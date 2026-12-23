using DuplicateFinder.Reporters;

namespace DuplicateFinder.Files.FileGroupings;

internal static class FileInfoTupleExtensions
{
    public static string ToCsvImpl(
        this IFileInfoTuple fileInfoTuple,
        char separator = CsvValues.Separator,
        char delimiter = CsvValues.Delimiter,
        IDictionary<string, string>? verbs = null)
    {
        var values = (
                from t in fileInfoTuple
                let verb = verbs?.TryGetValue(t.FullName, out var v) == true ? v : null
                select $"{verb ?? string.Empty}{delimiter}{t.FullName}{delimiter}")
            .Cast<object>()
            .ToList();

        var propertiesValue = fileInfoTuple.Properties?.ToCsv(separator, delimiter);
        if (propertiesValue != null)
        {
            values.Add(propertiesValue);
        }

        return CsvReporter.ToCsv(values, separator);
    }
}