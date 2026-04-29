using System;

// BASE PRODUCT 
public abstract class Product
{
    public string Name;
    public double Price;

    public abstract string GetDetails();
}

// PRODUCT TYPES 
public class Electronics : Product
{
    public override string GetDetails()
    {
        return $"Electronics: {Name}, Price: {Price}";
    }
}

public class Clothing : Product
{
    public override string GetDetails()
    {
        return $"Clothing: {Name}, Price: {Price}";
    }
}

// FACTORY
public class ProductFactory
{
    public static Product Create(string type, string name, double price)
    {
        if (type.ToLower() == "electronics")
            return new Electronics { Name = name, Price = price };

        if (type.ToLower() == "clothing")
            return new Clothing { Name = name, Price = price };

        throw new Exception("Invalid type");
    }
}

// DECORATOR BASE 
public abstract class DiscountDecorator : Product
{
    protected Product product;

    public DiscountDecorator(Product p)
    {
        product = p;
    }
}

// FESTIVAL DISCOUNT
public class FestivalDiscount : DiscountDecorator
{
    public FestivalDiscount(Product p) : base(p)
    {
        this.Price = p.Price * 0.9; 
        this.Name = p.Name;
    }

    public override string GetDetails()
    {
        return $"Festival Discount Applied\n{product.GetDetails()} | New Price: {Price}";
    }
}

// COUPON DISCOUNT 
public class CouponDiscount : DiscountDecorator
{
    public CouponDiscount(Product p) : base(p)
    {
        this.Price = p.Price - 100; 
        this.Name = p.Name;
    }

    public override string GetDetails()
    {
        return $"Coupon Discount Applied\n{product.GetDetails()} | New Price: {Price}";
    }
}