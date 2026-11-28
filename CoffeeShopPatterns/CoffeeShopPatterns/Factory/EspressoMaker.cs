using System;
using CoffeeShopPatterns.Interfaces;
using CoffeeShopPatterns.Models;

namespace CoffeeShopPatterns.Factory
{
    public class EspressoMaker : BeverageMaker
    {
        protected override IBeverage Brew()
        {
            return new Espresso();
        }
    }
}
