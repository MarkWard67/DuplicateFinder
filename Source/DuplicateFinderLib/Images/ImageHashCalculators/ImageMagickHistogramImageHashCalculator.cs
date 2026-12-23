using DuplicateFinderLib.Images.ImageHashes;

using ImageMagick;

namespace DuplicateFinderLib.Images.ImageHashCalculators;

public class ImageMagickHistogramImageHashCalculator
    : IImageMagickImageHashCalculator
{
    public IImageHashValue Calculate(MagickImage image, bool imageIsPreprepared)
    {
        var preparedImage = imageIsPreprepared ? image : PrepareImage(image);
        var pixels = preparedImage.GetPixels();

        var whiteRegions = preparedImage.GetWhiteRegions(pixels);

        var histogram = new Histogram();
        for (var y = 0; y < preparedImage.Height; y++)
        {
            for (var x = 0; x < preparedImage.Width; x++)
            {
                if (whiteRegions.Contains((x, y)))
                {
                    continue;
                }

                var pixel = pixels.GetPixel(x, y);
                var intensity = pixel.GetChannel(0);
                histogram.Add(intensity);
            }
        }

        return new HistogramImageHashValue(histogram);
    }

    public MagickImage PrepareImage(MagickImage image)
    {
        var preparedImage = (MagickImage)image.Clone();
        preparedImage.ColorSpace = ColorSpace.Gray;

        var pixelCount = preparedImage.Width * preparedImage.Height;
        if (pixelCount <= 10_000)
        {
            return preparedImage;
        }

        var scalePercentage = 100 * Math.Sqrt(10_000.0 / pixelCount);
        preparedImage.Scale(new Percentage(scalePercentage));

        return preparedImage;
    }

    public bool RequiresImageRotation => false;
}