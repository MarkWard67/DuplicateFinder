namespace DuplicateFinderLib.Files.FileExcluders;

public interface IFileExcluder
{
    bool ExcludeFile(FileInfo fileInfo);
}