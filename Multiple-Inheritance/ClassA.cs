using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Multiple_Inheritance
{
    internal class ClassA
    {
        // C# does not support multiple inheritance with classes, but it does support multiple inheritance with interfaces.
        
        public void ShowMessage()
        {
            Console.WriteLine("This is ClassA message.");
        }
    }
}
