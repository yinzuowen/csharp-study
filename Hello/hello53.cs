namespace HelloWorld
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Person p1 = new("Ada", "Lovelace") { MiddleName = "King" };
            Console.WriteLine(p1);

            Person p2 = new("Grace", "Hopper");
            Console.WriteLine(p2);

            // Common escape sequences inside a regular string literal.
            string tabbed = "name:\tAda";          // \t  tab
            string twoLines = "line 1\nline 2";      // \n  newline
            string quoted = "She said \"hi\".";    // \"  literal quote
            string path = "C:\\src\\app";        // \\  literal backslash

            Console.WriteLine(tabbed);
            Console.WriteLine(twoLines);
            Console.WriteLine(quoted);
            Console.WriteLine(path);

            string json = """
    {
        "name": "Ada",
        "roles": ["admin", "editor"]
    }
    """;

            string sql = """
    SELECT Id, Name
    FROM   Users
    WHERE  Name = 'O''Brien'
    """;

            Console.WriteLine(json);
            Console.WriteLine(sql);
        }

        static string getDeliveryMessage(Delivery? delivery) => delivery switch
        {
            null => "No delivery scheduled",
            ExpressDelivery express => $"Express delivery to {express.Address} in {express.DeliveryTime} minutes",
            StandardDelivery standard => $"Standard delivery to {standard.Address} in {standard.DeliveryTime} minutes",
            _ => "Unknown delivery type"
        };
    }

    internal sealed class Person(string firstName, string lastName)
    {
        public string FirstName { get; } = firstName;
        public string? MiddleName { get; init; }
        public string LastName { get; } = lastName;

        public override string ToString() => MiddleName is null
            ? $"{FirstName} {LastName}"
            : $"{FirstName} {MiddleName} {LastName}";
    }
}