using System.Security.Cryptography.X509Certificates;

namespace MarketManager;

class Stock
{
    public string Name { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal TotalValue => Quantity * Price;
    public int MinStock { get; set; } = 10;
    public int TargetStock { get; set; } = 100;

    public Stock(string name, int quantity, decimal price)
    {
        Name = name;
        Quantity = quantity;
        Price = price;
    }
}

class Program
{
    public static decimal budget = 1000.0m;
    const decimal wholeSaleDiscount = 0.60m;

    public static void ReStock(Stock stock)
    {
        if (stock.Quantity >= stock.MinStock) return;

        int desired = Math.Max(0, stock.TargetStock - stock.Quantity);
        if (desired == 0) return;

        decimal unitCost = stock.Price * wholeSaleDiscount;
        if (unitCost <= 0)
        {
            Console.WriteLine($"⚠️ Invalid unit cost for {stock.Name}.");
            return;
        }

        // How many can we afford?
        int affordable = (int)(budget / unitCost);
        int orderAmount = Math.Min(desired, affordable);

        if (orderAmount <= 0)
        {
            Console.WriteLine($"Not enough budget to restock {stock.Name}. Need ~{desired} units at {unitCost:C} each.");
            return;
        }

        decimal cost = orderAmount * unitCost;
        budget -= cost;
        stock.Quantity += orderAmount;

        Console.WriteLine($"Restocked {orderAmount} x {stock.Name} at {unitCost:C} each. " +
                          $"Cost {cost:C}. New qty: {stock.Quantity}. Budget: {budget:C}");
    }

    public static void CustomersBuy(Stock stock, int amount)
    {
        if (amount <= 0) return;
        if (amount > stock.Quantity)
        {
            Console.WriteLine($"Not enough {stock.Name} in stock to sell {amount}.\n Current stock: {stock.Quantity}");
            return;
        }

        decimal revenue = amount * stock.Price;
        stock.Quantity -= amount;
        budget += revenue;
        Console.WriteLine($"Sold {amount} x {stock.Name} for {revenue:C}.\n New qty: {stock.Quantity}. Budget: {budget:C}");
    }
    
    
    public static void Delay()
    {
        System.Threading.Thread.Sleep(10000);
    }
    
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to Kam Market");
        Console.WriteLine();

        Console.WriteLine($"Initial Budget: {budget:C}");
        Console.WriteLine();

        List<Stock> stocks = new List<Stock>
        {
            new Stock("Apple", 100, 5.0m),
            new Stock("Banana", 100, 5.5m),
            new Stock("Orange", 1, 6.0m)
        };

        stocks.Add(new Stock("Grapes", 60, 7.0m));

        Delay();

        Random rand = new Random();
        int daysToSimulate = 7;
        for (int day = 1; day < daysToSimulate; day++)
        {
            Console.WriteLine($"--- Day {day} ---");
            foreach (var stock in stocks)
            {
                ReStock(stock); // This will check and restock if needed
                Console.WriteLine($"Product: {stock.Name}, Quantity: {stock.Quantity}, Price: {stock.Price:C}");
            }

            Console.WriteLine();
            // Simulate some random customer purchases
            int customerCount = rand.Next(1, 5);
            for (int c = 0; c < customerCount; c++)
            {
                int stockIndex = rand.Next(stocks.Count);
                int buyAmount = rand.Next(1, 20);

                CustomersBuy(stocks[stockIndex], buyAmount);
                Delay();
            }

            Console.WriteLine();
            Console.WriteLine($"End of Day {day} Budget: {budget:C}");

            Delay();

        }


        Console.WriteLine();
        Console.WriteLine("Market is closed.");
        Console.WriteLine($"Final Budget: {budget:C}");
        Console.WriteLine("Inventory cost: " +
                          $"{stocks.Sum(s => s.TotalValue):C}");

    }
}
