namespace DuplicateFinder.Files.FilePairers;

internal class FileNameFilePairer : FilePairer
{
    public FileNameFilePairer()
    {
    }

    public FileNameFilePairer(params IEnumerable<object> redundantFolderSpecs)
        : base(redundantFolderSpecs)
    {
    }

    protected override bool ShouldPair(FileInfo fileInfo1, FileInfo fileInfo2)
    {
        return fileInfo1.Name.Equals(fileInfo2.Name, StringComparison.OrdinalIgnoreCase);
    }
}