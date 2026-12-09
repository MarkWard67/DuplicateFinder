namespace DuplicateFinder.Images.ImageHashes;

internal class ByteArrayImageHash(byte[][] value) : ImageHash<byte[][]>(value)
{
    public override double SumSquaredDistance(byte[][] other)
    {
        if (this.TypedValue.Length != other.Length)
        {
            throw new ArgumentException("Incompatible image hash lengths");
        }

        var defaultIfEmpty = this.TypedValue.Max(x => x.Length);

        return (
                from b1 in this.TypedValue
                from b2 in other
                select (b1, b2)
            )
            .AsParallel()
            .WithDegreeOfParallelism(1) //Environment.ProcessorCount)
            .Select(x =>
            {
                var (b1, b2) = x;
                return SumSquaredDistance(b1, b2);
            })
            .TakeWhile(x => x != 0)
            .DefaultIfEmpty(defaultIfEmpty)
            .Min();
    }

    private static int SumSquaredDistance(byte[] hash1, byte[] hash2)
    {
        if (hash1.Length != hash2.Length)
        {
            throw new ArgumentException("Incompatible image hash lengths");
        }

        return Enumerable.Range(0, hash1.Length)
            .Select(x => hash1[x] - hash2[x])
            .Select(x => x * x)
            .Sum();
    }

    public override double MeanSquaredDistance(byte[][] other)
    {
        var sum = SumSquaredDistance(other);

        var size = this.TypedValue.Max(x => x.Length);
        return (double)sum / size;
    }
}