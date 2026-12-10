using System.Collections.Concurrent;
using ImageMagick;

namespace DuplicateFinder.Images.ImageHashes;

internal class ImageMagickGreyErrorImageHashCalculator(
    uint hashRectangleSize)
    : ImageMagickValueErrorImageHashCalculator(hashRectangleSize, HashChannel)
{
    private const HashChannel HashChannel = ImageHashes.HashChannel.Grey;

    public override MagickImage PrepareImage(MagickImage image)
    {
        return PrepareImage(image, ColorSpace.Gray);
    }

    protected override ConcurrentDictionary<HashChannel, byte> GetPixelValues(IPixel<byte> pixel)
    {
        return new ConcurrentDictionary<HashChannel, byte>
        {
            [HashChannel] = GetGrey(pixel)
        };
    }
}