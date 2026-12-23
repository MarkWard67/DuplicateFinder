namespace DuplicateFinderLib.Files.FileGroups.FileGroupers;

internal class NoopFileGrouper : IFileGrouper
{
    public IEnumerable<IEnumerable<FileInfo>> GroupFiles(IEnumerable<FileInfo> fileInfos)
    {
        return [fileInfos];
    }
}