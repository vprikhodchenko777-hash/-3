namespace Shop;

internal class Product
{
    private string name;
    private decimal price;
    private int stock;
    private int soldCount;
    private User? lastBuyer;

    public Product(string name, decimal price, int stock)
    {
        this.name = name;
        this.price = price;
        this.stock = stock;
    }

    public Product(string name, decimal price)
        : this(name, price, 10)
    {
    }

    public string GetName() => this.name;
    public decimal GetPrice() => this.price;
    public int GetStock() => this.stock;
    public int GetSoldCount() => this.soldCount;

    public bool Sell(int quantity)
    {
        if (quantity <= 0 || quantity > this.stock)
            return false;

        this.stock -= quantity;
        this.soldCount += quantity;

        return true;
    }

    public void Restock(int quantity)
    {
        this.stock += quantity;
    }

    public void RegisterBuyer(User user)
    {
        this.lastBuyer = user;
    }

    public void ApplyDiscount(int percent)
    {
        this.price -= this.price * percent / 100;
    }

    public void ApplyDiscount(string promoCode)
    {
        int percent = promoCode switch
        {
            "WINTER10" => 10,
            "BLACKFRIDAY" => 30,
            _ => 0
        };

        this.ApplyDiscount(percent);
    }

    public void PrintInfo()
    {
        Console.WriteLine($"{this.name} | {this.price} грн | на складе: {this.stock} | продано: {this.soldCount} | последний покупатель: {this.lastBuyer?.GetName() ?? "ещё не покупали"}");
    }
}