namespace DuplicateFinderLib.Files.FilePairs.FilePairingFilters;

public class FileNameFilePairingFilter : IFilePairingFilter
{
    public bool IsMatch(FileInfo fileInfo1, FileInfo fileInfo2)
    {
        return fileInfo1.FullName.Equals(fileInfo2.FullName, StringComparison.OrdinalIgnoreCase);
    }
}