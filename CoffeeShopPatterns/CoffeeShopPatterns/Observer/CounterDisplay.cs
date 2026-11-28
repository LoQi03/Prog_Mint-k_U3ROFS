using System;
using CoffeeShopPatterns.Interfaces;
using CoffeeShopPatterns.Models;

namespace CoffeeShopPatterns.Observer
{
    public class CounterDisplay : IOrderObserver
    {
        public void Update(Order order)
        {
            Console.WriteLine(" [Display] #{0} - {1}", order.Number, order.Status);
        }
    }
}
