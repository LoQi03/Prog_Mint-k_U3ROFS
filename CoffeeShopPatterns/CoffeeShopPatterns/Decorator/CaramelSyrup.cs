using System;
using CoffeeShopPatterns.Interfaces;

namespace CoffeeShopPatterns.Decorator
{
    public class CaramelSyrup : BeverageDecorator
    {
        public CaramelSyrup(IBeverage beverage) : base(beverage)
        {
        }

        public override string Description
        {
            get { return base.Description + " + caramel syrup"; }
        }

        public override int Price
        {
            get { return base.Price + 200; }
        }
    }
}
