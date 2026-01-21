namespace GlobalLead.API.Models.DTOs
{
    /// <summary>
    /// 统计信息DTO
    /// </summary>
    public class StatisticsDto
    {
        /// <summary>
        /// 企业统计
        /// </summary>
        public CompanyStatisticsDto CompanyStatistics { get; set; }
        
        /// <summary>
        /// 用户统计
        /// </summary>
        public UserStatisticsDto UserStatistics { get; set; }
        
        /// <summary>
        /// 系统统计
        /// </summary>
        public SystemStatisticsDto SystemStatistics { get; set; }
    }
    
    /// <summary>
    /// 企业统计
    /// </summary>
    public class CompanyStatisticsDto
    {
        /// <summary>
        /// 总企业数
        /// </summary>
        public int TotalCompanies { get; set; }
        
        /// <summary>
        /// 已验证企业数
        /// </summary>
        public int VerifiedCompanies { get; set; }
        
        /// <summary>
        /// 未验证企业数
        /// </summary>
        public int UnverifiedCompanies { get; set; }
        
        /// <summary>
        /// 今日新增企业数
        /// </summary>
        public int TodayNewCompanies { get; set; }
        
        /// <summary>
        /// 本周新增企业数
        /// </summary>
        public int ThisWeekNewCompanies { get; set; }
        
        /// <summary>
        /// 本月新增企业数
        /// </summary>
        public int ThisMonthNewCompanies { get; set; }
        
        /// <summary>
        /// 国家数量
        /// </summary>
        public int CountryCount { get; set; }
        
        /// <summary>
        /// 行业数量
        /// </summary>
        public int IndustryCount { get; set; }
        
        /// <summary>
        /// 平均数据质量评分
        /// </summary>
        public decimal AverageDataQualityScore { get; set; }
        
        /// <summary>
        /// 企业数量趋势（按天）
        /// </summary>
        public List<DataPoint> CompanyTrendByDay { get; set; } = new List<DataPoint>();
        
        /// <summary>
        /// 按行业分布
        /// </summary>
        public List<DistributionItem> DistributionByIndustry { get; set; } = new List<DistributionItem>();
        
        /// <summary>
        /// 按国家分布
        /// </summary>
        public List<DistributionItem> DistributionByCountry { get; set; } = new List<DistributionItem>();
    }
    
    /// <summary>
    /// 用户统计
    /// </summary>
    public class UserStatisticsDto
    {
        /// <summary>
        /// 总用户数
        /// </summary>
        public int TotalUsers { get; set; }
        
        /// <summary>
        /// 活跃用户数（最近30天）
        /// </summary>
        public int ActiveUsers { get; set; }
        
        /// <summary>
        /// 管理员数
        /// </summary>
        public int AdminCount { get; set; }
        
        /// <summary>
        /// 普通用户数
        /// </summary>
        public int UserCount { get; set; }
        
        /// <summary>
        /// 今日新增用户数
        /// </summary>
        public int TodayNewUsers { get; set; }
        
        /// <summary>
        /// 用户增长趋势
        /// </summary>
        public List<DataPoint> UserGrowthTrend { get; set; } = new List<DataPoint>();
    }
    
    /// <summary>
    /// 系统统计
    /// </summary>
    public class SystemStatisticsDto
    {
        /// <summary>
        /// 总搜索次数
        /// </summary>
        public int TotalSearches { get; set; }
        
        /// <summary>
        /// 今日搜索次数
        /// </summary>
        public int TodaySearches { get; set; }
        
        /// <summary>
        /// 总导出次数
        /// </summary>
        public int TotalExports { get; set; }
        
        /// <summary>
        /// 总AI分析次数
        /// </summary>
        public int TotalAIAnalyses { get; set; }
        
        /// <summary>
        /// 缓存命中率
        /// </summary>
        public decimal CacheHitRate { get; set; }
        
        /// <summary>
        /// 平均响应时间（毫秒）
        /// </summary>
        public decimal AverageResponseTime { get; set; }
        
        /// <summary>
        /// 系统运行时间（天）
        /// </summary>
        public int SystemUptimeDays { get; set; }
        
        /// <summary>
        /// 数据库大小（MB）
        /// </summary>
        public decimal DatabaseSizeMB { get; set; }
        
        /// <summary>
        /// 活跃会话数
        /// </summary>
        public int ActiveSessions { get; set; }
    }
    
    /// <summary>
    /// 数据点
    /// </summary>
    public class DataPoint
    {
        /// <summary>
        /// 标签（如日期）
        /// </summary>
        public string Label { get; set; }
        
        /// <summary>
        /// 值
        /// </summary>
        public int Value { get; set; }
    }
    
    /// <summary>
    /// 分布项
    /// </summary>
    public class DistributionItem
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        
        /// <summary>
        /// 数量
        /// </summary>
        public int Count { get; set; }
        
        /// <summary>
        /// 百分比
        /// </summary>
        public decimal Percentage { get; set; }
    }
}