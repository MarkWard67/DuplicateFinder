using ImageMagick;
using System.Threading.Channels;

namespace DuplicateFinder.Images.ImageHashes;

internal class ImageMagickLuminanceErrorImageHash(
    uint hashRectangleSize)
    : ImageMagickValueErrorImageHash(hashRectangleSize)
{
    protected override byte GetPixelValue(IPixel<byte> pixel)
    {
        var colour = pixel.ToColor();
        return colour!.R; // Color space is Grey, so all channels are the same. Just return the red channel (arbitrary).
    }
}