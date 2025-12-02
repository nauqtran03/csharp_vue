using Dapper;
using Microsoft.Extensions.Configuration;
using MISA.AssetManagement.Fresher.Core.Interfaces.Repository;
using MISA.AssetManagement.Fresher.Core.MISAAtribute;
using MISA.Core.Exceptions;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

namespace MISA.AssetManagement.Fresher.Infrastructure.Repositories
{
    /// <summary>
    /// Class base repository cho tất cả các entity, implement IBaseRepo
    /// </summary>
    /// <typeparam name="T">Loại entity</typeparam>
    /// CreatedBy: TQQUAN (15/11/2025)
    public class BaseRepo<T> : IBaseRepo<T>
    {
        protected readonly string connectionString;
        protected readonly string tableName;
        protected readonly string idFieldName;

        /// <summary>
        /// Constructor khởi tạo BaseRepo
        /// </summary>
        /// <param name="configuration">Configuration để lấy connection string</param>
        /// CreatedBy: TQQUAN (15/11/2025)
        public BaseRepo(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");

            var entityType = typeof(T);
            var tableNameAttribute = entityType.GetCustomAttributes(typeof(TableNameAttribute), true).FirstOrDefault() as TableNameAttribute;
            tableName = tableNameAttribute?.Name ?? entityType.Name.ToLower();
            idFieldName = $"{tableName}_id";
        }
        
        /// <summary>
        /// Tạo kết nối MySQL
        /// </summary>
        /// <returns>MySqlConnection</returns>
        /// CreatedBy: TQQUAN (15/11/2025)
        protected MySqlConnection CreateConnection()
        {
            return new MySqlConnection(connectionString);
        }
        
        /// <summary>
        /// Lấy tất cả bản ghi
        /// </summary>
        /// <returns>Danh sách các bản ghi</returns>
        /// CreatedBy: TQQUAN (15/11/2025)
        public IEnumerable<T> GetAll()
        {
            var sql = $"SELECT * FROM {tableName}";
            using (var connection = CreateConnection())
            {
                connection.Open();
                using (var command = new MySqlCommand(sql, connection))
                {
                    return connection.Query<T>(sql);
                }
            }
        }

        /// <summary>
        /// Lấy bản ghi theo Id
        /// </summary>
        /// <param name="id">Id bản ghi cần lấy</param>
        /// <returns>Bản ghi</returns>
        /// CreatedBy: TQQUAN (15/11/2025)
        public T GetById(Guid id)
        {
            var sql = $"SELECT * FROM {tableName} WHERE {idFieldName} = @Id";
            var parameters = new DynamicParameters();
            parameters.Add("@Id", id.ToString());
            using (var connection = CreateConnection())
            {
                return connection.QueryFirstOrDefault<T>(sql, parameters);
            }
        }

        /// <summary>
        /// Lấy bản ghi theo mã duy nhất (UniqueAttribute)
        /// </summary>
        /// <param name="code">Giá trị mã duy nhất</param>
        /// <returns>Bản ghi nếu tồn tại, null nếu không</returns>
        /// CreatedBy: TQQUAN (15/11/2025)
        public T GetByCode(string code)
        {
            // Xác định cột có UniqueAttribute (ví dụ: asset_type_code, department_code)
            var uniqueProp = typeof(T).GetProperties()
                .FirstOrDefault(p => Attribute.IsDefined(p, typeof(UniqueAttribute)));

            if (uniqueProp == null)
            {
                return default;
            }

            var columnAttr = uniqueProp.GetCustomAttribute<ColumnNameAttribute>();
            string columnName = columnAttr != null ? columnAttr.Name : uniqueProp.Name;

            // Trim và so sánh chính xác (case-sensitive)
            var sql = $"SELECT * FROM {tableName} WHERE TRIM({columnName}) = @Code COLLATE utf8mb4_bin LIMIT 1";
            var parameters = new DynamicParameters();
            parameters.Add("@Code", code?.Trim());

            using (var connection = CreateConnection())
            {
                return connection.QueryFirstOrDefault<T>(sql, parameters);
            }
        }

