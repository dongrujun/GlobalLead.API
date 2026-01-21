using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GlobalLead.API.Models.Entities
{
    /// <summary>
    /// AI分析结果实体
    /// </summary>
    [Table("AIAnalysis")]
    public class AIAnalysis
    {
        /// <summary>
        /// 分析ID
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AnalysisId { get; set; }
        
        /// <summary>
        /// 关联企业ID
        /// </summary>
        [Required]
        public int CompanyId { get; set; }
        
        /// <summary>
        /// 分析类型
        /// </summary>
        [Required]
        [StringLength(50)]
        public string AnalysisType { get; set; }
        
        /// <summary>
        /// 分析标题
        /// </summary>
        [StringLength(200)]
        public string AnalysisTitle { get; set; }
        
        /// <summary>
        /// 分析内容（JSON格式）
        /// </summary>
        public string AnalysisResult { get; set; }
        
        /// <summary>
        /// 原始输入数据
        /// </summary>
        public string InputData { get; set; }
        
        /// <summary>
        /// 置信度（0-100）
        /// </summary>
        [Range(0, 100)]
        public decimal Confidence { get; set; }
        
        /// <summary>
        /// 使用的AI模型
        /// </summary>
        [StringLength(100)]
        public string ModelUsed { get; set; }
        
        /// <summary>
        /// 消耗的Token数量
        /// </summary>
        public int TokensUsed { get; set; }
        
        /// <summary>
        /// 分析耗时（毫秒）
        /// </summary>
        public long ProcessingTimeMs { get; set; }
        
        /// <summary>
        /// 成本（如果计费）
        /// </summary>
        public decimal? Cost { get; set; }
        
        /// <summary>
        /// 请求ID（用于追踪）
        /// </summary>
        [StringLength(100)]
        public string RequestId { get; set; }
        
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuccess { get; set; } = true;
        
        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrorMessage { get; set; }
        
        /// <summary>
        /// 元数据（JSON格式）
        /// </summary>
        public string Metadata { get; set; }
        
        /// <summary>
        /// 标签（JSON数组格式）
        /// </summary>
        public string Tags { get; set; }
        
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        /// <summary>
        /// 创建用户ID
        /// </summary>
        public int? CreatedBy { get; set; }
        
        /// <summary>
        /// 关联企业
        /// </summary>
        [ForeignKey("CompanyId")]
        public virtual Company Company { get; set; }
        
        /// <summary>
        /// 创建用户
        /// </summary>
        [ForeignKey("CreatedBy")]
        public virtual User CreatedByUser { get; set; }
    }
}