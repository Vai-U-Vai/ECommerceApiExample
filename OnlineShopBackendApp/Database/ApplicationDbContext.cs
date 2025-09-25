using Microsoft.EntityFrameworkCore;

namespace OnlineShopBackendApp.Database
{
    // ApplicationDbContext - менеджер Ef для работы с БД
    public class ApplicationDbContext : DbContext
    {
        public DbSet<DbCategory> Categories { get; set; }
        public DbSet<DbProduct> Products { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderProduct> OrderProducts { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
               .SetBasePath(Directory.GetCurrentDirectory())
               .AddJsonFile("appsettings.json")
               .Build();
            string useConnection = configuration.GetSection("UseConnection").Value ?? "DefaultConnection";
            string? connectionString = configuration.GetConnectionString(useConnection);
            optionsBuilder.UseSqlServer(connectionString);
        }
    }
}
