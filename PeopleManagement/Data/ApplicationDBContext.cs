using Microsoft.EntityFrameworkCore;
using PeopleManagement.Models;

namespace PeopleManagement.Data
{
    public class ApplicationDbContext : DbContext
    {
        // The constructor allows the connection string to be passed in from Program.cs
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSet properties represent the tables in database
        public DbSet<Person> Persons { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        public DbSet<User> Users { get; set; }

        // method is used to define relationships between tables
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Defines the one-to-many relationship: a Person has many Accounts
            modelBuilder.Entity<Person>()
                .HasMany(p => p.Accounts)
                .WithOne(a => a.Person)
                .HasForeignKey(a => a.PersonCode);

            // Defines the one-to-many relationship: an Account has many Transactions
            modelBuilder.Entity<Account>()
                .HasMany(a => a.Transactions)
                .WithOne(t => t.Account)
                .HasForeignKey(t => t.AccountCode);
        }
    }
}