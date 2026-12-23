namespace DuplicateFinderLib.Folders.FolderExcluders;

internal class SpecificFolderExcluder(params IEnumerable<string> folderFullPaths)
    : IFolderExcluder
{
    private readonly HashSet<string> _folderFullPaths = folderFullPaths
        .Distinct(StringComparer.InvariantCultureIgnoreCase)
        .ToHashSet(StringComparer.InvariantCultureIgnoreCase);

    public bool ExcludeFolder(string folderFullPath)
    {
        return _folderFullPaths.Contains(folderFullPath);
    }
}