namespace DuplicateFinder.Images.ImageHashes;

internal abstract class ImageHash<T>(T value) : IImageHash where T : notnull
{
    public T TypedValue { get; } = value;
    public object Value { get; } = value;

    public double SumSquaredDistance(IImageHash other)
    {
        return other.Value is T typedHash
            ? SumSquaredDistance(typedHash)
            : throw new ArgumentException("Invalid hash type");
    }

    public double MeanSquaredDistance(IImageHash other)
    {
        return other.Value is T typedHash
            ? MeanSquaredDistance(typedHash)
            : throw new ArgumentException("Invalid hash type");
    }

    public abstract double SumSquaredDistance(T other);

    public abstract double MeanSquaredDistance(T other);
}