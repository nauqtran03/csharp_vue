using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.AssetManagement.Fresher.Core.MISAAtribute
{
    /// <summary>
    /// Attribute đánh dấu thuộc tính là duy nhất
    /// </summary>
    /// CreatedBy: TQQUAN (15/11/2025)
    public class UniqueAttribute : Attribute
    {
        public string Name { get; set; }
        public UniqueAttribute(string name)
        {
            Name = name;
        }
    }
}
