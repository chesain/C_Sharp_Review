namespace Interfaces
{
    internal class Program
    {
        static void Main(string[] args)
        {
            iCustomer customer = new Customer(1, "John", "Doe", "jd@example.com", "123-456-7890", new DateOnly(1990, 1, 1), "123 Main St");

            Console.WriteLine($"Customer Full Name: {customer.GetFullName()}");
            //Console.WriteLine(customer.PrintCustomerDetails());

            Customer customer2 = new Customer(2, "Jane", "Smith", "fd@example.com", "987-654-3210", new DateOnly(1985, 5, 15), "456 Elm St");

            customer2.PrintCustomerInfo();
        }
    }
}
