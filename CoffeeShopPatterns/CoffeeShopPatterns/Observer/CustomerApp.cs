using System;
using CoffeeShopPatterns.Interfaces;
using CoffeeShopPatterns.Models;

namespace CoffeeShopPatterns.Observer
{
    public class CustomerApp : IOrderObserver
    {
        private string name;

        public CustomerApp(string name)
        {
            this.name = name;
        }

        public void Update(Order order)
        {
            if (order.Status == OrderStatus.Ready)
            {
                Console.WriteLine(" [App] {0}'s phone: \"Your {1} is ready, come and get it!\"", name, order.Beverage.Description);
            }
        }
    }
}
