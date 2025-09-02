using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Constructor
{
    internal class Student
    {
        // Constructors allocate memory for an object of a class

        // Auto-implemented properties
        public string Name { get; set; }  // default value if null
        public int Age { get; set; } // default value is 0
        public double Grade { get; set; }  // default value is 0.0

        // Explicitly defining a default constructor/ parameterless constructor
        public Student()
        {
            
        }

        // Parameterized constructor
        public Student(string name,int age, double grade)  // Since this is here the default constructor is not created you must explicitly create it if you want default constructor
        {
            Name = name;
            Age = age;
            Grade = grade;
        }

        // Copy Constructor
        public Student(Student student)
        {
            Name = student.Name;
            Age = student.Age;
            Grade = student.Grade;
        }
    }
}
