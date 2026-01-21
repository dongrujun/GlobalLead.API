using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GlobalLead.API.Models.Entities
{
    /// <summary>
    /// 用户偏好设置实体
    /// </summary>
    [Table("UserPreferences")]
    public class UserPreference : BaseEntity
    {
        /// <summary>
        /// 偏好设置ID
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PreferenceId { get; set; }
        
        /// <summary>
        /// 用户ID
        /// </summary>
        [Required]
        public int UserId { get; set; }
        
        /// <summary>
        /// 偏好设置类型（ui, search, notification, export等）
        /// </summary>
        [Required]
        [StringLength(50)]
        public string PreferenceType { get; set; }
        
        /// <summary>
        /// 偏好设置键
        /// </summary>
        [Required]
        [StringLength(100)]
        public string PreferenceKey { get; set; }
        
        /// <summary>
        /// 偏好设置值
        /// </summary>
        [Required]
        public string PreferenceValue { get; set; }
        
        /// <summary>
        /// 数据类型（string, int, bool, json等）
        /// </summary>
        [StringLength(20)]
        public string DataType { get; set; } = "string";
        
        /// <summary>
        /// 是否启用
        /// </summary>
        public bool IsEnabled { get; set; } = true;
        
        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }
        
        /// <summary>
        /// 元数据（JSON格式）
        /// </summary>
        public string Metadata { get; set; }
        
        /// <summary>
        /// 关联用户
        /// </summary>
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}