using ImageMagick;

namespace DuplicateFinder.Images.ImageHashes;

internal abstract class ImageMagickValueErrorImageHash(uint hashRectangleSize)
    : ImageMagickImageHash<byte[][]>
{
    protected override MagickImage PrepareImage(MagickImage image)
    {
        var clonedImage = image.Clone() as MagickImage;
        clonedImage!.ColorSpace = ColorSpace.Gray;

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

    protected virtual byte GetPixelValue(IPixel<byte> pixel)
    {
        var colour = pixel.ToColor();
        return colour!.R; // Color space is Grey, so all channels are the same. Just return the red channel (arbitrary).
    }

    protected sealed override IImageHash CalculateImpl(MagickImage preparedImage)
    {
        var luminanceValues = GetPixelValues(preparedImage);

        var origins = (
                from y in Enumerable.Range(0, (int)(preparedImage.Height + 1 - hashRectangleSize))
                from x in Enumerable.Range(0, (int)(preparedImage.Width + 1 - hashRectangleSize))
                select (x, y))
            .ToList();

        var byteArray = origins
            .AsParallel()
            .WithDegreeOfParallelism(1) //Environment.ProcessorCount)
            .Select(t => Calculate(luminanceValues, t))
            .ToArray();

        return new ByteArrayImageHash(byteArray);
    }

    private Dictionary<(int x, int y), byte> GetPixelValues(MagickImage preparedImage)
    {
        var pixels = preparedImage.GetPixels();

        // Get pixel is slow, so do that once and record the values required for the hash
        var pixelValues = new Dictionary<(int x, int y), byte>();

        for (var y = 0; y < preparedImage.Height; y++)
        {
            for (var x = 0; x < preparedImage.Width; x++)
            {
                pixelValues.Add((x, y), GetPixelValue(pixels.GetPixel(x, y)));
            }
        }

        return pixelValues;
    }

    private byte[] Calculate(
        Dictionary<(int x, int y), byte> pixelValues,
        (int x, int y) origin)
    {
        var hashLuminanceValues = (
                from y in Enumerable.Range(origin.y, (int)hashRectangleSize)
                from x in Enumerable.Range(origin.x, (int)hashRectangleSize)
                select pixelValues[(x, y)])
            .ToList();

        var midValue = GetPixelValuesMidValue(hashLuminanceValues);
        return hashLuminanceValues.Select(l => l >= midValue ? (byte)1 : (byte)0).ToArray();
    }

    protected virtual byte GetPixelValuesMidValue(List<byte> pixelValues)
    {
        return pixelValues.OrderBy(l => l).ElementAt(pixelValues.Count / 2);
    }

    public override double SumSquaredDistance(byte[][] hash1, byte[][] hash2)
    {
        if (hash1.Length != hash2.Length)
        {
            throw new ArgumentException("Incompatible image hash lengths");
        }

        return (
                from b1 in hash1
                from b2 in hash2
                select (b1, b2)
            )
            .AsParallel()
            .WithDegreeOfParallelism(1) //Environment.ProcessorCount)
            .Select(x =>
            {
                var (b1, b2) = x;
                return SumSquaredDistance(b1, b2);
            })
            .TakeWhile(x => x != 0)
            .DefaultIfEmpty((int)(hashRectangleSize * hashRectangleSize))
            .Min();
    }

    private int SumSquaredDistance(byte[] hash1, byte[] hash2)
    {
        if (hash1.Length != hash2.Length)
        {
            throw new ArgumentException("Incompatible image hash lengths");
        }

        return Enumerable.Range(0, (int)(hashRectangleSize * hashRectangleSize))
            .Select(x => hash1[x] - hash2[x])
            .Select(x => x * x)
            .Sum();
    }

    public override double MeanSquaredDistance(byte[][] hash1, byte[][] hash2)
    {
        return SumSquaredDistance(hash1, hash2) / (hashRectangleSize * hashRectangleSize);
    }
}