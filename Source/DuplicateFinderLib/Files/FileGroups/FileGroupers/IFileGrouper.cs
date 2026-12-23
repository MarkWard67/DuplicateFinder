namespace DuplicateFinderLib.Files.FileGroups.FileGroupers;

public interface IFileGrouper
{
    public IEnumerable<IEnumerable<FileInfo>> GroupFiles(IEnumerable<FileInfo> fileInfos);
}
