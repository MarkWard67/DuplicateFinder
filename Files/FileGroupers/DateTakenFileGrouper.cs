using System.Text.RegularExpressions;
using DuplicateFinder.Files.FileGroupings;

namespace DuplicateFinder.Files.FileGroupers;

internal class DateTakenFileGrouper : IFileGrouper
{
    private static readonly Regex[] DateRegexes =
    [
        new(@"(?<yyyy>(19|20)\d{2})-?(?<mm>(0[1-9]|10|11|12))-?(?<dd>([0-3]\d))", RegexOptions.Compiled)
    ];


    public IEnumerable<IFileInfoGrouping> GroupFiles(
        IEnumerable<FileInfo> fileInfos,
        FileInfoGroupingKey? key = null)
    {
        return GroupFiles(
            fileInfos,
            FileInfoGroupingFactory.Instance,
            key);
    }

    public IEnumerable<IFileInfoGrouping> GroupFiles(
        IEnumerable<FileInfo> fileInfos,
        IFileInfoGroupingFactory groupingFactory,
        FileInfoGroupingKey? key = null)
    {
        var result = fileInfos
            .GroupBy(GetDateTaken)
            .Select(g => groupingFactory.CreateFileInfoGrouping(
                g,
                FileInfoGroupingKey.Extend(key, g.Key)))
            .ToArray();
        return result;
    }

    public void Dispose()
    {
        // TODO release managed resources here
    }

    private static string GetDateTaken(FileInfo fileInfo)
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

            return new DateTime(year, month, day).ToString("yyyy-MMM-dd");
        }

        return "NoDate";
    }
}