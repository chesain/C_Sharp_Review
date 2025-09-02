using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    public interface iCustomer
    {
        public int CustomerID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string Address { get; set; }


        // Since this is an interface, we are not going to define the methods implementation logic in here in the interface definition
        void UpdateContactInfo(string email, string phoneNumber);   

        string GetFullName();

        int GetAge();

    }
}
