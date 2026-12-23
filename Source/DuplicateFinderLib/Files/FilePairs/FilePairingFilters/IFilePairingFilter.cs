namespace DuplicateFinderLib.Files.FilePairs.FilePairingFilters;

public interface IFilePairingFilter
{
    bool IsMatch(FileInfo fileInfo1, FileInfo fileInfo2);
}