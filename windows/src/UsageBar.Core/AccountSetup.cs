namespace UsageBar.Core;

/// <summary>
/// What a first launch found signed in on this PC (decision 16). Gathered without calling DPAPI: whether Claude
/// Code's login file holds a token (checked, never kept or logged), <c>~/.claude.json</c>, and the Claude app's config.json.
/// </summary>
public sealed record FoundSignIns(bool ClaudeCodeLogin = false, string? ClaudeCodeAccountUuid = null,
                                  bool ClaudeAppHasTokenCache = false, string? ClaudeAppAccountUuid = null)
{
    /// <summary>
    /// Sources to create accounts for, in order: one per unique account signed in. The Claude app is skipped only when
    /// Claude Code is signed in to the same account, so that account appears once.
    /// </summary>
    public IReadOnlyList<SourceKind> Kinds
    {
        get
        {
            var kinds = new List<SourceKind>();
            if (ClaudeCodeLogin) kinds.Add(SourceKind.ClaudeCode);
            var sameAsClaudeCode = ClaudeCodeLogin && string.Equals(ClaudeAppAccountUuid, ClaudeCodeAccountUuid, StringComparison.OrdinalIgnoreCase);
            if (ClaudeAppHasTokenCache && ClaudeAppAccountUuid is { Length: > 0 } && !sameAsClaudeCode)
                kinds.Add(SourceKind.ClaudeDesktop);
            return kinds;
        }
    }
}

/// <summary>First launch only: finds which sign-ins exist, so the fresh settings hold just those accounts.</summary>
public static class SignInDetector
{
    public static FoundSignIns Detect() =>
        Detect(Paths.Expand(Paths.DefaultClaudeConfigDir), Paths.ClaudeAccountInfo(Paths.DefaultClaudeConfigDir), Paths.ClaudeDesktop);

    public static FoundSignIns Detect(string claudeConfigDir, string claudeJsonPath, string claudeAppDir)
    {
        var login = HoldsAToken(claudeConfigDir);
        var cli = ClaudeCodeAccountInfo.Read(claudeJsonPath);
        DesktopConfig? app = null;
        try { app = DesktopConfig.Parse(Paths.ReadShared(Path.Combine(claudeAppDir, "config.json"))); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or CredentialException or ArgumentException) { }
        return new FoundSignIns(login, cli?.AccountUuid,
                                app?.EncryptedCaches.Any(c => c.Key == "oauth:tokenCacheV2") ?? false, app?.LastKnownAccountUuid);
    }

    /// <summary>
    /// A Claude Code sign-in is a login file that holds a token: an empty token (a signed-out file keeps its keys) or a
    /// file that isn't a login doesn't count. The token is only checked for being there, never kept or logged. A file
    /// locked while Claude Code rewrites it still counts.
    /// </summary>
    static bool HoldsAToken(string claudeConfigDir)
    {
        if (!File.Exists(Path.Combine(claudeConfigDir, ClaudeCodeCredentials.FileName))) return false;
        try { _ = ClaudeCodeCredentials.Read(claudeConfigDir); return true; }
        catch (CredentialException e) { return e.Error == CredentialError.Denied; }
    }
}

public enum DropdownView { Empty, Stacked, OneAtATime }

/// <summary>What the flyout shows for the chosen layout and number of accounts.</summary>
public readonly record struct DropdownContent(DropdownView View, bool Tabs)
{
    /// <summary>No accounts: the empty state whatever the layout. One at a time: tabs only when there is another account to switch to.</summary>
    public static DropdownContent For(DropdownLayout layout, int accountCount) =>
        accountCount == 0 ? new(DropdownView.Empty, false)
        : layout == DropdownLayout.BothAccounts ? new(DropdownView.Stacked, false)
        : new(DropdownView.OneAtATime, accountCount > 1);
}
