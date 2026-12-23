namespace DuplicateFinderLib.Files.FileGroups.FileGroupers;

public class DirectoryNameFileGrouper : IFileGrouper
{
    public IEnumerable<IEnumerable<FileInfo>> GroupFiles(IEnumerable<FileInfo> fileInfos)
    {
        return fileInfos.GroupBy(f => f.DirectoryName).Select(g => g);
    }
}