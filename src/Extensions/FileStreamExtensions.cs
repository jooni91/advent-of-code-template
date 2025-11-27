namespace AdventOfCode.Extensions;

/// <summary>
/// Provides extension methods for working with <see cref="FileStream"/> instances.
/// </summary>
/// <remarks>
/// Methods in this class are convenience helpers intended for simple asynchronous file line enumeration.
/// </remarks>
public static class FileStreamExtensions
{
    /// <summary>
    /// Asynchronously enumerates lines from the specified <see cref="FileStream"/>.
    /// </summary>
    /// <param name="fileStream">The <see cref="FileStream"/> to read from. The stream is read from its current position to the end.</param>
    /// <param name="leaveOpen">If <c>true</c>, the underlying <see cref="FileStream"/> is left open when enumeration completes; otherwise the stream is closed.</param>
    /// <returns>An <see cref="IAsyncEnumerable{String}"/> that yields lines read from the stream in order.</returns>
    /// <remarks>
    /// This method creates a <see cref="StreamReader"/> over the provided <paramref name="fileStream"/> and
    /// disposes the reader when enumeration completes. When <paramref name="leaveOpen"/> is <c>false</c> (the default),
    /// disposing the reader will also dispose the underlying stream. When <paramref name="leaveOpen"/> is <c>true</c>,
    /// the underlying stream is left open and may be used by the caller after enumeration finishes.
    /// </remarks>
    public static async IAsyncEnumerable<string> ReadLineAsync(this FileStream fileStream, bool leaveOpen = false)
    {
        using var sr = new StreamReader(fileStream, leaveOpen: leaveOpen);

        string? line = null;

        while ((line = await sr.ReadLineAsync()) != null)
        {
            yield return line;
        }
    }
}
