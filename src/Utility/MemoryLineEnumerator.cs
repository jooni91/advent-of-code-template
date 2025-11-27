using System.Diagnostics;

namespace AdventOfCode.Utility;

/// <summary>
/// Lightweight enumerator that yields lines from a <see cref="ReadOnlyMemory{Char}"/> without allocating.
/// </summary>
/// <remarks>
/// This struct implements a minimal pattern-compatible enumerator for iterating over lines in a
/// character memory buffer. It recognizes Windows (CRLF) and Unix (LF) line endings and returns
/// each line as a <see cref="ReadOnlyMemory{Char}"/> that references the original buffer without copying.
/// The enumerator is a value type and is intended for high-performance parsing scenarios.
/// </remarks>
#if !DEBUG
[DebuggerStepThrough]
#endif
public struct MemoryLineEnumerator
{
    private ReadOnlyMemory<char> _remaining;
    private ReadOnlyMemory<char> _current;
    private bool _isEnumeratorActive;

    /// <summary>
    /// Initializes the enumerator to iterate over the provided character buffer.
    /// </summary>
    /// <param name="buffer">The character buffer to enumerate lines from.</param>
    internal MemoryLineEnumerator(ReadOnlyMemory<char> buffer)
    {
        _remaining = buffer;
        _current = default;
        _isEnumeratorActive = true;
    }

    /// <summary>
    /// Gets the current line as a <see cref="ReadOnlyMemory{Char}"/>. The memory references the original buffer.
    /// </summary>
    public readonly ReadOnlyMemory<char> Current => _current;

    /// <summary>
    /// Returns the enumerator instance to support C# foreach pattern usage.
    /// </summary>
    /// <returns>The enumerator instance.</returns>
    public readonly MemoryLineEnumerator GetEnumerator() => this;

    /// <summary>
    /// Advances the enumerator to the next line.
    /// </summary>
    /// <returns>
    /// <c>true</c> if a line was produced and <see cref="Current"/> contains valid data; otherwise <c>false</c> when enumeration is complete.
    /// Note: the final non-empty segment (trailing text without a line terminator) is returned once and subsequent calls return <c>false</c>.
    /// </returns>
    public bool MoveNext()
    {
        if (!_isEnumeratorActive)
            return false; // EOF previously reached or enumerator was never initialized

        var remaining = _remaining;

        int idx = remaining.Span.IndexOfAny("\r\n");

        if ((uint)idx < (uint)remaining.Length)
        {
            int stride = 1;

            if (remaining.Span[idx] == '\r' && (uint)(idx + 1) < (uint)remaining.Length && remaining.Span[idx + 1] == '\n')
                stride = 2;

            _current = remaining[..idx];
            _remaining = remaining[(idx + stride)..];
        }
        else
        {
            // We've reached EOF, but we still need to return 'true' for this final
            // iteration so that the caller can query the Current property once more.

            _current = remaining;
            _remaining = default;
            _isEnumeratorActive = false;
        }

        return true;
    }
}
