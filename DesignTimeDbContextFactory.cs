using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Pharmacy_API.Context;

namespace Pharmacy_API
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AccountContext>
    {
        public AccountContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AccountContext>();

            // ✅ Dùng EXTERNAL URL (có .singapore-postgres.render.com)
            var connectionString = "Host=localhost;Port=5432;Database=pharmacy_db;Username=postgres;Password=2002@Hung";

            optionsBuilder.UseNpgsql(connectionString, npgsqlOptions =>
            {
                npgsqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
                npgsqlOptions.CommandTimeout(120);
            });

            return new AccountContext(optionsBuilder.Options);
        }
    }
}