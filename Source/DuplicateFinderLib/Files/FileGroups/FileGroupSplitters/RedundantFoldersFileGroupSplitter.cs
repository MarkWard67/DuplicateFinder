using System.Text.RegularExpressions;

namespace DuplicateFinderLib.Files.FileGroups.FileGroupSplitters;

public class RedundantFoldersFileGroupSplitter : IFileGroupSplitter
{
    private readonly HashSet<string> _redundantFolderPaths = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<Regex> _redundantFolderRegexes = [];

    public RedundantFoldersFileGroupSplitter(params IEnumerable<object> redundantFolderSpecs)
    {
        foreach (var folderSpec in redundantFolderSpecs)
        {
            switch (folderSpec)
            {
                case string folderPath:
                    _redundantFolderPaths.Add(folderPath);
                    break;

                case Regex folderRegex:
                    _redundantFolderRegexes.Add(folderRegex);
                    break;

                case null:
                    break;

                default:
                    throw new ArgumentException("Strings or Regexes only, please", nameof(redundantFolderSpecs));
            }
        }
    }


    public (IEnumerable<FileInfo> LoopFeederFiles, IEnumerable<FileInfo>? OtherFiles) SplitFileGroup(
        IEnumerable<FileInfo> fileGroup)
    {
        var fileGroupResolved = fileGroup.ToList();
        var filesByRedundancy = fileGroupResolved
            .GroupBy(x => IsRedundantFolder(x.DirectoryName))
            .ToDictionary(
                g => g.Key,
                g => g.ToList());

        if (filesByRedundancy.TryGetValue(true, out var redundantFolderFiles) &&
            filesByRedundancy.TryGetValue(false, out var otherFiles))
        {
            return (LoopFeederFiles: redundantFolderFiles, OtherFiles: otherFiles);
        }

        return (fileGroupResolved, null);
    }

    private bool IsRedundantFolder(string? directoryName)
    {
        return directoryName != null && (_redundantFolderPaths.Contains(directoryName) ||
                                         _redundantFolderRegexes.Any(x => x.IsMatch(directoryName)));
    }
}