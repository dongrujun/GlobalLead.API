using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GlobalLead.API.Models.Entities
{
    /// <summary>
    /// 审计日志实体
    /// </summary>
    [Table("AuditLogs")]
    public class AuditLog
    {
        /// <summary>
        /// 日志ID
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LogId { get; set; }
        
        /// <summary>
        /// 用户ID
        /// </summary>
        public int? UserId { get; set; }
        
        /// <summary>
        /// 操作类型
        /// </summary>
        [Required]
        [StringLength(50)]
        public string Action { get; set; }
        
        /// <summary>
        /// 实体类型
        /// </summary>
        [StringLength(50)]
        public string EntityType { get; set; }
        
        /// <summary>
        /// 实体ID
        /// </summary>
        public int? EntityId { get; set; }
        
        /// <summary>
        /// 实体名称
        /// </summary>
        [StringLength(200)]
        public string EntityName { get; set; }
        
        /// <summary>
        /// 旧值（JSON格式）
        /// </summary>
        public string OldValues { get; set; }
        
        /// <summary>
        /// 新值（JSON格式）
        /// </summary>
        public string NewValues { get; set; }
        
        /// <summary>
        /// 变更详情（JSON格式）
        /// </summary>
        public string Changes { get; set; }
        
        /// <summary>
        /// IP地址
        /// </summary>
        [StringLength(45)]
        public string IpAddress { get; set; }
        
        /// <summary>
        /// 用户代理
        /// </summary>
        [StringLength(500)]
        public string UserAgent { get; set; }
        
        /// <summary>
        /// 请求方法（GET, POST, PUT, DELETE等）
        /// </summary>
        [StringLength(10)]
        public string RequestMethod { get; set; }
        
        /// <summary>
        /// 请求路径
        /// </summary>
        [StringLength(500)]
        public string RequestPath { get; set; }
        
        /// <summary>
        /// 请求查询参数
        /// </summary>
        public string RequestQuery { get; set; }
        
        /// <summary>
        /// 请求体
        /// </summary>
        public string RequestBody { get; set; }
        
        /// <summary>
        /// 响应状态码
        /// </summary>
        public int? ResponseStatusCode { get; set; }
        
        /// <summary>
        /// 响应体
        /// </summary>
        public string ResponseBody { get; set; }
        
        /// <summary>
        /// 操作耗时（毫秒）
        /// </summary>
        public long? DurationMs { get; set; }
        
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuccess { get; set; } = true;
        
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
        /// 标签（JSON数组格式）
        /// </summary>
        public string Tags { get; set; }
        
        /// <summary>
        /// 时间戳
        /// </summary>
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        
        /// <summary>
        /// 关联用户
        /// </summary>
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}