using Microsoft.AspNetCore.Http;
using MISA.AssetManagement.Fresher.Core.DTOs.Response;
using MISA.Core.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MISA.AssetManagement.Fresher.Core.Exceptions
{
    /// <summary>
    /// Middleware xử lý exception tập trung cho toàn ứng dụng
    /// Bắt và chuyển đổi các exception thành response chuẩn cho FE
    /// </summary>
    /// CreatedBy: TQQUAN (15/11/2025)
    public class ValidateExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        
        /// <summary>
        /// Constructor khởi tạo ValidateExceptionMiddleware
        /// </summary>
        /// <param name="next">RequestDelegate tiếp theo trong pipeline</param>
        /// CreatedBy: TQQUAN (15/11/2025)
        public ValidateExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        /// <summary>
        /// Xử lý request và bắt các exception
        /// - NotFoundException: Trả về StatusCode 200 với ServiceResponse.Error
        /// - ValidateException: Trả về StatusCode 200 với ServiceResponse.Error
        /// - Exception khác: Trả về StatusCode 500 với message
        /// </summary>
        /// <param name="context">HttpContext của request hiện tại</param>
        /// CreatedBy: TQQUAN (15/11/2025)
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (NotFoundException ex)
            {
                context.Response.StatusCode = 200;
                context.Response.ContentType = "application/json";
                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };

                var json = JsonSerializer.Serialize(ServiceResponse<object>.Error(ex.Message, ex.Message), options);
                await context.Response.WriteAsync(json);
            }
            catch (ValidateException ex)
            {
                context.Response.StatusCode = 200;
                context.Response.ContentType = "application/json";
                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };

                var json = JsonSerializer.Serialize(ServiceResponse<object>.Error(ex.Message, ex.Message), options);
                await context.Response.WriteAsync(json);
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = 500;
                await context.Response.WriteAsync(ex.Message);
            }

        }
    }
}
