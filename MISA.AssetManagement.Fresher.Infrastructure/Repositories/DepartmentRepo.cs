using Microsoft.Extensions.Configuration;
using MISA.AssetManagement.Fresher.Core.Entities;
using MISA.AssetManagement.Fresher.Core.Interfaces.Repository;

namespace MISA.AssetManagement.Fresher.Infrastructure.Repositories
{
    public class DepartmentRepo : BaseRepo<Department>, IDepartmentRepo
    {
        public DepartmentRepo(IConfiguration configuration) : base(configuration)
        {
        }
    }
}
