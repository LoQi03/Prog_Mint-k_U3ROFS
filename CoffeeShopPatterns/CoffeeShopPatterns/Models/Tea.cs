using System;
using CoffeeShopPatterns.Interfaces;

namespace CoffeeShopPatterns.Models
{
    public class Tea : IBeverage
    {
        private readonly string description;
        private readonly int price;

        public Tea()
        {
            description = "Earl Grey tea";
            price = 490;
        }

        public string Description
        {
            get { return description; }
        }

        public int Price
        {
            get { return price; }
        }
    }
}
