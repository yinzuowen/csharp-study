// 主题：Semaphore —— 信号量：最多允许 N 个线程同时进入；Release() 返回释放前的计数
//
// Semaphore 包装的是操作系统内核信号量（继承 WaitHandle），每次等待都要切到内核态，开销较大，而且不支持异步等待。
// 同一进程内限制并发数一般用更轻量的 SemaphoreSlim（支持 await WaitAsync()），两者的详细对比见 13-semaphore-slim.cs。
// 只有这些场景才需要 Semaphore：
//   - 跨进程限流：构造时起名字 new Semaphore(1, 1, "Global\\MyApp")，同名的信号量在各进程间共享
//   - 和其他 WaitHandle 一起 WaitHandle.WaitAll / WaitAny
//
// 这里 initialCount = 0：一开始谁都进不去，5 个任务都卡在 WaitOne()；
// 主线程每 Release() 一次放行一个，Release() 返回释放前的计数；Release 超过 maxCount 会抛 SemaphoreFullException

namespace HelloWorld
{
    internal class Program
    {
        static int initialCount = 0;
        static int maxCount = 5;
        static int sum = 0;
        static Semaphore semaphore = new Semaphore(initialCount, maxCount);

        static void Main(string[] args)
        {
            Console.WriteLine("main thread start");

            List<Task> tasks = new List<Task>(5);

            for (int i = 0; i < maxCount; i++)
            {
                var task = Task.Factory.StartNew((param) =>
                   {
                       semaphore.WaitOne();
                       Console.WriteLine($"param = {param}");
                       Interlocked.Add(ref sum, (int)param!);
                   }, i);

                tasks.Add(task);
            }

            int prevCount = -1;

            prevCount = semaphore.Release();
            Console.WriteLine($"prevCount = {prevCount}");

            prevCount = semaphore.Release();
            Console.WriteLine($"prevCount = {prevCount}");

            prevCount = semaphore.Release();
            Console.WriteLine($"prevCount = {prevCount}");

            prevCount = semaphore.Release();
            Console.WriteLine($"prevCount = {prevCount}");

            prevCount = semaphore.Release();
            Console.WriteLine($"prevCount = {prevCount}");

            Task.WaitAll(tasks.ToArray());

            Console.WriteLine($"sum = {sum}");

            Console.WriteLine("main thread end");
        }
    }
}