using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GlobalLead.API.Models.Entities
{
    /// <summary>
    /// 沟通记录实体
    /// </summary>
    [Table("Communications")]
    public class Communication : BaseEntity
    {
        /// <summary>
        /// 沟通记录ID
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CommunicationId { get; set; }
        
        /// <summary>
        /// 关联实体类型（company, contact）
        /// </summary>
        [Required]
        [StringLength(20)]
        public string EntityType { get; set; }
        
        /// <summary>
        /// 关联实体ID
        /// </summary>
        [Required]
        public int EntityId { get; set; }
        
        /// <summary>
        /// 联系人ID（可选）
        /// </summary>
        public int? ContactId { get; set; }
        
        /// <summary>
        /// 用户ID
        /// </summary>
        [Required]
        public int UserId { get; set; }
        
        /// <summary>
        /// 沟通类型（email, phone, meeting, chat, letter等）
        /// </summary>
        [Required]
        [StringLength(50)]
        public string CommunicationType { get; set; }
        
        /// <summary>
        /// 沟通方向（incoming, outgoing）
        /// </summary>
        [Required]
        [StringLength(20)]
        public string Direction { get; set; }
        
        /// <summary>
        /// 主题/标题
        /// </summary>
        [StringLength(200)]
        public string Subject { get; set; }
        
        /// <summary>
        /// 内容
        /// </summary>
        [Required]
        public string Content { get; set; }
        
        /// <summary>
        /// 摘要
        /// </summary>
        [StringLength(500)]
        public string Summary { get; set; }
        
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }
        
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }
        
        /// <summary>
        /// 持续时间（分钟）
        /// </summary>
        public int? DurationMinutes { get; set; }
        
        /// <summary>
        /// 发送状态（sent, delivered, read, failed）
        /// </summary>
        [StringLength(20)]
        public string Status { get; set; }
        
        /// <summary>
        /// 是否重要
        /// </summary>
        public bool IsImportant { get; set; } = false;
        
        /// <summary>
        /// 是否需要跟进
        /// </summary>
        public bool RequiresFollowUp { get; set; } = false;
        
        /// <summary>
        /// 跟进截止日期
        /// </summary>
        public DateTime? FollowUpDate { get; set; }
        
        /// <summary>
        /// 跟进状态（pending, completed, cancelled）
        /// </summary>
        [StringLength(20)]
        public string FollowUpStatus { get; set; }
        
        /// <summary>
        /// 附件（JSON数组格式）
        /// </summary>
        public string Attachments { get; set; }
        
        /// <summary>
        /// 元数据（JSON格式）
        /// </summary>
        public string Metadata { get; set; }
        
        /// <summary>
        /// 标签（JSON数组格式）
        /// </summary>
        public string Tags { get; set; }
        
        /// <summary>
        /// 关联联系人
        /// </summary>
        [ForeignKey("ContactId")]
        public virtual Contact Contact { get; set; }
        
        /// <summary>
        /// 创建用户
        /// </summary>
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}