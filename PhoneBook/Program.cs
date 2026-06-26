using Microsoft.EntityFrameworkCore;
using PhoneBook;

static int ReadNumber()
{
    int number;

    while (!int.TryParse(Console.ReadLine(), out number))
    {
        Console.WriteLine("Invalid number. Try again.");
    }

    return number;
}

var optionBuilder = new DbContextOptionsBuilder<PhonebookContext>();
optionBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=PhonebookDb;Trusted_Connection=True;");

using var context = new PhonebookContext(optionBuilder.Options);
var service = new ContactService(context);
bool exit = false;
int id;
string name, phonenumber, email;

do
{
    Console.WriteLine("Select option: Insert(i) Update(u) Delete(d) View(v) Exit(e)");
    char option = Console.ReadKey().KeyChar;
    Console.WriteLine();

    switch (option)
    {
        case 'i':
            Console.WriteLine("Insert Name");
            name = Console.ReadLine() ?? "";
            Console.WriteLine("Enter Phone Number in one of these formats: 123-456-7890, +39 333 1234567, 987 654 3210");
            phonenumber = Console.ReadLine() ?? "";
            Console.WriteLine("Enter Email in this format: name@something.somethingelse");
            email = Console.ReadLine() ?? "";
            service.Insert(name, phonenumber, email);
            break;

        case 'u':
            Console.WriteLine("Insert Id of table to update");
            id = ReadNumber();
            Console.WriteLine("Insert new Phone Number");
            phonenumber = Console.ReadLine() ?? "";
            service.Update(id, phonenumber);
            break;

        case 'd':
            Console.WriteLine("Insert Id of table to delete");
            id = ReadNumber();
            service.Delete(id);
            break;

        case 'v':
            var entries = service.View();
            foreach (var entry in entries)
            {
                Console.WriteLine($"Id: {entry.Id}, Name: {entry.Name}, Phone Number: {entry.PhoneNumber}, Email: {entry.Email}");
            }
            break;

        case 'e':
            exit = true;
            break;

        default:
            Console.WriteLine("Invalid option. Please try again.");
            break;
    }
} while (!exit) ;