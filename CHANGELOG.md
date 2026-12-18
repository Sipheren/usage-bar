# Changelog

All notable changes to this project are recorded here.
The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and the project uses
[Semantic Versioning](https://semver.org/spec/v2.0.0.html).

**Platforms.** Entries up to 0.2.0 are the macOS app. Since then each entry names its platform, for
example `## [macOS 0.3.0] - 2026-10-26` or `## [Windows 0.1.0] - …`. Each platform keeps its own
version (`macos/VERSION`, `windows/VERSION`), and tags are `macos-vX.Y.Z` and `windows-vX.Y.Z`.
The existing tags `v0.1.0` and `v0.2.0` are macOS releases.

## [Unreleased]

### Added
- Repository (all platforms): source release zips, one per platform, made from git by
  `scripts/release.sh`. Each has `INSTALL.txt` (and `Install.cmd` on Windows) at the top and installs
  with one command; the README has a Download section.

## [macOS 0.3.8] - 2026-12-18

### Fixed
- macOS: the dropdown could open pinned to the right edge of the screen instead of under the menu bar
  icon, after the screens changed (for example moving from a home display to a dual-display desk). macOS
  places the menu under the position it holds for the icon, and after the screens changed that position
  could be left at the right edge of the new main display while the icon was drawn far to its left. When
  the screens change, the app now hides and re-shows its menu bar item so macOS places it again, and
  redraws the label.
- macOS: 0.3.7's change (holding the label while the menu is open) is removed. It aimed at the wrong
  cause: the logged position was already wrong before the menu opened.
- macOS: the log records the icon's position before and after each screen change, and the pointer
  position each time the menu opens.

## [macOS 0.3.7] - 2026-12-15

### Fixed
- macOS: the dropdown could open pinned to the right edge of a large or second display instead of under
  the menu bar icon. Opening the menu starts a refresh; when new numbers arrived while it was open, the
  icon's label changed width and macOS rebuilt the icon, so the open menu lost its anchor. The label now
  waits until the menu closes.
- macOS: each time the menu opens, the log records the screen, the icon's frame and the menu's frame
  (`log show --predicate 'subsystem == "com.sipheren.usagebar" AND category == "ui"'`), so a menu that
  still opens away from its icon can be traced.

## [macOS 0.3.6] - 2026-11-02

### Fixed
- macOS: the Claude app account uses only the app's tokens allowed to read usage (the cache key names
  `user:profile`, or names no scopes). The app also caches chat-only tokens for the same account, often
  with the latest expiry; when the cookie route failed, 0.3.5 could pick one and show "This sign-in can't
  read usage (scope)". It is still the Claude app's own sign-in (How it works, rule 5).
- macOS: first run counts the Claude Code login only when its Keychain item holds a token, not just because
  the item exists (How it works, rule 3). The token is checked for being there, never kept or logged.

## [Windows 0.1.11] - 2026-11-02

### Fixed
- Windows: a Claude app account reads usage while the Claude app is open. The app's cookie store is locked
  then, and of the app's own tokens 0.1.10 could pick a chat-only one, which got "This sign-in can't read
  usage (scope)". It now uses only tokens whose cache key names `user:profile`, the scope the usage
  endpoint needs. When none can, it says so without a request.
- Windows: first run counts a Claude Code login only when its `.credentials.json` holds a token. A
  signed-out file with an empty token no longer adds an account that can never read usage.
- Windows: an unexpected error is logged with its message and stack (home folder masked), not just its
  type.

### Changed
- Docs (both platforms): SPEC "How it works", decision 21 and an AGENTS.md product rule set out how
  accounts and sign-ins work: each account reads only its own sign-in, first start adds whatever sign-ins
  it finds, and nothing is ever renewed.

## [macOS 0.3.4] - 2026-10-30

### Fixed
- macOS: the first launch adds one account for each unique account it finds (decision 20), as Windows
  0.1.9 does. A Claude app signed in while Claude Code is signed out is added, even if `~/.claude.json`
  still names that account; before, that left no accounts.

## [macOS 0.3.5] - 2026-11-01

