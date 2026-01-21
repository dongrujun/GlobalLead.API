namespace GlobalLead.API.Models.Enums
{
    /// <summary>
    /// 企业状态枚举
    /// </summary>
    public enum CompanyStatus
    {
        /// <summary>
        /// 活跃
        /// </summary>
        Active = 1,
        
        /// <summary>
        /// 暂停
        /// </summary>
        Suspended = 2,
        
        /// <summary>
        /// 停用
        /// </summary>
        Inactive = 3,
        
        /// <summary>
        /// 待验证
        /// </summary>
        PendingVerification = 4,
        
        /// <summary>
        /// 已删除
        /// </summary>
        Deleted = 5
    }
}