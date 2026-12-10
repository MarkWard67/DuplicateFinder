namespace DuplicateFinder;

internal static class Globals
{
    public static int DegreeOfParallelism { get; } = Environment.ProcessorCount;
}