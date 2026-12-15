using DuplicateFinder.Files.FileGroupings;

namespace DuplicateFinder.Files.FileGroupers;

internal class FileNamePrefixFileGrouper : IFileGrouper
{
    // Order these by descending length so that the longest prefix is matched first.
    private static readonly string[] Prefixes =
    [
        "FB_IMG_",
        "DSCF",
        "HNI_",
        "IMG_",
        "IMG-",
        "PXL_"
    ];

    public FileNamePrefixFileGrouper()
    {
    }

    public IEnumerable<IFileInfoGrouping> GroupFiles(
        IEnumerable<FileInfo> fileInfos,
        FileInfoGroupingKey? key = null)
    {
        return GroupFiles(
            fileInfos,
            FileInfoGroupingFactory.Instance,
            key);
    }

    public IEnumerable<IFileInfoGrouping> GroupFiles(
        IEnumerable<FileInfo> fileInfos,
        IFileInfoGroupingFactory groupingFactory,
        FileInfoGroupingKey? key = null)
    {
        var result = fileInfos
            .GroupBy(GetFileNamePrefix)
            .Select(g => groupingFactory.CreateFileInfoGrouping(
                g,
                FileInfoGroupingKey.Extend(key, g.Key)))
            .ToArray();
        return result;
    }

    public void Dispose()
    {
        // TODO release managed resources here
    }

    private static string GetFileNamePrefix(FileInfo fileInfo)
    {
        var fileName = fileInfo.Name;
        foreach (var prefix in Prefixes.Where(x => fileName.StartsWith(x, StringComparison.OrdinalIgnoreCase)))
        {
            return prefix;
        }

        return "NoPrefix";
    }
}