namespace DuplicateFinder.Images.ImageHashes;

internal class DictionaryOfByteArrayImageHashValue<T>(Dictionary<T, byte[][]> value)
    : ImageHashValue<Dictionary<T, byte[][]>>(value) where T : notnull
{
    public override double SumSquaredDistance(Dictionary<T, byte[][]> other)
    {
        var keys = TypedValue.Keys.Intersect(other.Keys).ToList();
        if (keys.Count == 0)
        {
            throw new ArgumentException("Incompatible image hashes");
        }

        var defaultIfEmpty = TypedValue.Max(x => x.Value.Length);

        return keys
            .AsParallel()
            .WithDegreeOfParallelism(1) //Environment.ProcessorCount)
            .Select(k =>
            {
                var h1 = new ByteArrayImageHashValue(TypedValue[k]);
                var h2 = new ByteArrayImageHashValue(other[k]);
                return h1.SumSquaredDistance(h2);
            })
            .TakeWhile(x => x != 0)
            .DefaultIfEmpty(defaultIfEmpty)
            .Min();
    }

    public override double MeanSquaredDistance(Dictionary<T, byte[][]> other)
    {
        var sum = SumSquaredDistance(other);

        var size = TypedValue.Max(x => x.Value.Length);
        return sum / size;
    }
}