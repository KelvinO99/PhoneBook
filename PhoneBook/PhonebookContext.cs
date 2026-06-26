using Microsoft.EntityFrameworkCore;


namespace PhoneBook
{
    public class PhonebookContext : DbContext
    {
        public PhonebookContext(DbContextOptions<PhonebookContext> options) : base(options) {}
        public DbSet<Contact> Contacts { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Contact>().HasKey(c => c.Id);
            modelBuilder.Entity<Contact>().Property(c => c.Name).IsRequired();
            modelBuilder.Entity<Contact>().Property(c => c.PhoneNumber).IsRequired();
            modelBuilder.Entity<Contact>().HasData(
                new Contact { Id = 1,
                    Name = "Alice Smith",
                    PhoneNumber = "123-456-7890",
                    Email = "testmail@maile.com"},
                new Contact
                {
                    Id = 2,
                    Name = "Kane Parsons",
                    PhoneNumber = "987-654-3210",
                    Email = "heisonly20@yearsold.com"}
            );

        }

    }
}
