using Microsoft.EntityFrameworkCore;
using Project.Entities;

namespace Project.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<InvoiceRow> InvoiceRows { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<InvoiceRow>()
            .HasOne(r => r.Invoice)
            .WithMany(i => i.Rows)
            .HasForeignKey(r => r.InvoiceId);
    }
}