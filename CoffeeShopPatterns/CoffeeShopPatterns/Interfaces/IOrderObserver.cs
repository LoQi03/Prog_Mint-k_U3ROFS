using System;
using CoffeeShopPatterns.Observer;

namespace CoffeeShopPatterns.Interfaces
{
    public interface IOrderObserver
    {
        void Update(Order order);
    }
}
