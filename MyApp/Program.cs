// Program.cs
using Microsoft.EntityFrameworkCore;
using MyApp.Data;
using MyApp.Models;
using MyApp.Services;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure; // if needed

var builder = WebApplication.CreateBuilder(args);

// ------------------ Configuration (appsettings.json should have a DefaultConnection) ------------------
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Server=localhost;Port=3306;Database=myappdb;Uid=root;Pwd=your_password;";

// Add DbContext (Pomelo MySQL)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
);

builder.Services.AddControllersWithViews();

// Register services
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();

var app = builder.Build();

// Ensure DB is created and seed fake data
using (var scope = app.Services.CreateScope())
{
    var ctx = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    ctx.Database.EnsureCreated(); // for quick setup without migrations

    // Seed if no accounts
    if (!ctx.Accounts.Any())
    {
        var rnd = new Random();
        var accounts = new List<Account>();

        for (int i = 1; i <= 5; i++)
        {
            var acct = new Account
            {
                AccountNumber = $"ACCT-{DateTime.UtcNow:yyyyMMdd}-{i:D3}",
                OwnerName = $"Client {i}",
                Balance = 0m,
                CreatedAt = DateTime.UtcNow.AddDays(-rnd.Next(0, 365))
            };

            // create 15 transactions per account
            decimal runningBalance = 0m;
            for (int t = 0; t < 15; t++)
            {
                var isDeposit = rnd.NextDouble() > 0.4; // more deposits than withdrawals maybe
                var amount = Math.Round((decimal)(rnd.Next(100, 5000) + rnd.NextDouble()), 2);
                var tx = new Transaction
                {
                    Amount = amount,
                    Type = isDeposit ? TransactionType.Deposit : TransactionType.Withdrawal,
                    Date = DateTime.UtcNow.AddDays(-rnd.Next(0, 365)).AddMinutes(-rnd.Next(0, 10000)),
                    Description = isDeposit ? "Dépôt aléatoire" : "Retrait aléatoire"
                };

                if (isDeposit) runningBalance += amount;
                else runningBalance -= amount;

                acct.Transactions.Add(tx);
            }

            acct.Balance = Math.Round(runningBalance, 2);
            accounts.Add(acct);
        }

        ctx.Accounts.AddRange(accounts);
        ctx.SaveChanges();
    }
}

// Configure middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Map routes (assuming controller AccountController exists)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Details}/{id?}"
);

app.Run();
