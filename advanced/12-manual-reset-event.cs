// 主题：ManualResetEvent —— Set() 后门一直开着，所有等待的线程都放行，直到 Reset()
//
// ManualResetEvent 包装的是操作系统内核事件（继承 WaitHandle），每次等待都要切到内核态，开销较大。
// 同一进程内的线程通知一般用更轻量的 ManualResetEventSlim，两者的详细对比见 12-manual-reset-event-slim.cs。
// 只有这些场景才需要 ManualResetEvent：
//   - 跨进程通知（用父类 EventWaitHandle 起名字）
//   - 和其他 WaitHandle 一起 WaitHandle.WaitAll / WaitAny（见 04-manual-reset-event.cs）
//   - 配合 ThreadPool.RegisterWaitForSingleObject

namespace HelloWorld
{
    // ManualReset: 调用 Set() 后门打开，变成有信号状态，而且会一直保持打开，直到有人显式调用 Reset() 才会关上。
    // 门开着的时候，所有正在等待的线程都会被放行。之后再来调用 WaitOne() 的线程也不会阻塞，会直接通过。
    internal class Program
    {
        static ManualResetEvent manualResetEvent = new ManualResetEvent(false);

        static void Main(string[] args)
        {
            Console.WriteLine("main thread start");

            List<Task> tasks = new List<Task>(5);

            for (int i = 0; i < 5; i++)
            {
                var task = Task.Factory.StartNew((param) =>
                   {
                       manualResetEvent.WaitOne();
                       Console.WriteLine($"param = {param}");
                   }, i);

                tasks.Add(task);
            }

            manualResetEvent.Set();

            Task.WaitAll(tasks.ToArray());

            Console.WriteLine("main thread end");
        }
    }
}