using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GlobalLead.API.Models.Entities
{
    /// <summary>
    /// 搜索缓存实体
    /// </summary>
    [Table("SearchCache")]
    public class SearchCache
    {
        /// <summary>
        /// 缓存ID
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CacheId { get; set; }
        
        /// <summary>
        /// 搜索关键词（唯一）
        /// </summary>
        [Required]
        [StringLength(500)]
        public string SearchKey { get; set; }
        
        /// <summary>
        /// 搜索参数哈希
        /// </summary>
        [Required]
        [StringLength(64)]
        public string SearchHash { get; set; }
        
        /// <summary>
        /// 搜索参数（JSON格式）
        /// </summary>
        public string SearchParameters { get; set; }
        
        /// <summary>
        /// 搜索结果（JSON格式）
        /// </summary>
        public string SearchResults { get; set; }
        
        /// <summary>
        /// 结果数量
        /// </summary>
        public int ResultCount { get; set; }
        
        /// <summary>
        /// 命中次数
        /// </summary>
        public int HitCount { get; set; } = 0;
        
        /// <summary>
        /// 最后访问时间
        /// </summary>
        public DateTime LastAccessed { get; set; } = DateTime.UtcNow;
        
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime ExpiresAt { get; set; } = DateTime.UtcNow.AddHours(1);
        
        /// <summary>
        /// 缓存大小（字节）
        /// </summary>
        public long CacheSize { get; set; }
        
        /// <summary>
        /// 缓存标签（JSON数组格式）
        /// </summary>
        public string Tags { get; set; }
    }
}