using ImageMagick;

namespace DuplicateFinder.Images.ImageHashes;

internal class ImageMagickColourErrorImageHash(uint hashRectangleSize)
    : ImageMagickImageHash<Dictionary<Channels, byte[][]>>
{
    private readonly ImageMagickLuminanceErrorImageHash _redHash = new(hashRectangleSize);
    private readonly ImageMagickLuminanceErrorImageHash _greenHash = new(hashRectangleSize);
    private readonly ImageMagickLuminanceErrorImageHash _blueHash = new(hashRectangleSize);

    public override double SumSquaredDistance(Dictionary<Channels, byte[][]> hash1, Dictionary<Channels, byte[][]> hash2)
    {
        var values = new List<double>
        {
            _redHash.SumSquaredDistance(hash1[Channels.Red], hash2[Channels.Red]),
            _greenHash.SumSquaredDistance(hash1[Channels.Green], hash2[Channels.Green]),
            _blueHash.SumSquaredDistance(hash1[Channels.Blue], hash2[Channels.Blue]),
        };

        return values.Min();
    }

    protected override IImageHash CalculateImpl(MagickImage preparedImage)
    {
        var clonedImage = preparedImage.Clone() as MagickImage;
        clonedImage!.ColorSpace = ColorSpace.RGB;

        var channelImages = clonedImage.Separate(Channels.RGB);
        var red = _redHash.Calculate((channelImages[0] as MagickImage)!);
        var green = _greenHash.Calculate((channelImages[1] as MagickImage)!);
        var blue = _blueHash.Calculate((channelImages[2] as MagickImage)!);

        var hashDictionary = new Dictionary<Channels, byte[][]>
        {
            [Channels.Red] = (red.Value as byte[][])!,
            [Channels.Green] = (green.Value as byte[][])!,
            [Channels.Blue] = (blue.Value as byte[][])!
        };

        return new DictionaryOfByteArrayImageHash(hashDictionary);
    }

    protected override MagickImage PrepareImage(MagickImage image)
    {
        return image;
    }
}