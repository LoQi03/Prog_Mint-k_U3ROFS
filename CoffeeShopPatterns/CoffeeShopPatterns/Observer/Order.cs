using System;
using System.Collections.Generic;
using CoffeeShopPatterns.Interfaces;
using CoffeeShopPatterns.Models;

namespace CoffeeShopPatterns.Observer
{
    public class Order
    {
        private int number;
        private IBeverage beverage;
        private OrderStatus status;
        private List<IOrderObserver> observers = new List<IOrderObserver>();

        public Order(int number, IBeverage beverage)
        {
            this.number = number;
            this.beverage = beverage;
            this.status = OrderStatus.Received;
        }

        public void Subscribe(IOrderObserver observer)
        {
            observers.Add(observer);
        }

        public void Unsubscribe(IOrderObserver observer)
        {
            observers.Remove(observer);
        }

        public void Notify()
        {
            foreach (IOrderObserver observer in new List<IOrderObserver>(observers))
            {
                observer.Update(this);
            }
        }

        public OrderStatus Status
        {
            get { return status; }
            set
            {
                if (status != value)
                {
                    status = value;
                    Notify();
                }
            }
        }

        public int Number
        {
            get { return number; }
        }

        public IBeverage Beverage
        {
            get { return beverage; }
        }
    }
}
