using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GlobalLead.API.Models.Entities
{
    /// <summary>
    /// 企业附件实体
    /// </summary>
    [Table("CompanyAttachments")]
    public class CompanyAttachment : BaseEntity
    {
        /// <summary>
        /// 附件ID
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AttachmentId { get; set; }
        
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
        /// 文件名称
        /// </summary>
        [Required]
        [StringLength(255)]
        public string FileName { get; set; }
        
        /// <summary>
        /// 原始文件名称
        /// </summary>
        [StringLength(255)]
        public string OriginalFileName { get; set; }
        
        /// <summary>
        /// 文件路径
        /// </summary>
        [Required]
        [StringLength(500)]
        public string FilePath { get; set; }
        
        /// <summary>
        /// 文件URL
        /// </summary>
        [StringLength(500)]
        public string FileUrl { get; set; }
        
        /// <summary>
        /// 文件类型
        /// </summary>
        [Required]
        [StringLength(100)]
        public string FileType { get; set; }
        
        /// <summary>
        /// 文件大小（字节）
        /// </summary>
        public long FileSize { get; set; }
        
        /// <summary>
        /// 文件扩展名
        /// </summary>
        [StringLength(20)]
        public string FileExtension { get; set; }
        
        /// <summary>
        /// MIME类型
        /// </summary>
        [StringLength(100)]
        public string MimeType { get; set; }
        
        /// <summary>
        /// 附件类型（document, image, certificate, contract等）
        /// </summary>
        [StringLength(50)]
        public string AttachmentType { get; set; } = "document";
        
        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }
        
        /// <summary>
        /// 是否公开
        /// </summary>
        public bool IsPublic { get; set; } = false;
        
        /// <summary>
        /// 下载次数
        /// </summary>
        public int DownloadCount { get; set; } = 0;
        
        /// <summary>
        /// 缩略图路径
        /// </summary>
        [StringLength(500)]
        public string ThumbnailPath { get; set; }
        
        /// <summary>
        /// 元数据（JSON格式）
        /// </summary>
        public string Metadata { get; set; }
        
        /// <summary>
        /// 标签（JSON数组格式）
        /// </summary>
        public string Tags { get; set; }
        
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