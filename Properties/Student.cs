using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Properties
{
    internal class Student
    {
        private string _name;
        private int _age;
        private double _grade;

        public Student(string name, int age, double grade)
        {
            Name = name;
            Age = age;
            Grade = grade;
        }
        public string Name
        {
            get => _name;
            set => _name = !string.IsNullOrEmpty(value) ? value : "No Name";
        }

        public int Age
        {
            get 
            { 
                return _age; 
            }
            set 
            { 
                 _age = value;
            }
        }

        public double Grade
        {
            get
            {
                return _grade;
            }
            set
            {
                if(value >= 0 && value <= 100)
                    _grade = value;
            }
        }
    }
}
