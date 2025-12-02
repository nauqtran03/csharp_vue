using Microsoft.AspNetCore.Mvc;
using MISA.AssetManagement.Fresher.Core.Entities;
using MISA.AssetManagement.Fresher.Core.Interfaces.Service;

namespace MISA.AssetManagement.Fresher.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssetTypesController : BasesController<AssetType>
    {
        public AssetTypesController(IAssetTypeService service) : base(service)
        {
        }
    }
}
