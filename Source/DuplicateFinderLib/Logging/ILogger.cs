namespace DuplicateFinderLib.Logging;

public interface ILogger
{
    void LogInfo(object subject);

    void LogWarning(object subject);
}