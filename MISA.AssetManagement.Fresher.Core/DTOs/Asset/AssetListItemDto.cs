using System;

namespace MISA.AssetManagement.Fresher.Core.DTOs.Asset
{
    /// <summary>
    /// DTO danh sách tài sản (đã join) theo yêu cầu hiển thị
    /// </summary>
    public class AssetListItemDto
    {
        public Guid AssetId { get; set; }
        public string AssetCode { get; set; }
        public string AssetName { get; set; }
        public string AssetTypeName { get; set; }
        public string DepartmentName { get; set; }
        public int AssetQuantity { get; set; }
        public decimal AssetPrice { get; set; }
        public decimal AssetTypeLifeTime { get; set; }
        public decimal AssetAnnualDepreciation { get; set; }
        public decimal ResidualValue { get; set; }
    }
}
