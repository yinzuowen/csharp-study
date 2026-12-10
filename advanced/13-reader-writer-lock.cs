// 主题：读写锁 —— 读和读可以并发，写和任何操作互斥；新代码用 ReaderWriterLockSlim
//
// ReaderWriterLock 是 .NET 1.0 的老设计，.NET 3.5 起用 ReaderWriterLockSlim 替代，两者的详细对比见 13-reader-writer-lock-slim.cs。
// 老版的几个缺陷（下面 OldApiPitfalls 里有演示）：
//   - Acquire 必须传超时（不想超时传 Timeout.Infinite），超时抛 ApplicationException，而不是返回 false
//   - UpgradeToWriterLock() 先释放读锁再抢写锁，中间有空档：别的线程可能趁机写入，升级后读到的数据可能已经变了，
//     要用 WriterSeqNum + AnyWritersSince() 检查（Slim 用 EnterUpgradeableReadLock，没有这个空档）
//   - 默认允许递归、读线程多时写线程可能饥饿、性能差、没有实现 IDisposable

namespace HelloWorld
{
    internal class Person
    {
        public int Balance { get; set; }
    }
    internal class Program
    {
        static Person person = new Person();
        // ReaderWriterLock 是老 API，新代码用 ReaderWriterLockSlim（EnterReadLock / ExitReadLock），更快也更不容易出错
        static ReaderWriterLock readerWriterLock = new ReaderWriterLock();

        static void Main(string[] args)
        {
            Console.WriteLine("main thread start");

            List<Task> tasks = new List<Task>();

            var task1 = Task.Run(Write);
            var task2 = Task.Run(Read);
            var task3 = Task.Run(Read);
            var task4 = Task.Run(Read);

            tasks.Add(task1);
            tasks.Add(task2);
            tasks.Add(task3);
            tasks.Add(task4);

            Task.WaitAll(tasks.ToArray());

            Console.WriteLine("--------------------------");
            OldApiPitfalls();

            Console.WriteLine("main thread end");
        }

        static void OldApiPitfalls()
        {
            var rw = new ReaderWriterLock();
            int value = 0;

            // 1. UpgradeToWriterLock 的空档：升级时先释放读锁，排在前面的写线程会先拿到锁
            rw.AcquireReaderLock(Timeout.Infinite);
            int seq = rw.WriterSeqNum;                                    // 记下当前的写入序号
            Console.WriteLine($"1. 持有读锁时 value = {value}");
            var writer = Task.Run(() =>
            {
                rw.AcquireWriterLock(Timeout.Infinite);                   // 读锁还在，先排队
                value = 100;
                rw.ReleaseWriterLock();
            });
            Thread.Sleep(100);                                            // 让 writer 先排上队

            LockCookie cookie = rw.UpgradeToWriterLock(Timeout.Infinite); // 释放读锁 → writer 先写 → 这里才拿到写锁
            Console.WriteLine($"1. 升级后 AnyWritersSince = {rw.AnyWritersSince(seq)}, value = {value}");   // True, 100：数据被别人改了
            rw.DowngradeFromWriterLock(ref cookie);
            rw.ReleaseReaderLock();
            writer.Wait();

            // 2. 超时抛 ApplicationException，而不是返回 false
            rw.AcquireReaderLock(Timeout.Infinite);
            try
            {
                Task.Run(() => rw.AcquireWriterLock(100)).Wait();         // 另一个线程：读锁没释放，100ms 拿不到写锁
            }
            catch (AggregateException ex) when (ex.InnerException is ApplicationException)
            {
                Console.WriteLine("2. AcquireWriterLock 超时: ApplicationException");
            }
            finally
            {
                rw.ReleaseReaderLock();
            }
        }

        static void Write()
        {
            var id = $"[{Thread.CurrentThread.ManagedThreadId}]";
            readerWriterLock.AcquireWriterLock(Timeout.Infinite);
            try
            {
                Thread.Sleep(500);
                person.Balance += 10;
                Console.WriteLine($"{id} Balance += 10");
            }
            finally
            {
                readerWriterLock.ReleaseWriterLock();
            }
        }

        static void Read()
        {
            var id = $"[{Thread.CurrentThread.ManagedThreadId}]";
            readerWriterLock.AcquireReaderLock(Timeout.Infinite);
            try
            {
                Thread.Sleep(500);
                Console.WriteLine($"{id} Balance = {person.Balance}");
            }
            finally
            {
                readerWriterLock.ReleaseReaderLock();
            }
        }
    }
}