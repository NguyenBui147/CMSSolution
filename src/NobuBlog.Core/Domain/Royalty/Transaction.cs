using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NobuBlog.Core.Domain.Royalty
{
    [Table("Transactions")]
    public class Transaction
    {
        [Key]
        public Guid Id { get; set; }

        [MaxLength(250)]
        public string? FromUserName { get; set; }

        public Guid? FromUserId { get; set; }

        [Required]
        public Guid ToUserId { get; set; }

        [MaxLength(250)]
        public string ToUserName { get; set; } = null!;

        public double Amount { get; set; }

        public TransactionType TransactionType { get; set; }

        public DateTime DateCreated { get; set; }

        public string? Note { get; set; }
    }

    public enum TransactionType
    {
        RoyaltyPay = 0,
        NewMonthPromote = 1
    }
}
