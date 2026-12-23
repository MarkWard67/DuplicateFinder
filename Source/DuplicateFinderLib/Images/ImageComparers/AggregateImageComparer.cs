using DuplicateFinderLib.Images.ImageComparison;
using static System.GC;

namespace DuplicateFinderLib.Images.ImageComparers;

public class AggregateImageComparer(params IEnumerable<IImageComparer> imageComparers)
    : IImageComparer
{
    private readonly IEnumerable<IImageComparer> _imageComparers = imageComparers;

    public async Task<ImageComparisonResult> CompareImagesAsync(FileInfo fileInfo1, FileInfo fileInfo2, CancellationToken cancellationToken)
    {
        foreach (var imageComparer in _imageComparers)
        {
            var result = await imageComparer.CompareImagesAsync(fileInfo1, fileInfo2, cancellationToken);
            if (result.Type.ImagesMatch())
            {
                return result;
            }
        }

        return ImageComparisonResult.NoMatch(fileInfo1.FullName, fileInfo2.FullName);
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

        foreach (var imageComparer in _imageComparers)
        {
            imageComparer.Dispose();
        }
    }
}