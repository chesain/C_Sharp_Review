using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Multiple_Inheritance
{
    internal class Employee : iPayable, iReportable
    {
        public string Name { get; set; }
        public string Department { get; set; }

        public Employee(string name, string department)
        {
            Name = name;
            Department = department;
        }

        public void ProcessSalary()
        {
            Console.WriteLine($"Processing salary for {Name} in {Department} department.");
        }

        public void GenerateReport()
        {
            Console.WriteLine($"Generating report for {Name} in {Department} department.");
        }


        // Explicit interface implementation to resolve same method name conflict between the two interfaces
        void iReportable.Test()
        {
            Console.WriteLine("iReportable Test method implementation.");
        }

        void iPayable.Test()
        {
            Console.WriteLine("iPayable Test method implementation.");
        }
    }
}
