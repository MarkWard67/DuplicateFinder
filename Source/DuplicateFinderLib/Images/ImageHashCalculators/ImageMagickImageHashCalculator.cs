using DuplicateFinderLib.Images.ImageHashes;

using ImageMagick;

namespace DuplicateFinderLib.Images.ImageHashCalculators;

internal abstract class ImageMagickImageHashCalculator(bool requiresImageRotation) : IImageMagickImageHashCalculator
{
    public bool RequiresImageRotation { get; } = requiresImageRotation;

    public IImageHashValue Calculate(
        MagickImage image,
        bool imageIsPreprepared)
    {
        var preparedImage = imageIsPreprepared ? image : PrepareImage(image);
        return CalculateImpl(preparedImage);
    }

    protected abstract IImageHashValue CalculateImpl(MagickImage preparedImage);

    public abstract MagickImage PrepareImage(MagickImage image);


}