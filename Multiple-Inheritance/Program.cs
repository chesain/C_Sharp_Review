namespace Multiple_Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee employee = new Employee("Alice", "HR");

            employee.ProcessSalary();
            employee.GenerateReport();

            ((iPayable)employee).Test();
            ((iReportable)employee).Test();
        }
    }
}
