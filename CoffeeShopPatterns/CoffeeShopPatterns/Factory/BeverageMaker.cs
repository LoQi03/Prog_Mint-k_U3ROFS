using System;
using CoffeeShopPatterns.Interfaces;

namespace CoffeeShopPatterns.Factory
{
    public abstract class BeverageMaker
    {
        protected abstract IBeverage Brew();

        public IBeverage Serve()
        {
            return Brew();
        }
    }
}
