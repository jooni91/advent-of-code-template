namespace AdventOfCode.Extensions;

/// <summary>
/// Static parsing helpers and extension methods for working with input strings.
/// </summary>
public static class InputParsingExtensions
{
    /// <summary>
    /// Splits the given input string by the provided separators and returns the non-empty parts.
    /// </summary>
    /// <param name="inputs">The input string to split.</param>
    /// <param name="separator">The characters to use as separators. If none are provided a comma (',') is used.</param>
    /// <returns>An array of non-empty string segments resulting from the split operation.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="inputs"/> is null.</exception>
    public static string[] SplitInputs(this string inputs, params char[] separator)
    {
        ArgumentNullException.ThrowIfNull(inputs);

        if (separator is null || separator.Length == 0)
        {
            separator = [','];
        }

        return inputs.Split(separator, StringSplitOptions.RemoveEmptyEntries);
    }

    /// <summary>
    /// Splits each string in the provided sequence by the given separators and yields an array of parts for each input string.
    /// </summary>
    /// <param name="inputs">A sequence of input strings to split.</param>
    /// <param name="keepSeparator">If <c>true</c>, the separator characters are preserved in the returned segments by using a regex capture group.</param>
    /// <param name="separator">The characters to use as separators. If none are provided a comma (',') is used.</param>
    /// <returns>A sequence of string arrays, where each array contains the parts for the corresponding input string.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="inputs"/> is null.</exception>
    public static IEnumerable<string[]> SplitInputs(this IEnumerable<string> inputs, bool keepSeparator, params char[] separator)
    {
        ArgumentNullException.ThrowIfNull(inputs);

        if (separator is null || separator.Length == 0)
        {
            separator = [','];
        }

        // Build a regex that matches any single separator. Each separator is escaped to avoid regex metacharacter issues.
        var pattern = keepSeparator
            ? "(" + string.Join("|", separator.Select(c => Regex.Escape(c.ToString()))) + ")"
            : null;

        foreach (var s in inputs)
        {
            if (s is null)
            {
                yield return Array.Empty<string>();
            }
            else
            {
                if (keepSeparator)
                {
                    yield return Regex.Split(s, pattern!);
                }
                else
                {
                    yield return s.Split(separator, StringSplitOptions.RemoveEmptyEntries);
                }
            }
        }
    }

    /// <summary>
    /// Converts each character of the string to an integer value and yields the results lazily.
    /// </summary>
    /// <param name="inputs">The string whose characters will be converted. Each character is converted via <see cref="Convert.ToInt32(object)"/> on the character's string representation.</param>
    /// <returns>An <see cref="IEnumerable{Int32}"/> that yields the integer value for each character in <paramref name="inputs"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="inputs"/> is null.</exception>
    /// <exception cref="FormatException">Thrown when a character cannot be converted to an integer.</exception>
    public static IEnumerable<int> ConvertInputsToIntegers(this string inputs)
    {
        ArgumentNullException.ThrowIfNull(inputs);

        var index = 0;

        foreach (var s in inputs)
        {
            if (!int.TryParse(s.ToString(), out var value))
            {
                throw new FormatException($"Failed to convert character '{s}' at index {index} to an integer.");
            }

            yield return value;

            index++;
        }
    }

    /// <summary>
    /// Converts each string in the provided array to an integer and yields the results lazily.
    /// </summary>
    /// <param name="inputs">An array of strings, each representing an integer value.</param>
    /// <returns>An <see cref="IEnumerable{Int32}"/> that yields the parsed integers from <paramref name="inputs"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="inputs"/> is null.</exception>
    /// <exception cref="FormatException">Thrown when a value cannot be parsed as an integer.</exception>
    public static IEnumerable<int> ConvertInputsToIntegers(this string[] inputs)
    {
        ArgumentNullException.ThrowIfNull(inputs);

        for (var i = 0; i < inputs.Length; i++)
        {
            var s = inputs[i] ?? throw new FormatException($"Input at index {i} is null and cannot be converted to int.");

            if (!int.TryParse(s, out var value))
            {
                throw new FormatException($"Input '{s}' at index {i} is not a valid integer.");
            }

            yield return value;
        }
    }

