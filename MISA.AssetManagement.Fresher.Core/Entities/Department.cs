using MISA.AssetManagement.Fresher.Core.MISAAtribute;
using System;

namespace MISA.AssetManagement.Fresher.Core.Entities
{
    /// <summary>
    /// Bộ phận
    /// </summary>
    [TableNameAttribute("department")]
    public class Department
    {
        /// <summary>
        /// Id bộ phận
        /// </summary>
        [ColumnNameAttribute("department_id")]
        [PrimaryKeyAttribute]
        public Guid DepartmentId { get; set; }

        /// <summary>
        /// Mã bộ phận
        /// </summary>
        [UniqueAttribute("Mã bộ phận")]
        [ColumnNameAttribute("department_code")]
        public string DepartmentCode { get; set; }

        /// <summary>
        /// Tên bộ phận
        /// </summary>
        [ColumnNameAttribute("department_name")]
        [NotEmptyAttribute("Tên bộ phận")]
        public string DepartmentName { get; set; }

        /// <summary>
        /// Tên viết tắt bộ phận
        /// </summary>
        [ColumnNameAttribute("department_abbreviation")]
        public string DepartmentAbbreviation { get; set; }
    }
}
