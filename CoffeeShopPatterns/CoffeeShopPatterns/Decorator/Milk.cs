using System;
using CoffeeShopPatterns.Interfaces;

namespace CoffeeShopPatterns.Decorator
{
    public class Milk : BeverageDecorator
    {
        public Milk(IBeverage beverage) : base(beverage)
        {
        }

        public override string Description
        {
            get { return base.Description + " + milk"; }
        }

        public override int Price
        {
            get { return base.Price + 150; }
        }
    }
}
