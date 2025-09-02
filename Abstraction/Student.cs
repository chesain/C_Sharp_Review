using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstraction
{

    // Abstract class help create a common blueprint/interface for related classes
    abstract class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public abstract void DisplayInformation();

        public void WelcomeMessage()
        {
            Console.WriteLine("Welcome to the University!");
        }
    }
}
