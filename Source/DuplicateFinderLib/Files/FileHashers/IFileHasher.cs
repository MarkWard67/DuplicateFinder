namespace DuplicateFinderLib.Files.FileHashers;

public interface IFileHasher : IDisposable
{
    public string ComputeFileHash(string fileFullName);

}
