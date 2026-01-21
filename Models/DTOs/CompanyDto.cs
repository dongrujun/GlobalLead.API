using System.ComponentModel.DataAnnotations;

namespace GlobalLead.API.Models.DTOs
{
    /// <summary>
    /// 企业DTO
    /// </summary>
    public class CompanyDto
    {
        /// <summary>
        /// 企业ID
        /// </summary>
        public int CompanyId { get; set; }
        
        /// <summary>
        /// 企业名称
        /// </summary>
        [Required]
        [StringLength(200)]
        public string CompanyName { get; set; }
        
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
        /// 主要产品/服务
        /// </summary>
        public string MainProducts { get; set; }
        
        /// <summary>
        /// 企业描述
        /// </summary>
        public string Description { get; set; }
        
        /// <summary>
        /// 是否已验证
        /// </summary>
        public bool IsVerified { get; set; }
        
        /// <summary>
        /// 数据质量评分
        /// </summary>
        [Range(1, 100)]
        public int DataQualityScore { get; set; }
        
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; }
        
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? UpdatedAt { get; set; }
        
        /// <summary>
        /// 联系人数量
        /// </summary>
        public int ContactCount { get; set; }
        
        /// <summary>
        /// AI分析数量
        /// </summary>
        public int AIAnalysisCount { get; set; }
        
        /// <summary>
        /// 关注者数量
        /// </summary>
        public int FollowerCount { get; set; }
        
        /// <summary>
        /// 是否已关注
        /// </summary>
        public bool IsFollowed { get; set; }
        
