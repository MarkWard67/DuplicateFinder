namespace DuplicateFinderLib.Images.ImageHashes;

internal class Histogram
{
    private const uint MaxOrdinal = 255;

    public int ValueCount;

    public int[] Counts { get; } = new int[MaxOrdinal + 1];

    public double[] NormalisedCounts => Counts.Select(c => (double)c / ValueCount).ToArray();

    public void Add(int value)
    {
        if (value < 0 || value > MaxOrdinal)
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "Value must be between 0 and 255.");
        }

        Counts[value]++;
        ValueCount++;
    }

    public static double Correlation(Histogram h1, Histogram h2)
    {
        var c1 = h1.NormalisedCounts;
        var c2 = h2.NormalisedCounts;

        var m1 = c1.Average();
        var m2 = c2.Average();

        double numerator = 0;
        double denominator1 = 0;
        double denominator2 = 0;

        for (var i = 0; i <= MaxOrdinal; i++)
        {
            var v1 = c1[i] - m1;
            var v2 = c2[i] - m2;
            numerator += v1 * v2;
            denominator1 += v1 * v1;
            denominator2 += v2 * v2;
        }

        return numerator / Math.Sqrt(denominator1 * denominator2);
    }
}