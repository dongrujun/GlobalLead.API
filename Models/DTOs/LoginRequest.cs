using System.ComponentModel.DataAnnotations;

namespace GlobalLead.API.Models.DTOs
{
    /// <summary>
    /// 登录请求DTO
    /// </summary>
    public class LoginRequest
    {
        /// <summary>
        /// 用户名或邮箱
        /// </summary>
        [Required(ErrorMessage = "用户名或邮箱不能为空")]
        [StringLength(100, ErrorMessage = "用户名或邮箱长度不能超过100个字符")]
        public string Username { get; set; }
        
        /// <summary>
        /// 密码
        /// </summary>
        [Required(ErrorMessage = "密码不能为空")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "密码长度必须在6-100个字符之间")]
        public string Password { get; set; }
        
        /// <summary>
        /// 是否记住登录状态
        /// </summary>
        public bool RememberMe { get; set; } = false;
        
        /// <summary>
        /// 验证码（可选）
        /// </summary>
        public string Captcha { get; set; }
    }
}