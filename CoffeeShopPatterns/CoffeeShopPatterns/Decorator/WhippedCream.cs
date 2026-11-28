using System;
using CoffeeShopPatterns.Interfaces;

namespace CoffeeShopPatterns.Decorator
{
    public class WhippedCream : BeverageDecorator
    {
        public WhippedCream(IBeverage beverage) : base(beverage)
        {
        }

        public override string Description
        {
            get { return base.Description + " + whipped cream"; }
        }

        public override int Price
        {
            get { return base.Price + 250; }
        }
    }
}
