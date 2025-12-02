using MISA.AssetManagement.Fresher.Core.Entities;
using MISA.AssetManagement.Fresher.Core.Interfaces.Repository;
using MISA.AssetManagement.Fresher.Core.Interfaces.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.AssetManagement.Fresher.Core.Services
{
    public class AssetTypeService : BaseService<AssetType>, IAssetTypeService
    {
        public AssetTypeService(IBaseRepo<AssetType> baseRepo) : base(baseRepo)
        {
        }
    }
}
