namespace DuplicateFinderLib.Images.ImageHashes;

internal class ByteArrayImageHashValue(byte[][] value) : ImageHashValue<byte[][]>(value)
{
    public override double SumSquaredDistance(byte[][] other)
    {
        if (other.Length == 0)
        {
            return TypedValue.Sum(x => x.Length);
        }

        if (this.TypedValue.Length == 0)
        {
            return other.Sum(x => x.Length);
        }

        return (
                from b1 in TypedValue
                from b2 in other
                select (b1, b2)
            )
            .AsParallel()
            .WithDegreeOfParallelism(Globals.DegreeOfParallelism) 
            .Select(x =>
            {
                var (b1, b2) = x;
                return SumSquaredDistance(b1, b2);
            })
            .TakeWhile(x => x != 0)
            .DefaultIfEmpty(0)
            .Min();
    }

    private static int SumSquaredDistance(byte[] hash1, byte[] hash2)
    {
        if (hash1.Length == 0 && hash2.Length == 0)
        {
            return 0;
        }

        return Enumerable.Range(0, Math.Max(hash1.Length, hash2.Length))
            .Select(x =>
            {
                int diff;

                if (x >= hash1.Length)
                {
                    diff = 0;
                }
                else
                {
                    diff = hash1[x];
                }

                if (x < hash2.Length)
                {

                    diff -= hash2[x];
                }

                return diff * diff; 
            })
            .Sum();
    }

    public override double MeanSquaredDistance(byte[][] other)
    {
        var sum = SumSquaredDistance(other);

        var size = TypedValue.Max(x => x.Length);
        return sum / size;
    }
}