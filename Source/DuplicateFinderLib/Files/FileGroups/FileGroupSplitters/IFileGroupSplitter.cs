namespace DuplicateFinderLib.Files.FileGroups.FileGroupSplitters;

public interface IFileGroupSplitter
{
    (IEnumerable<FileInfo> LoopFeederFiles, IEnumerable<FileInfo>? OtherFiles) SplitFileGroup(
        IEnumerable<FileInfo> fileGroup);
}