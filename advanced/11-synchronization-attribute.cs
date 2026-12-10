// 主题：[Synchronization] 特性 —— 只能在 .NET Framework 上用，已经淘汰；现在用 lock 或 [MethodImpl(Synchronized)]
//
// 老教程里的写法（.NET Framework 4.x 及以前，只能在 Windows 上运行）：
//
//   using System.Runtime.Remoting.Contexts;
//
//   [Synchronization(SynchronizationAttribute.REQUIRED, true)]
//   internal class Program : ContextBoundObject
//   {
//       ...
//   }
//
// 原理：继承 ContextBoundObject 的对象，调用方拿到的是一个代理；每次通过代理调用"实例方法"时，代理先加锁再转发，
//       相当于给整个对象的所有实例方法加了同一把锁。
//
// 为什么现在不能用：
//   - 它属于 .NET Remoting，.NET Core / .NET 5+ 没有移植 Remoting，所以 System.Runtime.Remoting.Contexts 不存在，
//     编译报 CS0234（命名空间不存在）、CS0246（找不到 SynchronizationAttribute）
//   - ContextBoundObject 这个类名还在，但只是为了兼容保留的空壳，继承它没有任何效果
//
// 就算在 .NET Framework 上，原来的写法也起不到作用：
//   - 只拦截通过代理调用的"实例方法"；Withdraw 是 static 方法、person 是静态字段，调用不经过代理，照样有竞态
//   - 整个对象一把大锁、每次调用都走代理，性能差，粒度也太粗
//
// 现在的替代写法：
//   - lock（最常用，见下面的代码，以及 11-lock.cs）
//   - [MethodImpl(MethodImplOptions.Synchronized)]：给整个方法加锁，效果最接近 [Synchronization]，但同样不推荐（见 11-method-impl-synchronized.cs）

namespace HelloWorld
{
    internal class Person
    {
        public int Balance { get; set; }
    }

    internal class Program
    {
        static Person person = new Person { Balance = 100 };
        static readonly object locker = new object();

        static async Task Main(string[] args)
        {
            Task t1 = Task.Run(() => Withdraw(20));
            Task t2 = Task.Run(() => Withdraw(40));
            Task t3 = Task.Run(() => Withdraw(60));
            Task t4 = Task.Run(() => Withdraw(80));

            await Task.WhenAll(t1, t2, t3, t4);      // 不等的话 Main 立刻结束，任务来不及执行
            Console.WriteLine($"余额：{person.Balance}");   // 一定 >= 0：检查余额和扣款在同一把锁里
        }

        static void Withdraw(int money)
        {
            lock (locker)                       // 检查 + 扣款必须放在同一把锁里，否则两个线程可能同时通过检查
            {
                Console.Write($"正在取款 {money} 元，");

                if (person.Balance >= money)
                {
                    Thread.Sleep(500);
                    Console.WriteLine("成功取出");
                    person.Balance -= money;
                }
                else
                {
                    Console.WriteLine("余额不足");
                }
            }
        }
    }
}
