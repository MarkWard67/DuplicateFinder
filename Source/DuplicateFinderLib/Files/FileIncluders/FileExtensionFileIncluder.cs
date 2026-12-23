namespace DuplicateFinderLib.Files.FileIncluders;

public class FileExtensionFileIncluder(params IEnumerable<string> fileExtensions)
    : IFileIncluder
{
    private readonly HashSet<string> _fileExtensions = fileExtensions
        .Distinct(StringComparer.InvariantCultureIgnoreCase)
        .ToHashSet(StringComparer.InvariantCultureIgnoreCase);

    public bool IncludeFile(FileInfo fileInfo)
    {
        return _fileExtensions.Contains(fileInfo.Extension);
    }
}