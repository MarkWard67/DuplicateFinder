namespace DuplicateFinderLib.Files.FilePairs;

public record FilePairs
{
    public required FileInfo MasterFileInfo { get; init; }

    public required IEnumerable<FileInfo> PairedFilesInfos
    {
        get;
        init
        {
            field = value;
            Count = value.Count();
        }
    }

    public virtual bool Equals(FilePairs? other)
    {
        return other != null && MasterFileInfo.FullName.Equals(other.MasterFileInfo.FullName, StringComparison.OrdinalIgnoreCase);
    }

    public override int GetHashCode()
    {
        return MasterFileInfo.FullName.GetHashCode();
    }

    public int Count { get; init; }
}