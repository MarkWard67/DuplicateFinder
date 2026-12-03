using System.Collections.Concurrent;
using DuplicateFinder.Caches;
using ImageMagick;

namespace DuplicateFinder.ImageComparers;

internal class ImageMagickCustomPerceptualHashImageComparer(
    double maxDistortionSameFileName,
    double maxDistortionDifferentFileNames,
    ICache<string, MagickImage> cache)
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
        var magickImage = (MagickImage)new MagickImage(imageFullName).Clone();
        magickImage.ColorSpace = ColorSpace.Gray;

        var geometry = CreateScaleGeometry(magickImage);
        magickImage.Scale(geometry);
        return Task.FromResult(magickImage);
    }

    protected override double CalculateDistortion(MagickImage image1, MagickImage image2, ErrorMetric errorMetric)
    {
        if (errorMetric != ErrorMetric.Undefined)
        {
            return base.CalculateDistortion(image1, image2, errorMetric);
        }

        var perceptualHashTask1 = _cache.GetOrCreateAsync(
            image1.FileName!,
            _ => Task.FromResult(CalculatePerceptualHash(image1)),
            CancellationToken.None);

        var perceptualHashTask2 = _cache.GetOrCreateAsync(
            image2.FileName!,
            _ => Task.FromResult(CalculatePerceptualHash(image2)),
            CancellationToken.None);

        Task.WaitAll(perceptualHashTask1, perceptualHashTask2);

        try
        {
            var distortion = SumSquaredDistance(perceptualHashTask1.Result, perceptualHashTask2.Result) / 256.0;
            return distortion;
        }
        catch (Exception)
        {
            // Temporary: lose this once the invalid color space issue is diagnosed
            return 1;
        }
    }

    private static int SumSquaredDistance(byte[][] hashes1, byte[][] hashes2)
    {
        //////////var best = int.MaxValue;

        return (
                from hash1 in hashes1
                from hash2 in hashes2
                select (hash1, hash2)
            ).AsParallel()
            .Select(x =>
            {
                var (hash1, hash2) = x;
                return SumSquaredDistance(hash1, hash2);
            })
            .TakeWhile(x => x != 0)
            .DefaultIfEmpty(0)
            .Min();

        //////////foreach (var hash1 in hashes1)
        //////////{
        //////////    foreach (var hash2 in hashes2)
        //////////    {
        //////////        var distance = SumSquaredDistance(hash1, hash2);
        //////////        if (distance == 0)
        //////////        {
        //////////            return 0;
        //////////        }

        //////////        if (distance < best)
        //////////        {
        //////////            best = distance;
        //////////        }
        //////////    }
        //////////}

        //////////return best;
    }


    private static int SumSquaredDistance(byte[] hash1, byte[] hash2)
    {
        return Enumerable.Range(0, 256)
            .Select(x => hash1[x] - hash2[x])
            .Select(x => x * x)
            .Sum();
    }

    private static byte[][] CalculatePerceptualHash(MagickImage image)
    {
        var pixels = image.GetPixels();

        // Get pixel is slow, so do that once and record the values required for the hash
        var luminanceValues = new ConcurrentDictionary<(int x, int y), byte>();
        for (var y = 0; y < image.Height; y++)
        {
            for (var x = 0; x < image.Width; x++)
            {
                var colour = pixels.GetPixel(x, y).ToColor();
                var channels = new[] { colour!.R, colour.G, colour.B }
                    .Order()
                    .ToArray();
                var max = channels[2];
                var min = channels[0];
                luminanceValues.TryAdd((x, y), (byte)((max + min) / 2));
            }
        }

        var origins = (
                from y in Enumerable.Range(0, (int)image.Height - 15)
                from x in Enumerable.Range(0, (int)image.Width - 15)
                select (x, y))
            .ToList();

        return origins
            .AsParallel()
            .WithDegreeOfParallelism(Environment.ProcessorCount)
            .Select(t => CalculatePerceptualHash(luminanceValues, t))
            .ToArray();

        //////////var hashes = new List<byte[]>();
        //////////for (var y = 0; y < image.Height - 15; y++)
        //////////{
        //////////    for (var x = 0; x < image.Width - 15; x++)
        //////////    {
        //////////        var origin = (x, y);
        //////////        var hash = CalculatePerceptualHash(luminanceValues, origin);
        //////////        hashes.Add(hash);
        //////////    }
        //////////}

        //////////return hashes.ToArray();
    }

    private static byte[] CalculatePerceptualHash(
        ConcurrentDictionary<(int x, int y), byte> luminanceValues,
        (int x, int y) origin)
    {
        var hashLuminanceValues = (
                from y in Enumerable.Range(origin.y, 16)
                from x in Enumerable.Range(origin.x, 16)
                select luminanceValues[(x, y)])
            .ToList();

        var medianLuminance = hashLuminanceValues.OrderBy(l => l).ElementAt(hashLuminanceValues.Count / 2);
        return hashLuminanceValues.Select(l => l >= medianLuminance ? (byte)1 : (byte)0).ToArray();
    }

    protected override async Task<bool> CanCompareAsync(
        string image1FullName,
        string image2FullName,
        CancellationToken cancellationToken)
    {
        return await Task.FromResult(FileNamesAreNested(image1FullName, image2FullName));
    }

    private class PerceptualHashCache()
        : Cache<string, byte[][]>(new SemaphoreSlimCache<string>());
}