namespace Constructor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student1 = new Student("Alice", 20, 3.5);
            Student student2 = new Student(student1); // Using copy constructor
            Subject subject1 = Subject.CreateSubject("Mathematics");
            //Subject subject2 = new Subject("Math"); // Default constructor

            //Teacher teacher1 = new Teacher();
            //Teacher teacher2 = new Teacher();

            Console.WriteLine($"Student 1: Name={student1.Name}, Age={student1.Age}, Grade={student1.Grade}");
            Console.WriteLine($"Student 2: Name={student2.Name}, Age={student2.Age}, Grade={student2.Grade}");
        }
    }
}
