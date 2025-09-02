using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstraction
{
    internal class UndergraduateStudent: Student
    {
        public string Major { get; set; }
        public override void DisplayInformation()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}, Major: {Major}");
        }
    }
}
