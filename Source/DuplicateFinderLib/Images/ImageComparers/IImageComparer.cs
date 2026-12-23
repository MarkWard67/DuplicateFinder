using DuplicateFinderLib.Images.ImageComparison;

namespace DuplicateFinderLib.Images.ImageComparers;

public interface IImageComparer : IDisposable
{
    Task<ImageComparisonResult> CompareImagesAsync(FileInfo fileInfo1, FileInfo fileInfo2, CancellationToken cancellationToken);
}