using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.AssetManagement.Fresher.Core.MISAAtribute
{

    /// <summary>
    /// Hiển thị tên cột trong database tươn ứng với thuộc tính ở class entity
    /// <summary>
    /// CreatedBy: TQQUAN (15/11/2025)
    public class ColumnNameAttribute : Attribute
    {
        public string Name { get; set; }
        public ColumnNameAttribute(string name)
        {
            Name = name;
        }
    }
}
