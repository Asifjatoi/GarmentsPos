using Microsoft.EntityFrameworkCore;

namespace GarmentSalePoint.Models
{
    public class GsDbContext : DbContext
    {
        public GsDbContext(DbContextOptions<GsDbContext> options)
           : base(options) { }
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceItem> InvoiceItems { get; set; }
        public DbSet<ProductReturn> ProductReturns { get; set; }

    }

}
