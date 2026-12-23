namespace DuplicateFinderLib.Images.ImageHashes;

public interface IImageHashValue
{
    object Value { get; }

    double SumSquaredDistance(IImageHashValue other);

    double MeanSquaredDistance(IImageHashValue other);
}