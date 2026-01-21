using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GlobalLead.API.Models.Entities
{
    /// <summary>
    /// 联系人备注实体
    /// </summary>
    [Table("ContactNotes")]
    public class ContactNote : BaseEntity
    {
        /// <summary>
        /// 备注ID
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int NoteId { get; set; }
        
        /// <summary>
        /// 联系人ID
        /// </summary>
        [Required]
        public int ContactId { get; set; }
        
        /// <summary>
        /// 用户ID
        /// </summary>
        [Required]
        public int UserId { get; set; }
        
        /// <summary>
        /// 备注标题
        /// </summary>
        [StringLength(200)]
        public string Title { get; set; }
        
        /// <summary>
        /// 备注内容
        /// </summary>
        [Required]
        public string Content { get; set; }
        
        /// <summary>
        /// 备注类型
        /// </summary>
        [StringLength(50)]
        public string NoteType { get; set; } = "general";
        
        /// <summary>
        /// 优先级
        /// </summary>
        [Range(1, 3)]
        public int Priority { get; set; } = 2;
        
        /// <summary>
        /// 是否私有
        /// </summary>
        public bool IsPrivate { get; set; } = false;
        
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