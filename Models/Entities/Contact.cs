using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GlobalLead.API.Models.Entities
{
    /// <summary>
    /// 联系人实体
    /// </summary>
    [Table("Contacts")]
    public class Contact : BaseEntity
    {
        /// <summary>
        /// 联系人ID
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ContactId { get; set; }
        
        /// <summary>
        /// 所属企业ID
        /// </summary>
        [Required]
        public int CompanyId { get; set; }
        
        /// <summary>
        /// 姓
        /// </summary>
        [StringLength(50)]
        public string LastName { get; set; }
        
        /// <summary>
        /// 名
        /// </summary>
        [StringLength(50)]
        public string FirstName { get; set; }
        
        /// <summary>
        /// 全名
        /// </summary>
        [StringLength(100)]
        public string FullName { get; set; }
        
        /// <summary>
        /// 职位/职务
        /// </summary>
        [StringLength(100)]
        public string Position { get; set; }
        
        /// <summary>
        /// 部门
        /// </summary>
        [StringLength(100)]
        public string Department { get; set; }
        
        /// <summary>
        /// 工作邮箱
        /// </summary>
        [EmailAddress]
        [StringLength(200)]
        public string Email { get; set; }
        
        /// <summary>
        /// 备用邮箱
        /// </summary>
        [EmailAddress]
        [StringLength(200)]
        public string AlternateEmail { get; set; }
        
        /// <summary>
        /// 工作电话
        /// </summary>
        [StringLength(50)]
        public string Phone { get; set; }
        
        /// <summary>
        /// 手机号码
        /// </summary>
        [StringLength(50)]
        public string Mobile { get; set; }
        
        /// <summary>
        /// 传真
        /// </summary>
        [StringLength(50)]
        public string Fax { get; set; }
        
        /// <summary>
        /// 分机号
        /// </summary>
        [StringLength(20)]
        public string Extension { get; set; }
        
        /// <summary>
        /// 即时通讯（Skype、WeChat等）
        /// </summary>
        [StringLength(100)]
        public string InstantMessaging { get; set; }
        
        /// <summary>
        /// 领英链接
        /// </summary>
        [Url]
        [StringLength(500)]
        public string LinkedInUrl { get; set; }
        
        /// <summary>
        /// 性别（M=男，F=女，O=其他）
        /// </summary>
        [StringLength(1)]
        public string Gender { get; set; }
        
        /// <summary>
        /// 出生日期
        /// </summary>
        public DateTime? BirthDate { get; set; }
        
        /// <summary>
        /// 是否是主要联系人
        /// </summary>
        public bool IsPrimary { get; set; } = false;
        
        /// <summary>
        /// 是否启用
        /// </summary>
        public bool IsActive { get; set; } = true;
        
        /// <summary>
        /// 备注
        /// </summary>
        public string Notes { get; set; }
        
        /// <summary>
        /// 语言偏好
        /// </summary>
        [StringLength(50)]
        public string LanguagePreference { get; set; }
        
        /// <summary>
        /// 沟通偏好（email, phone, wechat等）
        /// </summary>
        [StringLength(50)]
        public string CommunicationPreference { get; set; }
        
        /// <summary>
        /// 时区
        /// </summary>
        [StringLength(50)]
        public string Timezone { get; set; }
        
        /// <summary>
        /// 最后联系时间
        /// </summary>
        public DateTime? LastContacted { get; set; }
        
        /// <summary>
        /// 下次联系时间
        /// </summary>
        public DateTime? NextContactDate { get; set; }
        
        /// <summary>
        /// 所属企业
        /// </summary>
        [ForeignKey("CompanyId")]
        public virtual Company Company { get; set; }
        
        /// <summary>
        /// 备注集合
        /// </summary>
        public virtual ICollection<ContactNote> ContactNotes { get; set; } = new List<ContactNote>();
        
        /// <summary>
        /// 沟通记录集合
        /// </summary>
        public virtual ICollection<Communication> Communications { get; set; } = new List<Communication>();
    }
}