namespace DuplicateFinder.Files.FileIncluders;

internal interface IFileIncluder
{
    bool IncludeFile(FileInfo fileInfo);
}