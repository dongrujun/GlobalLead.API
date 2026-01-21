namespace GlobalLead.API.Models.DTOs
{
    /// <summary>
    /// API响应基类
    /// </summary>
    public class ApiResponse
    {
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool Success { get; set; }
        
        /// <summary>
        /// 消息
        /// </summary>
        public string Message { get; set; }
        
        /// <summary>
        /// 错误代码
        /// </summary>
        public string ErrorCode { get; set; }
        
        /// <summary>
        /// 错误详情
        /// </summary>
        public object Errors { get; set; }
        
        /// <summary>
        /// 时间戳
        /// </summary>
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        
        /// <summary>
        /// 请求ID（用于追踪）
        /// </summary>
        public string RequestId { get; set; }
        
        /// <summary>
        /// API版本
        /// </summary>
        public string Version { get; set; } = "1.0";
        
        public ApiResponse()
        {
            Success = true;
            Message = "操作成功";
        }
        
        public ApiResponse(string message, bool success = false)
        {
            Success = success;
            Message = message;
        }
        
        public ApiResponse(string message, object errors, bool success = false)
        {
            Success = success;
            Message = message;
            Errors = errors;
        }
    }
    
    /// <summary>
    /// 泛型API响应
    /// </summary>
    /// <typeparam name="T">数据类型</typeparam>
    public class ApiResponse<T> : ApiResponse
    {
        /// <summary>
        /// 数据
        /// </summary>
        public T Data { get; set; }
        
        public ApiResponse()
        {
            Success = true;
            Message = "操作成功";
        }
        
        public ApiResponse(T data)
        {
            Success = true;
            Message = "操作成功";
            Data = data;
        }
        
        public ApiResponse(T data, string message)
        {
            Success = true;
            Message = message;
            Data = data;
        }
    }
    
    /// <summary>
    /// 分页响应
    /// </summary>
    /// <typeparam name="T">数据类型</typeparam>
    public class PagedResponse<T> : ApiResponse<List<T>>
    {
        /// <summary>
        /// 页码
        /// </summary>
        public int Page { get; set; }
        
        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; }
        
        /// <summary>
        /// 总页数
        /// </summary>
        public int TotalPages { get; set; }
        
        /// <summary>
        /// 总记录数
        /// </summary>
        public int TotalRecords { get; set; }
        
        /// <summary>
        /// 是否有上一页
        /// </summary>
        public bool HasPreviousPage => Page > 1;
        
        /// <summary>
        /// 是否有下一页
        /// </summary>
        public bool HasNextPage => Page < TotalPages;
        
        public PagedResponse()
        {
        }
        
        public PagedResponse(List<T> data, int page, int pageSize, int totalRecords)
        {
            Success = true;
            Message = "操作成功";
            Data = data;
            Page = page;
            PageSize = pageSize;
            TotalRecords = totalRecords;
            TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);
        }
    }
}