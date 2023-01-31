using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassMetotDemo
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Customer customer1 = new Customer();
            customer1.Name = "Arda";
            customer1.Surname = "Çetin";
            customer1.YearOfBirth = 2006;
            customer1.AccountNo = 12345678910;

            Customer customer2 = new Customer();
            customer2.Name = "Osman";
            customer2.Surname = "Yılmaz";
            customer2.YearOfBirth = 2000;
            customer2.AccountNo = 10987654321;

            Customer[] customers = new Customer[] { customer1, customer2 }; 

            CustomerManager customerManager = new CustomerManager();
            customerManager.Add(customer1);
            customerManager.Add(customer2);

            Console.WriteLine(" ");

            customerManager.ListCustomer(customers );

            Console.WriteLine(" ");

            customerManager.Delete(customer1);
            customerManager.Delete(customer2);

        }
    }
}
