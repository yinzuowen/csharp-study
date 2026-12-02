// 主题：struct 的 readonly 成员 —— 承诺"不修改字段"，由编译器检查；避免 in 参数、readonly 字段上的防御性复制

var v = new Velocity { X = 3, Y = 4 };
Console.WriteLine(v);                    // (3, 4) speed=5.00
v.X = 6;                                 // 属性有 set，可以改
Console.WriteLine(v);

// ---------- 防御性复制：只读场合调用非 readonly 成员，编译器先复制一份，在副本上调用 ----------
var c = new Counter();
Bump(in c);
Console.WriteLine($"外面: {c.Count}");    // 0

static void Bump(in Counter x)
{
    x.Bump();                            // Bump 不是 readonly → 改的是临时副本
    x.Bump();
    Console.WriteLine($"in 参数上 Bump 两次后: {x.Count}");   // 0
}

struct Velocity
{
    // 自动属性的 get 本来就隐式是 readonly，这里写出来只是说明意图
    public double X { readonly get; set; }
    public double Y { readonly get; set; }

    // 只读取数据的成员都标 readonly：在 in 参数 / readonly 字段上调用时不会复制
    public readonly double Speed => Math.Sqrt(X * X + Y * Y);
    public readonly override string ToString() => $"({X}, {Y}) speed={Speed:F2}";
}

struct Counter
{
    int _n;
    public readonly int Count => _n;
    public void Bump() => _n++;

    // public readonly void Reset() => _n = 0;      // ❌ CS1604：readonly 成员里不能给字段赋值
    // public int Value { readonly get => _n; }     // ❌ CS8664：只有一个访问器时，readonly 写在属性上
}

// 整个 struct 都不可变时，直接写 readonly struct，所有成员自动是 readonly
