//18 var
using System.Collections;

Console.Write("Введите кол-во товаров: ");
int quantity = int.Parse(Console.ReadLine()!);

PRICE<int>[] prices = new PRICE<int>[quantity];

for (int i = 0; i < prices.Length; i++)
{
Console.WriteLine($"Введите данные для товара {i + 1}:");
Console.Write("Введите идентификатор товара: ");
int id = int.Parse(Console.ReadLine()!);
Console.Write("Введите название магазина: ");
string shopName = Console.ReadLine()!;
Console.Write("Введите стоимость товара (в рублях): ");
double cost = double.Parse(Console.ReadLine()!);
prices[i] = new PRICE<int>(id, shopName, cost);
}

Array.Sort(prices);

foreach (var item in prices) Console.WriteLine(item);

Console.Write("Введите название магазина: ");
string searchShop = Console.ReadLine()!;

        
foreach (var item in prices)
{
    if (item.ShopName.Equals(searchShop, StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine($"\nИнформация о товаре: {item}");
    }
}


Array.Sort(prices, new PriceCompareByCost<int>());
foreach (var item in prices)
Console.WriteLine(item);

PRICE<int> clonedPrice = (PRICE<int>)prices[0].Clone();
Console.WriteLine($"Оригинал: {prices[0]}");
Console.WriteLine($"Клон: {clonedPrice}");
    



class PRICE<T> : ICloneable, IComparable
{
    public T ProductId { get; }
    public string ShopName { get; set; }
    public double Cost { get; set; }

    public PRICE(T productId, string shopName, double cost)
    {
        ProductId = productId;
        ShopName = shopName;
        Cost = cost;
    }

    public object Clone()
    {
        return new PRICE<T>(ProductId, ShopName, Cost);
    }

    public int CompareTo(object? obj)
    {
        if (obj is PRICE<T> price)
            return ProductId!.ToString()!.CompareTo(price.ProductId!.ToString());
        else
            throw new ArgumentException("Некорректное значение");
    }

    public override string ToString()
    {
        return $"ID товара: {ProductId}, Магазин: {ShopName}, Стоимость: {Cost} руб.";
    }
}

class PriceCompareByCost<T> : IComparer<PRICE<T>>
{
    public int Compare(PRICE<T>? x, PRICE<T>? y)
    {
        if (x is null || y is null)
            throw new ArgumentException("Некорректные значения");
        return x.Cost.CompareTo(y.Cost);
    }
}