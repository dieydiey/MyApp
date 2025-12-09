// Models/DetailsViewModel.cs
using System.Collections.Generic;

namespace MyApp.Models
{
    public class DetailsViewModel
    {
        public string? SearchedAccountNumber { get; set; }
        public Account? Account { get; set; }

        // Transactions for current page
        public IEnumerable<Transaction> Transactions { get; set; } = new List<Transaction>();

        // Pagination
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalItems { get; set; }
        public int TotalPages => (int)System.Math.Ceiling(TotalItems / (double)PageSize);

        // Filter
        public TransactionType? FilterType { get; set; }

        // Stats
        public decimal TotalDeposits { get; set; }
        public decimal TotalWithdrawals { get; set; }
    }
}
