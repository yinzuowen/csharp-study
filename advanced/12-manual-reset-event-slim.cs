// 主题：ManualResetEventSlim —— 用法和 ManualResetEvent 一样，但更轻量；支持 CancellationToken、IsSet
//
// ManualResetEvent vs ManualResetEventSlim：
//                  ManualResetEvent                          ManualResetEventSlim
//   实现           包装操作系统内核事件（继承 WaitHandle）    纯 .NET 用户态：先自旋几圈，没等到再进 Monitor 等待
//   开销           每次等待都切到内核态，慢                   门很快打开时不进内核，快很多
//   等待方法       WaitOne()，可传超时                         Wait()，可传 CancellationToken / 超时
//   跨进程         可以（用父类 EventWaitHandle 起名字）       不行，只能在同一进程内
//   同时等多个     可以 WaitHandle.WaitAll / WaitAny          不能直接用（访问 .WaitHandle 会临时创建内核对象）
//   查询状态       没有直接的属性                             IsSet
//
// 怎么选：同一进程内的线程通知（尤其是等待时间短的）用 Slim；
//         要跨进程、要和别的 WaitHandle 一起 WaitAny/WaitAll、要配合 ThreadPool.RegisterWaitForSingleObject 才用 ManualResetEvent
// 两者都实现了 IDisposable，用完要 Dispose

namespace HelloWorld
{
    internal class Program
    {
        static ManualResetEventSlim manualResetEventSlim = new ManualResetEventSlim(false);

        static void Main(string[] args)
        {
            Console.WriteLine("main thread start");

            // ---------- 1. 和 ManualResetEvent 一样：Set() 后所有等待的线程都放行 ----------
            List<Task> tasks = new List<Task>(5);

            for (int i = 0; i < 5; i++)
            {
                var task = Task.Factory.StartNew((param) =>
                    {
                        manualResetEventSlim.Wait();             // ManualResetEvent 里叫 WaitOne()
                        Console.WriteLine($"param = {param}");
                    }, i);

                tasks.Add(task);
            }

            Console.WriteLine($"Set 前 IsSet = {manualResetEventSlim.IsSet}");   // False
            manualResetEventSlim.Set();
            Console.WriteLine($"Set 后 IsSet = {manualResetEventSlim.IsSet}");   // True

            Task.WaitAll(tasks.ToArray());

            Console.WriteLine("--------------------------");

            // ---------- 2. 超时：两者都支持（WaitOne(timeout) / Wait(timeout)）；CancellationToken：只有 Slim 支持 ----------
            using var gate = new ManualResetEventSlim(false);
            bool opened = gate.Wait(TimeSpan.FromMilliseconds(100));            // 超时返回 false
            Console.WriteLine($"等 100ms 门开了吗: {opened}");

            using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));
            try
            {
                gate.Wait(cts.Token);                                           // 门一直不开，100ms 后被取消
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("等待被取消: OperationCanceledException");
            }

            manualResetEventSlim.Dispose();
            Console.WriteLine("main thread end");
        }
    }
}
