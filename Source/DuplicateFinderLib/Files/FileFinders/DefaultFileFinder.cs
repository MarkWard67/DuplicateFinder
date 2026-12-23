using DuplicateFinderLib.Files.FileExcluders;
using DuplicateFinderLib.Files.FileIncluders;
using DuplicateFinderLib.Folders.FolderFinders;

namespace DuplicateFinderLib.Files.FileFinders;

public class DefaultFileFinder(
    IFolderFinder folderFinder,
    IFileIncluder fileIncluder,
    IFileExcluder? fileExcluder = null)
    : IFileFinder
{
    public FileInfo[] FindFiles()
    {
        var folders = folderFinder.FindFolders();

        return folders
            .SelectMany(dir => dir.EnumerateFiles(
                "*",
                new EnumerationOptions { RecurseSubdirectories = false }))
            .Where(f => !f.Attributes.HasFlag(FileAttributes.Directory)
                        && fileIncluder.IncludeFile(f)
                        && (fileExcluder == null || !fileExcluder.ExcludeFile(f)))
            .OrderBy(x => x.FullName)
            .ToArray();
    }
}