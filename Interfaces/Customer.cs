using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    public class Customer : iCustomer
    {
        public int CustomerID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string Address { get; set; }

        // Parameterized constructor
        public Customer(int customerID, string firstName, string lastName, string email, string phoneNumber, DateOnly dateOfBirth, string address)
        {
            CustomerID = customerID;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            PhoneNumber = phoneNumber;
            DateOfBirth = dateOfBirth;
            Address = address;
        }

        // Here we are providing the implementation logic for the methods defined in the interface
        public int GetAge()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            var age = today.Year - DateOfBirth.Year;
            if (DateOfBirth > today.AddYears(-age)) age--;
            return age;
            
        }

        public string GetFullName()
        {
            return $"{FirstName} {LastName}";
        }

        public void UpdateContactInfo(string email, string phoneNumber)
        {
            Email = email;
            PhoneNumber = phoneNumber;
        }

        public void PrintCustomerInfo()
        {
            Console.WriteLine($"Customer ID: {CustomerID}");
            Console.WriteLine($"Name: {GetFullName()}");
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"Phone Number: {PhoneNumber}");
            Console.WriteLine($"Date of Birth: {DateOfBirth}");
            Console.WriteLine($"Age: {GetAge()}");
            Console.WriteLine($"Address: {Address}");
        }
    }
}
