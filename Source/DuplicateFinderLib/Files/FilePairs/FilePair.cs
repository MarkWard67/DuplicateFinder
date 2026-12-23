//////////namespace DuplicateFinderLib.Files.FilePairs;

//////////public record FilePair
//////////{
//////////    public required FileInfo FileInfo1 { get; init; }

//////////    public required FileInfo FileInfo2 { get; init; }

//////////    protected FileInfo OrderedFileInfo1 =>
//////////        FileInfo1.FullName.CompareTo(FileInfo2.FullName, StringComparison.OrdinalIgnoreCase) <= 0
//////////            ? FileInfo1
//////////            : FileInfo2;

//////////    protected FileInfo OrderedFileInfo2 =>
//////////        FileInfo1.FullName.CompareTo(FileInfo2.FullName, StringComparison.OrdinalIgnoreCase) <= 0
//////////            ? FileInfo2
//////////            : FileInfo1;

//////////    public virtual bool Equals(FilePair? other)
//////////    {
//////////        return other != null &&
//////////               OrderedFileInfo1.FullName.Equals(other.OrderedFileInfo1.FullName, StringComparison.OrdinalIgnoreCase) &&
//////////               OrderedFileInfo2.FullName.Equals(other.OrderedFileInfo2.FullName, StringComparison.OrdinalIgnoreCase);
//////////    }

//////////    public override int GetHashCode()
//////////    {
//////////        return HashCode.Combine(OrderedFileInfo1.FullName, OrderedFileInfo2.FullName);
//////////    }
//////////}