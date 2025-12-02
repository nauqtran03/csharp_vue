using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Core.Exceptions
{
    /// <summary>
    /// Exception được ném khi dữ liệu không hợp lệ (validation failed)
    /// Sử dụng cho các thao tác Insert, Update với dữ liệu không đúng quy tắc
    /// </summary>
    /// CreatedBy: TQQUAN (15/11/2025)
    public class ValidateException : Exception
    {
        /// <summary>
        /// Constructor khởi tạo ValidateException với message
        /// </summary>
        /// <param name="message">Thông báo lỗi validation</param>
        /// CreatedBy: TQQUAN (15/11/2025)
        public ValidateException(string message)
            : base(message)
        {

        }
    }
}
