namespace DuplicateFinderLib.Files.FilePairs.FilePairingFilters;

public class FileExtensionFilePairingFilter : IFilePairingFilter
{
    public bool IsMatch(FileInfo fileInfo1, FileInfo fileInfo2)
    {
        return fileInfo1.Extension.Equals(fileInfo2.Extension, StringComparison.OrdinalIgnoreCase);
    }
}