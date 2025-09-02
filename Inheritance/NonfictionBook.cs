using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    // Hierarchical Inheritance
    internal class NonfictionBook: Book // Derived Class/ Sub Class/ Child Class
    {
        public string Subject { get; set; }  // Additional property in addition to the base class properties
        // Parameterized Constructor
        public NonfictionBook(string title, string author, double price, string subject, string description) : base(title, author, price, description) // Calling the base class constructor
        {
                       Subject = subject;
        }

        

        public override void PrintDescription()
        {
            Console.WriteLine($"Implementation for PrintDescription");
        }
    }
}
