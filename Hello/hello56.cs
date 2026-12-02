namespace HelloWorld
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 1;
            int b = 2;
            Test1(ref a);
            Test2(in b);
            Test3(out int x);

            Person person = new Person();
            Console.WriteLine($"person: {person.Name}, age: {person.Age}");
        }

        static void Test1(ref int x)
        {

        }

        static void Test2(in int x)
        {

        }

        static void Test3(out int x)
        {

        }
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