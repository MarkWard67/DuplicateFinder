namespace DuplicateFinderLib.Images.ImageHashes;

internal abstract class ImageHashValue<T>(T value) : IImageHashValue where T : notnull
{
    public T TypedValue { get; } = value;
    public object Value { get; } = value;

    public double SumSquaredDistance(IImageHashValue other)
    {
        return other.Value is T typedHash
            ? SumSquaredDistance(typedHash)
            : throw new ArgumentException("Incompatible hash type");
    }

    public double MeanSquaredDistance(IImageHashValue other)
    {
        return other.Value is T typedHash
            ? MeanSquaredDistance(typedHash)
            : throw new ArgumentException("Incompatible hash type");
    }

    public abstract double SumSquaredDistance(T other);

    public abstract double MeanSquaredDistance(T other);
}