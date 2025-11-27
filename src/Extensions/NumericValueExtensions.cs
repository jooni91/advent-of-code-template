namespace AdventOfCode.Extensions;

/// <summary>
/// Provides numeric helper extension methods for concatenating numeric values.
/// </summary>
/// <remarks>
/// The methods in this class append the digits of the second value to the
/// first value and return the combined numeric result. Methods perform
/// checked arithmetic and will throw <see cref="OverflowException"/> if the
/// resulting value cannot be represented in the return type.
/// </remarks>
public static class NumericValueExtensions
{
    /// <summary>
    /// Concatenates two unsigned 32-bit integers by appending the digits of <paramref name="b"/> to <paramref name="a"/>.
    /// </summary>
    /// <param name="a">The value that provides the high-order digits of the result.</param>
    /// <param name="b">The value whose decimal digits are appended to <paramref name="a"/>.</param>
    /// <returns>A 64-bit unsigned integer containing the decimal digits of <paramref name="a"/> followed by the decimal digits of <paramref name="b"/>.</returns>
    /// <exception cref="OverflowException">Thrown when the concatenated value cannot be represented in <see cref="ulong"/>.</exception>
    public static ulong Concat(this uint a, uint b)
    {
        if (b < 10U) return checked(10UL * a + b);
        if (b < 100U) return checked(100UL * a + b);
        if (b < 1000U) return checked(1000UL * a + b);
        if (b < 10000U) return checked(10000UL * a + b);
        if (b < 100000U) return checked(100000UL * a + b);
        if (b < 1000000U) return checked(1000000UL * a + b);
        if (b < 10000000U) return checked(10000000UL * a + b);
        if (b < 100000000U) return checked(100000000UL * a + b);
        return checked(1000000000UL * a + b);
    }

    /// <summary>
    /// Concatenates two signed 32-bit integers by appending the decimal digits of <paramref name="b"/> to <paramref name="a"/>.
    /// </summary>
    /// <param name="a">The value that provides the high-order digits of the result. Must be non-negative.</param>
    /// <param name="b">The value whose decimal digits are appended to <paramref name="a"/>. Must be non-negative.</param>
    /// <returns>A 64-bit signed integer containing the decimal digits of <paramref name="a"/> followed by the decimal digits of <paramref name="b"/>.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="a"/> or <paramref name="b"/> is negative.</exception>
    /// <exception cref="OverflowException">Thrown when the concatenated value cannot be represented in <see cref="long"/>.</exception>
    public static long Concat(this int a, int b)
    {
        if (a < 0 || b < 0)
        {
            throw new ArgumentException();
        }

        if (b < 10U) return checked(10L * a + b);
        if (b < 100U) return checked(100L * a + b);
        if (b < 1000U) return checked(1000L * a + b);
        if (b < 10000U) return checked(10000L * a + b);
        if (b < 100000U) return checked(100000L * a + b);
        if (b < 1000000U) return checked(1000000L * a + b);
        if (b < 10000000U) return checked(10000000L * a + b);
        if (b < 100000000U) return checked(100000000L * a + b);
        return checked(1000000000L * a + b);
    }

    /// <summary>
    /// Concatenates two signed 64-bit integers by appending the decimal digits of <paramref name="b"/> to <paramref name="a"/>.
    /// </summary>
    /// <param name="a">The value that provides the high-order digits of the result. Must be non-negative.</param>
    /// <param name="b">The value whose decimal digits are appended to <paramref name="a"/>. Must be non-negative.</param>
    /// <returns>A 64-bit signed integer containing the decimal digits of <paramref name="a"/> followed by the decimal digits of <paramref name="b"/>.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="a"/> or <paramref name="b"/> is negative.</exception>
    /// <exception cref="OverflowException">Thrown when the concatenated value cannot be represented in <see cref="long"/>.</exception>
    public static long Concat(this long a, long b)
    {
        if (a < 0 || b < 0)
        {
            throw new ArgumentException();
        }

        if (b < 10L) return checked(10L * a + b);
        if (b < 100L) return checked(100L * a + b);
        if (b < 1000L) return checked(1000L * a + b);
        if (b < 10000L) return checked(10000L * a + b);
        if (b < 100000L) return checked(100000L * a + b);
        if (b < 1000000L) return checked(1000000L * a + b);
        if (b < 10000000L) return checked(10000000L * a + b);
        if (b < 100000000L) return checked(100000000L * a + b);
        return checked(1000000000L * a + b);
    }
}
