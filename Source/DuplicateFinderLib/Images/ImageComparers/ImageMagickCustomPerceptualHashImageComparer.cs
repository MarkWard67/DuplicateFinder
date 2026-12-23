using DuplicateFinderLib.Caching;
using DuplicateFinderLib.Images.ImageHashCalculators;
using DuplicateFinderLib.Images.ImageHashes;
using ImageMagick;

namespace DuplicateFinderLib.Images.ImageComparers;

public class ImageMagickCustomPerceptualHashImageComparer(
    double maxDistortionSameFileName,
    double maxDistortionDifferentFileNames,
    ICache<string, MagickImage> cache,
    IImageMagickImageHashCalculator imageHashCalculator)
    : ImageMagickImageComparer(
        maxDistortionSameFileName,
        maxDistortionDifferentFileNames,
        cache,
        ErrorMetric.Undefined,
        Channels.Gray)
{
    private readonly PerceptualHashCache _cache = new();

    protected override void DecorateImage(MagickImage image)
    {
        // No decoration necessary
    }

    protected override (MagickImage, MagickImage) Scale(MagickImage image1, MagickImage image2)
    {
        return (image1, image2);
    }

    protected override Task<MagickImage> CreateImageAsync(string imageFullName)
    {
        var image = new MagickImage(imageFullName);
        image = imageHashCalculator.PrepareImage(image);
        return Task.FromResult(image);
    }

    protected override List<int> GetRotationAngles(MagickImage image1, MagickImage image2)
    {
        return imageHashCalculator.RequiresImageRotation
            ? base.GetRotationAngles(image1, image2)
            : [0];
    }

    protected override double CalculateDistortion(MagickImage image1, MagickImage image2, ErrorMetric _)
    {
        var perceptualHashTask1 = _cache.GetOrCreateAsync(
            image1.FileName!,
            _ => Task.FromResult(imageHashCalculator.Calculate(image1, image1.FileName == null)),
            CancellationToken.None);

        var perceptualHashTask2 = _cache.GetOrCreateAsync(
            image2.FileName!,
            _ => Task.FromResult(imageHashCalculator.Calculate(image2, image2.FileName == null)),
            CancellationToken.None);

        Task.WaitAll(perceptualHashTask1, perceptualHashTask2);

        try
        {
            return perceptualHashTask1.Result.MeanSquaredDistance(perceptualHashTask2.Result);
        }
        catch (Exception)
        {
            // Temporary: lose this once the invalid color space issue is diagnosed
            return 1;
        }
    }

    protected override async Task<bool> CanCompareAsync(
        string image1FullName,
        string image2FullName,
        CancellationToken cancellationToken)
    {
        return await Task.FromResult(FileNamesAreNested(image1FullName, image2FullName));
    }

    private class PerceptualHashCache()
        : Cache<string, IImageHashValue>(new SemaphoreSlimCache<string>());
}