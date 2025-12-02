using MISA.AssetManagement.Fresher.Core.Interfaces.Repository;
using MISA.AssetManagement.Fresher.Core.Interfaces.Service;
using MISA.AssetManagement.Fresher.Core.MISAAtribute;
using MISA.Core.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MISA.AssetManagement.Fresher.Core.Services
{
    /// <summary>
    /// Class base service cho tất cả các entity, implement IBaseService
    /// </summary>
    /// <typeparam name="T">Loại entity</typeparam>
    /// CreatedBy: TQQUAN (15/11/2025)
    public class BaseService<T> : IBaseService<T>
    {
        readonly IBaseRepo<T> _baseRepo;
        
        /// <summary>
        /// Constructor khởi tạo BaseService
        /// </summary>
        /// <param name="baseRepo">Repository để thao tác với database</param>
        /// CreatedBy: TQQUAN (15/11/2025)
        public BaseService(IBaseRepo<T> baseRepo)
        {
            _baseRepo = baseRepo;
        }
        
        /// <summary>
        /// Xử lí xóa bản ghi
        /// </summary>
        /// <param name="id">Id bản ghi cần xóa</param>
        /// <returns>1: Thành công, 0: Thất bại</returns>
        /// CreatedBy: TQQUAN (15/11/2025)
        public int Delete(Guid id)
        {
           _baseRepo.GetById(id);
            return _baseRepo.Delete(id);
        }

        /// <summary>
        /// Xử lý xóa nhiều bản ghi
        /// </summary>
        /// <param name="ids">Danh sách Id của các bản ghi cần xóa</param>
        /// <returns>Số bản ghi đã xóa thành công</returns>
        /// CreatedBy: TQQUAN (15/11/2025)
        public int DeleteMultiple(List<Guid> ids)
        {
            foreach (var id in ids)
            {
                _baseRepo.GetById(id);
            }
            return _baseRepo.DeleteMultiple(ids);
        }

        /// <summary>
        /// Hàm sinh mã mới theo tiền tố
        /// Công thức: Lấy cái mới nhất ra sau đó + 1
        /// </summary>
        /// <returns>Mã mới</returns>
        /// CreatedBy: TQQUAN (15/11/2025)
        public string GenerateNewCode()
        {
            try
            {
                return _baseRepo.GenerateNewCode();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi sinh mã mới: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Lấy tất cả bản ghi
        /// </summary>
        /// <returns>Danh sách các bản ghi</returns>
        /// CreatedBy: TQQUAN (15/11/2025)
        public IEnumerable<T> GetAll()
        {
            return _baseRepo.GetAll();
        }

        /// <summary>
        /// Lấy bản ghi theo mã duy nhất (UniqueAttribute)
        /// </summary>
        /// <param name="code">Giá trị mã duy nhất</param>
        /// <returns>Bản ghi nếu tồn tại</returns>
        /// CreatedBy: TQQUAN (15/11/2025)
        public T GetByCode(string code)
        {
            var entity = _baseRepo.GetByCode(code);
            if (entity == null)
            {
                throw new Exception("Không tìm thấy bản ghi theo mã");
            }
            return entity;
        }

        /// <summary>
        /// Lấy bản ghi theo Id
        /// </summary>
        /// <param name="id">Id bản ghi cần lấy</param>
        /// <returns>Bản ghi</returns>
        /// CreatedBy: TQQUAN (15/11/2025)
        public T GetById(Guid id)
        {
            var entity = _baseRepo.GetById(id);
            if(entity == null)
            {
                throw new Exception("Không tìm thấy bản ghi");
            }
            return entity;
        }

        /// <summary>
        /// Xử lí thêm mới bản ghi
        /// </summary>
        /// <param name="entity">Dữ liệu cần thêm</param>
        /// <returns>1: Thành công, 0: Thất bại</returns>
        /// CreatedBy: TQQUAN (15/11/2025)
        public int Insert(T entity)
        {
            CustomValidate(entity);
            ValidateData(entity);
            return _baseRepo.Insert(entity);
        }

        /// <summary>
        /// Xử lí cập nhật bản ghi
        /// </summary>
        /// <param name="entity">Dữ liệu cần cập nhật</param>
        /// <param name="id">Id của bản ghi cập nhật</param>
        /// <returns>1: Thành công, 0: Thất bại</returns>
        /// CreatedBy: TQQUAN (15/11/2025)
        public int Update(T entity, Guid id)
        {
            CustomValidate(entity);
            ValidateData(entity);
            var result = _baseRepo.Update(entity, id);
            if (result == 0)
            {
                throw new NotFoundException("Không tìm thấy bản ghi để cập nhật");
            }
            else
            {
                return result;
            }
        }
        /// <summary>
        /// Hàm validate dùng chung
        /// </summary>
        /// <param name="entity">Dữ liệu cần validate</param>
        /// CreatedBy: TQQUAN (19/11/2025)
        public void ValidateData(T entity)
        {
            var props = entity.GetType().GetProperties().Where(p => Attribute.IsDefined(p, typeof(NotEmptyAttribute)));

            // Quét qua các thuộc tính sử dụng attribute Notempty
            foreach (var prop in props)
            {
                var propValue = prop.GetValue(entity);
                var nameDisplay = prop.Name;

                var attributes = prop.GetCustomAttributes(typeof(NotEmptyAttribute), true);
                if (attributes.Length > 0)
                {
                    nameDisplay = ((NotEmptyAttribute)attributes[0]).Name;
                }
                if (propValue == null || (string.IsNullOrEmpty(propValue.ToString())))
                {
                    throw new ValidateException($"{nameDisplay} không được để trống");
                }
            }
        }

        /// <summary>
        /// Hàm validate theo custom riêng cho từng entity
        /// </summary>
        /// <param name="entity">Dữ liệu cần validate</param>
        /// CreatedBy: TQQUAN (19/11/2025)
        public virtual void CustomValidate(T entity)
        {

        }
    }
}
