using MISA.AssetManagement.Fresher.Core.MISAAtribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace MISA.AssetManagement.Fresher.Core.Entities
{
    /// <summary>
    /// Loại tài sản
    /// </summary>
    [TableNameAttribute("asset_type")]
    public class AssetType : CommonInfo
    {
        /// <summary>
        /// Id loại tài sản
        /// </summary>
        [ColumnNameAttribute("asset_type_id")]
        [PrimaryKeyAttribute]
        public Guid AssetTypeId { get; set; }

        /// <summary>
        /// Mã loại tài sản
        /// </summary>
        [UniqueAttribute("Mã loại tài sản")]
        [ColumnNameAttribute("asset_type_code")]
        public string AssetTypeCode { get; set; }

        /// <summary>
        /// Tên loại tài sản
        /// </summary>
        [ColumnNameAttribute("asset_type_name")]
        public string AssetTypeName { get; set; }

        /// <summary>
        /// Tên viết tắt loại tài sản
        /// </summary>
        [ColumnNameAttribute("asset_type_abbreviation")]
        public string AssetTypeAbbreviation { get; set; }

        /// <summary>
        /// Số năm sử dụng
        /// </summary>
        [ColumnNameAttribute("asset_type_lifetime")]
        public decimal AssetTypeLifeTime { get; set; }

        /// <summary>
        /// Tỉ lệ hao mòn (%)
        /// </summary>
        [ColumnNameAttribute("asset_type_depreciation_rate")]
        public decimal AssetTypeDepreciationRate { get; set; }
    }
}
