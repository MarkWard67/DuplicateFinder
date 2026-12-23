using System.ComponentModel;
using System.Text.RegularExpressions;
using DuplicateFinder;
using DuplicateFinder.FileGroupingReporters;
using DuplicateFinder.Files;
using DuplicateFinder.Files.FileExcluders;
using DuplicateFinder.Files.FileFinders;
using DuplicateFinder.Files.FileGroupers;
using DuplicateFinder.Files.FileHashers;
using DuplicateFinder.Files.FileIncluders;
using DuplicateFinder.Files.FilePairers;
using DuplicateFinder.Folders;
using DuplicateFinder.Folders.FolderExcluders;
using DuplicateFinder.Folders.FolderFinders;
using DuplicateFinder.Images.ImageComparers;
using DuplicateFinder.Images.ImageHashes;
using DuplicateFinder.Reporters;
using DuplicateFinderLib.Files.FileGroups.FileGroupSplitters;
using DuplicateFinderLib.Files.FilePairs.FilePairingFilters;
using DuplicateFinderLib.Images.ImageComparers;
using DuplicateFinderLib.Logging;
using ImageMagick;
using TextCopy;
using DuplicateFinderLib.Pipelines;
using FilePairer = DuplicateFinderLib.Files.FilePairs.FilePairers.FilePairer;
using IImageComparer = DuplicateFinder.Images.ImageComparers.IImageComparer;
using ImageMagickCustomPerceptualHashImageComparer = DuplicateFinder.Images.ImageComparers.ImageMagickCustomPerceptualHashImageComparer;

const string rootFolder = @"G:\";

var pipeline = new SimilarFilesPipeline(
    new DuplicateFinderLib.Files.FileFinders.DefaultFileFinder(
        new DuplicateFinderLib.Folders.FolderFinders.FolderFinder(
            [Path.Combine(rootFolder, @"Other computers\Office PC")],
            "*",
            true),
        new DuplicateFinderLib.Files.FileIncluders.FileExtensionFileIncluder(".jpg", ".png", ".gif", ".dng")),
    new DuplicateFinderLib.Files.FileGroups.FileGroupers.DirectoryNameFileGrouper(),
    new RedundantFoldersFileGroupSplitter(
        Path.Combine(rootFolder, @"Other computers\Office PC\Photos\From Google Photos 20261001"),
        Path.Combine(rootFolder, @"Other computers\Office PC\Photos\__MISCELLANEOUS"),
        Path.Combine(rootFolder, @"Other computers\Office PC\Photos\Friends and Family\Eileen 80"),
        Path.Combine(rootFolder, @"Other computers\Office PC\Photos\Printed"),
        EndsWithAYear()),
    new FilePairer(
        new AnyOfAggregateFilePairingFilter(
        new FileNameFilePairingFilter(),
        new PartialFileNameFilePairingFilter(),
        new DateTakenFilePairingFilter(),
        new FileExtensionFilePairingFilter())),
    new AggregateImageComparer(
        new FileHashImageComparer(new DuplicateFinderLib.Files.FileHashers.CachingSha256FileHasher()),
        new DuplicateFinderLib.Images.ImageComparers.ImageMagickCustomPerceptualHashImageComparer(
            0.2,
            0.1,
            new DuplicateFinderLib.Images.ImageMagickImageCache(),
            new DuplicateFinderLib.Images.ImageHashCalculators.ImageMagickHistogramImageHashCalculator())),
    new ConsoleLogger());

pipeline.Execute();

return 0;

//////////var xx = new ImageMagickGreyErrorImageHashCalculator(16);
//////////var hashl1 = xx.Calculate(
//////////    new MagickImage(@"G:\Other computers\Office PC\Photos\From Google Photos 20261001\2016-02-21 12-19-03.jpg"),
//////////    false);
//////////var hashl2 = xx.Calculate(
//////////    new MagickImage(@"G:\Other computers\Office PC\Photos\From Google Photos 20261001\2016-02-21 12-19-03.AutoEqualised.jpg"),
//////////    false);
//////////var diff1 = hashl1.MeanSquaredDistance(hashl2);

