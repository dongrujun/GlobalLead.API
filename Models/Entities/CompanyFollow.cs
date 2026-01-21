using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GlobalLead.API.Models.Entities
{
    /// <summary>
    /// 企业关注实体
    /// </summary>
    [Table("CompanyFollows")]
    public class CompanyFollow : BaseEntity
    {
        /// <summary>
        /// 关注ID
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FollowId { get; set; }
        
        /// <summary>
        /// 用户ID
        /// </summary>
        [Required]
        public int UserId { get; set; }
        
        /// <summary>
        /// 企业ID
        /// </summary>
        [Required]
        public int CompanyId { get; set; }
        
        /// <summary>
        /// 关注级别（normal, important, star）
        /// </summary>
        [StringLength(20)]
        public string FollowLevel { get; set; } = "normal";
        
        /// <summary>
        /// 是否接收更新通知
        /// </summary>
        public bool ReceiveNotifications { get; set; } = true;
        
        /// <summary>
        /// 通知频率（immediate, daily, weekly）
        /// </summary>
        [StringLength(20)]
        public string NotificationFrequency { get; set; } = "immediate";
        
        /// <summary>
        /// 自定义标签（JSON数组格式）
        /// </summary>
        public string CustomTags { get; set; }
        
        /// <summary>
        /// 备注
        /// </summary>
        public string Notes { get; set; }
        
        /// <summary>
        /// 最后查看时间
        /// </summary>
        public DateTime? LastViewed { get; set; }
        
        /// <summary>
        /// 查看次数
        /// </summary>
        public int ViewCount { get; set; } = 0;
        
        /// <summary>
        /// 元数据（JSON格式）
        /// </summary>
        public string Metadata { get; set; }
        
        /// <summary>
        /// 关联用户
        /// </summary>
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
        
        /// <summary>
        /// 关联企业
        /// </summary>
        [ForeignKey("CompanyId")]
        public virtual Company Company { get; set; }
    }
}