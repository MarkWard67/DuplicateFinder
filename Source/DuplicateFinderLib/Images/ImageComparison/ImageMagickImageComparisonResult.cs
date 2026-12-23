using ImageMagick;

namespace DuplicateFinderLib.Images.ImageComparison;

internal record ImageMagickImageComparisonResult : ImageComparisonResult
{
   public required ErrorMetric ErrorMetric { get; init; }
    public required Channels Channels { get; init; }
    public required double Distortion { get; init; }

    public required Percentage ColorFuzz { get; init; }

    public override string ToCsv()
    {
        return $"{base.ToCsv()},\"{ErrorMetric}\",\"{Channels}\",\"{Distortion:0.0000}\",\"{ColorFuzz}\"";
    }
}