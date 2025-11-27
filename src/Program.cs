using AdventOfCode.Benchmarking;
using BenchmarkDotNet.Running;
using System.Reflection;

using var cts = new CancellationTokenSource();

Console.CancelKeyPress += (s, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

var token = cts.Token;

string[] currentArgs = args;

while (!token.IsCancellationRequested)
{
    if (currentArgs is null || currentArgs.Length == 0)
    {
        Console.Write("Day (e.g. 1 or 01): ");

        var dayInput = ReadLineTrimmed();

        Console.Write("Run benchmark? (y/n): ");

        if (string.Equals(ReadLineTrimmed(), "y", StringComparison.OrdinalIgnoreCase))
        {
            await RunBenchmarkAsync(dayInput, token).ConfigureAwait(false);

            if (token.IsCancellationRequested)
            {
                break;
            }

            Console.WriteLine();
            Console.Write("Run another? (y/n): ");

            if (!string.Equals(ReadLineTrimmed(), "y", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            continue;
        }

        Console.Write("Part (1 or 2): ");

        currentArgs = [dayInput, ReadLineTrimmed()];
    }

    try
    {
        await RunSolutionAsync(currentArgs, token).ConfigureAwait(false);
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine("Operation cancelled.");
        break;
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine($"Error: {ex.Message}");
    }

    Console.WriteLine();
    Console.Write("Run another? (y/n): ");

    if (!string.Equals(ReadLineTrimmed(), "y", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    currentArgs = [];
}

static string ReadLineTrimmed()
{
    return (Console.ReadLine() ?? string.Empty).Trim();
}

static Type ResolveDayType(string dayRaw)
{
    var assembly = Assembly.GetAssembly(typeof(DayBase)) ?? Assembly.GetExecutingAssembly();
    var dayId = (dayRaw ?? string.Empty).Trim().PadLeft(2, '0');

    // Try common naming conventions first
    var type = assembly.GetTypes()
        .FirstOrDefault(t => !t.IsAbstract && typeof(DayBase).IsAssignableFrom(t) &&
                             (string.Equals(t.Name, $"Day{dayRaw}", StringComparison.OrdinalIgnoreCase) ||
                              string.Equals(t.Name, $"Day{dayId}", StringComparison.OrdinalIgnoreCase) ||
                              t.Name.Contains($"Day{dayId}", StringComparison.OrdinalIgnoreCase)));

    if (type == null)
    {
        throw new InvalidOperationException($"Couldn't find solution type for day {dayRaw}.");
    }

    return type;
}

static async Task RunSolutionAsync(string[] args, CancellationToken cancellationToken)
{
    if (args == null || args.Length != 2)
    {
        throw new ArgumentException("Expecting exactly two arguments: <day> <part>");
    }

    var dayRaw = args[0].Trim();
    var dayId = dayRaw.PadLeft(2, '0');
    var partRaw = args[1].Trim();

    if (!int.TryParse(partRaw, out var partInt) || (partInt != 1 && partInt != 2))
    {
        throw new ArgumentException("Part must be 1 or 2.", nameof(args));
    }

    Console.WriteLine($"Starting part {partInt} of day {dayId}.");

    if (Activator.CreateInstance(ResolveDayType(dayRaw)) is not DayBase solutionForDay)
    {
        throw new InvalidOperationException("Failed to instantiate solution for specified day.");
    }

    var result = await solutionForDay.GetResultAsync((Part)partInt, cancellationToken).ConfigureAwait(false);

    Console.WriteLine($"The result for day {dayId} part {partInt} is {result}.");
}

static async Task RunBenchmarkAsync(string dayInput, CancellationToken cancellationToken)
{
    var dayRaw = (dayInput ?? string.Empty).Trim();
    var dayId = dayRaw.PadLeft(2, '0');

    BenchmarkRunner.Run(typeof(BenchmarkWrapper<>).MakeGenericType(ResolveDayType(dayRaw)));

    await Task.CompletedTask.ConfigureAwait(false);
}