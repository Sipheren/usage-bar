namespace UsageBar.Core;

/// <summary>
/// Statuses and counts only: never tokens, cookies, emails or organization names. The app points <see cref="Sink"/>
/// at its log file; tests leave it unset.
/// </summary>
public static class Log
{
    public static Action<string>? Sink { get; set; }

    public static void Info(string message) => Sink?.Invoke($"{DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss} {message}");

    /// <summary>
    /// One line for an unexpected exception: type, message and stack, inner exceptions included, with
    /// <paramref name="home"/> (the user's profile folder) shown as %USERPROFILE%. Exceptions never carry tokens here.
    /// </summary>
    public static string Describe(Exception e, string home)
    {
        var text = e.ToString();
        if (home.Length > 0)
            foreach (var form in new[] { home, home.Replace('\\', '/') })
                text = text.Replace(form, "%USERPROFILE%", StringComparison.OrdinalIgnoreCase);
        return string.Join(" | ", text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
    }
}
