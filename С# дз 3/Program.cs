using Shop;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

Product first = ReadProduct(1);
Product second = ReadProduct(2);

decimal revenue = 0;

for (int i = 0; i < 2; i++)
{
    Console.Write($"Количество для продажи ({first.GetName()}): ");
    int quantity = int.Parse(Console.ReadLine() ?? "0");

    revenue += Checkout(first, quantity);
}

for (int i = 0; i < 2; i++)
{
    Console.Write($"Количество для продажи ({second.GetName()}): ");
    int quantity = int.Parse(Console.ReadLine() ?? "0");

    revenue += Checkout(second, quantity);
}

first.Restock(10);

Console.WriteLine($"Выручка: {revenue} грн");

first.PrintInfo();
second.PrintInfo();

Product headphones = new Product("Наушники", 2000);
User user = new User("Елена");

user.TopUp(5000);

headphones.ApplyDiscount("BLACKFRIDAY");

Console.WriteLine(user.Buy(headphones)
    ? "Покупка успешна"
    : "Покупка отклонена");

Console.WriteLine(user.Buy(headphones, quantity: 2)
    ? "Покупка успешна"
    : "Покупка отклонена");

user.PrintInfo();
headphones.PrintInfo();

Product ReadProduct(int number)
{
    Console.WriteLine($"Товар №{number}");

    Console.Write("Название: ");
    string name = Console.ReadLine() ?? "";

    Console.Write("Цена: ");
    decimal price = int.Parse(Console.ReadLine() ?? "0");

    Console.Write("Количество на складе: ");
    int stock = int.Parse(Console.ReadLine() ?? "0");

    return new Product(name, price, stock);
}

decimal Checkout(Product product, int quantity)
{
    if (product.Sell(quantity))
    {
        decimal sum = product.GetPrice() * quantity;

        Console.WriteLine($"Продано: {product.GetName()} x{quantity} = {sum} грн");

        return sum;
    }

    Console.WriteLine($"Недостаточно на складе: {product.GetName()} (есть {product.GetStock()}, нужно {quantity})");

    return 0;
}

/*
   

    1. User и Product находятся в одном пространстве имён Shop.
       Поэтому using не нужен.
       В Program.cs можно написать Shop.Product вместо Product.

    2. Поля класса получают значения по умолчанию.
       Для int это 0. Локальной переменной нужно присвоить
       значение перед использованием.
       При name = name параметр присваивается самому себе,
       а поле класса остаётся неизменным.

    3. Сначала выполняется основной конструктор с двумя
       параметрами, затем короткий конструктор.
       this(...) позволяет не дублировать код.

    4. this передаёт ссылку на текущий объект User.
       User? допускает null, потому что у товара может
       ещё не быть покупателя.
       PrintInfo выведет «ещё не покупали».
*/