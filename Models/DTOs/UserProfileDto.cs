namespace GlobalLead.API.Models.DTOs
{
    /// <summary>
    /// 用户资料DTO
    /// </summary>
    public class UserProfileDto
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public int UserId { get; set; }
        
        /// <summary>
        /// 用户名
        /// </summary>
        public string Username { get; set; }
        
        /// <summary>
        /// 邮箱地址
        /// </summary>
        public string Email { get; set; }
        
        /// <summary>
        /// 显示名称
        /// </summary>
        public string DisplayName { get; set; }
        
        /// <summary>
        /// 角色
        /// </summary>
        public string Role { get; set; }
        
        /// <summary>
        /// 是否启用
        /// </summary>
        public bool IsActive { get; set; }
        
        /// <summary>
        /// 邮箱是否已验证
        /// </summary>
        public bool EmailVerified { get; set; }
        
        /// <summary>
        /// 个人资料图片URL
        /// </summary>
        public string ProfileImageUrl { get; set; }
        
        /// <summary>
        /// 电话号码
        /// </summary>
        public string PhoneNumber { get; set; }
        
        /// <summary>
        /// 公司/组织
        /// </summary>
        public string Company { get; set; }
        
        /// <summary>
        /// 职位
        /// </summary>
        public string JobTitle { get; set; }
        
        /// <summary>
        /// 个人简介
        /// </summary>
        public string Biography { get; set; }
        
        /// <summary>
        /// 语言偏好
        /// </summary>
        public string Language { get; set; }
        
        /// <summary>
        /// 主题偏好
        /// </summary>
        public string Theme { get; set; }
        
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; }
        
        /// <summary>
        /// 最后登录时间
        /// </summary>
        public DateTime? LastLogin { get; set; }
        
        /// <summary>
        /// 用户统计信息
        /// </summary>
        public UserStatisticsDto Statistics { get; set; }
    }
    
    /// <summary>
    /// 用户统计信息DTO
    /// </summary>
    public class UserStatisticsDto
    {
        /// <summary>
        /// 关注的企业数量
        /// </summary>
        public int FollowedCompaniesCount { get; set; }
        
        /// <summary>
        /// 创建的企业数量
        /// </summary>
        public int CreatedCompaniesCount { get; set; }
        
        /// <summary>
        /// 执行的搜索次数
        /// </summary>
        public int SearchCount { get; set; }
        
        /// <summary>
        /// 导出次数
        /// </summary>
        public int ExportCount { get; set; }
        
        /// <summary>
        /// AI分析次数
        /// </summary>
        public int AIAnalysisCount { get; set; }
    }
}