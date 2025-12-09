// Services/IAccountService.cs
using MyApp.Models;
using System.Threading.Tasks;

namespace MyApp.Services
{
    public interface IAccountService
    {
        Task<Account?> GetByAccountNumberAsync(string acctNumber);
    }
}
