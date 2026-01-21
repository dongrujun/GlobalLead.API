namespace GlobalLead.API.Models.Enums
{
    /// <summary>
    /// 导出状态枚举
    /// </summary>
    public enum ExportStatus
    {
        /// <summary>
        /// 等待中
        /// </summary>
        Pending = 1,
        
        /// <summary>
        /// 处理中
        /// </summary>
        Processing = 2,
        
        /// <summary>
        /// 已完成
        /// </summary>
        Completed = 3,
        
        /// <summary>
        /// 失败
        /// </summary>
        Failed = 4,
        
        /// <summary>
        /// 已取消
        /// </summary>
        Cancelled = 5
    }
}