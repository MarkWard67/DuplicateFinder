using DuplicateFinder.Caches;
using DuplicateFinder.Images.ImageHashes;
using ImageMagick;

namespace DuplicateFinder.Images.ImageComparers;

internal class ImageMagickCustomPerceptualHashImageComparer(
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

    private static MagickGeometry CreateScaleGeometry(MagickImage image)
    {
        uint width = 16;
        uint height = 16;

        if (image.Width == image.Height)
        {
        }
        else if (image.Width > image.Height)
        {
            width = (uint)Math.Ceiling((double)image.Width / image.Height * 16);
        }
        else
        {
            height = (uint)Math.Ceiling((double)image.Height / image.Width * 16);
        }

        return new MagickGeometry(width, height)
        {
            FillArea = true,
            IgnoreAspectRatio = false
        };
    }

    protected override Task<MagickImage> CreateImageAsync(string imageFullName)
    {
        var image = new MagickImage(imageFullName);
        image = imageHashCalculator.PrepareImage(image);
        return Task.FromResult(image);



        //////////var magickImage = (MagickImage)new MagickImage(imageFullName).Clone();
        //////////magickImage.ColorSpace = ColorSpace.Gray;

        //////////var geometry = CreateScaleGeometry(magickImage);
        //////////magickImage.Scale(geometry);
        //////////return Task.FromResult(magickImage);
    }

    protected override double CalculateDistortion(MagickImage image1, MagickImage image2, ErrorMetric errorMetric)
    {
        if (errorMetric != ErrorMetric.Undefined)
        {
            return base.CalculateDistortion(image1, image2, errorMetric);
        }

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