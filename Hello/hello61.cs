Console.WriteLine("main start: " + Thread.CurrentThread.ManagedThreadId);

Task task = Task.Run(async () =>
{
    Console.WriteLine("task run: " + Thread.CurrentThread.ManagedThreadId);
    string content = await Task.FromResult("abc");
    return content;
});

task.Wait();

Console.WriteLine("main end: " + Thread.CurrentThread.ManagedThreadId);
