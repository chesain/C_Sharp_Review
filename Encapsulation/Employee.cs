using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulation
{
    internal class Employee
    {
        private string name;
        private int employeeId;
        private double salary;

        public Employee(string name, int employeeId, double salary)
        {
            this.name=name;
            this.employeeId=employeeId;
            this.salary=salary;
        }

        // Acts as an interface to interact with underlying fields in a safe manner
        public string Name
        {
            get { return name; }
            set { name = value; }

        }

        public int EmployeeId
        {
            get { return employeeId; }
        }

        public double Salary
        {
            get { return salary; } 
            set
            {
                if (value >= 0)
                    salary = value;
                else
                    Console.WriteLine("Salarycannot be negative value");
            }
        }

        public void DisplayEmployeeInfo()
        {
            Console.WriteLine($"EmployeeID: {EmployeeId} ");
            Console.WriteLine($"Name: {Name} ");
            Console.WriteLine($"Salary: {Salary} ");
        }
    }
}
