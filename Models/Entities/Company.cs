using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GlobalLead.API.Models.Entities
{
    /// <summary>
    /// 企业实体
    /// </summary>
    [Table("Companies")]
    public class Company : BaseEntity
    {
        /// <summary>
        /// 企业ID
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CompanyId { get; set; }
        
        /// <summary>
        /// 企业名称
        /// </summary>
        [Required]
        [StringLength(200)]
        public string CompanyName { get; set; }
        
        /// <summary>
        /// 统一社会信用代码/工商注册号
        /// </summary>
        [StringLength(50)]
        public string BusinessRegistrationNumber { get; set; }
        
        /// <summary>
        /// 国家
        /// </summary>
        [StringLength(50)]
        public string Country { get; set; }
        
        /// <summary>
        /// 省份/州
        /// </summary>
        [StringLength(50)]
        public string Province { get; set; }
        
        /// <summary>
        /// 城市
        /// </summary>
        [StringLength(100)]
        public string City { get; set; }
        
        /// <summary>
        /// 详细地址
        /// </summary>
        [StringLength(500)]
        public string Address { get; set; }
        
        /// <summary>
        /// 邮政编码
        /// </summary>
        [StringLength(20)]
        public string PostalCode { get; set; }
        
        /// <summary>
        /// 行业分类
        /// </summary>
        [StringLength(100)]
        public string Industry { get; set; }
        
        /// <summary>
        /// 子行业分类
        /// </summary>
        [StringLength(100)]
        public string SubIndustry { get; set; }
        
        /// <summary>
        /// 企业规模
        /// </summary>
        [StringLength(50)]
        public string CompanySize { get; set; }
        
        /// <summary>
        /// 成立年份
        /// </summary>
        public int? FoundedYear { get; set; }
        
        /// <summary>
        /// 官方网站
        /// </summary>
        [Url]
        [StringLength(500)]
        public string Website { get; set; }
        
        /// <summary>
        /// 企业邮箱
        /// </summary>
        [EmailAddress]
        [StringLength(200)]
        public string Email { get; set; }
        
        /// <summary>
        /// 联系电话
        /// </summary>
        [StringLength(50)]
        public string Phone { get; set; }
        
        /// <summary>
        /// 传真
        /// </summary>
        [StringLength(50)]
        public string Fax { get; set; }
        
        /// <summary>
        /// 主要产品/服务
        /// </summary>
        public string MainProducts { get; set; }
        
        /// <summary>
        /// 企业描述
        /// </summary>
        public string Description { get; set; }
        
        /// <summary>
        /// 关键优势
        /// </summary>
        public string KeyAdvantages { get; set; }
        
        /// <summary>
        /// 认证和资质
        /// </summary>
        public string Certifications { get; set; }
        
        /// <summary>
        /// 年营业额（单位：万元）
        /// </summary>
        public decimal? AnnualRevenue { get; set; }
        
        /// <summary>
        /// 员工人数
        /// </summary>
        public int? EmployeeCount { get; set; }
        
        /// <summary>
        /// 数据来源
        /// </summary>
        [Required]
        [StringLength(50)]
        public string Source { get; set; } = "manual";
        
        /// <summary>
        /// 来源URL
        /// </summary>
        [StringLength(500)]
        public string SourceUrl { get; set; }
        
        /// <summary>
        /// 是否已验证
        /// </summary>
        public bool IsVerified { get; set; } = false;
        
        /// <summary>
        /// 验证时间
        /// </summary>
        public DateTime? VerifiedAt { get; set; }
        
        /// <summary>
        /// 验证用户ID
        /// </summary>
        public int? VerifiedBy { get; set; }
        
        /// <summary>
        /// 数据质量评分（1-100）
        /// </summary>
        [Range(1, 100)]
        public int DataQualityScore { get; set; } = 50;
        
        /// <summary>
        /// 信誉评级（A,B,C,D）
        /// </summary>
        [StringLength(1)]
        public string CreditRating { get; set; }
        
        /// <summary>
        /// 进出口权
        /// </summary>
        public bool HasImportExportLicense { get; set; } = false;
        
        /// <summary>
        /// 主要出口市场
        /// </summary>
        public string ExportMarkets { get; set; }
        
        /// <summary>
        /// 主要进口来源
        /// </summary>
        public string ImportSources { get; set; }
        
        /// <summary>
        /// 标签（JSON数组格式）
        /// </summary>
        public string Tags { get; set; }
        
        /// <summary>
        /// 自定义字段（JSON格式）
        /// </summary>
        public string CustomFields { get; set; }
        
        /// <summary>
        /// 是否启用
        /// </summary>
        public bool IsActive { get; set; } = true;
        
        /// <summary>
        /// 联系人集合
        /// </summary>
        public virtual ICollection<Contact> Contacts { get; set; } = new List<Contact>();
        
        /// <summary>
        /// AI分析结果集合
        /// </summary>
        public virtual ICollection<AIAnalysis> AIAnalyses { get; set; } = new List<AIAnalysis>();
        
        /// <summary>
        /// 备注集合
        /// </summary>
        public virtual ICollection<CompanyNote> CompanyNotes { get; set; } = new List<CompanyNote>();
        
        /// <summary>
        /// 文件附件集合
        /// </summary>
        public virtual ICollection<CompanyAttachment> CompanyAttachments { get; set; } = new List<CompanyAttachment>();
        
        /// <summary>
        /// 交易记录集合
        /// </summary>
        public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
        
        /// <summary>
        /// 关注用户集合
        /// </summary>
        public virtual ICollection<CompanyFollow> FollowedByUsers { get; set; } = new List<CompanyFollow>();
    }
}