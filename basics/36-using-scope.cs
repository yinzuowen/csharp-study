// 主题：using var 什么时候 Dispose —— 写完文件马上读，为什么读不到；用 { } 或 using (...) { } 提前释放

string path = Path.Combine(Path.GetTempPath(), "using-scope-demo.txt");

// ---------- 1. 读不到：writer 还没 Dispose，数据留在内存缓冲区里 ----------
{
    using var writer = new StreamWriter(path);       // 会覆盖旧文件
    writer.WriteLine("Hello, World!");               // 只写进了 StreamWriter 的缓冲区
    using var reader = new StreamReader(new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
    Console.WriteLine($"1. 没释放就读: [{reader.ReadLine()}]");   // []：文件还是空的
}   // 到这里才倒序 Dispose：reader → writer（Flush 并关闭文件）

// ---------- 2. 用 { } 缩小作用域：出了大括号就 Dispose，Flush + 关闭文件 ----------
{
    using var stream = new FileStream(path, FileMode.Create);
    using var writer = new StreamWriter(stream);
    writer.WriteLine("Hello, World!");
}   // writer.Dispose() → Flush 到 stream；stream.Dispose() → 关闭文件句柄

using (var reader = new StreamReader(path))
{
    Console.WriteLine($"2. 先释放再读: [{reader.ReadLine()}]");   // [Hello, World!]
}

// ---------- 3. 也可以手动 Flush（文件仍然开着） ----------
using (var writer = new StreamWriter(path))
{
    writer.WriteLine("Flushed");
    writer.Flush();                                  // 立刻写到文件
    using var reader = new StreamReader(new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
    Console.WriteLine($"3. Flush 后读: [{reader.ReadLine()}]");    // [Flushed]
}

File.Delete(path);

// 注意：
//   - using var 是在"所在作用域结束"时 Dispose，不是"最后一次用到变量"时
//   - 写的句柄没关时再打开读，Windows 上通常会抛 IOException（文件被占用），macOS/Linux 不会；
//     上面 1、3 用 FileShare.ReadWrite 打开读，才能在各平台都运行
//   - FileMode.OpenOrCreate 不清空旧内容，新内容比旧内容短时会残留；要重写用 FileMode.Create
