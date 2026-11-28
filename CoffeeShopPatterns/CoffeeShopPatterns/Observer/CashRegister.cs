using System;
using CoffeeShopPatterns.Interfaces;
using CoffeeShopPatterns.Models;

namespace CoffeeShopPatterns.Observer
{
    public class CashRegister : IOrderObserver
    {
        private int revenue;

        public int Revenue
        {
            get { return revenue; }
        }

        public void Update(Order order)
        {
            if (order.Status != OrderStatus.Delivered)
            {
                return;
            }

            revenue += order.Beverage.Price;
            Console.WriteLine(" [Register] +{0} HUF (today's revenue: {1} HUF)", order.Beverage.Price, revenue);
            order.Unsubscribe(this);
        }
    }
}
