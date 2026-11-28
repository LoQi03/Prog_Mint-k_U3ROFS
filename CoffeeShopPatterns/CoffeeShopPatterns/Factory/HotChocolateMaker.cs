using System;
using CoffeeShopPatterns.Interfaces;
using CoffeeShopPatterns.Models;

namespace CoffeeShopPatterns.Factory
{
    public class HotChocolateMaker : BeverageMaker
    {
        protected override IBeverage Brew()
        {
            return new HotChocolate();
        }
    }
}
