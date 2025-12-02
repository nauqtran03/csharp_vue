using Microsoft.Extensions.Configuration;
using MISA.AssetManagement.Fresher.Core.Entities;
using MISA.AssetManagement.Fresher.Core.Interfaces.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.AssetManagement.Fresher.Infrastructure.Repositories
{
    public class AssetTypeRepo : BaseRepo<AssetType>, IAssetTypeRepo
    {
        public AssetTypeRepo(IConfiguration configuration) : base(configuration)
        {
        }
    }
}
