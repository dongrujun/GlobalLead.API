using System.ComponentModel.DataAnnotations;

namespace GlobalLead.API.Models.DTOs
{
    /// <summary>
    /// 联系人DTO
    /// </summary>
    public class ContactDto
    {
        /// <summary>
        /// 联系人ID
        /// </summary>
        public int ContactId { get; set; }
        
        /// <summary>
        /// 企业ID
        /// </summary>
        public int CompanyId { get; set; }
        
        /// <summary>
        /// 企业名称
        /// </summary>
        public string CompanyName { get; set; }
        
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
        /// 手机号码
        /// </summary>
        [StringLength(50)]
        public string Mobile { get; set; }
        
        /// <summary>
        /// 工作电话
        /// </summary>
        [StringLength(50)]
        public string Phone { get; set; }
        
        /// <summary>
        /// 领英链接
        /// </summary>
        [Url]
        [StringLength(500)]
        public string LinkedInUrl { get; set; }
        
        /// <summary>
        /// 是否是主要联系人
        /// </summary>
        public bool IsPrimary { get; set; }
        
        /// <summary>
        /// 是否启用
        /// </summary>
        public bool IsActive { get; set; }
        
        /// <summary>
        /// 最后联系时间
        /// </summary>
        public DateTime? LastContacted { get; set; }
        
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; }
        
        /// <summary>
        /// 备注数量
        /// </summary>
        public int NoteCount { get; set; }
        
        /// <summary>
        /// 沟通记录数量
        /// </summary>
        public int CommunicationCount { get; set; }
    }
    
    /// <summary>
    /// 联系人详情DTO
    /// </summary>
    public class ContactDetailDto : ContactDto
    {
        /// <summary>
        /// 备用邮箱
        /// </summary>
        [EmailAddress]
        [StringLength(200)]
        public string AlternateEmail { get; set; }
        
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
        /// 即时通讯
        /// </summary>
        [StringLength(100)]
        public string InstantMessaging { get; set; }
        
        /// <summary>
        /// 性别
        /// </summary>
        [StringLength(1)]
        public string Gender { get; set; }
        
        /// <summary>
        /// 出生日期
        /// </summary>
        public DateTime? BirthDate { get; set; }
        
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
        /// 沟通偏好
        /// </summary>
        [StringLength(50)]
        public string CommunicationPreference { get; set; }
        
        /// <summary>
        /// 时区
        /// </summary>
        [StringLength(50)]
        public string Timezone { get; set; }
        
        /// <summary>
        /// 下次联系时间
        /// </summary>
        public DateTime? NextContactDate { get; set; }
        
        /// <summary>
        /// 备注列表
        /// </summary>
        public List<ContactNoteDto> ContactNotes { get; set; } = new List<ContactNoteDto>();
        
        /// <summary>
        /// 沟通记录列表
        /// </summary>
        public List<CommunicationDto> Communications { get; set; } = new List<CommunicationDto>();
    }
    
    /// <summary>
    /// 创建联系人请求DTO
    /// </summary>
    public class CreateContactRequest
    {
        /// <summary>
        /// 姓
        /// </summary>
        [StringLength(50, ErrorMessage = "姓长度不能超过50个字符")]
        public string LastName { get; set; }
        
        /// <summary>
        /// 名
        /// </summary>
        [StringLength(50, ErrorMessage = "名长度不能超过50个字符")]
        public string FirstName { get; set; }
        
        /// <summary>
        /// 职位/职务
        /// </summary>
        [StringLength(100, ErrorMessage = "职位长度不能超过100个字符")]
        public string Position { get; set; }
        
        /// <summary>
        /// 部门
        /// </summary>
        [StringLength(100, ErrorMessage = "部门长度不能超过100个字符")]
        public string Department { get; set; }
        
        /// <summary>
        /// 工作邮箱
        /// </summary>
        [EmailAddress(ErrorMessage = "邮箱地址格式不正确")]
        [StringLength(200, ErrorMessage = "邮箱地址长度不能超过200个字符")]
        public string Email { get; set; }
        
        /// <summary>
        /// 手机号码
        /// </summary>
        [StringLength(50, ErrorMessage = "手机号码长度不能超过50个字符")]
        public string Mobile { get; set; }
        
        /// <summary>
        /// 工作电话
        /// </summary>
        [StringLength(50, ErrorMessage = "工作电话长度不能超过50个字符")]
        public string Phone { get; set; }
        
        /// <summary>
        /// 是否是主要联系人
        /// </summary>
        public bool IsPrimary { get; set; } = false;
        
        /// <summary>
        /// 备注
        /// </summary>
        public string Notes { get; set; }
    }
}