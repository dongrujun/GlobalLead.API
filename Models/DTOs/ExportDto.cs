using System.ComponentModel.DataAnnotations;

namespace GlobalLead.API.Models.DTOs
{
    /// <summary>
    /// 导出任务DTO
    /// </summary>
    public class ExportJobDto
    {
        /// <summary>
        /// 任务ID
        /// </summary>
        public int JobId { get; set; }
        
        /// <summary>
        /// 导出类型
        /// </summary>
        public string ExportType { get; set; }
        
        /// <summary>
        /// 导出格式
        /// </summary>
        public string Format { get; set; }
        
        /// <summary>
        /// 任务状态
        /// </summary>
        public string Status { get; set; }
        
        /// <summary>
        /// 进度百分比
        /// </summary>
        public int Progress { get; set; }
        
        /// <summary>
        /// 文件大小
        /// </summary>
        public long? FileSize { get; set; }
        
        /// <summary>
        /// 下载URL
        /// </summary>
        public string DownloadUrl { get; set; }
        
        /// <summary>
        /// 下载次数
        /// </summary>
        public int DownloadCount { get; set; }
        
        /// <summary>
        /// 总记录数
        /// </summary>
        public int TotalRecords { get; set; }
        
        /// <summary>
        /// 已处理记录数
        /// </summary>
        public int ProcessedRecords { get; set; }
        
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; }
        
        /// <summary>
        /// 完成时间
        /// </summary>
        public DateTime? CompletedAt { get; set; }
        
        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrorMessage { get; set; }
    }
    
    /// <summary>
    /// 导出请求DTO
    /// </summary>
    public class ExportRequest
    {
        /// <summary>
        /// 导出类型
        /// </summary>
        [Required]
        public string ExportType { get; set; }
        
        /// <summary>
        /// 导出格式
        /// </summary>
        [Required]
        public string Format { get; set; } = "excel";
        
        /// <summary>
        /// 筛选条件
        /// </summary>
        public Dictionary<string, object> Filters { get; set; } = new Dictionary<string, object>();
        
        /// <summary>
        /// 排序条件
        /// </summary>
        public Dictionary<string, string> SortOptions { get; set; } = new Dictionary<string, string>();
        
        /// <summary>
        /// 选择的字段
        /// </summary>
        public List<string> SelectedFields { get; set; } = new List<string>();
        
        /// <summary>
        /// 是否包含标题行
        /// </summary>
        public bool IncludeHeaders { get; set; } = true;
        
        /// <summary>
        /// 是否压缩
        /// </summary>
        public bool Compress { get; set; } = false;
        
        /// <summary>
        /// 文件编码
        /// </summary>
        public string Encoding { get; set; } = "UTF-8";
        
        /// <summary>
        /// 自定义文件名
        /// </summary>
        public string CustomFileName { get; set; }
        
        /// <summary>
        /// 通知设置
        /// </summary>
        public ExportNotificationSettings NotificationSettings { get; set; }
    }
    
    /// <summary>
    /// 导出通知设置
    /// </summary>
    public class ExportNotificationSettings
    {
        /// <summary>
        /// 是否发送邮件通知
        /// </summary>
        public bool SendEmail { get; set; } = true;
        
        /// <summary>
        /// 是否发送站内通知
        /// </summary>
        public bool SendInApp { get; set; } = true;
        
        /// <summary>
        /// 自定义邮件主题
        /// </summary>
        public string EmailSubject { get; set; }
    }
}