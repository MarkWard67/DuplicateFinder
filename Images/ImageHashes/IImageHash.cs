namespace DuplicateFinder.Images.ImageHashes;

internal interface IImageHash
{
    object Value { get; }

    double SumSquaredDistance(IImageHash other);

    double MeanSquaredDistance(IImageHash other);
}