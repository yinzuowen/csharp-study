namespace HelloWorld
{
    internal class Bouquet
    {
        public required List<string> Flowers { get; init; }
    }

    internal class Program
    {
        public static void Main(string[] args)
        {
            // SelectVsSelectMany();

            List<int> numbers = [35, 44, 200, 84, 3987, 4, 199, 329, 446, 208];

            IEnumerable<IGrouping<int, int>> query = numbers
                .GroupBy(number => number % 2);

            foreach (var group in query)
            {
                Console.WriteLine(group.Key);
                Console.WriteLine(group.Key == 0 ? "\nEven numbers:" : "\nOdd numbers:");
                foreach (int i in group)
                {
                    Console.WriteLine(i);
                }
            }
        }

        static void SelectVsSelectMany()
        {
            List<Bouquet> bouquets =
            [
                new Bouquet { Flowers = ["sunflower", "daisy", "daffodil", "larkspur"] },
                new Bouquet { Flowers = ["tulip", "rose", "orchid"] },
                new Bouquet { Flowers = ["gladiolis", "lily", "snapdragon", "aster", "protea"] },
                new Bouquet { Flowers = ["larkspur", "lilac", "iris", "dahlia"] }
            ];

            IEnumerable<List<string>> query1 = bouquets.Select(bq => bq.Flowers);

            IEnumerable<string> query2 = bouquets.SelectMany(bq => bq.Flowers);

            Console.WriteLine("Results by using Select():");
            // Note the extra foreach loop here.
            foreach (IEnumerable<string> collection in query1)
            {
                foreach (string item in collection)
                {
                    Console.WriteLine(item);
                }
            }

            Console.WriteLine("\nResults by using SelectMany():");
            foreach (string item in query2)
            {
                Console.WriteLine(item);
            }
        }
    }
}