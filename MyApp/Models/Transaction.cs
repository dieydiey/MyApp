// Models/Transaction.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyApp.Models
{
    public class Transaction
    {
        public int Id { get; set; }

        [Required]
        public int AccountId { get; set; }
        public Account Account { get; set; } = null!;

        public decimal Amount { get; set; }

        [Required]
        public TransactionType Type { get; set; }

        [MaxLength(250)]
        public string? Description { get; set; }

        public DateTime Date { get; set; } = DateTime.UtcNow;
    }
}
