using MISA.AssetManagement.Fresher.Core.MISAAtribute;
using System;

namespace MISA.AssetManagement.Fresher.Core.Entities
{
    /// <summary>
    /// Thông tin tài sản
    /// </summary>
    [TableNameAttribute("asset")]
    public class Asset : CommonInfo
    {

        /// <summary>
        /// Id tài sản
        /// </summary>
        [ColumnNameAttribute("asset_id")]
        [PrimaryKeyAttribute]
        public Guid AssetId { get; set; }

        /// <summary>
        /// Mã tài sản
        /// </summary>
        [PrefixAttribute("TS")]
        [UniqueAttribute("Mã tài sản")]
        [ColumnNameAttribute("asset_code")]
        [NotEmptyAttribute("Mã tài sản")]
        public string AssetCode { get; set; }

        /// <summary>
        /// Tên tài sản
        /// </summary>
        [ColumnNameAttribute("asset_name")]
        [NotEmptyAttribute("Tên tài sản")]
        public string AssetName { get; set; }

        /// <summary>
        /// Ngày mua
        /// </summary>
        [NotEmptyAttribute("Ngày mua")]
        [ColumnNameAttribute("asset_purchase_date")]
        public DateTime AssetPurchaseDate { get; set; }

        /// <summary>
        /// Ngày bắt đầy sử dụng
        /// </summary>
        [NotEmptyAttribute("Ngày bắt đầu sử dụng")]
        [ColumnNameAttribute("asset_start_date")]
        public DateTime AssetStartDate { get; set; }

        /// <summary>
        /// Năm sử dụng
        /// </summary>
        [NotEmptyAttribute("Năm sử dụng")]
        [ColumnNameAttribute("asset_use_year")]
        public decimal AssetUseYear { get; set; }

        /// <summary>
        /// Nguyên giá (VNĐ)
        /// </summary>
        [NotEmptyAttribute("Nguyên giá")]
        [ColumnNameAttribute("asset_price")]
        public decimal AssetPrice { get; set; }

        /// <summary>
        /// Tỉ lệ hao mòn theo năm (%)
        ///</summary>
        [ColumnNameAttribute("asset_annual_depreciation")]
        public decimal AssetAnnualDepreciation { get; set; }

        /// <summary>
        /// Số lượng tài sản
        /// </summary>
        [ColumnNameAttribute("asset_quantity")]
        [NotEmptyAttribute("Số lượng")]
        public int AssetQuantity { get; set; }

        /// <summary>
        /// Id bộ phân
        ///</summary>
        [NotEmptyAttribute("Bộ phận")]
        [ColumnNameAttribute("department_id")]
        public Guid DepartmentId { get; set; }

        /// <summary>
        /// Id loại tài sản
        ///</summary>
        [NotEmptyAttribute("Loại tài sản")]
        [ColumnNameAttribute("asset_type_id")]
        public Guid AssetTypeId { get; set; }
    }
}
