using System.Text.RegularExpressions;
using DuplicateFinder.Caches;

namespace DuplicateFinder.Files.FilePairers;

internal partial class FileNameWordsFilePairer : FilePairer
{
    private static readonly HashSet<string> IgnoredWords = new(
        [
            "DSCF",
            "IMG",
            "PXL"],
        StringComparer.OrdinalIgnoreCase);

    private readonly FileNameWordsCache _nameWordsCache = new();

    public FileNameWordsFilePairer()
    {
    }

    public FileNameWordsFilePairer(params IEnumerable<object> redundantFolderSpecs)
        : base(redundantFolderSpecs)
    {
    }

    protected override bool ShouldPair(FileInfo fileInfo1, FileInfo fileInfo2)
    {
        var words1 = _nameWordsCache.GetOrCreateAsync(
                fileInfo1.FullName,
                _ => Task.Run(() => GetFileNameWords(fileInfo1)),
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();

        if (words1.Length == 0)
        {
            return false;
        }

        var words2 = _nameWordsCache.GetOrCreateAsync(
                fileInfo2.FullName,
                _ => Task.Run(() => GetFileNameWords(fileInfo2)),
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();

        var result = words2.Length != 0 && words1.Intersect(words2, StringComparer.OrdinalIgnoreCase).Any();
        return result;
    }

    private static string[] GetFileNameWords(FileInfo fileInfo)
    {
        var fileName = fileInfo.Extension == "" ? fileInfo.Name : fileInfo.Name.Replace(fileInfo.Extension, "");
        fileName = ParenthesizedNumbersRegex().Replace(fileName, "");
        return fileName
            .Split([' ', '-', '_'], StringSplitOptions.RemoveEmptyEntries)
            .SelectMany(SplitWord)
            .Distinct()
            .Where(x => !IgnoreWord(x))
            .ToArray();
    }

    private static bool IgnoreWord(string word)
    {
        return word.Length < 3 || IgnoredWords.Contains(word) || IsNumberRegex().IsMatch(word);
    }

    private static string[] SplitWord(string word)
    {
        var words = CamelCaseWordBoundary()
            .Replace(word, m => $" {m.Value}")
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return words;
    }

    public override void Dispose()
    {
        _nameWordsCache.Dispose();
        base.Dispose();
    }


    [GeneratedRegex(@"\s*[(]\d+[)]", RegexOptions.Compiled)]
    private static partial Regex ParenthesizedNumbersRegex();

    [GeneratedRegex(@"^\d+$", RegexOptions.Compiled)]
    private static partial Regex IsNumberRegex();

    [GeneratedRegex("(?<=[a-z])([A-Z])|(?<=[a-zA-Z])([0-9])", RegexOptions.Compiled)]
    private static partial Regex CamelCaseWordBoundary();


    private class FileNameWordsCache() : Cache<string, string[]>(new SemaphoreSlimCache<string>());
}