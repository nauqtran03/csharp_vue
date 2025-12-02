using Microsoft.Extensions.Configuration;
using Dapper;
using MISA.AssetManagement.Fresher.Core.Entities;
using MISA.AssetManagement.Fresher.Core.Interfaces.Repository;
using MISA.AssetManagement.Fresher.Core.DTOs.Asset;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.AssetManagement.Fresher.Infrastructure.Repositories
{
    /// <summary>
    /// Repository cho Asset, kế thừa từ BaseRepo và implement IAssetRepo
    /// </summary>
    /// CreatedBy: TQQUAN (15/11/2025)
    public class AssetRepo : BaseRepo<Asset>, IAssetRepo
    {
        /// <summary>
        /// Constructor khởi tạo AssetRepo
        /// </summary>
        /// <param name="configuration">Configuration để lấy connection string</param>
        /// CreatedBy: TQQUAN (15/11/2025)
        public AssetRepo(IConfiguration configuration) : base(configuration)
        {
        }

        /// <summary>
        /// Lấy danh sách tài sản kèm tên loại tài sản và bộ phận
        /// Sử dụng LEFT JOIN để lấy thông tin từ các bảng liên quan
        /// </summary>
        /// <returns>Danh sách AssetListItemDto</returns>
        /// CreatedBy: TQQUAN (15/11/2025)
        public IEnumerable<AssetListItemDto> GetListWithNames()
        {
            var sql = @"SELECT 
                            a.asset_id AS AssetId,
                            a.asset_code AS AssetCode,
                            a.asset_name AS AssetName,
                            at.asset_type_name AS AssetTypeName,
                            at.asset_type_lifetime AS AssetTypeLifeTime,
                            d.department_name AS DepartmentName,
                            a.asset_quantity AS AssetQuantity,
                            a.asset_price AS AssetPrice,
                            (a.asset_price * (at.asset_type_depreciation_rate)/100) AS AssetAnnualDepreciation,
                            (a.asset_price - (a.asset_price * (at.asset_type_depreciation_rate)/100)) AS ResidualValue
                        FROM asset a
                        LEFT JOIN department d ON a.department_id = d.department_id
                        LEFT JOIN asset_type at ON a.asset_type_id = at.asset_type_id";

            using (var conn = CreateConnection())
            {
                return conn.Query<AssetListItemDto>(sql);
            }
        }

        /// <summary>
        /// Lấy danh sách tài sản có phân trang, lọc và tính tổng hợp
        /// Thực hiện 3 queries: 
        /// 1. Đếm tổng số bản ghi
        /// 2. Lấy dữ liệu phân trang
        /// 3. Tính tổng hợp (summary)
        /// </summary>
        /// <param name="query">Từ khóa tìm kiếm (mã hoặc tên tài sản)</param>
        /// <param name="departmentName">Tên bộ phận để lọc</param>
        /// <param name="assetTypeName">Tên loại tài sản để lọc</param>
        /// <param name="pageNumber">Số trang hiện tại</param>
        /// <param name="pageSize">Số bản ghi trên mỗi trang</param>
        /// <returns>AssetPagedResult chứa danh sách tài sản, thông tin phân trang và tổng hợp</returns>
        /// CreatedBy: TQQUAN (15/11/2025)
        public AssetPagedResult GetListWithFilter(
            string query, 
            string departmentName, 
            string assetTypeName, 
            int pageNumber, 
            int pageSize)
        {
            using (var conn = CreateConnection())
            {
                // Xây dựng điều kiện WHERE động
                var whereConditions = new List<string>();
                var parameters = new DynamicParameters();

                // Tìm trong mã và tên tài sản
                if (!string.IsNullOrWhiteSpace(query))
                {
                    whereConditions.Add("(a.asset_code LIKE @Query OR a.asset_name LIKE @Query)");
                    parameters.Add("Query", $"%{query}%");
                }

                // Lọc theo tên bộ phận
                if (!string.IsNullOrWhiteSpace(departmentName))
                {
                    whereConditions.Add("d.department_name = @DepartmentName");
                    parameters.Add("DepartmentName", departmentName);
                }

                // Lọc theo tên loại tài sản
                if (!string.IsNullOrWhiteSpace(assetTypeName))
                {
                    whereConditions.Add("at.asset_type_name = @AssetTypeName");
                    parameters.Add("AssetTypeName", assetTypeName);
                }

                var whereClause = whereConditions.Count > 0 
                    ? "WHERE " + string.Join(" AND ", whereConditions) 
                    : "";

                // Tính tổng các bản ghi 
                var countSql = $@"
                    SELECT COUNT(*) 
                    FROM asset a
                    LEFT JOIN department d ON a.department_id = d.department_id
                    LEFT JOIN asset_type at ON a.asset_type_id = at.asset_type_id
                    {whereClause}";

                var totalRecords = conn.ExecuteScalar<int>(countSql, parameters);

                // Lấy dữ liêu phân trang
                var offset = (pageNumber - 1) * pageSize;
                parameters.Add("Offset", offset);
                parameters.Add("PageSize", pageSize);

                var dataSql = $@"
                    SELECT 
                        a.asset_id AS AssetId,
                        a.asset_code AS AssetCode,
                        a.asset_name AS AssetName,
                        at.asset_type_name AS AssetTypeName,
                        at.asset_type_lifetime AS AssetTypeLifeTime,
                        d.department_name AS DepartmentName,
                        a.asset_quantity AS AssetQuantity,
                        a.asset_price AS AssetPrice,
                        (a.asset_price * (at.asset_type_depreciation_rate)/100) AS AssetAnnualDepreciation,
                        (a.asset_price - (a.asset_price * (at.asset_type_depreciation_rate)/100)) AS ResidualValue
                    FROM asset a
                    LEFT JOIN department d ON a.department_id = d.department_id
                    LEFT JOIN asset_type at ON a.asset_type_id = at.asset_type_id
                    {whereClause}
                    ORDER BY a.asset_code DESC
                    LIMIT @PageSize OFFSET @Offset";

                var items = conn.Query<AssetListItemDto>(dataSql, parameters);

                // Tính tổng của các trường
                var summarySql = $@"
                    SELECT 
                        COALESCE(SUM(a.asset_quantity), 0) AS QuantityTotal,
                        COALESCE(SUM(a.asset_price), 0) AS PriceTotal,
                        COALESCE(SUM(a.asset_price * (at.asset_type_depreciation_rate)/100), 0) AS AnnualDepreciationTotal,
                        COALESCE(SUM(a.asset_price - (a.asset_price * (at.asset_type_depreciation_rate)/100)), 0) AS RemainingValueTotal
                    FROM asset a
                    LEFT JOIN department d ON a.department_id = d.department_id
                    LEFT JOIN asset_type at ON a.asset_type_id = at.asset_type_id
                    {whereClause}";

                var summary = conn.QueryFirstOrDefault<AssetSummary>(summarySql, parameters);

                return new AssetPagedResult
                {
                    Items = items,
                    TotalRecords = totalRecords,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    Summary = summary ?? new AssetSummary()
                };
            }
        }

        /// <summary>
        /// Kiểm tra mã tài sản đã tồn tại hay chưa
        /// </summary>
        /// <param name="assetCode">Mã tài sản cần kiểm tra</param>
        /// <param name="excludeId">Id tài sản cần loại trừ (dùng cho Update)</param>
        /// <returns>true nếu mã đã tồn tại, false nếu chưa tồn tại</returns>
        /// CreatedBy: TQQUAN (27/11/2025)
        public bool CheckCodeExists(string assetCode, Guid? excludeId = null)
        {
            using (var conn = CreateConnection())
            {
                var sql = "SELECT EXISTS(SELECT 1 FROM asset WHERE TRIM(asset_code) = @AssetCode COLLATE utf8mb4_bin";
                var parameters = new DynamicParameters();
                parameters.Add("AssetCode", assetCode?.Trim());

                // Nếu có excludeId (trường hợp Update), loại trừ bản ghi đó
                if (excludeId.HasValue)
                {
                    sql += " AND asset_id <> @ExcludeId";
                    parameters.Add("ExcludeId", excludeId.Value);
                }

                sql += ")";

                return conn.ExecuteScalar<bool>(sql, parameters);
            }
        }
    }
}
