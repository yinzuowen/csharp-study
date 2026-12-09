{
    using var stream = new FileStream("test.txt", FileMode.OpenOrCreate);
    using var writer = new StreamWriter(stream);
    writer.WriteLine("Hello, World!");
}
using var reader = new StreamReader("test.txt");
Console.WriteLine(reader.ReadLine());