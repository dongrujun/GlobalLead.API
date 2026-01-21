using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GlobalLead.API.Models.Entities
{
    /// <summary>
    /// 导出任务实体
    /// </summary>
    [Table("ExportJobs")]
    public class ExportJob
    {
        /// <summary>
        /// 任务ID
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int JobId { get; set; }
        
        /// <summary>
        /// 用户ID
        /// </summary>
        [Required]
        public int UserId { get; set; }
        
        /// <summary>
        /// 导出类型（companies, contacts, analysis等）
        /// </summary>
        [Required]
        [StringLength(50)]
        public string ExportType { get; set; }
        
        /// <summary>
        /// 导出格式（csv, excel, json, pdf）
        /// </summary>
        [Required]
        [StringLength(20)]
        public string Format { get; set; }
        
        /// <summary>
        /// 任务状态（pending, processing, completed, failed, cancelled）
        /// </summary>
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "pending";
        
        /// <summary>
        /// 进度百分比（0-100）
        /// </summary>
        [Range(0, 100)]
        public int Progress { get; set; } = 0;
        
        /// <summary>
        /// 文件路径
        /// </summary>
        [StringLength(500)]
        public string FilePath { get; set; }
        
        /// <summary>
        /// 文件大小（字节）
        /// </summary>
        public long? FileSize { get; set; }
        
        /// <summary>
        /// 下载URL
        /// </summary>
        [StringLength(500)]
        public string DownloadUrl { get; set; }
        
        /// <summary>
        /// 下载次数
        /// </summary>
        public int DownloadCount { get; set; } = 0;
        
        /// <summary>
        /// 筛选条件（JSON格式）
        /// </summary>
        public string Filters { get; set; }
        
        /// <summary>
        /// 排序条件（JSON格式）
        /// </summary>
        public string SortOptions { get; set; }
        
        /// <summary>
        /// 选择的字段（JSON数组格式）
        /// </summary>
        public string SelectedFields { get; set; }
        
        /// <summary>
        /// 总记录数
        /// </summary>
        public int TotalRecords { get; set; }
        
        /// <summary>
        /// 已处理记录数
        /// </summary>
        public int ProcessedRecords { get; set; }
        
        /// <summary>
        /// 开始处理时间
        /// </summary>
        public DateTime? StartedAt { get; set; }
        
        /// <summary>
        /// 完成时间
        /// </summary>
        public DateTime? CompletedAt { get; set; }
        
        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrorMessage { get; set; }
        
        /// <summary>
        /// 错误堆栈
        /// </summary>
        public string ErrorStackTrace { get; set; }
        
        /// <summary>
        /// 元数据（JSON格式）
        /// </summary>
        public string Metadata { get; set; }
        
        /// <summary>
        /// 通知设置（JSON格式）
        /// </summary>
        public string NotificationSettings { get; set; }
        
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? UpdatedAt { get; set; }
        
        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime? ExpiresAt { get; set; }
        
        /// <summary>
        /// 关联用户
        /// </summary>
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}