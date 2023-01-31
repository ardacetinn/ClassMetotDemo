using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassMetotDemo
{
    internal class CustomerManager
    {

        public void Add(Customer customer)
        {
            Console.WriteLine("Customer Added : " + customer.Name);
        }

        public void ListCustomer(Customer[] customers)
        {
            foreach (var customer in customers)
            {
                Console.WriteLine(customer.Name + " " + customer.Surname);
            }

            Console.WriteLine("Müşteriler Listelendi");
        }

        public void Delete(Customer customer)
        {
            Console.WriteLine("Customer Deleted : " + customer.Name);
        }

    }
}
