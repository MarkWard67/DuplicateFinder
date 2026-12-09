using ImageMagick;

namespace DuplicateFinder.Images.ImageHashes;

internal class ImageMagickColourAndLuminanceErrorImageHashCalculator(uint hashRectangleSize)
    : ImageMagickValueErrorImageHashCalculator(
        hashRectangleSize,
        HashChannel.Red,
        HashChannel.Green,
        HashChannel.Blue,
        HashChannel.Grey)
{
    public override MagickImage PrepareImage(MagickImage image)
    {
        return PrepareImage(image, ColorSpace.sRGB);
    }
}