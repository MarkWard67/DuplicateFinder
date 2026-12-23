namespace DuplicateFinderLib.Files.FileExcluders;

internal class FileExcluder : IFileExcluder
{
    public virtual bool ExcludeFile(FileInfo fileInfo)
    {
        return fileInfo.Attributes.HasFlag(FileAttributes.Directory);
    }
}