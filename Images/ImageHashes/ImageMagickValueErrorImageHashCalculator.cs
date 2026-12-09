using ImageMagick;

namespace DuplicateFinder.Images.ImageHashes;

internal abstract class ImageMagickValueErrorImageHashCalculator(
    uint hashRectangleSize,
    params IEnumerable<HashChannel> channels)
    : ImageMagickImageHashCalculator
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

        var hashes = new Dictionary<HashChannel, byte[][]>();
        foreach (var channel in _channels)
        {
            var channelHashes = origins.AsParallel().WithDegreeOfParallelism(1).Select(o => Calculate(pixelValues, o, channel)).ToArray();
            hashes.Add(channel, channelHashes);
        }

        return new DictionaryOfByteArrayImageHashValue<HashChannel>(hashes);
    }

    private byte[] Calculate(
        Dictionary<(int x, int y), Dictionary<HashChannel, byte>> pixelChannelValues,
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

    private Dictionary<(int x, int y), Dictionary<HashChannel, byte>> GetPixelValues(MagickImage preparedImage)
    {
        var pixelCollection = preparedImage.GetPixels();

        var result = new Dictionary<(int x, int y), Dictionary<HashChannel, byte>>();
        for (var y = 0; y < preparedImage.Height; y++)
        {
            for (var x = 0; x < preparedImage.Width; x++)
            {
                if (!result.TryGetValue((x, y), out var imageChannelValues))
                {
                    imageChannelValues = new Dictionary<HashChannel, byte>();
                    result.Add((x, y), imageChannelValues);
                }

                var pixel = pixelCollection.GetPixel(x, y);
                var pixelChannelValues = GetPixelValues(pixel);

                if (_channels.Any(c => !pixelChannelValues.ContainsKey(c)))
                {
                    throw new InvalidOperationException($"Pixel ({x}, {y}) is missing values for one or more channels");
                }

                foreach (var channel in _channels)
                {
                    imageChannelValues.Add(channel, pixelChannelValues[channel]);
                }
            }
        }

        return result;
    }

    protected virtual Dictionary<HashChannel, byte> GetPixelValues(IPixel<byte> pixel)
    {
        var lazyColour = new Lazy<IMagickColor<byte>?>(pixel.ToColor);

        var result = new Dictionary<HashChannel, byte>();
        foreach (var channel in _channels)
        {
            if (channel == HashChannel.Red)
            {
                result.Add(channel, GetRed(GetColour()));
            }
            else if (channel == HashChannel.Green)
            {
                result.Add(channel, GetGreen(GetColour()));
            }
            else if (channel == HashChannel.Blue)
            {
                result.Add(channel, GetBlue(GetColour()));
            }
            else if (channel == HashChannel.Grey)
            {
                result.Add(channel, GetGrey(GetColour()));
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