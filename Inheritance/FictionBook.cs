using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{

    // Single Inheritance
    internal class FictionBook: Book // Derived Class/ Sub Class/ Child Class
    {
        public string Genre { get; set; }  // Additional property in addition to the base class properties

        // Parameterized Constructor
        public FictionBook(string title, string author, double price, string genre, string description) : base(title, author, price, description) // Calling the base class constructor which we made in the base class definition
        {
            Genre = genre;
        }

        // Overriding the base class method to include the Genre property to show that it is ovverriding the base class method.
        // This is an example of runtime polymorphism because the method that gets called is determined at runtime based on the object type
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Genre: {Genre}");
        }

        // The dereived class must override the abstract method to create an implemetation for it.
        public override void PrintDescription()
        {
            Console.WriteLine($"Fiction Book Description: {Description}");
        }
    }
}
