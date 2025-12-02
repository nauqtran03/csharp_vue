using MISA.AssetManagement.Fresher.Core.Entities;
using MISA.AssetManagement.Fresher.Core.Interfaces.Repository;
using MISA.AssetManagement.Fresher.Core.Interfaces.Service;
using MISA.AssetManagement.Fresher.Core.DTOs.Asset;
using MISA.Core.Exceptions;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace MISA.AssetManagement.Fresher.Core.Services
{
    /// <summary>
    /// Service cho Asset, kế thừa từ BaseService và implement IAssetService
    /// </summary>
    /// CreatedBy: TQQUAN (15/11/2025)
    public class AssetService : BaseService<Asset>, IAssetService
    {
        private readonly IAssetRepo _assetRepo;
        
        /// <summary>
        /// Constructor khởi tạo AssetService
        /// </summary>
        /// <param name="assetRepo">Asset repository để thao tác với database</param>
        /// CreatedBy: TQQUAN (15/11/2025)
        public AssetService(IAssetRepo assetRepo) : base(assetRepo)
        {
            _assetRepo = assetRepo;
        }

        /// <summary>
        /// Lấy danh sách tài sản kèm tên loại tài sản và bộ phận
        /// </summary>
        /// <returns>Danh sách AssetListItemDto</returns>
        /// CreatedBy: TQQUAN (15/11/2025)
        public IEnumerable<AssetListItemDto> GetListWithNames()
        {
            return _assetRepo.GetListWithNames();
        }

        /// <summary>
        /// Lấy danh sách tài sản có phân trang và lọc
        /// </summary>
        /// <param name="query">Từ khóa tìm kiếm (mã hoặc tên tài sản)</param>
        /// <param name="departmentName">Tên bộ phận để lọc</param>
        /// <param name="assetTypeName">Tên loại tài sản để lọc</param>
        /// <param name="pageNumber">Số trang hiện tại</param>
        /// <param name="pageSize">Số bản ghi trên mỗi trang</param>
        /// <returns>AssetPagedResult chứa danh sách tài sản và thông tin phân trang</returns>
        /// CreatedBy: TQQUAN (15/11/2025)
        public AssetPagedResult GetListWithFilter(
            string query, 
            string departmentName, 
            string assetTypeName, 
            int pageNumber, 
            int pageSize)
        {
            return _assetRepo.GetListWithFilter(query, departmentName, assetTypeName, pageNumber, pageSize);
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
            return _assetRepo.CheckCodeExists(assetCode, excludeId);
        }

        /// <summary>
        /// Override CustomValidate để validate format mã tài sản
        /// Phương thức này được gọi tự động từ Insert/Update của BaseService
        /// </summary>
        /// <param name="entity">Dữ liệu tài sản cần validate</param>
        /// <exception cref="ValidateException">Ném ngoại lệ nếu format không hợp lệ</exception>
        /// CreatedBy: TQQUAN (27/11/2025)
        public override void CustomValidate(Asset entity)
        {
            // Validate format mã tài sản (phải là TS + số)
            if (!ValidateAssetCodeFormat(entity.AssetCode))
            {
                throw new ValidateException("Mã tài sản không đúng định dạng.");
            }
        }

        /// <summary>
        /// Validate format mã tài sản (phải là TS + số)
        /// Ví dụ hợp lệ: TS00001, TS12345
        /// Ví dụ không hợp lệ: AS00001, TSRA00001, TS, 00001
        /// </summary>
        /// <param name="assetCode">Mã tài sản cần validate</param>
        /// <returns>true nếu format hợp lệ, false nếu không hợp lệ</returns>
        /// CreatedBy: TQQUAN (27/11/2025)
        public bool ValidateAssetCodeFormat(string assetCode)
        {
            if (string.IsNullOrWhiteSpace(assetCode))
            {
                return false;
            }

            // Pattern: Bắt đầu bằng "TS" theo sau bởi ít nhất 1 chữ số
            var pattern = @"^TS\d+$";
            return Regex.IsMatch(assetCode.Trim(), pattern);
        }
    }
}
