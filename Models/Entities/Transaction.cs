using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GlobalLead.API.Models.Entities
{
    /// <summary>
    /// 交易记录实体
    /// </summary>
    [Table("Transactions")]
    public class Transaction : BaseEntity
    {
        /// <summary>
        /// 交易ID
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TransactionId { get; set; }
        
        /// <summary>
        /// 企业ID
        /// </summary>
        [Required]
        public int CompanyId { get; set; }
        
        /// <summary>
        /// 用户ID
        /// </summary>
        [Required]
        public int UserId { get; set; }
        
        /// <summary>
        /// 交易类型（purchase, sale, refund, adjustment等）
        /// </summary>
        [Required]
        [StringLength(50)]
        public string TransactionType { get; set; }
        
        /// <summary>
        /// 交易状态（pending, completed, cancelled, refunded）
        /// </summary>
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "pending";
        
        /// <summary>
        /// 交易金额
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
        
        /// <summary>
        /// 货币代码
        /// </summary>
        [Required]
        [StringLength(3)]
        public string Currency { get; set; } = "CNY";
        
        /// <summary>
        /// 交易描述
        /// </summary>
        public string Description { get; set; }
        
        /// <summary>
        /// 参考编号
        /// </summary>
        [StringLength(100)]
        public string ReferenceNumber { get; set; }
        
        /// <summary>
        /// 支付方式（credit_card, bank_transfer, wechat_pay, alipay等）
        /// </summary>
        [StringLength(50)]
        public string PaymentMethod { get; set; }
        
        /// <summary>
        /// 支付网关交易ID
        /// </summary>
        [StringLength(100)]
        public string GatewayTransactionId { get; set; }
        
        /// <summary>
        /// 支付网关响应
        /// </summary>
        public string GatewayResponse { get; set; }
        
        /// <summary>
        /// 发票号码
        /// </summary>
        [StringLength(100)]
        public string InvoiceNumber { get; set; }
        
        /// <summary>
        /// 发票日期
        /// </summary>
        public DateTime? InvoiceDate { get; set; }
        
        /// <summary>
        /// 到期日期
        /// </summary>
        public DateTime? DueDate { get; set; }
        
        /// <summary>
        /// 已付金额
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal? PaidAmount { get; set; }
        
        /// <summary>
        /// 付款日期
        /// </summary>
        public DateTime? PaymentDate { get; set; }
        
        /// <summary>
        /// 备注
        /// </summary>
        public string Notes { get; set; }
        
        /// <summary>
        /// 元数据（JSON格式）
        /// </summary>
        public string Metadata { get; set; }
        
        /// <summary>
        /// 关联企业
        /// </summary>
        [ForeignKey("CompanyId")]
        public virtual Company Company { get; set; }
        
        /// <summary>
        /// 创建用户
        /// </summary>
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}