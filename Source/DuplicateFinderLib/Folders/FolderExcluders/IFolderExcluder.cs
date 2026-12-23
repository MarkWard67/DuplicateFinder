namespace DuplicateFinderLib.Folders.FolderExcluders;

public interface IFolderExcluder
{
    bool ExcludeFolder(string folderFullPath);
}