//////////var xxx = new ImageMagickColourErrorImageHashCalculator(16);
//////////var hashcl1 = xxx.Calculate(
//////////    new MagickImage(@"G:\Other computers\Office PC\Photos\From Google Photos 20261001\2016-02-21 12-19-03.jpg"),
//////////    false);
//////////var hashcl2 = xxx.Calculate(
//////////    new MagickImage(@"G:\Other computers\Office PC\Photos\From Google Photos 20261001\2016-02-21 12-19-03.AutoEqualised.jpg"),
//////////    false);
//////////var diff2 = hashcl1.MeanSquaredDistance(hashcl2);


//////////using var img = new MagickImage(@"G:\Other computers\Office PC\Photos\From Google Photos 20261001\2016-02-21 12-19-03.jpg");
//////////img.ColorSpace = ColorSpace.Grey;
//////////img.Scale(new MagickGeometry(16, 25) { FillArea = false, IgnoreAspectRatio = false });
//////////img.Write(@"C:\temp\output.jpg");

//////////var comparer = new ImageMagickCustomPerceptualHashImageComparer(
//////////    0.05,
//////////    0.02,
//////////    new ImageMagickImageCache());
//////////var bbb = comparer.CompareAsync(
//////////    @"G:\Other computers\Office PC\Photos\From Google Photos 20261001\2016-02-21 12-19-03.jpg",
//////////    @"c:\temp\2016-02-21 12-19-03.jpg",
//////////    CancellationToken.None);

var commandType = GetCommandType();

var folderFinder = new FolderFinder(
    [Path.Combine(rootFolder, @"Other computers\Office PC")],
    "*",
    true,
    new SpecificFolderExcluder(Path.Combine(rootFolder, @"Other computers\Office PC\Photos\From Google Photos 20261001"))); // temporary 10-Dec-2026
var fileIncluder = new FileExtensionFileIncluder(".jpg", ".png", ".gif", ".dng");
var fileExcluder = new FileNameFileExcluder(
    "Report.jpg",
    "Report 1.jpg",
    "Castlerigg.JPG",
    "castlerigg panorama.JPG",
    "Castlerigg Stones.jpg");

using var filePairer = new SimilarFilesFilePairer();

//    using var filePairer = new SimilarFilesFilePairer(
//    Path.Combine(rootFolder, @"Other computers\Office PC\Photos\From Google Photos 20261001"),
//    Path.Combine(rootFolder, @"Other computers\Office PC\Photos\__MISCELLANEOUS"),
//    Path.Combine(rootFolder, @"Other computers\Office PC\Photos\Friends and Family\Eileen 80"),
//    Path.Combine(rootFolder, @"Other computers\Office PC\Photos\Printed"),
//    EndsWithAYear());

using var cachingSha256FileHasher = new CachingSha256FileHasher();
using var imageCache = new ImageMagickImageCache();
using var imageComparer = new ImageMagickFallbackImageComparer(
[
    new ImageMagickMeanAbsoluteRgbaImageComparer(
        0.05,
        0.02,
        imageCache),
    new ImageMagickCustomPerceptualHashImageComparer(
        0.5,
        0.4,
        new ImageMagickImageCache(), // Separate cache for this comparer as it uses a different color space and scaling
        new ImageMagickHistogramImageHashCalculator()),
    new ImageMagickCustomPerceptualHashImageComparer(
        0.05,
        0.02,
        new ImageMagickImageCache(), // Separate cache for this comparer as it uses a different color space and scaling
        new ImageMagickGreyErrorImageHashCalculator(16)),
    new ImageMagickCustomPerceptualHashImageComparer(
        0.05,
        0.02,
        new ImageMagickImageCache(), // Separate cache for this comparer as it uses a different color space and scaling
        new ImageMagickColourErrorImageHashCalculator(16)) //new ImageMagickColourErrorImageHash(16))) 
]);

