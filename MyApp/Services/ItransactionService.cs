// Services/ITransactionService.cs
using MyApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyApp.Services
{
    public interface ITransactionService
    {
        Task<(IEnumerable<Transaction> Items, int Total)> GetPagedAsync(int accountId, int page, int pageSize, TransactionType? filter);
        Task<(decimal deposits, decimal withdrawals)> GetTotalsAsync(int accountId);
    }
}
