using Home_Work_3_ASPNET.Models;
using Microsoft.EntityFrameworkCore;

namespace Home_Work_3_ASPNET.Data;

public class InvoiceFlowDbContext : DbContext
{
    public InvoiceFlowDbContext(DbContextOptions<InvoiceFlowDbContext> options) : base(options)
    {}

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Invoice> Invoices => Set<Invoice>();

    public DbSet<InvoiceRow> InvoiceRows => Set<InvoiceRow>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Customer>(
            customer =>
            {
                customer.HasKey(c => c.Id);
                customer.Property(c => c.Name)
                   .IsRequired()
                   .HasMaxLength(200);
                customer.Property(c => c.Address)
                    .HasMaxLength(1000);
                customer.Property(c => c.Email)
                    .HasMaxLength(200);
                customer.Property(c => c.PhoneNumber)
                    .HasMaxLength(50);
                customer.Property(c => c.CreatedAt)
                    .IsRequired();

                customer.HasMany(c => c.Invoices)
                .WithOne(i => i.Customer)
                .HasForeignKey(i => i.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
            }
            );
        modelBuilder.Entity<Invoice>(
            invoice =>
            {
                invoice.HasKey(i => i.Id);


                invoice.Property(i => i.CreatedAt).IsRequired();
                invoice.Property(i => i.Status).IsRequired();

                invoice.HasMany(i => i.InvoiceRows)
                .WithOne(i => i.Invoice)
                .HasForeignKey(i => i.InvoiceId)
                .OnDelete(DeleteBehavior.Restrict);
            }
            );
        modelBuilder.Entity<InvoiceRow>(
            invoiceRow =>
            {
                invoiceRow.HasKey(i => i.Id);

                invoiceRow.Property(i => i.Service).HasMaxLength(250);
            }
            );
        
    }

}
