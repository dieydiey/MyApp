// Services/TransactionService.cs
using Microsoft.EntityFrameworkCore;
using MyApp.Data;
using MyApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyApp.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly AppDbContext _ctx;
        public TransactionService(AppDbContext ctx) => _ctx = ctx;

        public async Task<(IEnumerable<Transaction> Items, int Total)> GetPagedAsync(int accountId, int page, int pageSize, TransactionType? filter)
        {
            var q = _ctx.Transactions
                .Where(t => t.AccountId == accountId)
                .AsQueryable();

            if (filter.HasValue) q = q.Where(t => t.Type == filter.Value);

            var total = await q.CountAsync();

            var items = await q
                .OrderByDescending(t => t.Date)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, total);
        }

        public async Task<(decimal deposits, decimal withdrawals)> GetTotalsAsync(int accountId)
        {
            var q = _ctx.Transactions.Where(t => t.AccountId == accountId);

            var deposits = await q.Where(t => t.Type == TransactionType.Deposit)
                                  .Select(t => (decimal?)t.Amount).SumAsync() ?? 0m;

            var withdrawals = await q.Where(t => t.Type == TransactionType.Withdrawal)
                                     .Select(t => (decimal?)t.Amount).SumAsync() ?? 0m;

            return (deposits, withdrawals);
        }
    }
}
