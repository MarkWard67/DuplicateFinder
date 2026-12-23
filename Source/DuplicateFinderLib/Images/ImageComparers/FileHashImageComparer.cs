using DuplicateFinderLib.Files.FileHashers;
using DuplicateFinderLib.Images.ImageComparison;
using static System.GC;

namespace DuplicateFinderLib.Images.ImageComparers;

public class FileHashImageComparer(IFileHasher fileHasher) : IImageComparer
{
    public async Task<ImageComparisonResult> CompareImagesAsync(FileInfo fileInfo1, FileInfo fileInfo2, CancellationToken cancellationToken)
    {
        if (fileInfo1.FullName == fileInfo2.FullName)
        {
            return ImageComparisonResult.FullMatch(fileInfo1.FullName, fileInfo2.FullName);
        }

        if (fileInfo1.Length != fileInfo2.Length)
        {
            return ImageComparisonResult.NoMatch(fileInfo1.FullName, fileInfo2.FullName);
        }

        var fileHash1 = fileHasher.ComputeFileHash(fileInfo1.FullName);
        var fileHash2 = fileHasher.ComputeFileHash(fileInfo2.FullName);
        var result = fileHash1.Equals(fileHash2)
            ? ImageComparisonResult.FullMatch(fileInfo1.FullName, fileInfo2.FullName)
            : ImageComparisonResult.NoMatch(fileInfo1.FullName, fileInfo2.FullName);

        return await Task.FromResult(result);
    }

    public void Dispose()
    {
        Dispose(true);
        SuppressFinalize(this);  // Violates rule
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
            return;
        }

        fileHasher.Dispose();
    }
}