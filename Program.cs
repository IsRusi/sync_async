using System.Diagnostics;
namespace threads_async_await
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            await Run();
        }
         static async Task Run()
        {
            ThreadSimulator threadSimulator = new();
            Stopwatch syncTimer=new(),
                asyncTimer=new();

            Console.WriteLine($"Синхронная обработка");
            syncTimer.Start();

            Console.WriteLine(threadSimulator.ProcessData("Файл 1"));
            Console.WriteLine(threadSimulator.ProcessData("Файл 2"));
            Console.WriteLine(threadSimulator.ProcessData("Файл 3"));

            syncTimer.Stop();
            Console.WriteLine($"Cинхронная обработка заняла: {syncTimer.Elapsed.TotalSeconds:F2} с");

            Console.WriteLine("Асинхронная обработка");

            asyncTimer.Restart();

            var asyncSimulationOperation = new List<Task<string>>
            {
                threadSimulator.ProcessDataAsync("Файл 1"),
                threadSimulator.ProcessDataAsync("Файл 2"),
                threadSimulator.ProcessDataAsync("Файл 3")
            };

            string[] results =await Task.WhenAll(asyncSimulationOperation);
            
            foreach(var i in results)
            {
                Console.WriteLine(i);
            }
            asyncTimer.Stop();
            Console.WriteLine($"Асинхронная обработка заняла:{asyncTimer.Elapsed.TotalSeconds:F2} с");
            Console.WriteLine($"Разница между синхронными и асинхронными методами {syncTimer.Elapsed.TotalSeconds-asyncTimer.Elapsed.TotalSeconds}");
        }
    }
}
