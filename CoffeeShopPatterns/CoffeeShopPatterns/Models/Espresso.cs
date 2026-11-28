using System;
using CoffeeShopPatterns.Interfaces;

namespace CoffeeShopPatterns.Models
{
    public class Espresso : IBeverage
    {
        private readonly string description;
        private readonly int price;

        public Espresso()
        {
            description = "Espresso";
            price = 590;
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