### Fixed
- macOS: when Claude Code's sign-in token has lapsed, the Claude Code account no longer says "Claude Code
  login expired — run `claude` once". The token lasts about 8 hours and Claude Code renews it only while
  it is used; Usage Bar only reads it. The account keeps its last numbers with "Usage may be stale: old
  token · read more"; hovering over the note or clicking it explains why. Without numbers the same note
  shows inline. Nothing else changes: no request is made with an old token, as before.

## [Windows 0.1.10] - 2026-11-01

### Changed
- Windows: when Claude Code's sign-in token has run out (it lasts about 8 hours and Claude Code renews it
  only while it is used), the account keeps its last numbers with "Usage may be stale: old token · read
  more" instead of the orange "Claude Code login expired — run `claude` once". Hovering over or clicking
  the note explains it. Only the Claude Code account shows it; the numbers come back at the first check
  after Claude Code is used again.

## [Windows 0.1.9] - 2026-10-30

### Fixed
- Windows: the first launch adds one account for each unique account it finds (decision 20). A Claude
  app signed in while Claude Code is signed out is added, even if Claude Code's `~/.claude.json` still
  names that account; before, that left no accounts. A Claude app on the same account as a signed-in
  Claude Code is still added once, as Personal.

## [Windows 0.1.8] - 2026-10-30

### Fixed
- Windows: each account shows the usage of whatever its sign-in source is signed in to. The app no longer
  compares the Claude app or a claude.ai session with the Claude Code account in `~/.claude.json`, so it
  never hides their numbers behind "… is signed in to your Personal account". That message is gone.
- Windows: a claude.ai session (the Claude app's cookie, or the fixtures source) shows its `lastActiveOrg`
  organization, else the first on the list, whichever account Claude Code is signed in to.
- Windows: on its token, the Claude app takes the token for its own account, else the newest token that
  works. It asks for the profile only when the email isn't known yet.

## [macOS 0.3.3] - 2026-10-30

### Fixed
- macOS: each account shows the usage of whatever its sign-in source is signed in to. The app no longer
  compares a Safari session or the Claude app with the Claude Code account in `~/.claude.json`, so it
  never hides their numbers behind "… is signed in to your Personal account". That message is gone.
- macOS: a Safari or Claude app session shows its `lastActiveOrg` organization, else the first on the
  list, whichever account Claude Code is signed in to.
- macOS: on its token, the Claude app takes the token for its own account, else the newest token that
  works. It asks for the profile only when the email isn't known yet.

## [Windows 0.1.7] - 2026-10-28

### Changed
- Windows: Claude Code logins, and the Claude app on its token, check at most every 15 minutes (was 5).
  Anthropic publishes no limits for their usage endpoint, which Claude Code's own `/usage` and anything
  else watching the account share (decision 19).
- Windows: opening the flyout no longer checks those sign-ins, and Refresh Now checks them only once the
  last check is 5 minutes old. The Claude app on its claude.ai session keeps the refresh setting and the
  2-minute flyout check.
- Windows: every 429 waits its Retry-After plus a random 2 to 10 minutes, so the retry never lands on the
  moment the block ends. The log line shows the jitter and the backoff level.
- Windows: each 429 doubles that account's background interval, up to an hour (15, 30, 60 minutes for
  Claude Code). Three good checks in a row step it back one level.
- Windows: each account in the flyout shows its own "Updated N min ago" (layout A had one line for all).
- Windows: numbers grey out, in the flyout and the tray, by each account's own schedule, not after a flat
  15 minutes: only when older than the longest of 15 minutes, two of its current intervals and, after a
  429, the wait plus 15 minutes. An account checking on schedule never greys.
- Windows: the 429 header note is "Rate limited · next check 3:02 pm" and keeps the time on one line.
- Windows: when Refresh Now or Connect skips an account (inside a wait, or a token sign-in checked under
  5 minutes ago), its header says "Next check" and the time instead of doing nothing visible.
- Windows: the log notes the account count at launch and why a launch skipped each account.
- Windows: Settings > General explains the new rules under the refresh setting.

### Fixed
- Windows: the 429 wait, the backoff level and the Claude app's last route survive a relaunch. A wait
  saved by 0.1.6 gets the jitter on the first launch and counts as one 429.

