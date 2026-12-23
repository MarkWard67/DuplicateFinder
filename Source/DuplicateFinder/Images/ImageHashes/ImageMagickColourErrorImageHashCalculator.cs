using ImageMagick;

namespace DuplicateFinder.Images.ImageHashes;

internal class ImageMagickColourErrorImageHashCalculator(uint hashRectangleSize)
    : ImageMagickValueErrorImageHashCalculator(
        hashRectangleSize,
        HashChannel.Red,
        HashChannel.Green,
        HashChannel.Blue)
{
    public override MagickImage PrepareImage(MagickImage image)
    {
        return PrepareImage(image, ColorSpace.sRGB);
    }
}