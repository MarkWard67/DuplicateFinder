namespace DuplicateFinder.Files.FilePairers;

internal class SimilarFilesFilePairer : FilePairer
{
    private readonly IFilePairer[] _filePairers;

    public SimilarFilesFilePairer()
    {
        _filePairers =
        [
            new FileNameFilePairer(),
            new FilePartialNameFilePairer(),
            new FileNameWordsFilePairer()
        ];
    }

    public SimilarFilesFilePairer(params IEnumerable<object> redundantFolderSpecs)
        : this(redundantFolderSpecs.ToList())
    {
    }

    private SimilarFilesFilePairer(List<object> redundantFolderSpecs)
        : base(redundantFolderSpecs)
    {
        _filePairers =
        [
            new FileNameFilePairer(redundantFolderSpecs),
            new FilePartialNameFilePairer(redundantFolderSpecs)
        ];
    }

    protected override bool ShouldPair(FileInfo fileInfo1, FileInfo fileInfo2)
    {
        return !fileInfo1.FullName.Equals(fileInfo2.FullName, StringComparison.OrdinalIgnoreCase);
    }

    public override IEnumerable<FileInfoPairing> PairFiles(IEnumerable<FileInfo> fileInfos)
    {
        var result = new List<FileInfoPairing>();

        var fileInfoArray = fileInfos.ToArray();
        var pairedFileNames = new HashSet<string>();

        foreach (var filePairer in _filePairers)
        {
            var pairings = filePairer.PairFiles(fileInfoArray).ToList();
            result.AddRange(pairings);

            var loopPairedFileNames = pairings
                .SelectMany(x =>
                {
                    var ret = new List<FileInfo> { x.MasterFileInfo };
                    ret.AddRange(x.PairedFileInfos);
                    return ret;
                })
                .Select(f => f.FullName)
                .Distinct();

            foreach (var pairedFileName in loopPairedFileNames)
            {
                pairedFileNames.Add(pairedFileName);
            }

            fileInfoArray = fileInfoArray.Where(x => !pairedFileNames.Contains(x.FullName)).ToArray();
        }

        // These two lines were uncommented 10-Dec-2026
        var unpairedFileNames = fileInfoArray.Where(x => !pairedFileNames.Contains(x.FullName));
        result.AddRange(base.PairFiles(unpairedFileNames));

        return result;
    }

    public override void Dispose()
    {
        foreach (var filePairer in _filePairers)
        {
            filePairer.Dispose();
        }

        base.Dispose();
    }
}