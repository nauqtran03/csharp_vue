using Microsoft.AspNetCore.Mvc;
using MISA.AssetManagement.Fresher.Core.Entities;
using MISA.AssetManagement.Fresher.Core.Interfaces.Service;

namespace MISA.AssetManagement.Fresher.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : BasesController<Department>
    {
        public DepartmentsController(IBaseService<Department> baseService) : base(baseService)
        {
        }
    }
}