        /// <summary>
        /// Xử lí thêm mới bản ghi
        /// </summary>
        /// <param name="entity">Dữ liệu cần thêm</param>
        /// <returns>1: Thành công, 0: Thất bại</returns>
        /// CreatedBy: TQQUAN (15/11/2025)
        public int Insert(T entity)
        {
            // Kiểm tra mã đã tồn tại chưa
            if (CheckCodeExist(entity))
            {
                // Lấy tên field từ UniqueAttribute để hiển thị message
                var uniqueProp = entity.GetType().GetProperties()
                    .FirstOrDefault(p => Attribute.IsDefined(p, typeof(UniqueAttribute)));
                var uniqueAttr = uniqueProp?.GetCustomAttribute<UniqueAttribute>();
                var fieldName = uniqueAttr?.Name ?? uniqueProp?.Name ?? "Mã";
                var propValue = uniqueProp?.GetValue(entity);
                
                throw new ValidateException($"{fieldName} <{propValue}> đã tồn tại trong hệ thống.");
            }
            
            var props = entity.GetType().GetProperties();

            var columns = new List<string>();
            var values = new List<string>();

            foreach (var prop in props)
            {
                var primaryKeyAttr = prop.GetCustomAttribute<PrimaryKeyAttribute>();
                bool isPK = primaryKeyAttr != null;

                // Nếu là Guid PK tự sinh Guid cho entity 
                if (isPK && prop.PropertyType == typeof(Guid) && (prop.GetValue(entity) == null || (Guid)prop.GetValue(entity) == Guid.Empty))
                {
                    prop.SetValue(entity, Guid.NewGuid());
                }

                // Bỏ qua cột PK trong câu INSERT để dùng DEFAULT của DB
                if (isPK) continue;

                // Lấy tên cột để sinh danh sách cột
                var columnAttr = prop.GetCustomAttribute<ColumnNameAttribute>();
                string columnName = columnAttr?.Name ?? prop.Name;

                columns.Add(columnName);
                // Dùng tham số theo thuộc tính để Dapper map từ entity
                values.Add("@" + prop.Name);
            }

            var sql = $"INSERT INTO {tableName} ({string.Join(", ", columns)}) VALUES ({string.Join(", ", values)})";

            using (var conn = CreateConnection())
            {
                return conn.Execute(sql, entity);
            }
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
            // Kiểm tra mã đã tồn tại chưa (loại trừ chính bản ghi đang update)
            if (CheckCodeExist(entity, id))
            {
                // Lấy tên field từ UniqueAttribute để hiển thị message
                var uniqueProp = entity.GetType().GetProperties()
                    .FirstOrDefault(p => Attribute.IsDefined(p, typeof(UniqueAttribute)));
                var uniqueAttr = uniqueProp?.GetCustomAttribute<UniqueAttribute>();
                var fieldName = uniqueAttr?.Name ?? uniqueProp?.Name ?? "Mã";
                var propValue = uniqueProp?.GetValue(entity);
                
                throw new ValidateException($"{fieldName} <{propValue}> đã tồn tại trong hệ thống.");
            }
            
            var props = entity.GetType().GetProperties();
            var setClauses = new List<string>();
            DynamicParameters parameters = new DynamicParameters();

            string primaryKeyColumn = null;
            object primaryKeyValue = null;

            foreach (var prop in props)
            {
                // Lấy attribute PrimaryKey 
                var primaryKeyAttr = prop.GetCustomAttribute<PrimaryKeyAttribute>();
                var columnAttr = prop.GetCustomAttribute<ColumnNameAttribute>();
                string columnName = columnAttr != null ? columnAttr.Name : prop.Name;

                //Nếu có primarykey thì bỏ qua tiếp chạy
                if (primaryKeyAttr != null)
                {
                    primaryKeyColumn = columnName;
                    continue;  
                }
                
                // Sử dụng tên thuộc tính (PascalCase) làm tên tham số để Dapper map từ entity
                setClauses.Add($"{columnName} = @{prop.Name}");
            }
            var pkProp = entity.GetType().GetProperties().FirstOrDefault(p => Attribute.IsDefined(p, typeof(PrimaryKeyAttribute)));
            if (pkProp != null && pkProp.PropertyType == typeof(Guid))
            {
                pkProp.SetValue(entity, id);
            }

            // WHERE sử dụng tên cột PK, nhưng tham số dùng tên thuộc tính PK (ví dụ: asset_id = @AssetId)
            var sql = $"UPDATE {tableName} SET {string.Join(", ", setClauses)} WHERE {primaryKeyColumn} = @{pkProp.Name}";

            using (var conn = CreateConnection())
            {
                return conn.Execute(sql, entity);
            }
        }
        
        /// <summary>
        /// Xử lí xóa bản ghi
        /// </summary>
        /// <param name="id">Id bản ghi cần xóa</param>
        /// <returns>1: Thành công, 0: Thất bại</returns>
        /// CreatedBy: TQQUAN (15/11/2025)
        public int Delete(Guid id)
        {
            var sql = $"DELETE FROM {tableName} WHERE {idFieldName} = @Id";
            var parameters = new DynamicParameters();
            parameters.Add("@Id", id.ToString());

            using (var connection = CreateConnection())
            {
                connection.Open();
                using (var command = new MySqlCommand(sql, connection))
                {
                    return connection.Execute(sql, parameters);
                }
            }
        }

        /// <summary>
        /// Xử lý xóa nhiều bản ghi
        /// </summary>
        /// <param name="ids">Danh sách Id của các bản ghi cần xóa</param>
        /// <returns>Số bản ghi đã xóa thành công</returns>
        /// CreatedBy: TQQUAN (15/11/2025)
        public int DeleteMultiple(List<Guid> ids)
        {
            var sql = $"DELETE FROM {tableName} WHERE {idFieldName} IN @Ids";
            var parameters = new DynamicParameters();
            parameters.Add("@Ids", ids.Select(id => id.ToString()).ToList());
            using (var connection = CreateConnection())
            {
                return connection.Execute(sql, parameters);
            }
        }

