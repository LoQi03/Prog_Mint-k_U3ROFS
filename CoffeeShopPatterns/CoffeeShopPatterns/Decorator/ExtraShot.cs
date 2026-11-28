using System;
using CoffeeShopPatterns.Interfaces;

namespace CoffeeShopPatterns.Decorator
{
    public class ExtraShot : BeverageDecorator
    {
        public ExtraShot(IBeverage beverage) : base(beverage)
        {
        }

        public override string Description
        {
            get { return base.Description + " + extra shot"; }
        }

        public override int Price
        {
            get { return base.Price + 300; }
        }
    }
}
