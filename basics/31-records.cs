// 主题：record —— 自动生成按值相等、ToString、with；record class vs record struct vs readonly record struct
//
// record class vs 值类型记录：
//   属性        record class / readonly record struct → { get; init; }；record struct → { get; set; }
//   构造函数    record class → public 主构造 + protected 复制构造（给 with 用）；值类型记录 → public 主构造 + 无参构造
//   Equals      record class 还比较运行时类型；值类型记录只比较属性值

// ---------- 位置参数：一行生成 属性 + 构造函数 + Deconstruct ----------
var r1 = new Route("北京", "上海");
var r2 = new Route("北京", "上海");
Console.WriteLine(r1);                                              // Route { Start = 北京, End = 上海 }
Console.WriteLine($"r1 == r2: {r1 == r2}");                         // True：按值比较
Console.WriteLine($"ReferenceEquals: {ReferenceEquals(r1, r2)}");   // False：是两个不同的对象
var (from, to) = r1;                                                // 解构
Console.WriteLine($"from={from}, to={to}");
// r1.Start = "广州";                                               // ❌ CS8852：位置参数生成的属性是 { get; init; }

// ---------- with：复制一份再改部分属性，原对象不变 ----------
var r3 = r1 with { End = "广州" };
Console.WriteLine($"r1 = {r1}, r3 = {r3}");

// ---------- record class vs record struct ----------
var c1 = new RC(1, 2);
var c2 = c1;                                                        // 复制引用
Console.WriteLine($"record class 赋值后是同一个对象: {ReferenceEquals(c1, c2)}");

var s1 = new RS(1, 2);
var s2 = s1;                                                        // 复制整份数据
s2.X = 10;                                                          // ⚠️ record struct 默认可变
Console.WriteLine($"record struct 改副本: s1 = {s1}, s2 = {s2}");

var p = new RPS(1, 2);
// p.X = 10;                                                        // ❌ readonly record struct 不可变
Console.WriteLine($"with 产生副本: {p with { Y = 5 }}, p 没变: {p}");

RC? defaultClass = default;
Console.WriteLine($"default: class = {defaultClass?.ToString() ?? "null"}, struct = {default(RS)}");

// ---------- 不用位置参数：属性自己写，写 set 就可变，写 init 就不可变 ----------
var product = new Product { Name = "Laptop", Price = 999.99m };
product.Price = 899m;
Console.WriteLine(product);

// ---------- 值类型记录可以先 new 再赋值：结构体一定有无参构造函数 ----------
var s3 = new RS();                                                  // X = 0, Y = 0
s3.X = 3;
var p2 = new RPS { X = 3, Y = 4 };                                  // readonly 只能在对象初始化器里赋值
Console.WriteLine($"无参构造: {s3}, {p2}");
// var c3 = new RC();                                               // ❌ CS7036：record class 只有主构造函数（外加 protected 复制构造函数）

// ---------- Equals：record class 还比较类型，record struct 只比较属性值 ----------
Person person = new Person("Tom");
Person teacher = new Teacher("Tom");
Console.WriteLine($"Person == Teacher: {person == teacher}");       // False：属性相同，但运行时类型不同（EqualityContract）
Console.WriteLine($"RS == RS: {new RS(1, 2) == new RS(1, 2)}");     // True：值类型不能继承，只比较属性值

record Route(string Start, string End);     // = record class：引用类型，属性 { get; init; }
record class RC(int X, int Y);              // 和上面写法完全等价，C# 10 起可以写 class 和 struct 对应
record struct RS(int X, int Y);             // 值类型，属性 { get; set; }
readonly record struct RPS(int X, int Y);   // 值类型，属性 { get; init; }

// 自定义属性：record struct 里不写初始值也行（C# 11 起未赋值的成员自动为默认值，C# 10 要求必须初始化）
//             readonly record struct 里必须只读，写 { get; set; } 会报 CS8341
readonly record struct Temperature(double Celsius)
{
    public string Unit { get; init; } = "°C";
    // public string Note { get; set; }      // ❌ CS8341
}

record Person(string Name);
record Teacher(string Name) : Person(Name);   // record 只能继承 record

record Product
{
    public required string Name { get; set; }
    public decimal Price { get; set; }
}
