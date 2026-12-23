namespace DuplicateFinderLib.Files.FilePairs.FilePairingFilters;

public class AnyOfAggregateFilePairingFilter(params IEnumerable<IFilePairingFilter> filePairingFilters)
    : IFilePairingFilter
{
    public bool IsMatch(FileInfo fileInfo1, FileInfo fileInfo2)
    {
        return filePairingFilters.Any(filter => filter.IsMatch(fileInfo1, fileInfo2));
    }
}