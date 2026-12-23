namespace DuplicateFinderLib.Images.ImageHashes;

internal class DictionaryOfImageHashValue<TK, TV>(Dictionary<TK, TV> value)
    : ImageHashValue<Dictionary<TK, TV>>(value)
    where TK : notnull
    where TV : class, IImageHashValue;
{
    public override double SumSquaredDistance(Dictionary<TK, TV> other)
    {
        var keys = TypedValue.Keys.Intersect(other.Keys).ToList();
        if (keys.Count == 0)
        {
            throw new ArgumentException("Incompatible image hashes");
        }

        return keys
            .AsParallel()
            .WithDegreeOfParallelism(Globals.DegreeOfParallelism)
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