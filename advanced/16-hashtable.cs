// 主题：Hashtable —— 非泛型的老集合，键和值都是 object；新代码请用 Dictionary<TKey, TValue>

using System.Collections;

namespace HelloWorld
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Hashtable table = new Hashtable();

            table.Add("name", "Alice");
            // table.Add("name", "Bob");               // ❌ 运行时 ArgumentException：键已存在
            table["name"] = "Charlie";                  // 索引器：键存在就覆盖，不存在就添加
            table.Add("age", 30);                       // 值是 object，30 会被装箱

            int age = (int)table["age"]!;               // 取出来是 object，要强转（拆箱）
            Console.WriteLine($"name: {table["name"]}, age: {age}");

            // 不存在的键返回 null，不抛异常（Dictionary 的索引器会抛 KeyNotFoundException）
            Console.WriteLine($"missing: {table["missing"] ?? "null"}");
        }
    }
}
