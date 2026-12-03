namespace DuplicateFinder.Files.FileExcluders;

internal class FileFullNameFileExcluder(params IEnumerable<string> fileFullNames)
    : FileExcluder
{
    private readonly HashSet<string> _fileNames = fileFullNames
            .Distinct(StringComparer.InvariantCultureIgnoreCase)
            .ToHashSet(StringComparer.InvariantCultureIgnoreCase);

    public override bool ExcludeFile(FileInfo fileInfo)
    {
        return base.ExcludeFile(fileInfo) || _fileNames.Contains(fileInfo.FullName);
    }
}