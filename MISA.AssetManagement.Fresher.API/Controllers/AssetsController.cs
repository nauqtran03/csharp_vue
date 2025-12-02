using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MISA.AssetManagement.Fresher.Core.Entities;
using Dapper;
using MISA.AssetManagement.Fresher.Core.MISAAtribute;
using MISA.AssetManagement.Fresher.Core.Interfaces.Service;
using MISA.AssetManagement.Fresher.Core.DTOs.Asset;
using MISA.AssetManagement.Fresher.Core.DTOs.Response;

namespace MISA.AssetManagement.Fresher.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class AssetsController : BasesController<Asset>
    {
        private readonly IAssetService _assetService;
        public AssetsController(IAssetService assetService) : base(assetService)
        {
            _assetService = assetService;
        }
        // Controller xử lí get dữ liệu phân trang, search, filter
        [HttpGet]
        [Route("list")]
        public IActionResult GetList(
            [FromQuery] string p_query = null,
            [FromQuery] string p_department_name = null,
            [FromQuery] string p_asset_type_name = null,
            [FromQuery] int p_page_number = 1,
            [FromQuery] int p_page_size = 20)
       {
            // Gọi hàm ở service để xử lí
            var result = _assetService.GetListWithFilter(
                p_query, 
                p_department_name, 
                p_asset_type_name, 
                p_page_number, 
                p_page_size);

            // Format response cho FE
            var response = new
            {
                data = result.Items,
                summary = result.Summary,
                totalRecords = result.TotalRecords,
                pageNumber = result.PageNumber,
                pageSize = result.PageSize,
                totalPages = result.TotalPages
            };

            return Ok(ServiceResponse<object>.Ok(response, "Lấy dữ liệu thành công"));
        }
    }
}
