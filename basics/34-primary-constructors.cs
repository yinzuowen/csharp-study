// 主题：主构造函数（C# 12）—— class 名后面的括号是构造参数；和 record 不同，它不会自动生成属性

Person p1 = new("Ada", "Lovelace") { MiddleName = "King" };   // 目标类型 new() + 对象初始化器
Person p2 = new("Grace", "Hopper");
Console.WriteLine(p1);
Console.WriteLine(p2);
// Console.WriteLine(p1.firstName);                           // ❌ 参数不是属性，外部访问不到

var greeter = new Greeter("Hi");
Console.WriteLine(greeter.Greet("Tom"));

// 要把参数公开出去，就自己用它初始化属性
sealed class Person(string firstName, string lastName)
{
    public string FirstName { get; } = firstName;
    public string? MiddleName { get; init; }
    public string LastName { get; } = lastName;

    public override string ToString() => MiddleName is null
        ? $"{FirstName} {LastName}"
        : $"{FirstName} {MiddleName} {LastName}";
}

// 参数在整个类里都能直接用（依赖注入里很常见：class Service(ILogger logger)）
class Greeter(string prefix)
{
    public string Greet(string name) => $"{prefix}, {name}";
}
