using ImageMagick;

namespace DuplicateFinder.Images.ImageHashes;

internal interface IImageMagickImageHash
{
    IImageHash Calculate(MagickImage image);
}