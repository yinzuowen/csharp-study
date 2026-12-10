// 主题：SemaphoreSlim —— 最多允许 N 个任务同时进入；WaitAsync() 可以 await；Task.Factory.StartNew + async lambda 要 Unwrap()
//
// new SemaphoreSlim(initialCount, maxCount)：initialCount = 一开始能进几个，maxCount = 最多能 Release 到几个
// 这里 initialCount = 1，同一时间只放行 1 个任务，5 个任务排队，每隔约 1 秒打印一行，sum = 0+1+2+3+4 = 10
//
// 为什么 StartNew 里写 async lambda 要 Unwrap()：
//   async lambda 的返回值是 Task（代表整个异步方法跑完），StartNew 把它当成普通返回值，再包一层 → Task<Task>
//     外层 Task：StartNew 创建，lambda 遇到第一个真正暂停的 await 就返回，外层随即完成
//     内层 Task：外层的 Result，async lambda 返回的，代表整个方法跑完
//   Task<Task> 也是 Task，能放进 List<Task>，编译不报错；但 WaitAll 等的只是外层：
//     卡在 await WaitAsync() 的任务，外层立刻完成 → WaitAll 提前返回 → Main 结束，剩下的任务来不及执行
//   Unwrap() 返回一个代理 Task，内层完成它才完成（内层的异常、取消也会传出来）
//   Task.Run 对 Func<Task> 有专门的重载，内部自动 Unwrap，所以 async 代码推荐用 Task.Run
//
// Semaphore vs SemaphoreSlim：
//                  Semaphore                                  SemaphoreSlim
//   实现           包装操作系统内核信号量（继承 WaitHandle）   纯 .NET 用户态：先自旋，没等到再阻塞
//   开销           每次等待都切到内核态，慢                    不需要等待时不进内核，快很多
//   等待方法       WaitOne()，可传超时                         Wait()，可传超时、CancellationToken
//   异步等待       不支持，只能阻塞线程                        await WaitAsync()，等待期间不占线程
//   跨进程         可以，构造时传名字（见 13-semaphore.cs）     不行，只能在同一进程内
//   同时等多个     可以 WaitHandle.WaitAll / WaitAny           不能直接用
//   查询计数       没有属性，只能看 Release() 的返回值         CurrentCount
//   构造参数       必须传 maxCount                             maxCount 可省略，默认 int.MaxValue
//
// 相同点：Release() 返回释放前的计数；Release 超过 maxCount 都抛 SemaphoreFullException；
//         都没有"所有者"，A 线程 Wait、B 线程 Release 是允许的（和 Mutex、lock 不同）；都要 Dispose
//
// 怎么选：同一进程内限制并发数用 SemaphoreSlim，async 代码里只能用它（lock 里不能 await，Semaphore 不能异步等待），
//         new SemaphoreSlim(1, 1) 常被当作"异步版的 lock"；要跨进程限流（如整台机器最多 N 个实例）才用带名字的 Semaphore

namespace HelloWorld
{
    internal class Program
    {
        static int initialCount = 1;
        static int maxCount = 5;
        static int sum = 0;
        static SemaphoreSlim semaphoreSlim = new SemaphoreSlim(initialCount, maxCount);

        static void Main(string[] args)
        {
            Console.WriteLine("main thread start");

            // ---------- 1. 同步写法：Wait() 阻塞线程等信号量 ----------
            List<Task> tasks = new List<Task>(maxCount);
            for (int i = 0; i < maxCount; i++)
            {
                var task = Task.Factory.StartNew((param) =>
                    {
                        semaphoreSlim.Wait();
                        try
                        {
                            Thread.Sleep(1000);
                            Console.WriteLine($"1. param = {param}");
                            Interlocked.Add(ref sum, (int)param!);
                        }
                        finally
                        {
                            semaphoreSlim.Release();
                        }
                    }, i);

                tasks.Add(task);
            }
            Task.WaitAll(tasks.ToArray());
            Console.WriteLine($"1. sum = {sum}");                         // 10

            Console.WriteLine("--------------------------");

            // ---------- 2. 不 Unwrap 的坑：外层完成了，内层还没跑完 ----------
            semaphoreSlim.Wait();                                         // 先占住信号量，让下面的任务卡在 WaitAsync
            Task<Task> outer = Task.Factory.StartNew(async () =>
            {
                await semaphoreSlim.WaitAsync();
                semaphoreSlim.Release();
            });
            outer.Wait();                                                 // 只等外层
            Console.WriteLine($"2. 外层完成: {outer.IsCompleted}, 内层完成: {outer.Result.IsCompleted}");   // True, False
            semaphoreSlim.Release();
            outer.Unwrap().Wait();                                        // Unwrap 后才是真正等到跑完
            Console.WriteLine($"2. Unwrap 后内层完成: {outer.Result.IsCompleted}");                          // True

            Console.WriteLine("--------------------------");

            // ---------- 3. 异步写法：StartNew + async lambda，必须 Unwrap() ----------
            sum = 0;
            tasks.Clear();
            for (int i = 0; i < maxCount; i++)
            {
                var task = Task.Factory.StartNew(async (param) =>
                   {
                       await semaphoreSlim.WaitAsync();                   // 等待期间不占线程
                       try
                       {
                           await Task.Delay(1000);                        // async 方法里用 Task.Delay，不用 Thread.Sleep
                           Console.WriteLine($"3. param = {param}");
                           Interlocked.Add(ref sum, (int)param!);
                       }
                       finally
                       {
                           semaphoreSlim.Release();
                       }
                   }, i).Unwrap();                                        // 去掉 Unwrap：只打印 0~1 行就结束，sum 不对

                tasks.Add(task);
            }
            Task.WaitAll(tasks.ToArray());
            Console.WriteLine($"3. sum = {sum}");                         // 10

            Console.WriteLine("--------------------------");

            // ---------- 4. 推荐写法：Task.Run 自动 Unwrap ----------
            sum = 0;
            tasks.Clear();
            for (int i = 0; i < maxCount; i++)
            {
                int n = i;                                                // 复制一份，避免闭包捕获循环变量
                tasks.Add(Task.Run(async () =>
                {
                    await semaphoreSlim.WaitAsync();
                    try
                    {
                        await Task.Delay(1000);
                        Console.WriteLine($"4. param = {n}");
                        Interlocked.Add(ref sum, n);
                    }
                    finally
                    {
                        semaphoreSlim.Release();
                    }
                }));
            }
            Task.WaitAll(tasks.ToArray());
            Console.WriteLine($"4. sum = {sum}");                         // 10

            Console.WriteLine("--------------------------");

            // ---------- 5. Slim 独有：CurrentCount；两者相同：Release 超过 maxCount 抛 SemaphoreFullException ----------
            using var limiter = new SemaphoreSlim(2, 2);
            limiter.Wait();
            Console.WriteLine($"5. Wait 一次后 CurrentCount = {limiter.CurrentCount}");   // 1
            Console.WriteLine($"5. Release 返回释放前的计数 = {limiter.Release()}");       // 1，之后 CurrentCount = 2
            try
            {
                limiter.Release();                                        // 已经是 2 了，再释放就超过 maxCount
            }
            catch (SemaphoreFullException)
            {
                Console.WriteLine("5. 超过 maxCount: SemaphoreFullException");
            }

            Console.WriteLine("main thread end");
        }
    }
}