//////////var comparison = imageComparer.CompareAsync(
//////////    @"G:\Other computers\Office PC\Photos\From Google Photos 20261001\2016-02-21 12-19-03.jpg",
//////////    @"G:\Other computers\Office PC\Photos\From Google Photos 20261001\2016-02-21 12-19-03.AutoEqualised.jpg",
//////////    CancellationToken.None).GetAwaiter().GetResult();

//////////var xxx = imageComparer.Compare(
//////////@"G:\Other computers\Office PC\Photos\From Google Photos 20261001\2016-02-21 12-19.jpg",
//////////@"G:\Other computers\Office PC\Photos\Places\UK\Salisbury\2016-02-21 12-19.jpg");

IFileGroupingReporter? reporter = null;

try
{
    switch (commandType)
    {
        case CommandType.ExtractZipFiles:
            ExtractZipFiles("takeout-20261008*.zip");
            break;

        case CommandType.FindDuplicatesWithinFolders:
            // Handle finding duplicates in individual folders
            reporter = FindAndReportDuplicatesWithinFolders(folderFinder, fileIncluder, cachingSha256FileHasher, DefaultReporter.Instance);
            break;

        case CommandType.FindSimilarFilesWithinFolders:
            // Handle finding similar files in individual folders
            reporter = FindAndReportSimilarFilesInIndividualFolders(folderFinder, fileIncluder, filePairer, cachingSha256FileHasher, imageComparer, DefaultReporter.Instance);
            break;

        case CommandType.FindDuplicatesAcrossFolders:
            // Handle finding duplicates across folder structures
            reporter = FindAndReportDuplicateAcrossFolders(folderFinder, fileIncluder, cachingSha256FileHasher, DefaultReporter.Instance);
            break;

        case CommandType.FindSimilarFilesAcrossFolders:
            // Handle finding similar files across folder structures
            reporter = FindAndReportSimilarFilesAcrossFolders(folderFinder, fileIncluder, fileExcluder, filePairer, cachingSha256FileHasher, imageComparer, DefaultReporter.Instance);
            break;

        case CommandType.DeleteSimilarFilesWithinSpecificFolders:
            // Delete duplicate files and similar files within specific folders
            // If the files to which they are similar are in a different folder.
            reporter = FindAndReportSimilarFilesAcrossFolders(//new Regex(Regex.Escape(Path.Combine(rootFolder, @"Other computers\Office PC\Photos\Friends and Family\") + @"\d{4}"), RegexOptions.IgnoreCase),
                    //new Regex(Regex.Escape(Path.Combine(rootFolder, @"Other computers\Office PC\Photos\Years\") + @"\d{4}"), RegexOptions.IgnoreCase)),
                    folderFinder,
                    fileIncluder,
                    fileExcluder,
                    filePairer,
                    cachingSha256FileHasher,
                    imageComparer,
                    new EraseFilesReporter(
                        Path.Combine(rootFolder, @"Other computers\Office PC\Photos\From Google Photos 20261001"),
                        Path.Combine(rootFolder, @"Other computers\Office PC\Photos\__MISCELLANEOUS"),
                        Path.Combine(rootFolder, @"Other computers\Office PC\Photos\Friends and Family\Eileen 80"),
                        Path.Combine(rootFolder, @"Other computers\Office PC\Photos\Printed"),
                        EndsWithAYear()));
            break;

        case CommandType.FindCroppableImages:
            // Find croppable images across folders: doesn't really work as colours aren't reported as white. Image colour space?
            reporter = FindAndReportCroppableImagesAcrossFolders(folderFinder, fileIncluder);
            break;


        default:
            throw new ArgumentOutOfRangeException(nameof(commandType));
    }

    reporter?.SubReportAvailable += OnSubReportAvailable;
    reporter?.ProgressUpdate += OnProgressUpdate;

    var report = reporter?.Report();

    if (report == null)
    {
        Console.WriteLine("ERROR! NO REPORT");
        return 1;
    }

    try
    {
        ClipboardService.SetText(report);
    }
    catch (Win32Exception)
    {
        // Computer is asleep
    }

    Console.WriteLine(report);
}
finally
{
    reporter?.Dispose();
}

