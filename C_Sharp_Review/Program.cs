using C_Sharp_Review.Classes;

namespace C_Sharp_Review
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Bank bank = new Bank();

            Customer customer1 = new Customer();
            customer1.Name = "Bob";
            customer1.Address = "USA";
            bank.Customers.Add(customer1);
        }
    }
}
