using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Multiple_Inheritance
{
    internal class ClassC : InterfaceA, InterfaceB
    {
        public void MethodA()
        {
            Console.WriteLine("This is MethodA from InterfaceA.");
        }
        public void MethodB()
        {
            Console.WriteLine("This is MethodB from InterfaceB.");
        }
    }
}
