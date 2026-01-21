using System.ComponentModel.DataAnnotations;

namespace GlobalLead.API.Models.ViewModels
{
    /// <summary>
    /// 企业搜索视图模型
    /// </summary>
    public class CompanySearchViewModel
    {
        /// <summary>
        /// 搜索关键词
        /// </summary>
        public string Keyword { get; set; }
        
        /// <summary>
        /// 国家
        /// </summary>
        public string Country { get; set; }
        
        /// <summary>
        /// 行业
        /// </summary>
        public string Industry { get; set; }
        
        /// <summary>
        /// 城市
        /// </summary>
        public string City { get; set; }
        
        /// <summary>
        /// 验证状态
        /// </summary>
        public bool? IsVerified { get; set; }
        
        /// <summary>
        /// 排序方式
        /// </summary>
        public string SortBy { get; set; } = "createdAt";
        
        /// <summary>
        /// 排序方向
        /// </summary>
        public string SortDirection { get; set; } = "desc";
        
        /// <summary>
        /// 页码
        /// </summary>
        [Range(1, int.MaxValue)]
        public int Page { get; set; } = 1;
        
        /// <summary>
        /// 每页大小
        /// </summary>
        [Range(1, 100)]
        public int PageSize { get; set; } = 20;
        
        /// <summary>
        /// 标签
        /// </summary>
        public List<string> Tags { get; set; } = new List<string>();
        
        /// <summary>
        /// 数据质量评分最小值
        /// </summary>
        [Range(0, 100)]
        public int? MinQualityScore { get; set; }
        
        /// <summary>
        /// 数据质量评分最大值
        /// </summary>
        [Range(0, 100)]
        public int? MaxQualityScore { get; set; }
        
        /// <summary>
        /// 创建时间范围开始
        /// </summary>
        public DateTime? CreatedAfter { get; set; }
        
        /// <summary>
        /// 创建时间范围结束
        /// </summary>
        public DateTime? CreatedBefore { get; set; }
    }
}