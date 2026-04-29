using System;
using System.Collections.Generic;

// STRATEGY 
public interface IPayment
{
    void Pay(double amount);
}

public class UPI : IPayment
{
    public void Pay(double amount)
    {
        Console.WriteLine($"Paid {amount} using UPI");
    }
}

public class Card : IPayment
{
    public void Pay(double amount)
    {
        Console.WriteLine($"Paid {amount} using Card");
    }
}

// BUILDER 
public class Order
{
    public List<Product> Products = new List<Product>();
    public double Total;

    public void Show()
    {
        Console.WriteLine("\n--- Order Details ---");
        foreach (var p in Products)
            Console.WriteLine(p.GetDetails());

        Console.WriteLine($"Total Amount: {Total}");
    }
}

public class OrderBuilder
{
    private Order order = new Order();

    public void AddProduct(Product p)
    {
        order.Products.Add(p);
        order.Total += p.Price;
    }

    public Order Build()
    {
        return order;
    }
}

// OBSERVER 
public interface IObserver
{
    void Update(string msg);
}

public class Customer : IObserver
{
    public string Name;

    public void Update(string msg)
    {
        Console.WriteLine($"{Name} got notification: {msg}");
    }
}

public class Notifier
{
    private List<IObserver> observers = new List<IObserver>();

    public void Subscribe(IObserver o)
    {
        observers.Add(o);
    }

    public void Notify(string msg)
    {
        foreach (var o in observers)
            o.Update(msg);
    }
}