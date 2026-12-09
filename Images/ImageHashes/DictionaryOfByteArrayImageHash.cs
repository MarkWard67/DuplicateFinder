using ImageMagick;

namespace DuplicateFinder.Images.ImageHashes;

internal class DictionaryOfByteArrayImageHash(Dictionary<Channels, byte[][]> value) : ImageHash<Dictionary<Channels, byte[][]>>(value)
{
    public override double SumSquaredDistance(Dictionary<Channels, byte[][]> other)
    {
        if (TypedValue.Count != other.Count)
        {
            throw new ArgumentException("Incompatible image hash lengths");
        }

        var defaultIfEmpty = this.TypedValue.Max(x => x.Value.Length);

        var keys = this.TypedValue.Keys;
        return keys
            .AsParallel()
            .WithDegreeOfParallelism(1) //Environment.ProcessorCount)
            .Select(k =>
            {
                var h1 = new ByteArrayImageHash(this.TypedValue[k]);
                var h2 = new ByteArrayImageHash(other[k]);
                return h1.SumSquaredDistance(h2);
            })
            .TakeWhile(x => x != 0)
            .DefaultIfEmpty(defaultIfEmpty)
            .Min();
    }

    public override double MeanSquaredDistance(Dictionary<Channels, byte[][]> other)
    {
        var sum = SumSquaredDistance(other);

        var size = this.TypedValue.Max(x => x.Value.Length);
        return (double)sum / size;
    }
}