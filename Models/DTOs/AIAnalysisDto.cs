namespace GlobalLead.API.Models.DTOs
{
    /// <summary>
    /// AI分析DTO
    /// </summary>
    public class AIAnalysisDto
    {
        /// <summary>
        /// 分析ID
        /// </summary>
        public int AnalysisId { get; set; }
        
        /// <summary>
        /// 企业ID
        /// </summary>
        public int CompanyId { get; set; }
        
        /// <summary>
        /// 企业名称
        /// </summary>
        public string CompanyName { get; set; }
        
        /// <summary>
        /// 分析类型
        /// </summary>
        public string AnalysisType { get; set; }
        
        /// <summary>
        /// 分析标题
        /// </summary>
        public string AnalysisTitle { get; set; }
        
        /// <summary>
        /// 分析摘要
        /// </summary>
        public string AnalysisSummary { get; set; }
        
        /// <summary>
        /// 置信度
        /// </summary>
        public decimal Confidence { get; set; }
        
        /// <summary>
        /// 使用的AI模型
        /// </summary>
        public string ModelUsed { get; set; }
        
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; }
        
        /// <summary>
        /// 创建用户
        /// </summary>
        public string CreatedBy { get; set; }
        
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuccess { get; set; }
    }
    
    /// <summary>
    /// AI分析详情DTO
    /// </summary>
    public class AIAnalysisDetailDto : AIAnalysisDto
    {
        /// <summary>
        /// 分析结果（完整内容）
        /// </summary>
        public object AnalysisResult { get; set; }
        
        /// <summary>
        /// 原始输入数据
        /// </summary>
        public string InputData { get; set; }
        
        /// <summary>
        /// 消耗的Token数量
        /// </summary>
        public int TokensUsed { get; set; }
        
        /// <summary>
        /// 分析耗时（毫秒）
        /// </summary>
        public long ProcessingTimeMs { get; set; }
        
        /// <summary>
        /// 成本
        /// </summary>
        public decimal? Cost { get; set; }
        
        /// <summary>
        /// 请求ID
        /// </summary>
        public string RequestId { get; set; }
        
        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrorMessage { get; set; }
        
        /// <summary>
        /// 元数据
        /// </summary>
        public Dictionary<string, object> Metadata { get; set; } = new Dictionary<string, object>();
        
        /// <summary>
        /// 标签列表
        /// </summary>
        public List<string> Tags { get; set; } = new List<string>();
    }
    
    /// <summary>
    /// AI分析请求DTO
    /// </summary>
    public class AIAnalysisRequest
    {
        /// <summary>
        /// 分析类型
        /// </summary>
        [Required]
        public string AnalysisType { get; set; }
        
        /// <summary>
        /// 企业ID
        /// </summary>
        public int? CompanyId { get; set; }
        
        /// <summary>
        /// 输入文本
        /// </summary>
        public string InputText { get; set; }
        
        /// <summary>
        /// 参数
        /// </summary>
        public Dictionary<string, object> Parameters { get; set; } = new Dictionary<string, object>();
        
        /// <summary>
        /// 是否使用缓存
        /// </summary>
        public bool UseCache { get; set; } = true;
        
        /// <summary>
        /// 标签
        /// </summary>
        public List<string> Tags { get; set; } = new List<string>();
    }
}