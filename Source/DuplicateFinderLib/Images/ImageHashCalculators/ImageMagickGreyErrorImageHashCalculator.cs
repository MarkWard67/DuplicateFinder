using System.Collections.Concurrent;

using DuplicateFinderLib.Images.ImageHashes;

using ImageMagick;

namespace DuplicateFinderLib.Images.ImageHashCalculators;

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