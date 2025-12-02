using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.AssetManagement.Fresher.Core.Interfaces.Repository
{
    /// <summary>
    /// Interface Base Repository cho tất các entity
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IBaseRepo<T>
    {
        /// <summary>
        /// Lấy tất cả bản ghi
        /// </summary>
        /// <returns>Danh sách các bản ghi</returns>
        /// CreatedBy: TQQUAN (15/11/2025)
        IEnumerable<T> GetAll();

        /// <summary>
        /// Lấy bản ghi theo Id
        /// </summary>
        /// <param name="id">Id bản ghi cần lấy</param>
        /// <returns>Bản ghi</returns>
        /// CreatedBy: TQQUAN (15/11/2025)
        T GetById(Guid id);

        /// <summary>
        /// Lấy bản ghi theo mã duy nhất (UniqueAttribute)
        /// </summary>
        /// <param name="code">Giá trị mã duy nhất</param>
        /// <returns>Bản ghi nếu tồn tại, null nếu không</returns>
        /// CreatedBy: Cascade (20/11/2025)
        T GetByCode(string code);

        /// <summary>
        /// Xử lí thêm mới bản ghi
        /// </summary>
        /// <param name="entity">Dữ liệu cần thêm</param>
        /// <returns>1: Thành công, 0: Thất bai</returns>
        /// CreatedBy: TQQUAN (15/11/2025)
        int Insert(T entity);

        /// <summary>
        /// Xứ lí cập nhật bản ghi
        /// </summary>
        /// <param name="entity">Dữ liệu cần cập nhật</param>
        /// <param name="id">Id của bản ghi cập nhật</param>
        /// <returns>1: Thành công, 0: Thất bai</returns>
        /// CreatedBy: TQQUAN (15/11/2025)
        int Update(T entity, Guid id);

        /// <summary>
        /// Xử lí xóa bản ghi
        /// </summary>
        /// <param name="id">Id bản ghi cần xóa</param>
        /// <returns>1: Thành công, 0: Thất bai</returns>
        /// CreatedBy: TQQUAN (15/11/2025)
        int Delete(Guid id);

        /// <summary>
        /// Xử lý xóa nhiều bản ghi
        /// </summary>
        /// <param name="ids">Id của các bản ghi cần xóa</param>
        /// <returns>1: Thành công, 0: Thất bai</returns>
        /// CreatedBy: TQQUAN (15/11/2025)
        int DeleteMultiple(List<Guid> ids);
       
        /// <summary>
        /// Xử lý check mã đã tồn tại chưa
        /// </summary>
        /// <param name="entity">Dữ liệu cần kiểm tra</param>
        /// <param name="id">Id dữ liệu hiện tại cần kiểm tra</param>
        /// <returns>true - Mã đã tồn tại, false - Mã chưa tồn tại</returns>
        /// CreatedBy: TQQUAN (15/11/2025)
        bool CheckCodeExist(T entity, Guid? id = null);

        /// <summary>
        /// Hàm sinh mã mới theo tiền tố
        /// Công thức: Lấy cái mới nhất ra sau đó + 1 
        /// </summary>
        /// <returns>Mã tài sản mới</returns>
        /// CreatedBy: TQQUAN (15/11/2025)
        string GenerateNewCode();
    }
}
