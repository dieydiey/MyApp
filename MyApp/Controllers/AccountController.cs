using Microsoft.AspNetCore.Mvc;
using MyApp.Models;
using MyApp.Services;
using System.Threading.Tasks;

namespace MyApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly ITransactionService _transactionService;

        public AccountController(IAccountService accountService, ITransactionService transactionService)
        {
            _accountService = accountService;
            _transactionService = transactionService;
        }

        // GET : /Account/Details?accountNumber=...&page=1&pageSize=10&filterType=Deposit
        public async Task<IActionResult> Details(
            string? accountNumber,
            int page = 1,
            int pageSize = 10,
            string? filterType = null)
        {
            // modèle envoyé à la vue
            var vm = new DetailsViewModel
            {
                SearchedAccountNumber = accountNumber,
                PageNumber = page,
                PageSize = pageSize
            };

            // Si aucun numéro indiqué → afficher juste l’input
            if (string.IsNullOrWhiteSpace(accountNumber))
            {
                return View(vm);
            }

            // Récupérer le compte
            var account = await _accountService.GetByAccountNumberAsync(accountNumber);
            if (account == null)
            {
                ModelState.AddModelError("", "Compte introuvable.");
                return View(vm);
            }

            vm.Account = account;

            // Convertir le filtre texte vers enum
            TransactionType? enumFilter = null;
            if (!string.IsNullOrWhiteSpace(filterType))
            {
                if (System.Enum.TryParse(filterType, out TransactionType parsed))
                    enumFilter = parsed;
            }
            vm.FilterType = enumFilter;

            // Récupérer transactions paginées
            var (items, total) =
                await _transactionService.GetPagedAsync(account.Id, page, pageSize, enumFilter);

            vm.Transactions = items;
            vm.TotalItems = total;

            // Statistiques
            var (deposits, withdrawals) = await _transactionService.GetTotalsAsync(account.Id);
            vm.TotalDeposits = deposits;
            vm.TotalWithdrawals = withdrawals;

            return View(vm);
        }
    }
}
