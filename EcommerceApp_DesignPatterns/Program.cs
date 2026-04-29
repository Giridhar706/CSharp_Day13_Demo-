using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("===== E-Commerce System =====");

        // INPUT
        Console.Write("\nEnter Product Type (Electronics/Clothing): ");
        string type = Console.ReadLine();

        Console.Write("Enter Product Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Price: ");
        double price = Convert.ToDouble(Console.ReadLine());

        // FACTORY
        Product product = ProductFactory.Create(type, name, price);

        // DECORATOR
        Console.Write("Apply Discount (festival/coupon/none): ");
        string discount = Console.ReadLine();

        if (discount == "festival")
            product = new FestivalDiscount(product);
        else if (discount == "coupon")
            product = new CouponDiscount(product);

        // BUILDER
        OrderBuilder builder = new OrderBuilder();
        builder.AddProduct(product);
        Order order = builder.Build();

        order.Show();

        // STRATEGY
        Console.Write("\nChoose Payment (upi/card): ");
        string payType = Console.ReadLine();

        IPayment payment = (payType == "upi") ? new UPI() : new Card();
        payment.Pay(order.Total);

        // OBSERVER
        Notifier notifier = new Notifier();
        notifier.Subscribe(new Customer { Name = "\nGiridhar" });

        notifier.Notify("Order placed successfully!");
    }
}
