using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PhoneBook
{
    public class PhonebookContextFactory : IDesignTimeDbContextFactory<PhonebookContext>
    {
        public PhonebookContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<PhonebookContext>();
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=PhonebookDb;Trusted_Connection=True;");
            return new PhonebookContext(optionsBuilder.Options);
        }
    }
}