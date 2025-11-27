using System.Collections.Concurrent;

namespace AdventOfCode.Core;

/// <summary>
/// Base class for implementing solutions for a single Advent of Code day.
/// </summary>
/// <remarks>
/// Provides common helpers for loading input, running part implementations and
/// benchmarking. Derived classes should override the <c>PartOneAsync</c> and
/// <c>PartTwoAsync</c> members to provide puzzle-specific logic.
/// 
/// Caveat: this library deliberately uses <see cref="ValueTask{TResult}"/> in hot paths
/// for performance. Callers should follow ValueTask usage rules (do not await the same
/// ValueTask instance multiple times and avoid boxing). These APIs are primarily consumed
/// by the codebase itself rather than by end users.
/// </remarks>
[MemoryDiagnoser]
public abstract class DayBase
{
    /// <summary>
    /// Thread-safe cache mapping concrete day <see cref="Type"/> values to their inferred
    /// two-digit day identifier (for example, <c>"01"</c>).
    /// </summary>
    private static readonly ConcurrentDictionary<Type, string> _dayCache = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="DayBase"/> class and constructs
    /// an <see cref="InputLoader"/> resolved for the inferred <see cref="Day"/>.
    /// </summary>
    /// <remarks>
    /// This constructor uses the virtual <see cref="Day"/> property to infer the day
    /// identifier and create the loader. Because <see cref="Day"/> is virtual, derived
    /// types should avoid relying on overridden behavior during base construction.
    /// </remarks>
    public DayBase()
    {
        InputLoader = new InputLoader(Day);
    }

    /// <summary>
    /// The day number or identifier associated with the derived solution (for example "01").
    /// This value is inferred using a convention from the concrete type name (the first
    /// digit sequence found, zero-padded to two digits). The result is cached per type.
    /// </summary>
    public virtual string Day => _dayCache.GetOrAdd(GetType(), InferDayForType);

    /// <summary>
    /// Gets the <see cref="InputLoader"/> instance for this day that can be used by
    /// derived implementations to open input streams or read input text.
    /// </summary>
    public InputLoader InputLoader { get; }

    /// <summary>
    /// When set to <c>true</c> the implementation may alter behavior to facilitate unit testing.
    /// </summary>
    public bool UnitTestMode { get; set; } = false;

    /// <summary>
    /// Executes the requested part and returns its result as a string.
    /// </summary>
    /// <param name="part">The puzzle part to run (<see cref="Part.One"/> or <see cref="Part.Two"/>).</param>
    /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
    /// <returns>A <see cref="ValueTask{String}"/> that produces the solution text for the requested part.</returns>
    public ValueTask<string> GetResultAsync(Part part, CancellationToken cancellationToken = default)
    {
        return part == Part.One
            ? PartOneAsync(InputLoader.OpenInputStream(), cancellationToken)
            : PartTwoAsync(InputLoader.OpenInputStream(), cancellationToken);
    }

