using System.Collections;

namespace HelloWorld
{
    internal class Program
    {
        // const object o = 123;

        // readonly int @readonly = 456;

        static void Main(string[] args)
        {
            Hashtable hashtable = new Hashtable();

            hashtable.Add("name", "Alice");
            // hashtable.Add("name", "Bob");
            hashtable["name"] = "Charlie";
            hashtable.Add("age", 30);

            int @age = 123;

            ushort @ushort = 65535;


            string name = "Alice";

            DoSomething(name);

            Console.WriteLine($"name = {name}");

            Console.WriteLine($"@age: {@age}, @ushort: {@ushort}");

            Console.WriteLine($"name: {hashtable["name"]}, age: {hashtable["age"]}");
        }

        static void DoSomething(string name)
        {
            name = "Bob";
        }

        // static void Test1(ref int x)
        // {

        // }

        // static void Test2(in int x)
        // {

        // }

        // static void Test3(out int x)
        // {

        // }
    }

    internal struct Person
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }
    }
}