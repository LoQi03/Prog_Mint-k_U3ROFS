using System;
using CoffeeShopPatterns.Interfaces;

namespace CoffeeShopPatterns.Models
{
    public class HotChocolate : IBeverage
    {
        private readonly string description;
        private readonly int price;

        public HotChocolate()
        {
            description = "Hot chocolate";
            price = 790;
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
