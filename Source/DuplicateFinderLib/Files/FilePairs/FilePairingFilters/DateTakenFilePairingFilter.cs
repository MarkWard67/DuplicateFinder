using System.Text.RegularExpressions;
using DuplicateFinderLib.Caching;

namespace DuplicateFinderLib.Files.FilePairs.FilePairingFilters;

public partial class DateTakenFilePairingFilter : IFilePairingFilter
{
    private static readonly Regex[] DateRegexes =
    [
        DateTakenRegex()
    ];

    private readonly DateTakenCache _dateTakenCache = new();


    public bool IsMatch(FileInfo fileInfo1, FileInfo fileInfo2)
    {
        var dateTaken1 = _dateTakenCache.GetOrCreateAsync(
                fileInfo1.FullName,
                _ => Task.Run(() => GetDateTaken(fileInfo1)),
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();

        if (dateTaken1 == null)
        {
            return false;
        }

        var dateTaken2 = _dateTakenCache.GetOrCreateAsync(
                fileInfo2.FullName,
                _ => Task.Run(() => GetDateTaken(fileInfo2)),
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();

        if (dateTaken2 == null)
        {
            return false;
        }

        return dateTaken1 == dateTaken2;
    }

    private static DateTime? GetDateTaken(FileInfo fileInfo)
    {
        foreach (var regex in DateRegexes)
        {
            var match = regex.Match(fileInfo.Name);
            if (!match.Success)
            {
                continue;
            }

            var year = int.Parse(match.Groups["yyyy"].Value);
            if (year < 1900 || year > DateTime.Today.Year)
            {
                continue;
            }

            var month = int.Parse(match.Groups["mm"].Value);
            if (month is < 1 or > 12)
            {
                continue;
            }

            var day = int.Parse(match.Groups["dd"].Value);
            if (day < 1 || day > DateTime.DaysInMonth(year, month))
            {
                continue;
            }

            return new DateTime(year, month, day);
        }

        return null;
    }

    [GeneratedRegex(@"(?<yyyy>(19|20)\d{2})-?(?<mm>(0[1-9]|10|11|12))-?(?<dd>([0-3]\d))", RegexOptions.Compiled)]
    private static partial Regex DateTakenRegex();

    private class DateTakenCache() : Cache<string, DateTime?>(new SemaphoreSlimCache<string>());
}