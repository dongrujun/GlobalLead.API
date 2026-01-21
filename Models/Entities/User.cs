using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GlobalLead.API.Models.Entities
{
    /// <summary>
    /// 用户实体
    /// </summary>
    [Table("Users")]
    public class User : BaseEntity
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }
        
        /// <summary>
        /// 用户名（唯一）
        /// </summary>
        [Required]
        [StringLength(50)]
        public string Username { get; set; }
        
        /// <summary>
        /// 邮箱地址（唯一）
        /// </summary>
        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; }
        
        /// <summary>
        /// 密码哈希
        /// </summary>
        [Required]
        [StringLength(256)]
        public string PasswordHash { get; set; }
        
        /// <summary>
        /// 显示名称
        /// </summary>
        [StringLength(50)]
        public string DisplayName { get; set; }
        
        /// <summary>
        /// 用户角色
        /// </summary>
        [Required]
        [StringLength(20)]
        public string Role { get; set; } = "user";
        
        /// <summary>
        /// 最后登录时间
        /// </summary>
        public DateTime? LastLogin { get; set; }
        
        /// <summary>
        /// 是否启用
        /// </summary>
        public bool IsActive { get; set; } = true;
        
        /// <summary>
        /// 邮箱是否已验证
        /// </summary>
        public bool EmailVerified { get; set; } = false;
        
        /// <summary>
        /// 邮箱验证令牌
        /// </summary>
        [StringLength(100)]
        public string EmailVerificationToken { get; set; }
        
        /// <summary>
        /// 邮箱验证令牌过期时间
        /// </summary>
        public DateTime? EmailVerificationTokenExpiry { get; set; }
        
        /// <summary>
        /// 密码重置令牌
        /// </summary>
        [StringLength(100)]
        public string PasswordResetToken { get; set; }
        
        /// <summary>
        /// 密码重置令牌过期时间
        /// </summary>
        public DateTime? PasswordResetTokenExpiry { get; set; }
        
        /// <summary>
        /// 个人资料图片URL
        /// </summary>
        [StringLength(500)]
        public string ProfileImageUrl { get; set; }
        
        /// <summary>
        /// 电话号码
        /// </summary>
        [StringLength(20)]
        public string PhoneNumber { get; set; }
        
        /// <summary>
        /// 公司/组织
        /// </summary>
        [StringLength(100)]
        public string Company { get; set; }
        
        /// <summary>
        /// 职位
        /// </summary>
        [StringLength(100)]
        public string JobTitle { get; set; }
        
        /// <summary>
        /// 个人简介
        /// </summary>
        [StringLength(500)]
        public string Biography { get; set; }
        
        /// <summary>
        /// 时区
        /// </summary>
        [StringLength(50)]
        public string Timezone { get; set; }
        
        /// <summary>
        /// 语言偏好
        /// </summary>
        [StringLength(10)]
        public string Language { get; set; } = "zh-CN";
        
        /// <summary>
        /// 主题偏好
        /// </summary>
        [StringLength(20)]
        public string Theme { get; set; } = "light";
        
        /// <summary>
        /// 通知设置（JSON格式）
        /// </summary>
        public string NotificationSettings { get; set; }
        
        /// <summary>
        /// 导出任务集合
        /// </summary>
        public virtual ICollection<ExportJob> ExportJobs { get; set; } = new List<ExportJob>();
        
        /// <summary>
        /// 审计日志集合
        /// </summary>
        public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
        
        /// <summary>
        /// 用户偏好设置集合
        /// </summary>
        public virtual ICollection<UserPreference> UserPreferences { get; set; } = new List<UserPreference>();
    }
}