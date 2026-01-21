using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GlobalLead.API.Models.Entities
{
    /// <summary>
    /// 企业备注实体
    /// </summary>
    [Table("CompanyNotes")]
    public class CompanyNote : BaseEntity
    {
        /// <summary>
        /// 备注ID
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int NoteId { get; set; }
        
        /// <summary>
        /// 企业ID
        /// </summary>
        [Required]
        public int CompanyId { get; set; }
        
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
        /// 备注类型（general, follow_up, important, todo等）
        /// </summary>
        [StringLength(50)]
        public string NoteType { get; set; } = "general";
        
        /// <summary>
        /// 优先级（1=低，2=中，3=高）
        /// </summary>
        [Range(1, 3)]
        public int Priority { get; set; } = 2;
        
        /// <summary>
        /// 截止日期
        /// </summary>
        public DateTime? DueDate { get; set; }
        
        /// <summary>
        /// 是否已完成
        /// </summary>
        public bool IsCompleted { get; set; } = false;
        
        /// <summary>
        /// 完成时间
        /// </summary>
        public DateTime? CompletedAt { get; set; }
        
        /// <summary>
        /// 是否私有
        /// </summary>
        public bool IsPrivate { get; set; } = false;
        
        /// <summary>
        /// 标签（JSON数组格式）
        /// </summary>
        public string Tags { get; set; }
        
        /// <summary>
        /// 关联附件（JSON数组格式）
        /// </summary>
        public string Attachments { get; set; }
        
        /// <summary>
        /// 关联企业
        /// </summary>
        [ForeignKey("CompanyId")]
        public virtual Company Company { get; set; }
        
        /// <summary>
        /// 创建用户
        /// </summary>
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}