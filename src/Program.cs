using aoc_2026.AocClient;
using aoc_2026.Classes;
using aoc_2026.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace aoc_2026;

public class Program
{
    static void Main()
    {
        ServiceProvider serviceProvider = new ServiceCollection()
            .AddSingleton<ILogger, ConsoleLogger>()
            .AddSingleton<ISolutionManager, SolutionManager>()
            .AddSingleton<ISolutionChecker, SolutionChecker>()
            .AddSingleton<ILastExecutionManager, LastExecutionManager>()
            .AddSingleton<IAocClient, AocHttpClient>()
            .AddSingleton<IRunner, ConsoleRunner>()
            .AddSingleton<ITestManager, TestManager>()
            .AddSingleton<IController, ConsoleController>()
            .BuildServiceProvider();

        IController inputController = serviceProvider.GetRequiredService<IController>();
        inputController.Run();
    }
}
