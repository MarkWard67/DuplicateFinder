namespace DuplicateFinderLib.Files.FileIncluders;

internal class AggregateFileIncluder(params IEnumerable<IFileIncluder> fileIncluders)
    : IFileIncluder
{
    private readonly IFileIncluder[] _fileIncluders = fileIncluders.ToArray();

    public bool IncludeFile(FileInfo fileInfo)
    {
        return _fileIncluders.All(x => x.IncludeFile(fileInfo));
    }
}