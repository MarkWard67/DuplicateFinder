using ImageMagick;

namespace DuplicateFinder.Images.ImageHashes;

internal interface IImageMagickImageHashCalculator
{
    IImageHashValue Calculate(MagickImage image, bool imageIsPreprepared);
    MagickImage PrepareImage(MagickImage image);
}