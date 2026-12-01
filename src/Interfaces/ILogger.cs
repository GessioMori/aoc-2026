namespace aoc_2026.Interfaces;

public interface ILogger
{
    void Log(string message, LogSeverity logSeverity);
}
