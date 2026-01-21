using System.ComponentModel.DataAnnotations;

namespace GlobalLead.API.Models.ViewModels
{
    /// <summary>
    /// 导出视图模型
    /// </summary>
    public class ExportViewModel
    {
        /// <summary>
        /// 导出类型
        /// </summary>
        [Required]
        public string ExportType { get; set; }
        
        /// <summary>
        /// 文件格式
        /// </summary>
        [Required]
        public string Format { get; set; } = "csv";
        
        /// <summary>
        /// 包含的字段
        /// </summary>
        public List<string> IncludeFields { get; set; } = new List<string>();
        
        /// <summary>
        /// 筛选条件
        /// </summary>
        public Dictionary<string, object> Filters { get; set; } = new Dictionary<string, object>();
        
        /// <summary>
        /// 排序方式
        /// </summary>
        public Dictionary<string, string> Sort { get; set; } = new Dictionary<string, string>();
        
        /// <summary>
        /// 是否压缩
        /// </summary>
        public bool Compress { get; set; } = false;
        
        /// <summary>
        /// 自定义文件名
        /// </summary>
        public string FileName { get; set; }
        
        /// <summary>
        /// 导出选项
        /// </summary>
        public ExportOptions Options { get; set; } = new ExportOptions();
    }
    
    /// <summary>
    /// 导出选项
    /// </summary>
    public class ExportOptions
    {
        /// <summary>
        /// 是否包含标题行
        /// </summary>
        public bool IncludeHeaders { get; set; } = true;
        
        /// <summary>
        /// 文件编码
        /// </summary>
        public string Encoding { get; set; } = "UTF-8";
        
        /// <summary>
        /// 分隔符（CSV）
        /// </summary>
        public string Delimiter { get; set; } = ",";
        
        /// <summary>
        /// 日期格式
        /// </summary>
        public string DateFormat { get; set; } = "yyyy-MM-dd";
        
        /// <summary>
        /// 数字格式
        /// </summary>
        public string NumberFormat { get; set; } = "#,##0.00";
        
        /// <summary>
        /// 是否格式化数据
        /// </summary>
        public bool FormatData { get; set; } = true;
        
        /// <summary>
        /// 是否包含公式（Excel）
        /// </summary>
        public bool IncludeFormulas { get; set; } = false;
        
        /// <summary>
        /// 是否包含样式（Excel）
        /// </summary>
        public bool IncludeStyles { get; set; } = true;
    }
}