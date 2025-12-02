using System;
using System.Collections.Generic;

namespace MISA.AssetManagement.Fresher.Core.DTOs.Asset
{
    /// <summary>
    /// Kết quả phân trang danh sách tài sản
    /// </summary>
    public class AssetPagedResult
    {
        /// <summary>
        /// Danh sách tài sản của trang hiện tại
        /// </summary>
        public IEnumerable<AssetListItemDto> Items { get; set; }

        /// <summary>
        /// Tổng số bản ghi (sau khi filter)
        /// </summary>
        public int TotalRecords { get; set; }

        /// <summary>
        /// Trang hiện tại
        /// </summary>
        public int PageNumber { get; set; }

        /// <summary>
        /// Số bản ghi trên 1 trang
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// Tổng số trang
        /// </summary>
        public int TotalPages => (int)Math.Ceiling((double)TotalRecords / PageSize);

        /// <summary>
        /// Thống kê tổng hợp
        /// </summary>
        public AssetSummary Summary { get; set; }
    }

    /// <summary>
    /// Thống kê tổng hợp tài sản
    /// </summary>
    public class AssetSummary
    {
        public int QuantityTotal { get; set; }
        public decimal PriceTotal { get; set; }
        public decimal AnnualDepreciationTotal { get; set; }
        public decimal RemainingValueTotal { get; set; }
    }
}
