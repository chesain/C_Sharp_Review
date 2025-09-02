using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism.MethodOverloading
{
    internal class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }


        // Method Overloading: Same method name with different parameters
        // With method overloading which method to call is determined at compile time based on the method signature (aka the number and types of parameters)
        public void DisplayInformation()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}");
        }

        public void DisplayInformation(string additionalInfo)
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}, Info: {additionalInfo}");
        }

        public void DisplayInformation(string additionalInfo, int grade)
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}, Info: {additionalInfo}, Grade: {grade}");
        }
    }
}
