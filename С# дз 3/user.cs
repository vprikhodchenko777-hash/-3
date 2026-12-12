namespace Shop;

internal class User
{
    private string name;
    private decimal balance;
    private Product? lastPurchase;

    public User(string name, decimal balance)
    {
        this.name = name;
        this.balance = balance;
    }

    public User(string name) : this(name, 0)
    {
    }

    public string GetName() => this.name;
    public decimal GetBalance() => this.balance;

    public void TopUp(decimal amount)
    {
        this.balance += amount;
    }

    public bool Buy(Product product, int quantity = 1)
    {
        decimal cost = product.GetPrice() * quantity;

        if (this.balance >= cost && product.Sell(quantity))
        {
            this.balance -= cost;
            this.lastPurchase = product;
            product.RegisterBuyer(this);

            return true;
        }

        return false;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"{this.name} | баланс {this.balance} грн | последняя покупка: {this.lastPurchase?.GetName() ?? "нет"}");
    }
}