    /// <summary>
    /// Converts each string in the provided sequence to an integer and yields the results lazily.
    /// </summary>
    /// <param name="inputs">A sequence of strings, each representing an integer value.</param>
    /// <returns>An <see cref="IEnumerable{Int32}"/> that yields the parsed integers from <paramref name="inputs"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="inputs"/> is null.</exception>
    /// <exception cref="FormatException">Thrown when a value cannot be parsed as an integer.</exception>
    public static IEnumerable<int> ConvertInputsToIntegers(this IEnumerable<string> inputs)
    {
        ArgumentNullException.ThrowIfNull(inputs);

        var index = 0;

        foreach (var s in inputs)
        {
            if (s is null)
            {
                throw new FormatException($"Input at index {index} is null and cannot be converted to int.");
            }

            if (!int.TryParse(s, out var value))
            {
                throw new FormatException($"Input '{s}' at index {index} is not a valid integer.");
            }

            yield return value;

            index++;
        }
    }

    /// <summary>
    /// Converts each string in the provided array to a long integer and yields the results lazily.
    /// </summary>
    /// <param name="inputs">An array of strings, each representing a long integer value.</param>
    /// <returns>An <see cref="IEnumerable{Int64}"/> that yields the parsed long integers from <paramref name="inputs"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="inputs"/> is null.</exception>
    /// <exception cref="FormatException">Thrown when a value cannot be parsed as a long integer.</exception>
    public static IEnumerable<long> ConvertInputsToLongs(this string[] inputs)
    {
        ArgumentNullException.ThrowIfNull(inputs);

        for (var i = 0; i < inputs.Length; i++)
        {
            var s = inputs[i] ?? throw new FormatException($"Input at index {i} is null and cannot be converted to long.");

            if (!long.TryParse(s, out var value))
            {
                throw new FormatException($"Input '{s}' at index {i} is not a valid long integer.");
            }

            yield return value;
        }
    }

    /// <summary>
    /// Converts each string in the provided sequence to a long integer and yields the results lazily.
    /// </summary>
    /// <param name="inputs">A sequence of strings, each representing a long integer value.</param>
    /// <returns>An <see cref="IEnumerable{Int64}"/> that yields the parsed long integers from <paramref name="inputs"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="inputs"/> is null.</exception>
    /// <exception cref="FormatException">Thrown when a value cannot be parsed as a long integer.</exception>
    public static IEnumerable<long> ConvertInputsToLongs(this IEnumerable<string> inputs)
    {
        ArgumentNullException.ThrowIfNull(inputs);

        var index = 0;

        foreach (var s in inputs)
        {
            if (s is null)
            {
                throw new FormatException($"Input at index {index} is null and cannot be converted to long.");
            }

            if (!long.TryParse(s, out var value))
            {
                throw new FormatException($"Input '{s}' at index {index} is not a valid long integer.");
            }

            yield return value;

            index++;
        }
    }

    /// <summary>
    /// Converts each <see cref="char"/> in the provided array to its integer value and yields the results lazily.
    /// </summary>
    /// <remarks>
    /// Converting a <see cref="char"/> with <see cref="Convert.ToInt32(object)"/> returns the UTF-16 code unit value for the character.
    /// If you intend to parse numeric digit characters to their numeric values, consider using <see cref="char.GetNumericValue(char)"/> or parsing the string representation.
    /// </remarks>
    /// <param name="inputs">An array of characters to convert.</param>
    /// <returns>An <see cref="IEnumerable{Int32}"/> that yields the integer (UTF-16 code) value for each character in <paramref name="inputs"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="inputs"/> is null.</exception>
    public static IEnumerable<int> ConvertInputsToIntegers(this char[] inputs)
    {
        ArgumentNullException.ThrowIfNull(inputs);

        foreach (var s in inputs)
        {
            yield return Convert.ToInt32(s);
        }
    }

    /// <summary>
    /// Enumerates the lines in the provided multi-line string.
    /// </summary>
    /// <param name="inputs">The multi-line string to read lines from.</param>
    /// <returns>An <see cref="IEnumerable{String}"/> that yields each line in the input string in order.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="inputs"/> is null.</exception>
    public static IEnumerable<string> ReadInputLines(this string inputs)
    {
        ArgumentNullException.ThrowIfNull(inputs);

        using var sr = new StringReader(inputs);

        while (sr.Peek() >= 0)
        {
            yield return sr.ReadLine()!;
        }
    }
}
