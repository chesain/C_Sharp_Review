using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Constructor
{
    internal class Subject
    {
        public string Name { get; private set; }
        public string Description { get; private set; }

        public Subject()
        {
            
        }

        // Private constructor to prevent direct instantiation/or implementing singleton design pattern
        // Can only be called within this class definition
        private Subject(string name)
        {
            Name = name;
            Description = name;
        }

        public static Subject CreateSubject(string name)
        {
            // Additional logic can be added here if needed
            return new Subject(name);
        }
    }
}
