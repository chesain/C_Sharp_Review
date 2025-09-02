using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    // Multi-level Inheritance
    internal class MysteryFictionBook: FictionBook // Derived Class/ Sub Class/ Child 
    {
        public string MysteryType { get; set; }  // Additional property in addition to the base class properties
        // Parameterized Constructor
        public MysteryFictionBook(string title, string author, double price, string genre, string description, string mysteryType) : base(title, author, price, genre, description) // Calling the base class constructor which we made in the base class definition
        {
            MysteryType = mysteryType;
        }
        // Overriding the base class method to include the MysteryType property to show that it is ovverriding the base class method.
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Mystery Type: {MysteryType}");
        }
        // The dereived class must override the abstract method to create an implemetation for it.
        public override void PrintDescription()
        {
            Console.WriteLine($"Mystery Fiction Book Description: {Description}");
        }

    }
}
