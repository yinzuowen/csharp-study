namespace HelloWorld
{
    internal class Program
    {
        public static async Task Main(string[] args)
        {
            int defaultInt = default;
            bool defaultBool = default;
            string defaultString = default;
            Console.WriteLine($"default int: {defaultInt}, default bool: {defaultBool}, default string: {defaultString ?? "null"}");

            Route route = new Route { Start = "Beijing", End = "Shanghai" };
            Console.WriteLine($"route: {route.Start} -> {route.End}");
            route.Start = "Guangzhou";
            Console.WriteLine($"updated route: {route.Start} -> {route.End}");

            // Product product = new Product () { Name = "Laptop", Price = 999.99m };
            Product product = new Product("Laptop", 999.99m);
            // product.Name = "Laptop2";
            Console.WriteLine($"product: {product.Name}, price: {product.Price}");

            Console.WriteLine(DescribeSeason(Season.Spring));
            Console.WriteLine(DescribeSeason(Season.Summer));
            Console.WriteLine(DescribeSeason(Season.Autumn));
            Console.WriteLine(DescribeSeason(Season.Winter));
            Console.WriteLine(DescribeSeason(Season.Winter));

            var parsed = Enum.Parse<Season>("Winter");
            Console.WriteLine(parsed);

            if (Enum.TryParse<Season>("Winter", out var season))
            {
                Console.WriteLine($"season = {season}");
            }
            else
            {
                Console.WriteLine("Failed to parse season");
            }

            Task<string> greeting = Task.FromResult("Hello, World!");
            Console.WriteLine(await greeting);

            Func<int, bool> isEven = (int x) => x % 2 == 0;

            Console.WriteLine(isEven(4));

            (string Name, int Age) person = ("Alice", 30);
            Console.WriteLine($"Name: {person.Name}, Age: {person.Age}");

            var (name, age) = person;
            Console.WriteLine($"name: {name}, age: {age}");

            var named = (X: 1, Y: 2);
            var different = (A: '1', B: 2);
            Console.WriteLine(named == different);

            var add = (int x, int y) => x + y;
            Console.WriteLine($"add(3, 5) = {add(3, 5)}");


            int? a = 10;
            int? b = 20;
            int? c = null;

            int? d = a + b;   // both non-null: result is 30
            int? e = a * c;   // one operand is null: result is null

            Console.WriteLine(d);               // 30
            Console.WriteLine($"{e}, {e.HasValue}");

            Console.WriteLine("main thread end");
        }
        static string DescribeSeason(Season season) => season switch
        {
            Season.Spring => "Spring is warm",
            Season.Summer => "Summer is hot",
            Season.Autumn => "Autumn is cool",
            Season.Winter => "Winter is cold",
            _ => "Unknown season"
        };
    }

    // internal record Route(string Start, string End);
    // internal record class Route(string Start, string End);

    internal record struct Route
    {
        public string Start { get; set; }
        public string End { get; set; }
    }

    // internal record Product
    // {
    //     public required string Name { get; set; }
    //     public decimal Price { get; set; }
    // }

    internal record Product(string Name, decimal Price);

    enum Season
    {
        Spring,
        Summer,
        Autumn,
        Winter
    }
}