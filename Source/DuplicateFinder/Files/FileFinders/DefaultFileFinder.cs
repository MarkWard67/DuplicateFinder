using DuplicateFinder.Files.FileExcluders;
using DuplicateFinder.Files.FileIncluders;
using DuplicateFinder.Folders.FolderFinders;

namespace DuplicateFinder.Files.FileFinders;

internal class DefaultFileFinder(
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