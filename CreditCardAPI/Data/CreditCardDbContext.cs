using CreditCardAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CreditCardAPI.Data
{
    public class CreditCardDbContext : DbContext
    {
        public CreditCardDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Applicant> Applicants { get; set; }
        public DbSet<CreditCardApplication> CreditCardApplications { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Applicant>()
                .Property(a => a.AnnualIncome)
                .HasPrecision(18, 2);

            modelBuilder.Entity<CreditCardApplication>()
                .Property(c => c.CreditLimit)
                .HasPrecision(18, 2);
        }
    }
    }

