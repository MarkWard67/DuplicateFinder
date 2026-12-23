namespace DuplicateFinderLib.Files.FileGroups.FileGroupSplitters;

internal class NoopFileGroupSplitter : IFileGroupSplitter
{
    public (IEnumerable<FileInfo> LoopFeederFiles, IEnumerable<FileInfo>? OtherFiles) SplitFileGroup(
        IEnumerable<FileInfo> fileGroup)
    {
        return (fileGroup, null);
    }
}