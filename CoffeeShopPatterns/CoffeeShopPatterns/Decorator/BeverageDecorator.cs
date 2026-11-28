using System;
using CoffeeShopPatterns.Interfaces;

namespace CoffeeShopPatterns.Decorator
{
    public abstract class BeverageDecorator : IBeverage
    {
        protected IBeverage beverage;

        public BeverageDecorator(IBeverage beverage)
        {
            this.beverage = beverage;
        }

        public virtual string Description
        {
            get { return beverage.Description; }
        }

        public virtual int Price
        {
            get { return beverage.Price; }
        }
    }
}
