using System.Diagnostics;
using System.IO;

namespace Taskly.Infrastructure.Logging;

public static class CallTrace
{
    private static readonly object Sync = new();
    private static int _depth;
    private static readonly string LogPath = Path.Combine(AppContext.BaseDirectory, "taskly_calls.log");

    public static string FilePath => LogPath;

    public static void WriteLine(string message)
    {
        var line = $"[{DateTime.Now:HH:mm:ss.fff}] {message}";
        lock (Sync)
        {
            Console.WriteLine(line);
            Debug.WriteLine(line);
            try
            {
                File.AppendAllText(LogPath, line + Environment.NewLine);
            }
            catch (IOException)
            {
            }
        }
    }

    public static IDisposable Enter(string operation)
    {
        lock (Sync)
        {
            WriteLineLocked($"{new string(' ', _depth * 2)}▶ {operation}");
            _depth++;
        }
        return new Scope();
    }

    public static void Result(string message)
    {
        lock (Sync)
        {
            var depth = Math.Max(0, _depth - 1);
            WriteLineLocked($"{new string(' ', depth * 2)}↳ {message}");
        }
    }

    public static void Error(Exception ex)
    {
        lock (Sync)
        {
            var depth = Math.Max(0, _depth - 1);
            WriteLineLocked($"{new string(' ', depth * 2)}✖ {ex.GetType().Name}: {ex.Message}");
        }
    }

    private static void WriteLineLocked(string message)
    {
        var line = $"[{DateTime.Now:HH:mm:ss.fff}] {message}";
        Console.WriteLine(line);
        Debug.WriteLine(line);
        try
        {
            File.AppendAllText(LogPath, line + Environment.NewLine);
        }
        catch (IOException)
        {
        }
    }

    private sealed class Scope : IDisposable
    {
        private bool _disposed;

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;
            lock (Sync)
            {
                _depth = Math.Max(0, _depth - 1);
            }
        }
    }
}
