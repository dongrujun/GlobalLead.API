using System.ComponentModel.DataAnnotations;

namespace GlobalLead.API.Models.DTOs
{
    /// <summary>
    /// 注册请求DTO
    /// </summary>
    public class RegisterRequest
    {
        /// <summary>
        /// 用户名
        /// </summary>
        [Required(ErrorMessage = "用户名不能为空")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "用户名长度必须在3-50个字符之间")]
        [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "用户名只能包含字母、数字和下划线")]
        public string Username { get; set; }
        
        /// <summary>
        /// 邮箱地址
        /// </summary>
        [Required(ErrorMessage = "邮箱地址不能为空")]
        [EmailAddress(ErrorMessage = "邮箱地址格式不正确")]
        [StringLength(100, ErrorMessage = "邮箱地址长度不能超过100个字符")]
        public string Email { get; set; }
        
        /// <summary>
        /// 密码
        /// </summary>
        [Required(ErrorMessage = "密码不能为空")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "密码长度必须在6-100个字符之间")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$", 
            ErrorMessage = "密码必须包含大小写字母和数字")]
        public string Password { get; set; }
        
        /// <summary>
        /// 确认密码
        /// </summary>
        [Required(ErrorMessage = "确认密码不能为空")]
        [Compare("Password", ErrorMessage = "两次输入的密码不一致")]
        public string ConfirmPassword { get; set; }
        
        /// <summary>
        /// 显示名称
        /// </summary>
        [StringLength(50, ErrorMessage = "显示名称长度不能超过50个字符")]
        public string DisplayName { get; set; }
        
        /// <summary>
        /// 电话号码
        /// </summary>
        [Phone(ErrorMessage = "电话号码格式不正确")]
        [StringLength(20, ErrorMessage = "电话号码长度不能超过20个字符")]
        public string PhoneNumber { get; set; }
        
        /// <summary>
        /// 公司名称
        /// </summary>
        [StringLength(100, ErrorMessage = "公司名称长度不能超过100个字符")]
        public string Company { get; set; }
        
        /// <summary>
        /// 验证码
        /// </summary>
        public string Captcha { get; set; }
        
        /// <summary>
        /// 是否同意服务条款
        /// </summary>
        [Required(ErrorMessage = "必须同意服务条款")]
        [Range(typeof(bool), "true", "true", ErrorMessage = "必须同意服务条款")]
        public bool AcceptTerms { get; set; }
    }
}