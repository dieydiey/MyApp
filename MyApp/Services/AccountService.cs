// Services/AccountService.cs
using Microsoft.EntityFrameworkCore;
using MyApp.Data;
using MyApp.Models;
using System.Threading.Tasks;

namespace MyApp.Services
{
    public class AccountService : IAccountService
    {
        private readonly AppDbContext _ctx;
        public AccountService(AppDbContext ctx) => _ctx = ctx;

        public async Task<Account?> GetByAccountNumberAsync(string acctNumber)
        {
            return await _ctx.Accounts
                .Include(a => a.Transactions)
                .FirstOrDefaultAsync(a => a.AccountNumber == acctNumber);
        }
    }
}
