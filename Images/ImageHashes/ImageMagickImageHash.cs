using ImageMagick;

namespace DuplicateFinder.Images.ImageHashes;

internal abstract class ImageMagickImageHash<T> : IImageMagickImageHash
    where T : notnull
{
    public IImageHash Calculate(MagickImage image)
    {
        var preparedImage = PrepareImage(image);
        return CalculateImpl(preparedImage);
    }

    public abstract double SumSquaredDistance(T hash1, T hash2);

    public virtual double MeanSquaredDistance(T hash1, T hash2)
    {
        return SumSquaredDistance(hash1, hash2);
    }

    protected abstract IImageHash CalculateImpl(MagickImage preparedImage);

    protected abstract MagickImage PrepareImage(MagickImage image);
}