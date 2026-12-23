using DuplicateFinderLib.Images.ImageHashes;

using ImageMagick;

namespace DuplicateFinderLib.Images.ImageHashCalculators;

public interface IImageMagickImageHashCalculator
{
    IImageHashValue Calculate(MagickImage image, bool imageIsPreprepared);
    MagickImage PrepareImage(MagickImage image);

    bool RequiresImageRotation { get; }
}