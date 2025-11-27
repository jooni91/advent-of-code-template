namespace AdventOfCode.Benchmarking;

/// <summary>
/// Generic benchmark wrapper that executes the part implementations for a concrete <see cref="DayBase"/>.
/// </summary>
/// <typeparam name="T">A concrete <see cref="DayBase"/> implementation with a parameterless constructor.</typeparam>
[MemoryDiagnoser]
public class BenchmarkWrapper<T> where T : DayBase, new()
{
    private readonly T _solution;
    private readonly ReadOnlyMemory<char> _input;

    public BenchmarkWrapper()
    {
        _solution = new T();
        _input = LoadInput(_solution.Day);
    }

    [Benchmark]
    public async Task RunPartOneBenchmark()
    {
        await _solution.RunPartOneBenchmark(_input).ConfigureAwait(false);
    }

    [Benchmark]
    public async Task RunPartTwoBenchmark()
    {
        await _solution.RunPartTwoBenchmark(_input).ConfigureAwait(false);
    }

    private ReadOnlyMemory<char> LoadInput(string day)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(day);

        if (!File.Exists(_solution.InputLoader.InputPath))
        {
            return ReadOnlyMemory<char>.Empty;
        }

        using var stream = _solution.InputLoader.OpenInputStream();
        using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, bufferSize: _solution.InputLoader.CalculatedBufferSize);

        char[] buffer = new char[_solution.InputLoader.CalculatedBufferSize];

        return buffer.AsMemory(0, reader.Read(buffer, 0, buffer.Length));
    }
}
