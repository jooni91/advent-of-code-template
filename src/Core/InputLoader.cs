namespace AdventOfCode.Core;

/// <summary>
/// Loads input files for a specific Advent of Code day and provides accessors for reading them.
/// </summary>
public sealed class InputLoader
{
    /// <summary>
    /// Backing field for the lazily-computed buffer size. When non-null contains the previously
    /// computed buffer size based on the resolved input file length.
    /// </summary>
    public int? calculatedBufferSize = null;

    /// <summary>
    /// Creates a new <see cref="InputLoader"/> and resolves the input file path for the provided day identifier.
    /// </summary>
    /// <param name="day">The two-digit day identifier (for example, "01").</param>
    /// <exception cref="FileNotFoundException">Thrown when no candidate input file exists for the provided day.</exception>
    public InputLoader(string day)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(day);

        var candidates = new[]
        {
            Path.Combine("Solutions", $"Day{day}", "Input.txt"),
            Path.Combine("Solutions", $"Day{day}", $"Day{day}.txt"),
            Path.Combine("InputFiles", $"Day{day}.txt")
        };

        foreach (var c in candidates)
        {
            if (File.Exists(c))
            {
                InputPath = c;
                return;
            }
        }

        throw new FileNotFoundException($"Input file for day {day} not found. Tried: {string.Join(", ", candidates)}");
    }

    /// <summary>
    /// The resolved input file path.
    /// </summary>
    public string InputPath { get; }

    /// <summary>
    /// Gets a buffer size appropriate for reading the resolved input file. The value is
    /// computed from the file length and cached on first access. The returned value is at
    /// least 1024 and never greater than <see cref="int.MaxValue"/>.
    /// </summary>
    public int CalculatedBufferSize
    {
        get
        {
            return calculatedBufferSize ??= Math.Max((int)Math.Min(new FileInfo(InputPath).Length, int.MaxValue), 1024);
        }
    }

    /// <summary>
    /// Opens the resolved input file as a readable <see cref="FileStream"/>.
    /// </summary>
    /// <returns>A <see cref="FileStream"/> opened for read access.</returns>
    /// <exception cref="FileNotFoundException">Thrown when the resolved input file does not exist.</exception>
    public FileStream OpenInputStream()
    {
        if (string.IsNullOrWhiteSpace(InputPath) || !File.Exists(InputPath))
        {
            throw new FileNotFoundException($"The resolved input file was not found: {InputPath}", InputPath);
        }

        return File.OpenRead(InputPath);
    }

    /// <summary>
    /// Reads all text from the resolved input file and returns it as a single string.
    /// </summary>
    /// <returns>The file contents as a <see cref="string"/>.</returns>
    /// <exception cref="FileNotFoundException">Thrown when the resolved input file does not exist.</exception>
    public string ReadAllText()
    {
        if (string.IsNullOrWhiteSpace(InputPath) || !File.Exists(InputPath))
        {
            throw new FileNotFoundException($"The resolved input file was not found: {InputPath}", InputPath);
        }

        return File.ReadAllText(InputPath);
    }
}
