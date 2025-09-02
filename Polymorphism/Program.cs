using Polymorphism.MethodOverloading;

namespace Polymorphism
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student1 = new Student { Name = "Alice", Age = 20 };

            // Here we can demonstrate method overloading
            // The compiler will determine which method to call based on the number and types of parameters
            student1.DisplayInformation();
            student1.DisplayInformation("Excellent student");
            student1.DisplayInformation("Excellent student", 95);
        }
    }
}
