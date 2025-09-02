using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Constructor
{
    internal class Teacher
    {
        private static int totalTeachers;

        public string Name { get; set; }
        public int Age { get; set; }

        // Static constructor to initialize static members
        // Static constructors do not take access modifiers or parameters
        // Static constructors cannot be inherited or overloaded
        // A class can only have one static constructor
        // If a class has only a static constructor, then C# still provides a default public constructor
        // Static constructors cannot access non-static members directly
        static Teacher()
        {
            Console.WriteLine("Static constructor called. Initializing totalTeachers to 0.");
            totalTeachers = 0;
        }

        public Teacher(string name, int age)
        {
            this.Name = name;
            this.Age = age;

            totalTeachers++;
            
        }
    }
}
