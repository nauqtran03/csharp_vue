using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.AssetManagement.Fresher.Core.MISAAtribute
{
    /// <summary>
    /// Hiển thị tương ứng tên bảng trong database với class entity
    /// </summary>
    /// CreatedBy: TQQUAN (15/11/2025)
    public class TableNameAttribute : Attribute
    {
        public string Name { get; set; }
        public TableNameAttribute(string name)
        {
            Name = name;
        }
    }
}
