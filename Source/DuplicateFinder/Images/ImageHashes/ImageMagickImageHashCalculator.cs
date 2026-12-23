using ImageMagick;

namespace DuplicateFinder.Images.ImageHashes;

internal abstract class ImageMagickImageHashCalculator : IImageMagickImageHashCalculator
{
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