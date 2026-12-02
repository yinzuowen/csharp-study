// 主题：字符串 —— 转义、逐字 @、插值 $ 与格式化、原始字符串 """、$$ 插值

string name = "Tom";
int age = 7;
double price = 3.5;

// ---------- 普通字符串：\ 是转义符 ----------
Console.WriteLine("name:\tAda");          // \t 制表符
Console.WriteLine("line 1\nline 2");      // \n 换行
Console.WriteLine("She said \"hi\".");    // \" 引号
Console.WriteLine("C:\\src\\app");        // \\ 反斜杠

// ---------- 逐字字符串 @：\ 不转义，" 写成 ""，可以直接换行（缩进原样保留） ----------
Console.WriteLine(@"C:\src\app");
Console.WriteLine(@"say ""hi""");
Console.WriteLine(@"line1
    line2");

// ---------- 插值 $：{表达式,对齐:格式} ----------
Console.WriteLine($"[{age:D3}] [{price:F2}] [{name,6}] [{name,-6}]");   // [007] [3.50] [   Tom] [Tom   ]
Console.WriteLine($"{(age > 5 ? "big" : "small")}");                    // 三元运算符要加括号，否则 : 被当成格式符
Console.WriteLine($"{{literal}} {name}");                               // 字面的 { 写成 {{
Console.WriteLine($@"C:\Users\{name}");                                 // $@ 和 @$ 一样：插值 + 逐字

// ---------- 原始字符串 """：里面什么都不用转义 ----------
// 开头 """ 后必须换行；结尾 """ 单独一行，它前面有几个空格，每行就去掉几个空格
string sql = """
    SELECT Id, Name
    FROM   Users
    WHERE  Name = 'O''Brien'
    """;
Console.WriteLine(sql);
Console.WriteLine(""""He said """hi""" """");   // 内容里有 """：界定符用 4 个引号

// ---------- $$"""：两层花括号才是插值，单个 { } 是普通字符，适合 JSON ----------
string json = $$"""
    { "name": "{{name}}", "age": {{age}} }
    """;
Console.WriteLine(json);
Console.WriteLine($$"""{{{name}}}""");          // {Tom}：花括号比 $ 多，最外层一对按字面输出
