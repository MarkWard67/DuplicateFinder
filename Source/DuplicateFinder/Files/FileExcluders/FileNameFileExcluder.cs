namespace DuplicateFinder.Files.FileExcluders;

internal class FileNameFileExcluder(params IEnumerable<string> fileNames)
    : FileExcluder
{
    private readonly HashSet<string> _fileNames = fileNames
            .Distinct(StringComparer.InvariantCultureIgnoreCase)
            .ToHashSet(StringComparer.InvariantCultureIgnoreCase);

    public override bool ExcludeFile(FileInfo fileInfo)
    {
        return base.ExcludeFile(fileInfo) || _fileNames.Contains(fileInfo.Name);
    }
}