namespace AdventOfCode.Solutions;

public class Day1 : DayBase
{
    private readonly Dictionary<string, int> stringNumberMap = new()
        {
            { "one", 1 },
            { "two", 2 },
            { "three", 3 },
            { "four", 4 },
            { "five", 5 },
            { "six", 6 },
            { "seven", 7 },
            { "eight", 8 },
            { "nine", 9 }
        };
    private readonly Dictionary<char, int> charNumberMap = new()
        {
            { '1', 1 },
            { '2', 2 },
            { '3', 3 },
            { '4', 4 },
            { '5', 5 },
            { '6', 6 },
            { '7', 7 },
            { '8', 8 },
            { '9', 9 }
        };

    protected override ValueTask<string> PartOneAsync(string input, CancellationToken cancellationToken = default)
    {
        return base.PartOneAsync(input, cancellationToken);
    }
    protected override ValueTask<string> PartTwoAsync(string input, CancellationToken cancellationToken = default)
    {
        return base.PartTwoAsync(input, cancellationToken);
    }
    protected override ValueTask<string> PartOneAsync(ReadOnlyMemory<char> input, CancellationToken cancellationToken = default)
    {
        return ValueTask.FromResult(ExtractTwoDigitNumber(input).ToString());
    }
    protected override ValueTask<string> PartTwoAsync(ReadOnlyMemory<char> input, CancellationToken cancellationToken = default)
    {
        return ValueTask.FromResult(ExtractTwoDigitNumberWithWrittenDigits(input).ToString());
    }

    private int ExtractTwoDigitNumber(ReadOnlyMemory<char> input)
    {
        int sum = 0;

        Span<char> digits = ['1', '2', '3', '4', '5', '6', '7', '8', '9'];

        foreach (var line in new MemoryLineEnumerator(input))
        {
            var firstIndex = line.Span.IndexOfAny(digits);
            var lastIndex = line.Span.LastIndexOfAny(digits);

            sum += (int)charNumberMap[line.Span[firstIndex]].Concat(charNumberMap[line.Span[lastIndex]]);
        }

        return sum;
    }
    private int ExtractTwoDigitNumberWithWrittenDigits(ReadOnlyMemory<char> input)
    {
        int sum = 0;

        Span<char> digits = ['1', '2', '3', '4', '5', '6', '7', '8', '9'];
        Span<string> writtenDigits = ["one", "two", "three", "four", "five", "six", "seven", "eight", "nine"];

        Span<int> letterIndieces = stackalloc int[4];
        int letterCount = 0;

        foreach (var line in new MemoryLineEnumerator(input))
        {
            int min = input.Length;
            int minVal = 0;
            int max = -1;
            int maxVal = 0;

            var firstIndex = line.Span.IndexOfAny(digits);
            var lastIndex = line.Span.LastIndexOfAny(digits);

            if (firstIndex > -1 && min > firstIndex)
            {
                min = firstIndex;
                minVal = charNumberMap[line.Span[firstIndex]];
            }

            if (lastIndex > -1 && max < lastIndex)
            {
                max = lastIndex;
                maxVal = charNumberMap[line.Span[lastIndex]];
            }

            for (int i = 0; i < writtenDigits.Length; i++)
            {
                letterCount = KMP.SearchAllIndieces(line.Span, writtenDigits[i].AsSpan(), ref letterIndieces);

                for (int j = 0; j < letterCount; j++)
                {
                    if (min > letterIndieces[j])
                    {
                        min = letterIndieces[j];
                        minVal = stringNumberMap[writtenDigits[i]];
                    }
                    if (max < letterIndieces[j])
                    {
                        max = letterIndieces[j];
                        maxVal = stringNumberMap[writtenDigits[i]];
                    }
                }
            }

            sum += (int)minVal.Concat(maxVal);
        }

        return sum;
    }
}

public static class KMP
{
    public static List<int> SearchAllIndexes(string source, string match)
    {
        List<int> indices = [];
        int sourceIndex = 0;
        int matchIndex = 0;
        Span<int> failure = stackalloc int[match.Length];

        ComputeFailure(match, ref failure);

        while (sourceIndex < source.Length)
        {
            if (match[matchIndex] == source[sourceIndex])
            {
                matchIndex++;
                if (matchIndex == match.Length)
                {
                    indices.Add(sourceIndex - match.Length + 1);
                    matchIndex = failure[matchIndex - 1];
                }
                sourceIndex++;
            }
            else if (matchIndex > 0)
            {
                matchIndex = failure[matchIndex - 1];
            }
            else
            {
                sourceIndex++;
            }
        }

        return indices;
    }
    public static List<int> SearchAllIndieces(ReadOnlySpan<char> source, ReadOnlySpan<char> match)
    {
        List<int> indices = [];
        int sourceIndex = 0;
        int matchIndex = 0;
        Span<int> failure = stackalloc int[match.Length];

        ComputeFailure(match, ref failure);

        while (sourceIndex < source.Length)
        {
            if (matchIndex < match.Length && match[matchIndex] == source[sourceIndex])
            {
                matchIndex++;
                if (matchIndex == match.Length)
                {
                    indices.Add(sourceIndex - match.Length + 1);
                    matchIndex = failure[matchIndex - 1];
                }
                sourceIndex++;
            }
            else if (matchIndex > 0)
            {
                matchIndex = failure[matchIndex - 1];
            }
            else
            {
                sourceIndex++;
            }
        }

        return indices;
    }
    public static List<int> SearchAllIndieces(ReadOnlySpan<char> source, char delimiter)
    {
        return SearchAllIndieces(source, delimiter.ToString().AsSpan());
    }

    public static int SearchAllIndieces(ReadOnlySpan<char> source, ReadOnlySpan<char> match, ref Span<int> buffer)
    {
        int sourceIndex = 0;
        int matchIndex = 0;
        int found = 0;
        Span<int> failure = stackalloc int[match.Length];

        ComputeFailure(match, ref failure);

        while (sourceIndex < source.Length)
        {
            if (matchIndex < match.Length && match[matchIndex] == source[sourceIndex])
            {
                matchIndex++;
                if (matchIndex == match.Length)
                {
                    buffer[found] = sourceIndex - match.Length + 1;
                    matchIndex = failure[matchIndex - 1];
                    found++;
                }
                sourceIndex++;
            }
            else if (matchIndex > 0)
            {
                matchIndex = failure[matchIndex - 1];
            }
            else
            {
                sourceIndex++;
            }
        }

        return found;
    }
    public static int SearchAllIndieces(ReadOnlySpan<char> source, char delimiter, ref Span<int> buffer)
    {
        int index = 0;
        int found = 0;

        while (index < source.Length)
        {
            if (delimiter == source[index])
            {
                buffer[found] = index;
                found++;
            }

            index++;
        }

        return found;
    }

    private static void ComputeFailure(ReadOnlySpan<char> pattern, ref Span<int> failure)
    {
        int j = 0;

        for (int i = 1; i < pattern.Length; i++)
        {
            while (j > 0 && pattern[i] != pattern[j])
            {
                j = failure[j - 1];
            }

            if (pattern[i] == pattern[j])
            {
                j++;
            }

            failure[i] = j;
        }
    }
    private static void ComputeFailure(string pattern, ref Span<int> failure)
    {
        int j = 0;

        for (int i = 1; i < pattern.Length; i++)
        {
            while (j > 0 && pattern[i] != pattern[j])
            {
                j = failure[j - 1];
            }

            if (pattern[i] == pattern[j])
            {
                j++;
            }

            failure[i] = j;
        }
    }
}
