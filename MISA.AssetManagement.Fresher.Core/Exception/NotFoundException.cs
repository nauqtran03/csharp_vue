using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Core.Exceptions
{
    /// <summary>
    /// Exception được ném khi không tìm thấy bản ghi trong database
    /// Sử dụng cho các thao tác GetById, Update, Delete
    /// </summary>
    /// CreatedBy: TQQUAN (15/11/2025)
    public class NotFoundException : Exception
    {
        /// <summary>
        /// Constructor khởi tạo NotFoundException với message
        /// </summary>
        /// <param name="message">Thông báo lỗi</param>
        /// CreatedBy: TQQUAN (15/11/2025)
        public NotFoundException(string message)
            : base(message)
        {
        }
    }
}
