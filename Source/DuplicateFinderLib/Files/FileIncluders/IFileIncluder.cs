namespace DuplicateFinderLib.Files.FileIncluders;

public interface IFileIncluder
{
    bool IncludeFile(FileInfo fileInfo);
}