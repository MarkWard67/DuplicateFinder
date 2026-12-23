using System.Collections.Concurrent;

using DuplicateFinderLib.Images.ImageHashes;

using ImageMagick;

namespace DuplicateFinderLib.Images.ImageHashCalculators;

internal abstract class ImageMagickValueErrorImageHashCalculator(
    uint hashRectangleSize,
    params IEnumerable<HashChannel> channels)
    : ImageMagickImageHashCalculator(true)
{
    private readonly HashChannel[] _channels = channels.ToArray();

    protected MagickImage PrepareImage(MagickImage image, ColorSpace targetColorSpace)
    {
        var clonedImage = image.Clone() as MagickImage;
        clonedImage!.ColorSpace = targetColorSpace;

        var geometry = CreateScaleGeometry(clonedImage, hashRectangleSize);
        clonedImage.Scale(geometry);
        return clonedImage;
    }

    private static MagickGeometry CreateScaleGeometry(MagickImage image, uint targetSize)
    {
        var width = targetSize;
        var height = targetSize;

        if (image.Width == image.Height)
        {
        }
        else if (image.Width > image.Height)
        {
            width = (uint)Math.Ceiling((double)image.Width / image.Height * targetSize);
        }
        else
        {
            height = (uint)Math.Ceiling((double)image.Height / image.Width * targetSize);
        }

        return new MagickGeometry(width, height)
        {
            FillArea = true,
            IgnoreAspectRatio = false
        };
    }

    protected sealed override IImageHashValue CalculateImpl(MagickImage preparedImage)
    {
        var pixelValues = GetPixelValues(preparedImage);

        var origins = (
                from y in Enumerable.Range(0, (int)(preparedImage.Height + 1 - hashRectangleSize))
                from x in Enumerable.Range(0, (int)(preparedImage.Width + 1 - hashRectangleSize))
                select (x, y))
            .ToList();

        var channelOrigins = 
            from c in _channels
            from o in origins
            select (c, o);

        var hashes = 
            channelOrigins
                .AsParallel()
                .WithDegreeOfParallelism(Globals.DegreeOfParallelism)
                .Select(x =>
                {
                    var (c, o) = x;
                    return new
                    {
                        Channel = c,
                        Hashes = Calculate(pixelValues, o, c)
                    };
                })
                .GroupBy(x => x.Channel)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => x.Hashes).ToArray());

        return CreateFinalHash(hashes);
    }

    protected virtual IImageHashValue CreateFinalHash(Dictionary<HashChannel, byte[][]> hashes)
    {
        if (hashes.Count == 1)
        {
            // Optional, but means less data being thrown around in memory downstream.
            return new ByteArrayImageHashValue(hashes[hashes.Keys.First()]);
        }

        return new DictionaryOfImageHashValue<HashChannel>(hashes);
    }

    private byte[] Calculate(
        ConcurrentDictionary<(int x, int y), ConcurrentDictionary<HashChannel, byte>> pixelChannelValues,
        (int x, int y) origin,
        HashChannel channel)
    {
        var values = new List<byte>();
        for (var y = origin.y; y < origin.y + hashRectangleSize; y++)
        {
            for (var x = origin.x; x < origin.x + hashRectangleSize; x++)
            {
                var pixelValue = pixelChannelValues[(x, y)][channel];
                values.Add(pixelValue);
            }
        }

        var midValue = values.Order().ElementAt(values.Count / 2);
        return values.Select(l => l >= midValue ? (byte)1 : (byte)0).ToArray();
    }

    private ConcurrentDictionary<(int x, int y), ConcurrentDictionary<HashChannel, byte>> GetPixelValues(MagickImage preparedImage)
    {
        var pixelCollection = preparedImage.GetPixels();

        var result = new ConcurrentDictionary<(int x, int y), ConcurrentDictionary<HashChannel, byte>>();
        for (var y = 0; y < preparedImage.Height; y++)
        {
            for (var x = 0; x < preparedImage.Width; x++)
            {
                var point = (x, y);
                var pixel = pixelCollection.GetPixel(x, y);
                var pixelChannelValues = GetPixelValues(pixel);

                if (_channels.Any(c => !pixelChannelValues.ContainsKey(c)))
                {
                    throw new InvalidOperationException($"Pixel ({point}) is missing values for one or more channels");
                }

                result[point] = pixelChannelValues;
            }
        }

        return result;
    }

    protected virtual ConcurrentDictionary<HashChannel, byte> GetPixelValues(IPixel<byte> pixel)
    {
        var lazyColour = new Lazy<IMagickColor<byte>?>(pixel.ToColor);

        var result = new ConcurrentDictionary<HashChannel, byte>();
        foreach (var channel in _channels)
        {
            switch (channel)
            {
                case HashChannel.Red:
                    result[channel] = GetRed(GetColour());
                    break;

                case HashChannel.Green:
                    result[channel] = GetGreen(GetColour());
                    break;

                case HashChannel.Blue:
                    result[channel] = GetBlue(GetColour());
                    break;

                case HashChannel.Grey:
                    result[channel] = GetGrey(GetColour());
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(channel), "Unsupported channel");
            }
        }

        return result;

        IMagickColor<byte> GetColour()
        {
            return lazyColour.Value ?? throw new InvalidOperationException("Pixel colour is null");
        }
    }

    protected static byte GetRed(IPixel<byte> pixel)
    {
        return GetRed(pixel.ToColor());
    }

    private static byte GetRed(IMagickColor<byte>? color)
    {
        return color?.R ?? throw new InvalidOperationException("Pixel colour is null");
    }

    protected static byte GetGreen(IPixel<byte> pixel)
    {
        return GetGreen(pixel.ToColor());
    }

    private static byte GetGreen(IMagickColor<byte>? color)
    {
        return color?.G ?? throw new InvalidOperationException("Pixel colour is null");
    }

    
    protected static byte GetBlue(IPixel<byte> pixel)
    {
        return GetBlue(pixel.ToColor());
    }

    private static byte GetBlue(IMagickColor<byte>? color)
    {
        return color?.B ?? throw new InvalidOperationException("Pixel colour is null");
    }

    protected static byte GetGrey(IPixel<byte> pixel)
    {
        return GetGrey(pixel.ToColor());
    }

    private static byte GetGrey(IMagickColor<byte>? colour)
    {
        if (colour == null)
        {
            throw new InvalidOperationException("Pixel colour is null");
        }

        var colours = new List<byte>
            {
                colour.R,
                colour.G,
                colour.B
            }
            .Order()
            .ToList();

        return (byte)((colours[0] + colours[2]) / 2); // Average of darkest and lightest channels.
    }
}