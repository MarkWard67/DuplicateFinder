using DuplicateFinderLib.Logging;

namespace DuplicateFinderLib.Images.ImageComparison;

public record ImageComparisonResult : ICsvLog
{
    public required string? FileFullName1 { get; init; }

    public required string? FileFullName2 { get; init; }

    public required ImageComparisonResultType Type
    {
        get;
        init;
    }

    public Exception? Exception { get; init; }

    public static ImageComparisonResult Cancellation => new()
    {
        Type = ImageComparisonResultType.Cancellation,
        FileFullName1 = null,
        FileFullName2 = null
    };

    public static ImageComparisonResult FullMatch(string fileInfo1, string fileInfo2) => new()
    {
        Type = ImageComparisonResultType.FullMatch,
        FileFullName1 = fileInfo1,
        FileFullName2 = fileInfo2
    };

    public static ImageComparisonResult NoMatch(string fileInfo1, string fileInfo2) => new()
    {
        Type = ImageComparisonResultType.NoMatch,
        FileFullName1 = fileInfo1,
        FileFullName2 = fileInfo2
    };

    public static ImageComparisonResult Failure(string fileInfo1, string fileInfo2, Exception ex)
    {
        return new ImageComparisonResult
        {
            Type = ImageComparisonResultType.Failure,
            Exception = ex,
            FileFullName1 = fileInfo1,
            FileFullName2 = fileInfo2

        };
    }

    public virtual string ToCsv()
    {
        return $"\"{FileFullName1}\",\"{FileFullName2}\",\"{Type}\"";
    }
}