    /// <summary>
    /// Benchmark wrapper for part one using <see cref="ReadOnlyMemory{Char}"/> input.
    /// </summary>
    /// <param name="input">Input data to use for benchmarking.</param>
    /// <param name="cancellationToken">A token to observe while waiting for the benchmark to complete.</param>
    /// <returns>A <see cref="ValueTask"/> that completes when the benchmarked method has finished.</returns>
    public async ValueTask RunPartOneBenchmark(ReadOnlyMemory<char> input, CancellationToken cancellationToken = default)
    {
        await PartOneAsync(input, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Benchmark wrapper for part two using <see cref="ReadOnlyMemory{Char}"/> input.
    /// </summary>
    /// <param name="input">Input data to use for benchmarking.</param>
    /// <param name="cancellationToken">A token to observe while waiting for the benchmark to complete.</param>
    /// <returns>A <see cref="ValueTask"/> that completes when the benchmarked method has finished.</returns>
    public async ValueTask RunPartTwoBenchmark(ReadOnlyMemory<char> input, CancellationToken cancellationToken = default)
    {
        await PartTwoAsync(input, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the input file for the current day and calls the part one implementation that accepts a <see cref="FileStream"/>.
    /// </summary>
    /// <param name="input">A <see cref="FileStream"/> positioned at the start of the input.</param>
    /// <param name="cancellationToken">A token to observe while waiting for I/O to complete.</param>
    /// <returns>A <see cref="ValueTask{String}"/> that produces the result string from <c>PartOneAsync</c>.</returns>
    protected virtual async ValueTask<string> PartOneAsync(FileStream input, CancellationToken cancellationToken = default)
    {
        char[] buffer = new char[InputLoader.CalculatedBufferSize];

        using StreamReader reader = new(input, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, bufferSize: InputLoader.CalculatedBufferSize, leaveOpen: true);

        int bytesRead = await reader.ReadAsync(buffer.AsMemory(0, buffer.Length), cancellationToken).ConfigureAwait(false);

        return await PartOneAsync(buffer.AsMemory(0, bytesRead), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Part one implementation that accepts a <see cref="ReadOnlyMemory{Char}"/>. Derived types can override this to avoid string allocations.
    /// </summary>
    /// <param name="input">The input as a <see cref="ReadOnlyMemory{Char}"/>.</param>
    /// <param name="cancellationToken">A token to observe while waiting for the operation to complete.</param>
    /// <returns>A <see cref="ValueTask{String}"/> that produces the result string for part one.</returns>
    protected virtual ValueTask<string> PartOneAsync(ReadOnlyMemory<char> input, CancellationToken cancellationToken = default)
    {
        return PartOneAsync(input.ToString(), cancellationToken);
    }

    /// <summary>
    /// Part one implementation that accepts the entire input as a <see cref="string"/>. Derived types should override one of the PartOneAsync methods.
    /// </summary>
    /// <param name="input">The input as a string.</param>
    /// <param name="cancellationToken">A token to observe while waiting for the operation to complete.</param>
    /// <returns>A <see cref="ValueTask{String}"/> that produces the result string for part one.</returns>
    protected virtual ValueTask<string> PartOneAsync(string input, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Reads the input file for the current day and calls the part two implementation that accepts a <see cref="FileStream"/>.
    /// </summary>
    /// <param name="input">A <see cref="FileStream"/> positioned at the start of the input.</param>
    /// <param name="cancellationToken">A token to observe while waiting for I/O to complete.</param>
    /// <returns>A <see cref="ValueTask{String}"/> that produces the result string from <c>PartTwoAsync</c>.</returns>
    protected virtual async ValueTask<string> PartTwoAsync(FileStream input, CancellationToken cancellationToken = default)
    {
        char[] buffer = new char[InputLoader.CalculatedBufferSize];

        using StreamReader reader = new(input, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, bufferSize: InputLoader.CalculatedBufferSize, leaveOpen: true);

        int bytesRead = await reader.ReadAsync(buffer.AsMemory(0, buffer.Length), cancellationToken).ConfigureAwait(false);

        return await PartTwoAsync(buffer.AsMemory(0, bytesRead), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Part two implementation that accepts a <see cref="ReadOnlyMemory{Char}"/>. Derived types can override this to avoid string allocations.
    /// </summary>
    /// <param name="input">The input as a <see cref="ReadOnlyMemory{Char}"/>.</param>
    /// <param name="cancellationToken">A token to observe while waiting for the operation to complete.</param>
    /// <returns>A <see cref="ValueTask{String}"/> that produces the result string for part two.</returns>
    protected virtual ValueTask<string> PartTwoAsync(ReadOnlyMemory<char> input, CancellationToken cancellationToken = default)
    {
        return PartTwoAsync(input.ToString(), cancellationToken);
    }

    /// <summary>
    /// Part two implementation that accepts the entire input as a <see cref="string"/>. Derived types should override one of the PartTwoAsync methods.
    /// </summary>
    /// <param name="input">The input as a string.</param>
    /// <param name="cancellationToken">A token to observe while waiting for the operation to complete.</param>
    /// <returns>A <see cref="ValueTask{String}"/> that produces the result string for part two.</returns>
    protected virtual ValueTask<string> PartTwoAsync(string input, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Infer the two-digit day identifier from the provided concrete <see cref="Type"/>.
    /// </summary>
    /// <param name="t">The concrete day <see cref="Type"/> whose name is used to infer the day number.</param>
    /// <returns>The inferred two-digit day identifier (for example <c>"01"</c>).</returns>
    /// <exception cref="InvalidOperationException">Thrown when the type name does not contain any digits.</exception>
    private static string InferDayForType(Type t)
    {
        string name = t.Name;
        int i = 0;

        while (i < name.Length && !char.IsDigit(name[i]))
        {
            i++;
        }

        if (i == name.Length)
        {
            throw new InvalidOperationException($"Cannot infer day from type name '{name}'. Ensure the concrete class name contains the day number (e.g. 'Day01') or override the 'Day' property.");
        }

        int value = 0;

        while (i < name.Length && char.IsDigit(name[i]))
        {
            value = value * 10 + (name[i] - '0');
            i++;
        }

        // Zero-pad to two digits as callers expect (e.g. "01").
        return value.ToString("D2");
    }
}

/// <summary>
/// Indicates which puzzle part to execute.
/// </summary>
public enum Part
{
    /// <summary>
    /// Execute part one of the puzzle.
    /// </summary>
    One = 1,

    /// <summary>
    /// Execute part two of the puzzle.
    /// </summary>
    Two = 2
}
