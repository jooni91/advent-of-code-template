using System.Diagnostics.CodeAnalysis;

namespace AdventOfCode.Extensions;

/// <summary>
/// Provides extension methods for working with <see cref="Span{T}"/> and <see cref="ReadOnlySpan{T}"/> instances.
/// </summary>
/// <remarks>
/// Helpers in this class are small, performance-oriented utilities intended to be used
/// from performance-sensitive code paths (e.g. puzzle input parsing). They use stack
/// allocation and operate on spans to avoid unnecessary allocations.
/// </remarks>
public static class SpanExtensions
{
    /// <summary>
    /// Parses decimal integer values from the specified character span and writes the parsed values into the provided integer buffer.
    /// </summary>
    /// <param name="source">The source characters to parse. Parsing starts at <paramref name="start"/> and continues until <paramref name="length"/>.</param>
    /// <param name="buffer">A span of integers used to receive parsed values. The caller is responsible for providing sufficient capacity.</param>
    /// <param name="start">The zero-based index in <paramref name="source"/> at which to begin parsing.</param>
    /// <param name="length">The exclusive upper bound index in <paramref name="source"/> at which to stop parsing.</param>
    /// <returns>The number of integers written into <paramref name="buffer"/>.</returns>
    /// <remarks>
    /// This method scans <paramref name="source"/> for contiguous digit sequences, converts each sequence to an <see cref="int"/>,
    /// and stores the results in <paramref name="buffer"/> in the order encountered. It uses a small stack-allocated buffer to
    /// accumulate digits for the current number and relies on the project's numeric concatenation helpers to assemble digits.
    /// A conservative precondition check is performed: callers must ensure <paramref name="start"/> and <paramref name="length"/> define a valid range
    /// within <paramref name="source"/>, and <paramref name="buffer"/> must have capacity at least <c>(length - start)</c> to guarantee safe writes.
    /// Negative numbers and non-digit characters other than separators are ignored except as separators between numbers.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="start"/> or <paramref name="length"/> are out of range for <paramref name="source"/>.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="buffer"/> does not have sufficient capacity.</exception>
    public static int ExtractNumbers(this ReadOnlySpan<char> source, ref Span<int> buffer, int start, int length)
    {
        // Validate indices
        if (start < 0 || start > length)
        {
            throw new ArgumentOutOfRangeException(nameof(start));
        }

        if (length < 0 || length > source.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(length));
        }

        if (buffer.Length < length - start)
        {
            throw new ArgumentException("Provided buffer does not have sufficient capacity for the parsed numbers.", nameof(buffer));
        }

        var resultIndex = 0;

        Span<int> currentNumberBuffer = stackalloc int[10];
        var currentBufferIndex = -1;

        for (int i = start; i < length; i++)
        {
            if (char.IsDigit(source[i]))
            {
                currentBufferIndex++;
                currentNumberBuffer[currentBufferIndex] = (int)char.GetNumericValue(source[i]);
                continue;
            }

            if (Flush(ref currentNumberBuffer, ref currentBufferIndex, out var res))
            {
                buffer[resultIndex] = res;
                resultIndex++;
            }
        }

        if (Flush(ref currentNumberBuffer, ref currentBufferIndex, out var result))
        {
            buffer[resultIndex] = result;
            resultIndex++;
        }

        return resultIndex;

        static bool Flush(ref Span<int> buffer, ref int index, [NotNullWhen(true)] out int result)
        {
            result = 0;

            if (index > -1)
            {
                for (int i = 0; i <= index; i++)
                {
                    result = (int)result.Concat(buffer[i]);
                }
            }

            buffer.Clear();
            index = -1;

            return result > 0;
        }
    }
}
