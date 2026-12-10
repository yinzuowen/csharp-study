// 主题：ReaderWriterLockSlim —— 读读共享、读写互斥、写写互斥；可升级读锁（EnterUpgradeableReadLock）
//
// ReaderWriterLock vs ReaderWriterLockSlim（两者都是纯 .NET 实现，都不能跨进程；Slim 是 .NET 3.5 重新设计的替代品）：
//                  ReaderWriterLock（老）                         ReaderWriterLockSlim（新）
//   读锁           AcquireReaderLock(timeout) / ReleaseReaderLock  EnterReadLock() / ExitReadLock()
//   写锁           AcquireWriterLock(timeout) / ReleaseWriterLock  EnterWriteLock() / ExitWriteLock()
//   超时           必须传（不想超时传 Timeout.Infinite），         TryEnterReadLock(timeout) 等返回 bool，不抛异常
//                  超时抛 ApplicationException
//   读锁升级写锁   UpgradeToWriterLock() 先释放读锁再抢写锁，      EnterUpgradeableReadLock() 后再 EnterWriteLock()，
//                  中间有空档，别的线程可能趁机写入               没有空档；同一时间只允许一个线程处于可升级模式
//   递归           默认允许                                        默认不允许，抛 LockRecursionException；
//                                                                  需要时构造传 LockRecursionPolicy.SupportsRecursion
//   写线程饥饿     读线程源源不断时，写线程可能一直抢不到           写优先：有写线程在等时，新来的读线程要排队
//   性能           慢                                              快很多
//   查询状态       只有 IsReaderLockHeld 等少数属性                IsReadLockHeld、CurrentReadCount、WaitingWriteCount 等
//   释放           没有实现 IDisposable                            实现了 IDisposable，用完要 Dispose
//
// 相同点：读读共享、读写互斥、写写互斥；只能在同一进程内用；
//         有线程亲和性：哪个线程加的锁就要哪个线程释放，所以加锁和释放之间不能 await
//         （await 后可能换线程，释放时抛 SynchronizationLockException；async 代码用 SemaphoreSlim）
//
// 怎么选：直接用 ReaderWriterLockSlim，ReaderWriterLock 只在维护老代码时会遇到；
//         读写锁只在"读远多于写、持锁时间较长"时划算，临界区很短的话普通 lock 往往更快

namespace HelloWorld
{
    internal class Program
    {
        static readonly string child = "刘禅";
        static readonly string[] names = { "刘备", "关羽", "张飞" };
        static Dictionary<string, int> passengers = new Dictionary<string, int>();
        static ReaderWriterLockSlim readerWriterLockSlim = new ReaderWriterLockSlim();

        static void Main(string[] args)
        {
            Console.WriteLine("main thread start");

            List<Task> tasks = new List<Task>();

            Task task1 = Task.Run(Enter);
            Task task21 = Task.Run(() => Print(names[0]));
            Task task22 = Task.Run(() => Print(names[1]));
            Task task23 = Task.Run(() => Print(names[2]));
            Task task211 = Task.Run(() => Print(child));
            Task task3 = Task.Run(() => TryUpgradeable(names[0]));

            tasks.Add(task1);
            tasks.Add(task21);
            tasks.Add(task22);
            tasks.Add(task23);
            tasks.Add(task211);
            tasks.Add(task3);

            Task.WaitAll(tasks.ToArray());

            Console.WriteLine("--------------------------");
            SlimFeatures();

            readerWriterLockSlim.Dispose();
            Console.WriteLine("main thread end");
        }

        // Slim 和老版不同的几个行为
        static void SlimFeatures()
        {
            using var rw = new ReaderWriterLockSlim();

            // 1. 默认不允许递归：同一线程重复加读锁抛 LockRecursionException（老版默认允许）
            rw.EnterReadLock();
            try
            {
                rw.EnterReadLock();
            }
            catch (LockRecursionException)
            {
                Console.WriteLine("1. 重复加读锁: LockRecursionException");
            }
            Console.WriteLine($"1. IsReadLockHeld = {rw.IsReadLockHeld}, CurrentReadCount = {rw.CurrentReadCount}");   // True, 1

            // 2. TryEnter 超时返回 false，不抛异常（老版超时抛 ApplicationException）
            bool gotWrite = Task.Run(() => rw.TryEnterWriteLock(100)).Result;   // 另一个线程：读锁还没释放，拿不到写锁
            Console.WriteLine($"2. 有读锁时 TryEnterWriteLock(100) = {gotWrite}");                                 // False
            rw.ExitReadLock();
        }

        static void Enter()
        {
            readerWriterLockSlim.EnterWriteLock();

            try
            {
                for (int i = 0; i < names.Length; i++)
                {
                    Thread.Sleep(1000);
                    Console.WriteLine($"{names[i]} enter");
                    passengers.Add(names[i], DateTime.Now.Second);
                }
            }
            finally
            {
                readerWriterLockSlim.ExitWriteLock();
            }
        }

        static void Print(string name)
        {
            while (true)
            {
                readerWriterLockSlim.EnterReadLock();

                try
                {
                    if (passengers.TryGetValue(name, out int number))
                    {
                        Console.WriteLine($"{name}: {number}");
                        break;
                    }
                }
                finally
                {
                    readerWriterLockSlim.ExitReadLock();
                }
            }
        }

        static void TryUpgradeable(string name)
        {
            while (true)
            {
                readerWriterLockSlim.EnterUpgradeableReadLock();

                try
                {
                    if (passengers.TryGetValue(name, out int number))     // 可升级读锁：可以读，和普通读锁共存
                    {
                        Console.WriteLine($"{name} enter with child: {number}");

                        readerWriterLockSlim.EnterWriteLock();            // 要写之前必须升级成写锁：等其他读锁都退出，中间没有空档
                        try
                        {
                            passengers.Add(child, 60);
                        }
                        finally
                        {
                            readerWriterLockSlim.ExitWriteLock();         // 降回可升级读锁
                        }
                        break;
                    }
                }
                finally
                {
                    readerWriterLockSlim.ExitUpgradeableReadLock();
                }
            }
        }
    }
}