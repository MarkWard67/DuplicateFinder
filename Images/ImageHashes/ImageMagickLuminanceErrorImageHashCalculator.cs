using ImageMagick;

namespace DuplicateFinder.Images.ImageHashes;

internal class ImageMagickLuminanceErrorImageHashCalculator(
    uint hashRectangleSize)
    : ImageMagickValueErrorImageHashCalculator(hashRectangleSize, HashChannel.Grey)
{
    public override MagickImage PrepareImage(MagickImage image)
    {
        return PrepareImage(image, ColorSpace.Gray);
    }

    protected override Dictionary<HashChannel, byte> GetPixelValues(IPixel<byte> pixel)
    {
        return new Dictionary<HashChannel, byte>()
        {
            {
                HashChannel.Grey,
                GetGrey(pixel)
            }
        };
    }
}