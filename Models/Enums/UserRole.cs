namespace GlobalLead.API.Models.Enums
{
    /// <summary>
    /// 用户角色枚举
    /// </summary>
    public enum UserRole
    {
        /// <summary>
        /// 超级管理员
        /// </summary>
        SuperAdmin = 1,
        
        /// <summary>
        /// 管理员
        /// </summary>
        Admin = 2,
        
        /// <summary>
        /// 普通用户
        /// </summary>
        User = 3,
        
        /// <summary>
        /// 访客
        /// </summary>
        Guest = 4
    }
}