return 0;

static Regex EndsWithAYear()
{
    return new Regex(@"\d{4}$", RegexOptions.IgnoreCase);
}

static void OnSubReportAvailable(object? sender, SubReportEventArgs e)
{
    var color = Console.ForegroundColor;
    try
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(e.SubReport);
    }
    finally
    {
        Console.ForegroundColor = color;
    }
}

static void OnProgressUpdate(object? sender, string e)
{
    var color = Console.ForegroundColor;
    try
    {
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.Write($"{DateTime.Now:G} ");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(e);
    }
    finally
    {
        Console.ForegroundColor = color;
    }
}

static CommandType GetCommandType()
{
    return CommandType.FindSimilarFilesWithinFolders;
}

static void ExtractZipFiles(string zipFileSpec)
{
    var zipFileExtractor = new ZipFileExtractor(
        rootFolder,
        KnownFolders.GetPath(KnownFolder.Downloads),
        zipFileSpec);
    zipFileExtractor.ProgressChanged += (_, e) => Console.WriteLine(e.Value);
    zipFileExtractor.Extract();
}

static IFileGroupingReporter FindAndReportDuplicatesWithinFolders(
    IFolderFinder folderFinder,
    IFileIncluder fileIncluder,
    IFileHasher fileHasher,
    IReporter reporter)
{
    return new DuplicatesFileGroupingReporter(
        new DefaultFileFinder(
            folderFinder,
            fileIncluder),
        new DirectoryNameFileGrouper(),
        fileHasher,
        reporter);
}

static IFileGroupingReporter FindAndReportSimilarFilesInIndividualFolders(
    IFolderFinder folderFinder,
    IFileIncluder fileIncluder,
    IFilePairer filePairer,
    IFileHasher fileHasher,
    IImageComparer imageComparer,
    IReporter reporter)
{
    return new SimilarFilesFileGroupingReporter(
        new DefaultFileFinder(
            folderFinder,
            fileIncluder),
        new DirectoryNameFileGrouper(),
        fileHasher,
        imageComparer,
        reporter,
        filePairer);
}

static IFileGroupingReporter FindAndReportSimilarFilesAcrossFolders(
    IFolderFinder folderFinder,
    IFileIncluder fileIncluder,
    IFileExcluder fileExcluder,
    IFilePairer filePairer, IFileHasher fileHasher,
    IImageComparer imageComparer,
    IReporter reporter)
{
    return new SimilarFilesFileGroupingReporter(
        new DefaultFileFinder(
            folderFinder,
            fileIncluder,
            fileExcluder),
        NoopFileGrouper.Instance,
        fileHasher,
        imageComparer,
        reporter,
        filePairer);
}

static IFileGroupingReporter FindAndReportDuplicateAcrossFolders(
    IFolderFinder folderFinder,
    IFileIncluder fileIncluder,
    IFileHasher fileHasher,
    IReporter reporter)
{
    return new DuplicatesFileGroupingReporter(
        new DefaultFileFinder(
            folderFinder,
            fileIncluder),
        NoopFileGrouper.Instance,
        fileHasher,
        reporter);
}

static IFileGroupingReporter FindAndReportCroppableImagesAcrossFolders(
    IFolderFinder folderFinder,
    IFileIncluder fileIncluder)
{
    return new FileGroupingReporter(
        new CroppableImageFileFinder(
            folderFinder,
            fileIncluder),
        NoopFileGrouper.Instance,
        DefaultReporter.Instance);
}
