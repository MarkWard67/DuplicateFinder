namespace DuplicateFinderLib.Images.ImageHashes;

internal class HistogramImageHashValue(Histogram value)
    : ImageHashValue<Histogram>(value)
{
    private readonly Histogram _value = value;

    public override double SumSquaredDistance(Histogram other)
    {
        return 1 - Math.Abs(Histogram.Correlation(_value, other));
    }

    public override double MeanSquaredDistance(Histogram other)
    {
        return SumSquaredDistance(other);
    }
}