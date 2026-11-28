using System;

namespace CoffeeShopPatterns.Interfaces
{
    public interface IBeverage
    {
        string Description { get; }
        int Price { get; }
    }
}
