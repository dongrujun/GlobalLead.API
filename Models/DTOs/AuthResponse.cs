namespace GlobalLead.API.Models.DTOs
{
    /// <summary>
    /// 认证响应DTO
    /// </summary>
    public class AuthResponse
    {
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool Success { get; set; }
        
        /// <summary>
        /// 访问令牌
        /// </summary>
        public string AccessToken { get; set; }
        
        /// <summary>
        /// 刷新令牌
        /// </summary>
        public string RefreshToken { get; set; }
        
        /// <summary>
        /// 令牌过期时间（秒）
        /// </summary>
        public int ExpiresIn { get; set; }
        
        /// <summary>
        /// 令牌类型
        /// </summary>
        public string TokenType { get; set; } = "Bearer";
        
        /// <summary>
        /// 用户信息
        /// </summary>
        public UserProfileDto User { get; set; }
        
        /// <summary>
        /// 消息
        /// </summary>
        public string Message { get; set; }
    }
}