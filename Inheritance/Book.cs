using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    abstract class Book // Base Class
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public double Price { get; set; }
        public string Description { get; set; }

        // Parameterized Constructor - when this is added, the default constructor is removed, which means that the derived class must call this constructor explicitly or else it will result in a compilation error.
        public Book(string title, string author, double price, string description)
        {
            Title = title;
            Author = author;
            Price = price;
            Description = description;
        }

        // With this being a virtual method, it can be overridden in the derived class and used polymorphically.
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Title: {Title}, Author: {Author}, Price: {Price}");
        }

        // Abstract method
        // Abstract method can only be in an abstract class hence why we changed this class to abstract
        // In an abstract method, the base class doesn't provide any implementation, just the method signature
        public abstract void PrintDescription();
    }
}
