namespace DuplicateFinder.ImageComparers;

internal class ImageMagickFallbackImageComparer(
    ImageMagickImageComparer fastComparer,
    ImageMagickImageComparer slowComparer)
    : IImageComparer
{
    private readonly ImageMagickMeanAbsoluteRgbaImageComparer _fastComparer = (ImageMagickMeanAbsoluteRgbaImageComparer)fastComparer;
    private readonly ImageMagickPerceptualHashRgbImageComparer _slowComparer = (ImageMagickPerceptualHashRgbImageComparer)slowComparer;

    public void Dispose()
    {
        _fastComparer.Dispose();
        _slowComparer.Dispose();
    }

    public async Task<ImageComparisonResult> CompareAsync(string image1FullName, string image2FullName, CancellationToken cancellationToken)
    {
        var fastComparisonResult = await _fastComparer.CompareAsync(image1FullName, image2FullName, cancellationToken);
        if (fastComparisonResult.Type.ImagesMatch())
        {
            return fastComparisonResult;
        }

        var baseName1 = Path.GetFileNameWithoutExtension(image1FullName);
        var baseName2 = Path.GetFileNameWithoutExtension(image2FullName);
        if ((baseName2.Length > 3 && baseName1.Contains(baseName2, StringComparison.OrdinalIgnoreCase)) ||
            (baseName1.Length > 3 && baseName2.Contains(baseName1, StringComparison.OrdinalIgnoreCase)))
        {
            return await _slowComparer.CompareAsync(image1FullName, image2FullName, cancellationToken);
        }

        return fastComparisonResult;
    }
}