## [macOS 0.3.2] - 2026-10-28

### Changed
- macOS: Claude Code logins, and the Claude app on its token, check at most every 15 minutes (was 5).
  Anthropic publishes no limits for their usage endpoint, which Claude Code's own `/usage` and anything
  else watching the account share (decision 19).
- macOS: opening the menu no longer checks those sign-ins, and Refresh Now checks them only once the
  last check is 5 minutes old. Safari sessions, and the Claude app on its claude.ai session, keep the
  refresh setting and the 2-minute menu check.
- macOS: every 429 waits its Retry-After plus a random 2 to 10 minutes, so the retry never lands on the
  moment the block ends. The log line shows the jitter and the backoff level.
- macOS: each 429 doubles that account's background interval, up to an hour (15, 30, 60 minutes for
  Claude Code). Three good checks in a row step it back one level.
- macOS: each account in the dropdown shows its own "Updated N min ago" (layout A had one line for all).
- macOS: numbers grey out by each account's own schedule, not after a flat 15 minutes: only when older
  than the longest of 15 minutes, two of its current intervals and, after a 429, the wait plus 15
  minutes. An account checking on schedule never greys.
- macOS: the 429 header note is "Rate limited · next check 3:02 pm" and keeps the time on one line.
- macOS: when Refresh Now or Connect skips an account (inside a wait, or a token sign-in checked under
  5 minutes ago), its header says "Next check" and the time instead of doing nothing visible.
- macOS: the log notes the app version at launch and why a launch skipped each account.

### Fixed
- macOS: the 429 wait, the backoff level and the Claude app's last route survive a relaunch. A wait
  saved by 0.3.1 gets the jitter on the first launch and counts as one 429.
- Docs: the OAuth usage endpoint's "about 5 requests every few minutes" was a guess, not a published
  figure; the docs now say what is actually known.

## [Windows 0.1.6] - 2026-10-27

### Fixed
- Windows: a 429 with `Retry-After: 0` (which Anthropic often sends) now waits 5 minutes instead of
  retrying straight away. Retry-After is honoured up to an hour (it was a day).
