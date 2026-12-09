// 引用类型记录：使用 record 关键字声明类 record class
//   1.继承性：record 之间可以相互继承，record 与 class 之间不能相互继承
//   2.相等性：record 会自动重写 Equals、GetHashCode、== 和 !==
//   3.输出格式：record 名 { 属性名1 = 属性值1, 属性名2 = 属性值2, 属性名3 = 属性值3 }

// 值类型记录：使用 record 关键字声明结构体 record struct

// 值类型记录与引用类型记录的不同
//   1.属性访问器：值类型记录分为 record struct 和 readonly record struct 两种
//       record struct          → 位置参数生成 { get; set; }，可以修改
//       readonly record struct → 位置参数生成 { get; init; }，和 record class 一样，创建后不能修改
//   2.构造函数：
//       record class  → 生成两个：public 主构造函数（包含所有位置参数）
//                       + protected 复制构造函数 Student(Student original)，供 <Clone>$() 和 with 使用
//       record struct / readonly record struct → 只生成一个 public 主构造函数
//                       + 默认的无参构造函数（结构体天生就有），所以可以 new Point() 后再给属性赋值
//   3.自定义属性：两种记录都可以自定义属性
//       record struct          → 课件说必须初始化（C# 10 的规则）；C# 11 起结构体会自动把未赋值的成员设为默认值，不再强制
//       readonly record struct → 属性必须是只读的（只能有 get 或 init，不能有 set）
//   4.Equals：
//       record class  → 除了比较属性值，还会比较运行时类型（EqualityContract），
//                       所以父类记录和子类记录即使属性相同也不相等
//       record struct → 值类型不能继承，只比较属性值


public record Student1(string Name, int Age, string Gender);

public record Student2
{
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Gender { get; set; } = string.Empty;
}

public record Student3(string Name)
{
    public int Age { get; set; }
    public string Gender { get; set; } = string.Empty;
}

public record Student4(string Name)
{
    public int Age { get; set; }
    public string Gender { get; set; } = string.Empty;
    public Student4(string name, int age, string gender) : this(name)
    {
        this.Age = age;
        this.Gender = gender;
    }
}

public record Student5(string Name)
{
    public int Age { get; set; }
    public string Gender { get; set; } = string.Empty;
    public void Show()
    {
        Console.WriteLine($"Name: {Name}, Age: {Age}, Gender: {Gender}");
    }
}

// ---------- 值类型记录 ----------

// record struct：位置参数生成 { get; set; }
public record struct Point(int X, int Y)
{
    // 自定义属性：C# 11+ 不写初始值也能编译（自动为默认值），这里显式初始化以对应课件
    public string Label { get; set; } = "";
}

// readonly record struct：位置参数生成 { get; init; }
public readonly record struct ReadonlyPoint(int X, int Y)
{
    // 自定义属性必须只读：只能 get / init，写 set 会报 CS8341
    public string Label { get; init; } = "";
    // public string Tag { get; set; }   // error CS8341
}

// 用于演示 record class 的 Equals 会比较类型
public record Person(string Name);
public record Teacher(string Name) : Person(Name);

public class Program
{
    public static void Main()
    {
        var student11 = new Student1("Alice", 18, "F");
        Console.WriteLine(student11);

        // error CS8852: Init-only property or indexer 'Student1.Name' can only be assigned in an object initializer, or on 'this' or 'base' in an instance constructor or an 'init' accessor.
        // student1.Name = "Bob";

        var student12 = student11 with { Name = "Alex" };
        Console.WriteLine(student12);

        // ---------- 值类型记录 ----------

        // 1.record struct 的属性可以修改；readonly record struct 不行
        var p1 = new Point(1, 2);
        p1.X = 10;                       // OK：get; set;
        Console.WriteLine(p1);           // Point { X = 10, Y = 2, Label =  }

        var rp1 = new ReadonlyPoint(1, 2);
        // rp1.X = 10;                   // error CS8852：get; init;
        Console.WriteLine(rp1 with { X = 10 });   // 只能用 with 生成新值

        // 2.值类型记录有无参构造函数，可以先创建再赋值
        var p2 = new Point();
        p2.X = 3;
        p2.Y = 4;
        Console.WriteLine(p2);           // Point { X = 3, Y = 4, Label =  }

        var rp2 = new ReadonlyPoint { X = 3, Y = 4 };   // readonly 只能在对象初始化器里赋值
        Console.WriteLine(rp2);

        // 4.Equals：record class 会比较类型，record struct 只比较属性值
        Person person = new Person("Tom");
        Person teacher = new Teacher("Tom");
        Console.WriteLine(person.Equals(teacher));                    // False：类型不同
        Console.WriteLine(new Point(1, 2).Equals(new Point(1, 2)));   // True：属性值相同
    }
}