        /// <summary>
        /// 标签列表
        /// </summary>
        public List<string> Tags { get; set; } = new List<string>();
    }
    
    /// <summary>
    /// 企业详情DTO
    /// </summary>
    public class CompanyDetailDto : CompanyDto
    {
        /// <summary>
        /// 统一社会信用代码/工商注册号
        /// </summary>
        [StringLength(50)]
        public string BusinessRegistrationNumber { get; set; }
        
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
        /// 企业规模
        /// </summary>
        [StringLength(50)]
        public string CompanySize { get; set; }
        
        /// <summary>
        /// 成立年份
        /// </summary>
        public int? FoundedYear { get; set; }
        
        /// <summary>
        /// 传真
        /// </summary>
        [StringLength(50)]
        public string Fax { get; set; }
        
        /// <summary>
        /// 关键优势
        /// </summary>
        public string KeyAdvantages { get; set; }
        
        /// <summary>
        /// 认证和资质
        /// </summary>
        public string Certifications { get; set; }
        
        /// <summary>
        /// 年营业额（万元）
        /// </summary>
        public decimal? AnnualRevenue { get; set; }
        
        /// <summary>
        /// 员工人数
        /// </summary>
        public int? EmployeeCount { get; set; }
        
        /// <summary>
        /// 信誉评级
        /// </summary>
        [StringLength(1)]
        public string CreditRating { get; set; }
        
        /// <summary>
        /// 是否有进出口权
        /// </summary>
        public bool HasImportExportLicense { get; set; }
        
        /// <summary>
        /// 主要出口市场
        /// </summary>
        public string ExportMarkets { get; set; }
        
        /// <summary>
        /// 主要进口来源
        /// </summary>
        public string ImportSources { get; set; }
        
        /// <summary>
        /// 数据来源
        /// </summary>
        public string Source { get; set; }
        
        /// <summary>
        /// 来源URL
        /// </summary>
        public string SourceUrl { get; set; }
        
        /// <summary>
        /// 验证时间
        /// </summary>
        public DateTime? VerifiedAt { get; set; }
        
        /// <summary>
        /// 验证用户
        /// </summary>
        public string VerifiedBy { get; set; }
        
        /// <summary>
        /// 自定义字段
        /// </summary>
        public Dictionary<string, object> CustomFields { get; set; } = new Dictionary<string, object>();
        
        /// <summary>
        /// 联系人列表
        /// </summary>
        public List<ContactDto> Contacts { get; set; } = new List<ContactDto>();
        
        /// <summary>
        /// 备注列表
        /// </summary>
        public List<CompanyNoteDto> Notes { get; set; } = new List<CompanyNoteDto>();
        
        /// <summary>
        /// AI分析列表
        /// </summary>
        public List<AIAnalysisDto> AIAnalyses { get; set; } = new List<AIAnalysisDto>();
        
        /// <summary>
        /// 附件列表
        /// </summary>
        public List<CompanyAttachmentDto> Attachments { get; set; } = new List<CompanyAttachmentDto>();
        
        /// <summary>
        /// 沟通记录列表
        /// </summary>
        public List<CommunicationDto> Communications { get; set; } = new List<CommunicationDto>();
    }
    
    /// <summary>
    /// 创建企业请求DTO
    /// </summary>
    public class CreateCompanyRequest
    {
        /// <summary>
        /// 企业名称
        /// </summary>
        [Required(ErrorMessage = "企业名称不能为空")]
        [StringLength(200, ErrorMessage = "企业名称长度不能超过200个字符")]
        public string CompanyName { get; set; }
        
        /// <summary>
        /// 国家
        /// </summary>
        [StringLength(50, ErrorMessage = "国家长度不能超过50个字符")]
        public string Country { get; set; }
        
        /// <summary>
        /// 城市
        /// </summary>
        [StringLength(100, ErrorMessage = "城市长度不能超过100个字符")]
        public string City { get; set; }
        
        /// <summary>
        /// 行业分类
        /// </summary>
        [StringLength(100, ErrorMessage = "行业分类长度不能超过100个字符")]
        public string Industry { get; set; }
        
        /// <summary>
        /// 官方网站
        /// </summary>
        [Url(ErrorMessage = "网站地址格式不正确")]
        [StringLength(500, ErrorMessage = "网站地址长度不能超过500个字符")]
        public string Website { get; set; }
        
        /// <summary>
        /// 企业邮箱
        /// </summary>
        [EmailAddress(ErrorMessage = "邮箱地址格式不正确")]
        [StringLength(200, ErrorMessage = "邮箱地址长度不能超过200个字符")]
        public string Email { get; set; }
        
        /// <summary>
        /// 联系电话
        /// </summary>
        [StringLength(50, ErrorMessage = "联系电话长度不能超过50个字符")]
        public string Phone { get; set; }
        
        /// <summary>
        /// 主要产品/服务
        /// </summary>
        [Required(ErrorMessage = "主要产品/服务不能为空")]
        public string MainProducts { get; set; }
        
        /// <summary>
        /// 企业描述
        /// </summary>
        public string Description { get; set; }
        
        /// <summary>
        /// 是否验证
        /// </summary>
        public bool IsVerified { get; set; } = false;
        
        /// <summary>
        /// 标签列表
        /// </summary>
        public List<string> Tags { get; set; } = new List<string>();
        
        /// <summary>
        /// 自定义字段
        /// </summary>
        public Dictionary<string, object> CustomFields { get; set; } = new Dictionary<string, object>();
        
        /// <summary>
        /// 联系人列表
        /// </summary>
        public List<CreateContactRequest> Contacts { get; set; } = new List<CreateContactRequest>();
    }
    
    /// <summary>
    /// 更新企业请求DTO
    /// </summary>
    public class UpdateCompanyRequest
    {
        /// <summary>
        /// 企业名称
        /// </summary>
        [StringLength(200, ErrorMessage = "企业名称长度不能超过200个字符")]
        public string CompanyName { get; set; }
        
        /// <summary>
        /// 国家
        /// </summary>
        [StringLength(50, ErrorMessage = "国家长度不能超过50个字符")]
        public string Country { get; set; }
        
        /// <summary>
        /// 城市
        /// </summary>
        [StringLength(100, ErrorMessage = "城市长度不能超过100个字符")]
        public string City { get; set; }
        
        /// <summary>
        /// 行业分类
        /// </summary>
        [StringLength(100, ErrorMessage = "行业分类长度不能超过100个字符")]
        public string Industry { get; set; }
        
        /// <summary>
        /// 官方网站
        /// </summary>
        [Url(ErrorMessage = "网站地址格式不正确")]
        [StringLength(500, ErrorMessage = "网站地址长度不能超过500个字符")]
        public string Website { get; set; }
        
        /// <summary>
        /// 企业邮箱
        /// </summary>
        [EmailAddress(ErrorMessage = "邮箱地址格式不正确")]
        [StringLength(200, ErrorMessage = "邮箱地址长度不能超过200个字符")]
        public string Email { get; set; }
        
        /// <summary>
        /// 联系电话
        /// </summary>
        [StringLength(50, ErrorMessage = "联系电话长度不能超过50个字符")]
        public string Phone { get; set; }
        
        /// <summary>
        /// 主要产品/服务
        /// </summary>
        public string MainProducts { get; set; }
        
        /// <summary>
        /// 企业描述
        /// </summary>
        public string Description { get; set; }
        
        /// <summary>
        /// 是否验证
        /// </summary>
        public bool? IsVerified { get; set; }
        
        /// <summary>
        /// 数据质量评分
        /// </summary>
        [Range(1, 100, ErrorMessage = "数据质量评分必须在1-100之间")]
        public int? DataQualityScore { get; set; }
        
        /// <summary>
        /// 标签列表
        /// </summary>
        public List<string> Tags { get; set; }
        
        /// <summary>
        /// 自定义字段
        /// </summary>
        public Dictionary<string, object> CustomFields { get; set; }
        
        /// <summary>
        /// 是否替换联系人
        /// </summary>
        public bool ReplaceContacts { get; set; } = false;
        
        /// <summary>
        /// 联系人列表
        /// </summary>
        public List<CreateContactRequest> Contacts { get; set; }
    }
    
    /// <summary>
    /// 企业搜索请求DTO
    /// </summary>
    public class CompanySearchRequest
    {
        /// <summary>
        /// 搜索关键词
        /// </summary>
        public string Keyword { get; set; }
        
        /// <summary>
        /// 国家
        /// </summary>
        public string Country { get; set; }
        
        /// <summary>
        /// 行业
        /// </summary>
        public string Industry { get; set; }
        
        /// <summary>
        /// 城市
        /// </summary>
        public string City { get; set; }
        
        /// <summary>
        /// 验证状态
        /// </summary>
        public bool? IsVerified { get; set; }
        
        /// <summary>
        /// 数据质量评分最小值
        /// </summary>
        [Range(1, 100)]
        public int? MinDataQualityScore { get; set; }
        
        /// <summary>
        /// 数据质量评分最大值
        /// </summary>
        [Range(1, 100)]
        public int? MaxDataQualityScore { get; set; }
        
        /// <summary>
        /// 创建时间起始
        /// </summary>
        public DateTime? CreatedFrom { get; set; }
        
        /// <summary>
        /// 创建时间截止
        /// </summary>
        public DateTime? CreatedTo { get; set; }
        
        /// <summary>
        /// 更新时间起始
        /// </summary>
        public DateTime? UpdatedFrom { get; set; }
        
        /// <summary>
        /// 更新时间截止
        /// </summary>
        public DateTime? UpdatedTo { get; set; }
        
        /// <summary>
        /// 排序字段
        /// </summary>
        public string SortBy { get; set; } = "CreatedAt";
        
        /// <summary>
        /// 是否降序排序
        /// </summary>
        public bool SortDescending { get; set; } = true;
        
        /// <summary>
        /// 页码
        /// </summary>
        [Range(1, int.MaxValue)]
        public int Page { get; set; } = 1;
        
        /// <summary>
        /// 每页大小
        /// </summary>
        [Range(1, 100)]
        public int PageSize { get; set; } = 20;
        
        /// <summary>
        /// 是否使用全文搜索
        /// </summary>
        public bool UseFullTextSearch { get; set; } = true;
        
        /// <summary>
        /// 标签筛选
        /// </summary>
        public List<string> Tags { get; set; } = new List<string>();
        
        /// <summary>
        /// 是否只返回已关注的企业
        /// </summary>
        public bool OnlyFollowed { get; set; } = false;
    }
    
    /// <summary>
    /// 企业批量更新DTO
    /// </summary>
    public class BatchCompanyUpdate
    {
        /// <summary>
        /// 企业ID列表
        /// </summary>
        [Required]
        [MinLength(1, ErrorMessage = "至少需要选择一个企业")]
        public List<int> CompanyIds { get; set; }
        
        /// <summary>
        /// 更新操作
        /// </summary>
        [Required]
        public string Operation { get; set; } // verify, unverify, tag, untag, delete
        
        /// <summary>
        /// 更新数据
        /// </summary>
        public Dictionary<string, object> Data { get; set; } = new Dictionary<string, object>();
    }
}