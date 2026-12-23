namespace DuplicateFinder.Images.ImageHashes;

internal interface IImageHashValue
{
    object Value { get; }

    double SumSquaredDistance(IImageHashValue other);

    double MeanSquaredDistance(IImageHashValue other);
}