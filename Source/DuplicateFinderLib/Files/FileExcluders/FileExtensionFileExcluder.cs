namespace DuplicateFinderLib.Files.FileExcluders;

internal class FileExtensionFileExcluder(params IEnumerable<string> fileExtensions)
    : FileExcluder
{
    private readonly HashSet<string> _fileExtensions = fileExtensions
        .Distinct(StringComparer.InvariantCultureIgnoreCase)
        .ToHashSet(StringComparer.InvariantCultureIgnoreCase);

    public override bool ExcludeFile(FileInfo fileInfo)
    {
        return base.ExcludeFile(fileInfo) || _fileExtensions.Contains(fileInfo.Extension);
    }
}