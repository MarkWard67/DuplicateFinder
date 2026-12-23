namespace DuplicateFinderLib.Files.FilePairs.FilePairers;

public interface IFilePairer
{
    IEnumerable<FilePairs> PairFiles(IEnumerable<FileInfo> loopFeederFiles, IEnumerable<FileInfo>? otherFiles);
}