- Windows: a 429 from claude.ai (the Claude app's cookie) now pauses the account until its Retry-After
  passes, instead of showing "HTTP 429" and trying again on the next refresh.

### Changed
- Windows: Claude Code logins check at most every 5 minutes in the background, whatever the refresh
  setting (decision 18). A 60-second timer fetches each account once its own interval is due, so changing
  the setting no longer resets a timer.
- Windows: the Claude app tries its claude.ai session first and uses its token only when the session
  doesn't work; on the token it also checks at most every 5 minutes. The cookie is read once per fetch.
- Windows: opening the flyout checks an account once its last check is 2 minutes old (1 minute for a
  claude.ai session on the 1-minute setting), whatever the refresh setting.
- Windows: the Claude app's token route asks for the profile only when it needs the email or has to check
  the account isn't the personal one, not on every refresh.
- Windows: Settings > General explains the 5-minute limit under the refresh setting. The log notes each
  429's Retry-After header and the wait.
- Windows (tests): the file-sharing control test runs only on Windows, so the Core tests pass on macOS too.

## [macOS 0.3.1] - 2026-10-27

### Fixed
- macOS: a 429 with `Retry-After: 0` (which Anthropic often sends) now waits 5 minutes instead of retrying
  straight away. Retry-After is honoured up to an hour.
- macOS: a 429 from claude.ai (the Safari session and the Claude app's cookie) now pauses the account
  until its Retry-After passes, instead of showing "HTTP 429" and trying again on the next refresh.

### Changed
- macOS: Claude Code logins check at most every 5 minutes in the background, whatever the refresh
  setting. Their usage endpoint allows only about 5 requests every few minutes, shared with Claude
  Code's own `/usage`. Safari sessions keep the chosen interval.
- macOS: the Claude app tries its claude.ai session first (that endpoint has its own allowance) and uses
  its token only when the session doesn't work. On the token, it also checks at most every 5 minutes.
- macOS: opening the menu checks an account once its last check is 2 minutes old (1 minute for a
  claude.ai session on the 1-minute setting), whatever the refresh setting.
- macOS: the Claude app's token route asks for the profile only when it needs the email or has to
  check the account isn't the personal one, not on every refresh.
- macOS: Settings > General explains the 5-minute limit under the refresh setting. The 429 log line
  shows the Retry-After header and the wait.

## [macOS 0.3.0] - 2026-10-26

### Added
- macOS: `--export-fixtures` and `--fixtures-expected` debug commands, which write anonymised API fixtures
  and an answer sheet for testing a port without real accounts (local data, never committed).
- macOS: a "No accounts" state in the dropdown (both layouts, with **Open Settings…**, which opens the
  Accounts tab) and in Settings > Accounts.
- macOS: debug commands `--demo-accounts N` (demo mode with 0 to 3 accounts), `--detect-sign-ins` (what
  a first run would add) and `--set-style` (switch the menu bar style).

### Changed
- Repository (all platforms): `.gitattributes` marks `*.png` and `*.ico` as binary, for Windows checkouts.
- Docs: `docs/PORTING.md` records what the Windows build verified on a real machine; the README lists the
  Windows app and its tray icons.
- Docs: the authorship note is one line at the end of the README instead of a quote at the top of the
  README and the devlog.
- macOS: the About credit is now a short footer line ("MIT License. Made with Claude by Sipheren.").
- Repository (all platforms): reorganised for more than one platform: the macOS app moved to `macos/` (package,
  sources, tests, `VERSION`, build scripts), its architecture and development notes to `docs/macos/`,
  and the mockups to `design/mockup/`. Shared docs, design assets and repo-wide scripts stay at the
  root.
- All platforms (docs): the contract is now one or more accounts, up to one per sign-in source, and a
  first run adds only what's signed in (`docs/SPEC.md`, `docs/DATA-SOURCES.md` "First-run detection",
  decision 16).
- macOS: a fresh install adds only the sign-ins it finds, with no prompt: Personal when the Claude Code
  login's Keychain item exists (checked without reading it), and a Claude app account when the app's
  `config.json` shows a sign-in to a different account. Safari is never probed on first run; add it from
  Settings. Existing saved settings load unchanged.
- macOS: the dropdown layout "Both accounts" is now "All accounts" (the saved value is unchanged).
- macOS: Layout B hides its tab strip with a single account, and tab names truncate cleanly.
- macOS: a new Claude app account is violet (`#8E6AC8`), so three accounts never share a colour.

### Fixed
- macOS: a fresh install without a Safari sign-in no longer shows an empty Work account.
- macOS: with no account in the menu bar, the label's tooltip and accessibility text were blank; they
  now read "Claude usage", and the label is the spark alone.
- macOS: the Sign-in source picker could put two accounts on one source; a source another account uses
  is now greyed out, and choosing it is refused.
- macOS: one unreadable saved account (an unknown source kind, a bad id) replaced the whole list with
  Personal + Work; the others now load, it is kept and saved back unchanged, and settings that can't be
  read at all are copied to `settings.v1.unreadable` before a fresh start.

## [Windows 0.1.5] - 2026-10-26

Fixes from the Mac-side review of 0.1.4 (all edge cases).

### Fixed
- Windows: a startup error no longer leaves an invisible copy running that holds the single-instance lock
  and swallows every later launch; it logs the error type and exits.
- Windows: a damaged `settings.json` can't stop the app or lose accounts. A null account is dropped; an
  account this build can't read (no source, an unknown source kind, a bad id) is set aside and written
  back unchanged, and the others load with their ids. Only a file without an account list falls back to
  Personal. A `settings.json` that isn't JSON at all is copied to `settings.unreadable.json` before the
  fresh start replaces it.
- Windows: reading Claude Code's and the Claude app's files no longer blocks them from rewriting those
  files in place, moving them or deleting them. Saving by renaming a new file over one being read still
  waits for the read, which Windows doesn't let a reader prevent; reads take microseconds.
- Windows: a login file that can't be read (locked, path too long) or holds an out-of-range expiry shows
  "Couldn't read the Claude Code login" instead of silently doing nothing; any other fetch failure shows
  "Couldn't check this account". A huge Retry-After is capped at a day. One account's cost logs failing no
  longer stops the others.
- Windows: with `CLAUDE_CONFIG_DIR` set, the account file is read from inside that folder everywhere (first
  run, the Claude app's same-account check, fixtures), as Claude Code writes it there.
- Windows: "Paused by rate limit" comes back after a relaunch while the pause lasts.
- Windows: an account's Sign-in source picker greys out a source another account uses.
- Windows: a blanked name or tag goes back to the saved one when you leave the box.
- Windows: changing an account's source while it's fetching no longer runs two requests at once.
- Windows: the Claude app's cookie fallback works from a user folder with `%`, `#` or `?` in its name.
- Windows: the Claude Code version in requests is read each time, so an update shows without a restart.
- Windows: Launch at login shows On for any Usage Bar entry, so one left by another copy can be turned off.
- Windows: a light/dark switch redraws an open flyout, the Settings preview and the colour swatches.
- Windows: absurd server values (`decimal_places` of 29, a far-future rate time) no longer throw.
- Windows: `install.ps1` builds before stopping anything (a failed build leaves the running copy alone),
  stops only the installed copy, installs into a clean folder, and says so plainly when `dotnet` is missing.

### Changed
- Windows: the About credit is now a short footer line ("MIT License. Made with Claude by Sipheren.").

## [Windows 0.1.4] - 2026-10-26

### Changed
- Windows: the first launch adds an account only for each sign-in it finds, with no prompt and nothing
  decrypted: Personal when Claude Code's credentials file exists, and a Claude app account when the app is
  signed in to a different account than Claude Code. Nothing found means no accounts (decision 16).
- Windows: saved settings load unchanged. 0.1.1's one-time removal of an unused default Work account is
  gone.
- Windows: Add Account offers each sign-in source once (a source in use is greyed out) and adds that
  source's account: Personal, or Claude app in purple.
- Windows: the "Both accounts" layout is now "All accounts" (the saved value is unchanged).

### Added
- Windows: a "No accounts" state in the flyout, whose **Open Settings…** opens the Accounts tab, and in
  Settings > Accounts.
- Windows: debug options `--demo-accounts 0|1|2` and `--detect-sign-ins <file>`.

### Fixed
- Windows: settings weren't saved until you changed one, so every launch gave the account a new id: a new
  tray-icon entry in Windows' list each time, and saved usage that was never reused. The first run now
  saves straight away, and saved state for accounts that no longer exist is dropped.
- Windows: demo mode no longer reads or fetches anything when an account is added or switched, or the
  currency changes.
- Windows: context menus (Add Account, text-box edit menus) follow the app's light or dark palette, and the
  Add Account buttons have an accessible name.

## [Windows 0.1.3] - 2026-10-26

### Fixed
- Windows: a closed Settings window stayed in memory after its Accounts tab was shown (about 7 MB and 40
  GDI objects each time). The colour swatches used unfrozen brushes, which kept the window reachable.
- Windows: the flyout finds the taskbar from Windows instead of guessing from the work area, so it opens
  beside the taskbar when the taskbar auto-hides or an app bar is docked.
- Windows: with many accounts the flyout scrolls inside the screen height, and the menu rows stay below.
- Windows: clicking another account's tray icon while the flyout is open moves the flyout to it instead of
  only closing it.
- Windows: open windows restyle their title bar and backdrop when Windows switches light or dark.
- Windows: a long account name wraps instead of running into the cost, and the One at a time title wraps
  instead of running under the refresh button. With more than four accounts the tabs show badges only,
  with the name as a tooltip. The badge and cost line up with the name's first line, as on the Mac.
- Windows: Settings moves up to stay on screen when a taller tab opens.
- Windows: a settings or cache file that can't be written (access denied) is logged instead of closing the
  app. Any other unexpected error is logged by type only.
- Windows: the tray icon size follows the main display's current scale, not the scale at sign-in.

### Added
- Windows: `--selftest <report>` (a resource-leak run) and `--scenario edge` (eight awkward accounts)
  for testing; the colour sheet also shows the icons at 16, 24 and 32 px.

## [Windows 0.1.2] - 2026-10-26

### Changed
- Windows: account colours are ten presets (Orange, Blue, Green, Purple, Pink, Teal, Yellow, Red, Lime,
  Grey), each with a shade for dark and for light taskbars and a badge shade. The tray and the flyout use
  the same shade, so the colour you pick is the colour you see. Tests hold every preset to measured contrast
  and keep them distinct. Colours saved by 0.1.x map to the preset of the same hue (clay stays orange).
- Windows: the tray bars sit on a neutral track; a track tinted with the account colour made orange read
  as red.
- Windows: the colour picker in Settings lists the presets by name with a swatch.

## [Windows 0.1.1] - 2026-10-26

### Changed
- Windows: tray icons show only an account's bars, or its session and weekly percentages as two numbers,
  in the account's colour; colour tells the accounts apart (decision 17). The tag badge is gone.
- Windows: one account by default (Personal, on the Claude Code login). Others are added in Settings, so no
  account appears without a sign-in behind it. Settings saved by 0.1.0 drop the untouched default Work
  account.
- Windows: `--fixtures` adds a Work test account that is never saved, instead of switching a saved account.
- Windows: the one-at-a-time flyout hides the account tabs when there is only one account.

## [Windows 0.1.0] - 2026-10-26

The first Windows version, in `windows/` (C# on .NET 10 with WPF). Tags for it are `windows-vX.Y.Z`.

### Added
- Windows: notification-area icons, one per account by default (a tag badge over the account's bars or
  session percentage) or a single icon (bars, percentage or the spark), drawn at the real pixel size,
  white on a dark taskbar and black on a light one; tooltips with each limit and its reset.
- Windows: a flyout with both layouts (both accounts, the default, or one at a time with the 30-day chart)
  on Windows 11 acrylic, anchored above the tray; a right-click menu with Refresh Now, Settings…, About and
  Quit.
- Windows: Settings with General, Accounts and About, as on the Mac: tray style and icons, limits, layout,
  refresh interval, launch at login (the per-user Run key, off by default) and currency; account names,
  tags, colours, sign-in sources, add and remove.
- Windows: the Claude Code source (`.credentials.json`), the Claude app source (DPAPI and AES-256-GCM,
  read only after Connect…, with the cookie fallback), the cost estimate from Claude Code logs, exchange
  rates, persisted fetch state and rate-limit handling, all ported from the macOS core with its tests.
- Windows: parity tests that reproduce the macOS answer sheet from a fixtures folder, a fixture source
  (`--fixtures`) for testing the Work account without a work sign-in, demo mode (`--demo`), and
  `install.ps1` / `uninstall.ps1`.

## [0.2.0] - 2026-10-26

### Added
- Currency setting for cost figures: AUD (default), USD, EUR, GBP, NZD, CAD, JPY, plus your locale's
  currency when the rate list has it. USD needs no exchange rate and makes no rate request.
- MIT licence.
- Authorship note in the README and the About tab.

### Changed
- Menu bar icon: vector trace of the Claude spark, drawn from a path in code. The app no longer ships
  the Claude app's tray icon PNGs.

### Fixed
- Memory held after switching Settings tabs. Each switch left SwiftUI observation-tracking registrations
  behind (about 130 KB), and nothing released them until the app quit. The Settings window is now torn down
  when it closes and rebuilt on the next open. Measured: 32 MB with the window open, back to 13 MB after
  closing, flat across rounds.

## [0.1.0] - 2026-10-26

### Added
- Menu bar app showing Claude plan limits (5-hour session, weekly, model weekly) for two accounts.
- Sign-in sources: Claude Code login, Claude app login, Safari session. All read-only.
- Menu bar styles: Bars (default), Percentages, Compact, Icon only. Monochrome label.
- Dropdown layouts: both accounts (default) and one at a time, with pace markers and pace lines.
- Cost estimate from Claude Code logs at API prices, in AUD, with a 30-day chart.
- Extra usage display.
- Settings window with General, Accounts and About tabs; Launch at login.
- Rate-limit handling: Retry-After, kept numbers during a pause, no refetch on relaunch when not due.
- Demo mode (`--demo`) with sample data.
- Unified logging (subsystem `com.sipheren.usagebar`).
- Scripts: install, uninstall, build, check-secrets, setup-dev, screenshot QA; pre-commit hook.
