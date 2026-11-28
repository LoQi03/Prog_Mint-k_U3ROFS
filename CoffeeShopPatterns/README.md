# Design patterns – Coffee shop

One C# console application that demonstrates three design patterns, one from each GoF category,
on a shared coffee shop example. Each pattern has its own folder (and namespace) inside the project:

| Folder        | Pattern            | Category    | What it does                                                       |
|---------------|--------------------|-------------|--------------------------------------------------------------------|
| `Factory/`    | **Factory Method** | Creational  | prepares the base beverage (espresso, tea, hot chocolate)          |
| `Decorator/`  | **Decorator**      | Structural  | adds extras (milk, syrup, cream, shot) to a beverage at runtime    |
| `Observer/`   | **Observer**       | Behavioral  | notifies the display, the register and the customer app about the order status |

The three patterns build on each other in `Program.cs`: the **factory method** prepares the beverage →
the **decorators** add extras → the finished beverage becomes an **order**, whose status changes are
pushed to the **observers**.

## Running

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download) or Visual Studio 2022.

- **Visual Studio:** open `CoffeeShopPatterns.sln`, then press F5.
- **Command line:**

```bash
dotnet run --project CoffeeShopPatterns              # runs straight through
dotnet run --project CoffeeShopPatterns -- --step    # waits for Enter after each part – for live demos
```

## Factory Method

**Intent:** define an interface for creating an object, but let subclasses decide which class to instantiate.

| Role            | Class                                              |
|-----------------|----------------------------------------------------|
| Product         | `IBeverage`                                        |
| ConcreteProduct | `Espresso`, `Tea`, `HotChocolate`                  |
| Creator         | `BeverageMaker` (factory method: `Brew()`)         |
| ConcreteCreator | `EspressoMaker`, `TeaMaker`, `HotChocolateMaker`   |

The client calls `maker.Serve()` instead of `new Espresso()`, so it does not depend on the concrete classes.
A new beverage needs one new product and one new maker class; existing code stays unchanged (open/closed principle).

## Decorator

**Intent:** attach additional responsibilities to an object dynamically, without subclassing.

| Role              | Class                                               |
|-------------------|-----------------------------------------------------|
| Component         | `IBeverage`                                         |
| ConcreteComponent | `Espresso`, `Tea`, `HotChocolate`                   |
| Decorator         | `BeverageDecorator`                                 |
| ConcreteDecorator | `Milk`, `CaramelSyrup`, `WhippedCream`, `ExtraShot` |

```csharp
IBeverage latte = new ExtraShot(new CaramelSyrup(new Milk(new Espresso())));
// "Espresso + milk + caramel syrup + extra shot" - 1240 HUF
```

3 beverages × 4 optional extras would need 3 · 2⁴ = 48 classes with inheritance; with decorators, 7.

## Observer

**Intent:** a one-to-many dependency; when one object changes state, all its subscribers are notified automatically.

| Role               | Class                                             |
|--------------------|---------------------------------------------------|
| Publisher          | `Order` (`Subscribe`, `Unsubscribe`, `Notify`)    |
| Subscriber         | `IOrderObserver` (`Update`)                       |
| ConcreteSubscriber | `CounterDisplay`, `CustomerApp`, `CashRegister`   |

The order does not know who is watching or what they do. Each observer reacts differently: the display shows
every change, the app only reacts to `Ready`, and the register records the revenue on delivery and then
unsubscribes at runtime.

## Structure

```
CoffeeShopPatterns.sln
CoffeeShopPatterns/
├── CoffeeShopPatterns.csproj
├── Program.cs
├── Interfaces/   IBeverage.cs, IOrderObserver.cs
├── Models/       Espresso.cs, Tea.cs, HotChocolate.cs, OrderStatus.cs
├── Factory/      BeverageMaker.cs, EspressoMaker.cs, TeaMaker.cs, HotChocolateMaker.cs
├── Decorator/    BeverageDecorator.cs, Milk.cs, CaramelSyrup.cs, WhippedCream.cs, ExtraShot.cs
└── Observer/     Order.cs, CounterDisplay.cs, CustomerApp.cs, CashRegister.cs
```

The shared interfaces live in `Interfaces/` and the data classes (beverages, order status) in `Models/`;
each pattern folder contains the classes that make up that pattern (the `Order` publisher lives in `Observer/`).
The pattern classes do not write to the console – printing is done by `Program` and by the observers.
