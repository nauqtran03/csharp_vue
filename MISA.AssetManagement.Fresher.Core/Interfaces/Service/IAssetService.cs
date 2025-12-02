using MISA.AssetManagement.Fresher.Core.Entities;
using MISA.AssetManagement.Fresher.Core.DTOs.Asset;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.AssetManagement.Fresher.Core.Interfaces.Service
{
    /// <summary>
    /// Interface service cho Asset, kế thừa từ IBaseService
    /// </summary>
    /// CreatedBy: TQQUAN (15/11/2025)
    public interface IAssetService : IBaseService<Asset>
    {
        /// <summary>
        /// Lấy danh sách tài sản kèm tên loại tài sản và bộ phận
        /// </summary>
        /// <returns>Danh sách AssetListItemDto</returns>
        /// CreatedBy: TQQUAN (15/11/2025)
        IEnumerable<AssetListItemDto> GetListWithNames();
        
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
        AssetPagedResult GetListWithFilter(
            string query, 
            string departmentName, 
            string assetTypeName, 
            int pageNumber, 
            int pageSize);

        /// <summary>
        /// Validate format mã tài sản (phải là TS + số)
        /// </summary>
        /// <param name="assetCode">Mã tài sản cần validate</param>
        /// <returns>true nếu format hợp lệ, false nếu không hợp lệ</returns>
        /// CreatedBy: TQQUAN (27/11/2025)
        bool ValidateAssetCodeFormat(string assetCode);

        /// <summary>
        /// Kiểm tra mã tài sản đã tồn tại hay chưa
        /// </summary>
        /// <param name="assetCode">Mã tài sản cần kiểm tra</param>
        /// <param name="excludeId">Id tài sản cần loại trừ (dùng cho Update)</param>
        /// <returns>true nếu mã đã tồn tại, false nếu chưa tồn tại</returns>
        /// CreatedBy: TQQUAN (27/11/2025)
        bool CheckCodeExists(string assetCode, Guid? excludeId = null);
    }
}
