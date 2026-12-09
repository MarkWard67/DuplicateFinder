using System.Diagnostics;
using DuplicateFinder.Files.FileExcluders;
using DuplicateFinder.Files.FileIncluders;
using DuplicateFinder.Folders.FolderFinders;
using ImageMagick;

namespace DuplicateFinder.Files.FileFinders;

internal class CroppableImageFileFinder(
    IFolderFinder folderFinder,
    IFileIncluder fileIncluder,
    IFileExcluder? fileExcluder = null)
    : IFileFinder
{
    public FileInfo[] FindFiles()
    {
        var folders = folderFinder.FindFolders();

        var fileInfos = folders
            .SelectMany(dir => dir.EnumerateFiles(
                "*",
                new EnumerationOptions { RecurseSubdirectories = false }))
            .Where(f => !f.Attributes.HasFlag(FileAttributes.Directory)
                        && fileIncluder.IncludeFile(f)
                        && (fileExcluder == null || !fileExcluder.ExcludeFile(f)))
            .OrderBy(x => x.FullName)
            .ToArray();

        fileInfos = fileInfos.Where(x => x.DirectoryName?.EndsWith("Photos") == true).ToArray();

        var croppableFileInfos = fileInfos
            .AsParallel()
            .WithDegreeOfParallelism(1) //Environment.ProcessorCount)
            .Select(x => new { FileInfo = x, Image = CreateImage(x.FullName) })
            .Where(x => x.Image != null)
            .Select(x =>
            {
                var isCroppable = TryGetCropGeometry(x.Image!, out _);
                return new { x.FileInfo, isCroppable };
            })
            .Where(x => x.isCroppable)
            .Select(x => x.FileInfo)
            .ToArray();

        return croppableFileInfos;
    }

    private static MagickImage? CreateImage(string imageFullName)
    {
        try
        {
            var magickImage = new MagickImage(imageFullName);
            magickImage.ColorSpace = ColorSpace.RGB;
            return magickImage;
        }
        catch (MagickErrorException)
        {
            return null;
        }
    }


    private static bool TryGetCropGeometry(MagickImage image, out MagickGeometry? cropGeometry)
    {
        Debug.Assert(image.FileName != "Deliberate_Croppable.jpg");
        var white = new MagickColor(255, 255, 255);
        var colorFuzz = new Percentage(10);
        var pixels = image.GetPixels();

        var xyWhiteness = (
                from y in Enumerable.Range(0, (int)image.Height)
                from x in Enumerable.Range(0, (int)image.Width)
                select new
                {
                    x,
                    y,
                    isWhite = pixels.GetPixel(x, y).ToColor()?.FuzzyEquals(white, colorFuzz) == true
                })
            .ToList();

        var whiteColumns = xyWhiteness
            .GroupBy(p => p.x)
            .Select(g =>
            {
                var yIsAllWhite = g.All(y => y.isWhite);
                (int, int)? yIsBlackBetween;
                if (yIsAllWhite)
                {
                    yIsBlackBetween = null;
                }
                else
                {
                    var blackRows = g
                        .Where(y => !y.isWhite)
                        .Select(p => p.y)
                        .Order()
                        .ToList();
                    yIsBlackBetween = (blackRows.First(), blackRows.Last());
                }

                return new
                {
                    x = g.Key,
                    yIsAllWhite,
                    yIsBlackBetween
                };
            })
            .Where(c => c.yIsAllWhite)
            .Select(c => c.x)
            .ToHashSet();

        if (whiteColumns.Count == 0)
        {
            cropGeometry = null;
            return false;
        }

        var rowFacts = xyWhiteness
            .GroupBy(p => p.y)
            .Select(g =>
            {
                var xIsAllWhite = g.All(x => x.isWhite);
                (int, int)? xIsBlackBetween;
                if (xIsAllWhite)
                {
                    xIsBlackBetween = null;
                }
                else
                {
                    var blackColumns = g
                        .Where(x => !x.isWhite)
                        .Select(p => p.x)
                        .Order()
                        .ToList();
                    xIsBlackBetween = (blackColumns.First(), blackColumns.Last());
                }

                return new
                {
                    y = g.Key,
                    xIsAllWhite,
                    xIsBlackBetween
                };
            })
            .ToList();

        var whiteRows = rowFacts
            .Where(r => r.xIsAllWhite)
            .Select(r => r.y)
            .ToHashSet();

        if (whiteRows.Count == 0)
        {
            cropGeometry = null;
            return false;
        }

        var mixedRows = rowFacts
            .Where(r => !r.xIsAllWhite)
            .ToDictionary(
                r => r.y,
                r => r.xIsBlackBetween!);

        var mixedRowNumbers = mixedRows.Keys.Order().ToList();

        (int x, int y)? topLeft = null;
        (int x, int y)? bottomRight = null;
        foreach (var y in mixedRowNumbers)
        {
            var mixedRow = mixedRows[y];
            if (mixedRow == null)
            {
                // shouldn't happen
                continue;
            }

            for (var x = mixedRow.Value.Item1; x <= mixedRow.Value.Item2; x++)
            {
                topLeft ??= (x, y);
                bottomRight = (x, y);
            }
        }

        if (topLeft == null || bottomRight == null)
        {
            // Shouldn't happen
            cropGeometry = null;
            return false;
        }

        var size = (Width: 1 + bottomRight.Value.x - topLeft.Value.x,
            Height: 1 + bottomRight.Value.y - topLeft.Value.y);
        cropGeometry = new MagickGeometry(topLeft.Value.x, topLeft.Value.y, (uint)size.Width, (uint)size.Height);
        return true;
    }
}