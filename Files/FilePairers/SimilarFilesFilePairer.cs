namespace DuplicateFinder.Files.FilePairers;

internal class SimilarFilesFilePairer : FilePairer
{
    private readonly IFilePairer[] _filePairers;

    public SimilarFilesFilePairer()
    {
        _filePairers =
        [
            new FileNameFilePairer(),
            new FilePartialNameFilePairer()
        ];
    }

    public SimilarFilesFilePairer(string redundantFilesFolderPath)
        : base(redundantFilesFolderPath)
    {
        _filePairers =
        [
            new FileNameFilePairer(redundantFilesFolderPath),
            new FilePartialNameFilePairer(redundantFilesFolderPath)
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
        var fileNamesToIgnore = new HashSet<string>();

        foreach (var filePairer in _filePairers)
        {
            var pairings = filePairer.PairFiles(fileInfoArray).ToList();
            result.AddRange(pairings);

            var pairedFileNames = pairings
                .SelectMany(x =>
                {
                    var ret = new List<FileInfo> { x.MasterFileInfo };
                    ret.AddRange(x.PairedFileInfos);
                    return ret;
                })
                .Select(f => f.FullName)
                .Distinct();

            foreach (var pairedFileName in pairedFileNames)
            {
                fileNamesToIgnore.Add(pairedFileName);
            }

            fileInfoArray = fileInfoArray.Where(x => !fileNamesToIgnore.Contains(x.FullName)).ToArray();
        }

        result.AddRange(base.PairFiles(fileInfoArray));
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