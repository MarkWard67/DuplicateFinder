namespace DuplicateFinder.Images.ImageComparers;

internal class ImageMagickFallbackImageComparer(IEnumerable<ImageMagickImageComparer> imageComparers)
    : IImageComparer
{
    public void Dispose()
    {
        foreach (var comparer in imageComparers)
        {
            comparer.Dispose();
        }
    }

    public async Task<ImageComparisonResult> CompareAsync(string image1FullName, string image2FullName, CancellationToken cancellationToken)
    {
        foreach (var imageComparer in imageComparers)
        {
            var comparisonResult = await imageComparer.CompareAsync(
                image1FullName,
                image2FullName,
                cancellationToken);

            if (comparisonResult.Type.ImagesMatch())
            {
                return comparisonResult;
            }
        }

        return new ImageComparisonResult { Type = ImageComparisonResultType.NoMatch };
    }
}