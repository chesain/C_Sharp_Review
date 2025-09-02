namespace Abstraction
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student undergrad = new UndergraduateStudent
            {
                Name = "Alice",
                Age = 20,
                Major = "Computer Science"
            };

            Student grad = new GraduateStudent
            {
                Name = "Bob",
                Age = 25,
                ResearchTopic = "Artificial Intelligence"
            };

            //Student student1 = new Student();     // This line would cause a compile-time error because we cannot instantiate an abstract class directly.

            // Abstraction allows us to have a uniform interface for different student types to display their information.
            undergrad.WelcomeMessage();
            undergrad.DisplayInformation();
            Console.WriteLine("------------------------");
            grad.WelcomeMessage();
            grad.DisplayInformation();
        }
    }
}
