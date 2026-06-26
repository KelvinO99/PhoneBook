using System.ComponentModel.DataAnnotations;

namespace PhoneBook
{
    public class ContactService
    {
        private readonly PhonebookContext _context;

        public ContactService(PhonebookContext context)
        {
            _context = context;
        }

        public void Insert(string name, string phonenumber, string email) {

            var contact = new Contact
            {
                Name = name,
                PhoneNumber = phonenumber,
                Email = email
            };

            if(!Validate(contact))
            { 
                return;
            }

        _context.Contacts.Add(contact);
            _context.SaveChanges();
        }

        public List<Contact> View()
        {
            return _context.Contacts.ToList();
        }

        public void Update(int id, string newPhone)
        {
            var contact = _context.Contacts.Find(id);
            if (contact == null)
            {
                Console.WriteLine("contact not found");
                return;
            }

            var tempContact = new Contact
            {
                Id = contact.Id,
                Name = contact.Name,
                PhoneNumber = newPhone,
                Email = contact.Email
            };
            
            if(!Validate(tempContact))
            {
                return;
            }
            
            contact.PhoneNumber = newPhone;
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var contact = _context.Contacts.Find(id);
            if (contact != null)
            {
                _context.Contacts.Remove(contact);
                _context.SaveChanges();
            }
            else Console.WriteLine("contact not found");
        }

        private bool Validate(Contact contact)
        {
            var results = new List<ValidationResult>();
            var validationContext = new ValidationContext(contact);
            bool isValid = Validator.TryValidateObject(contact, validationContext, results, true);
            if (!isValid)
            {
                foreach (var validationResult in results)
                {
                    Console.WriteLine(validationResult.ErrorMessage);
                }
            }
            return isValid;
        }
    }
}