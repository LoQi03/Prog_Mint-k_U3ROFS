using System;
using CoffeeShopPatterns.Interfaces;
using CoffeeShopPatterns.Models;
using CoffeeShopPatterns.Factory;
using CoffeeShopPatterns.Decorator;
using CoffeeShopPatterns.Observer;

namespace CoffeeShopPatterns
{
    class Program
    {
        private static bool stepByStep;

        static void Main(string[] args)
        {
            stepByStep = Array.IndexOf(args, "--step") >= 0;

            Console.WriteLine("COFFEE SHOP ORDERING SYSTEM - design patterns demo");

            Header("1. Factory Method - creational pattern");

            BeverageMaker[] makers = new BeverageMaker[3];
            makers[0] = new EspressoMaker();
            makers[1] = new TeaMaker();
            makers[2] = new HotChocolateMaker();

            foreach (BeverageMaker maker in makers)
            {
                IBeverage beverage = Serve(maker);
                Console.WriteLine("   -> {0,-15} {1,5} HUF  (type: {2})",
                    beverage.Description, beverage.Price, beverage.GetType().Name);
            }

            Header("2. Decorator - structural pattern");

            IBeverage latte = Serve(new EspressoMaker());
            Display("Base", latte);

            latte = new Milk(latte);
            Display("+ Milk", latte);

            latte = new CaramelSyrup(latte);
            Display("+ Caramel", latte);

            latte = new ExtraShot(latte);
            Display("+ Extra shot", latte);

            IBeverage chocolate = new WhippedCream(new CaramelSyrup(Serve(new HotChocolateMaker())));
            Display("Another drink", chocolate);

            Console.WriteLine("\n   4 decorators + 3 beverages = 7 classes");
            Console.WriteLine("   with inheritance it would take 3 x 2^4 = 48 classes!");

            Header("3. Observer - behavioral pattern");

            CounterDisplay display = new CounterDisplay();
            CashRegister register = new CashRegister();
            CustomerApp annaApp = new CustomerApp("Anna");

            Order order = new Order(42, latte);
            order.Subscribe(display);
            order.Subscribe(register);
            order.Subscribe(annaApp);

            Console.WriteLine("Order #{0}: {1} ({2} HUF)", order.Number, order.Beverage.Description, order.Beverage.Price);
            Console.WriteLine("Subscribers: Display, Register, Anna's app\n");

            ChangeStatus(order, OrderStatus.Preparing);
            ChangeStatus(order, OrderStatus.Ready);

            order.Unsubscribe(annaApp);
            Console.WriteLine("(Anna's app unsubscribed)\n");

            ChangeStatus(order, OrderStatus.Delivered);

            Header("Summary");
            Console.WriteLine("Factory Method : HOW is the beverage created?   -> the subclass decides");
            Console.WriteLine("Decorator      : WHAT is the beverage made of?  -> runtime composition");
            Console.WriteLine("Observer       : WHO knows when it changes?     -> subscribe / notify");
            Console.WriteLine();
        }

        static void Header(string title)
        {
            if (stepByStep)
            {
                Console.Write("\n(Press Enter to continue...)");
                Console.ReadLine();
            }

            Console.WriteLine();
            Console.WriteLine(new string('=', 60));
            Console.WriteLine("  " + title);
            Console.WriteLine(new string('=', 60));
        }

        static IBeverage Serve(BeverageMaker maker)
        {
            IBeverage beverage = maker.Serve();
            Console.WriteLine("[{0}] prepared: {1}", maker.GetType().Name, beverage.Description);
            return beverage;
        }

        static void ChangeStatus(Order order, OrderStatus status)
        {
            Console.WriteLine(">> Order #{0} new status: {1}", order.Number, status);
            order.Status = status;
            Console.WriteLine();
        }

        static void Display(string label, IBeverage beverage)
        {
            Console.WriteLine("   {0,-15} {1} - {2} HUF", label + ":", beverage.Description, beverage.Price);
        }
    }
}
