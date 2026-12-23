namespace DuplicateFinderLib;

internal static class Globals
{
    public static int DegreeOfParallelism { get; } = Environment.ProcessorCount;
}