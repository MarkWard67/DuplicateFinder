using DuplicateFinderLib.Files.FilePairs.FilePairingFilters;

namespace DuplicateFinderLib.Files.FilePairs.FilePairers;

public class FilePairer(IFilePairingFilter filePairingFilter) : IFilePairer
{
    public IEnumerable<FilePairs> PairFiles(
        IEnumerable<FileInfo> loopFeederFiles,
        IEnumerable<FileInfo>? otherFiles)
    {
        var loopFeederFilesResolved = loopFeederFiles.ToList();
        var otherFilesResolved = otherFiles?.ToList();

        var filePairings = new HashSet<FilePairs>();
        foreach (var file in loopFeederFilesResolved)
        {
            var matchingFilesPool = otherFilesResolved ??
                                   loopFeederFilesResolved
                                       .Where(x => x.FullName.CompareTo(
                                           file.FullName,
                                           StringComparison.OrdinalIgnoreCase) > 0)
                                       .ToList();

            if (matchingFilesPool.Count == 0)
            {
                continue;
            }

            var matchingFiles = matchingFilesPool
                .AsParallel()
                .WithDegreeOfParallelism(Globals.DegreeOfParallelism)
                .Where(x => filePairingFilter.IsMatch(file, x))
                .ToList();

            if (matchingFiles.Count == 0)
            {
                // No special filter matches, so we will just use the pool of files to pair with.
                matchingFiles = matchingFilesPool;
            }

            filePairings.Add(new FilePairs { MasterFileInfo = file, PairedFilesInfos = matchingFiles});
        }

        return filePairings;
    }
}