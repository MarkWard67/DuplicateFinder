using DuplicateFinderLib.Files.FileFinders;
using DuplicateFinderLib.Files.FileGroups.FileGroupers;
using DuplicateFinderLib.Files.FileGroups.FileGroupSplitters;
using DuplicateFinderLib.Files.FilePairs.FilePairers;
using DuplicateFinderLib.Images.ImageComparers;
using DuplicateFinderLib.Images.ImageComparison;
using DuplicateFinderLib.Logging;

namespace DuplicateFinderLib.Pipelines;

public class SimilarFilesPipeline(
    IFileFinder fileFinder,
    IFileGrouper fileGrouper,
    IFileGroupSplitter fileGroupSplitter,
    IFilePairer filePairer,
    IImageComparer imageComparer,
    ILogger logger) : IPipeline
{
    public void Execute()
    {
        logger.LogInfo("START");
        var cts = new CancellationTokenSource();

        var files = fileFinder.FindFiles();
        var fileGroups = fileGrouper.GroupFiles(files);

        var filePairIndex = 0;
        var filePairCount = 0;
        foreach (var fileGroup in fileGroups)
        {
            var (loopFeederFiles, otherFiles) = fileGroupSplitter.SplitFileGroup(fileGroup);
            var filePairs = filePairer.PairFiles(loopFeederFiles, otherFiles).ToList();

            foreach (var filePair in filePairs.OrderBy(x => x.MasterFileInfo.FullName))
            {
                var pairedFileInfos = filePair.PairedFilesInfos.ToList();
                foreach (var pairedFileInfo in pairedFileInfos)
                {
                    filePairCount += pairedFileInfos.Count;

                    //////////if (filePairIndex % 1000 == 0)
                    //////////{
                    //////////    logger.LogInfo($"{filePairIndex + 1} of {filePairs.Count} => Comparing {filePair.MasterFileInfo.FullName} with {pairedFileInfo.FullName}");
                    //////////}

                    var comparisonResult = imageComparer.CompareImagesAsync(filePair.MasterFileInfo, pairedFileInfo, cts.Token).GetAwaiter().GetResult();
                    if (comparisonResult.Type.ImagesMatch())
                    {
                        logger.LogWarning(comparisonResult);
                    }

                    filePairIndex++;
                }
            }
        }

        logger.LogInfo("END");
    }
}