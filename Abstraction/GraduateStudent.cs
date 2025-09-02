using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstraction
{
    internal class GraduateStudent:Student
    {
        public string ResearchTopic { get; set; }
        public override void DisplayInformation()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}, Research Topic: {ResearchTopic}");
        }
    }
}
