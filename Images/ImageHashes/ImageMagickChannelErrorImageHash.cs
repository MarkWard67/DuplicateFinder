//////////using ImageMagick;

//////////namespace DuplicateFinder.Images.ImageHashes;

//////////internal class ImageMagickChannelErrorImageHash(
//////////    uint hashRectangleSize,
//////////    Channels channel)
//////////    : ImageMagickValueErrorImageHash(hashRectangleSize)
//////////{
//////////    protected override byte GetPixelValue(IPixel<byte> pixel)
//////////    {
//////////        var colour = pixel.ToColor();
//////////        return colour!.R; // Gray so all channels are the same. Just return the red channel (arbitrary).
//////////    }

//////////    protected override byte GetPixelValuesMidValue(List<byte> pixelValues)
//////////    {
//////////        return pixelValues.OrderBy(l => l).ElementAt(pixelValues.Count / 2);
//////////    }

//////////    protected override MagickImage PrepareImage(MagickImage image)
//////////    {
//////////        var clonedImage = image.Clone() as MagickImage;
//////////        clonedImage!.ColorSpace = ColorSpace.RGB;

//////////        var channelImage = clonedImage.Separate(channel)[0] as MagickImage;
//////////        return base.PrepareImage(channelImage!);
//////////    }
//////////}