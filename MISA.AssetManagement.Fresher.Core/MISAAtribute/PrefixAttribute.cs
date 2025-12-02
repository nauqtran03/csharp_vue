using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.AssetManagement.Fresher.Core.MISAAtribute
{
    /// <summary>
    /// Hiển thị tiền tố cho mã của một thực thể
    /// </summary>
    /// CreatedBy: TQQUAN (15/11/2025)
    public class PrefixAttribute : Attribute
    {
        public string Name { get; set; }
        public PrefixAttribute(string name)
        {
            Name = name;
        }
    }
}
