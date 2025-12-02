using MISA.AssetManagement.Fresher.Core.MISAAtribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.AssetManagement.Fresher.Core.Entities
{
    /// <summary>
    /// Thông tin chung về người tạo, sửa đổi và thời gian tạo, sửa đổi
    /// </summary>
    public class CommonInfo
    {
        /// <summary>
        /// Người tạo
        /// </summary>
        [ColumnNameAttribute("created_by")]
        public string? CreatedBy { get; set; }

        /// <summary>
        /// Ngày tạo
        /// </summary>
        [ColumnNameAttribute("created_date")]
        public DateTime? CreatedDate { get; set; }

        /// <summary>
        /// Người thay đổi
        /// </summary>
        [ColumnNameAttribute("modified_by")]
        public string? ModifiedBy { get; set; }

        /// <summary>
        /// Ngày thay đổi
        /// </summary>
        [ColumnNameAttribute("modified_date")]
        public DateTime? ModifiedDate { get; set; }
    }
}