        /// <summary>
        /// Xử lý check mã đã tồn tại chưa (Optimized version)
        /// </summary>
        /// <param name="entity">Dữ liệu cần kiểm tra</param>
        /// <param name="id">Id dữ liệu hiện tại cần kiểm tra (dùng cho Update)</param>
        /// <returns>true - Mã đã tồn tại, false - Mã chưa tồn tại</returns>
        /// CreatedBy: TQQUAN (15/11/2025)
        /// ModifiedBy: TQQUAN (27/11/2025)
        public bool CheckCodeExist(T entity, Guid? id = null)
        {
            // Lấy property có UniqueAttribute 
            var uniqueProp = typeof(T).GetProperties()
                .FirstOrDefault(p => Attribute.IsDefined(p, typeof(UniqueAttribute)));

            if (uniqueProp == null)
                return false;

            // Lấy tên cột được set trong Entity Asset
            var columnAttr = uniqueProp.GetCustomAttribute<ColumnNameAttribute>();
            string columnName = columnAttr?.Name ?? uniqueProp.Name;
            var propValue = uniqueProp.GetValue(entity);

            // Nếu giá trị null hoặc empty, không cần check
            if (propValue == null || string.IsNullOrWhiteSpace(propValue.ToString()))
                return false;

            // Build SQL
            string sql;

            // Chống Injection SQL
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("PropValue", propValue);

            if (id.HasValue)
            {
                // Lấy PK column name
                var pkProp = typeof(T).GetProperties()
                    .FirstOrDefault(p => Attribute.IsDefined(p, typeof(PrimaryKeyAttribute)));
                var pkColumn = pkProp?.GetCustomAttribute<ColumnNameAttribute>()?.Name ?? pkProp?.Name;

                sql = $"SELECT EXISTS(SELECT 1 FROM {tableName} WHERE {columnName} = @PropValue AND {pkColumn} <> @Id LIMIT 1)";
                parameters.Add("Id", id.Value);
            }
            else
            {
                // Câu lệnh sql check code tồn tại
                sql = $"SELECT EXISTS(SELECT 1 FROM {tableName} WHERE {columnName} = @PropValue LIMIT 1)";
            }

            // Execute query
            using (var connection = new MySqlConnection(connectionString))
            {
                return connection.ExecuteScalar<bool>(sql, parameters);
            }
        }


        /// <summary>
        /// Xử lý lấy thông tin prefix từ unique attribute
        /// </summary>
        /// <returns>Tên cột (columnName) và tiền tố (prefix)</returns>
        /// <exception cref="Exception">Ném ngoại lệ nếu không tìm thấy UniqueAttribute</exception>
        /// CreatedBy: TQQUAN (19/11/2025)
        public static object GetPrefix()
        {
            var type = typeof(T);
            var UProp = type.GetProperties()
                .FirstOrDefault(prop => Attribute.IsDefined(prop, typeof(UniqueAttribute)));

            if (UProp == null)
            {
                throw new Exception($"Entity {type.Name} không có thuộc tính nào được đánh dấu là [UniqueAttribute].");
            }
            var columnAttr = UProp.GetCustomAttribute<ColumnNameAttribute>();
            var columnName = columnAttr?.Name ?? UProp.Name.ToLower();

            var prefixAttr = UProp.GetCustomAttribute<PrefixAttribute>();
            var prefix = prefixAttr?.Name ?? string.Empty;

            return new
            {
                columnName,
                prefix
            };
        }
        
        /// <summary>
        /// Hàm sinh mã mới theo tiền tố
        /// Công thức: Lấy cái mới nhất ra sau đó + 1
        /// </summary>
        /// <returns>Mã mới</returns>
        /// CreatedBy: TQQUAN (15/11/2025)
        public string GenerateNewCode()
        {
            dynamic prefixInfo = GetPrefix();
            var sql = @$"SELECT {prefixInfo.columnName} FROM {tableName} WHERE {prefixInfo.columnName} LIKE '{prefixInfo.prefix}%' ORDER BY {prefixInfo.columnName} DESC LIMIT 1;
            ";

            using (var connection = new MySqlConnection(connectionString))
            {
                // Lấy trực tiếp chuỗi code
                var code = connection.QueryFirstOrDefault<string>(sql);

                if (string.IsNullOrEmpty(code))
                {
                    // Nếu chưa có dữ liệu, bắt đầu từ TS001
                    return $"{prefixInfo.prefix}00001";
                }

                // Tách phần chữ và phần số
                var match = Regex.Match(code, @"^([A-Za-z]+)(\d+)$");
                if (match.Success)
                {
                    string prefix = match.Groups[1].Value; // TS
                    string numberPart = match.Groups[2].Value;  // VD: 001

                    int number = int.Parse(numberPart) + 1;

                    // numberPart.Length: số chứ số tối thiểu
                    // nếu number.length < numberPart.Length thì sẽ thêm số 0 vào trước
                    // ngược lại thì không cần thêm số 0 và giữ nguyên 

                    string newCode = $"{prefix}{number.ToString(new string('0', numberPart.Length))}";

                    return newCode;
                }
                return code;
            }
        }
    }
}
