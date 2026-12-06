# Smithton Livestream Guide

A small Windows desktop app that shows the Smithton Free Church livestream
setup guide (power on, cameras, lights, Restream, RTMP Web Player, the T-15
go-live sequence, etc.) as a clean, always-available reference window — so
whoever is running the desk doesn't need to dig up a printed sheet or a
shared doc.

It's a static reference viewer: nothing to click through or check off, just
the guide laid out clearly. A File menu holds **Settings** (a "Start with
Windows" toggle, so the guide is already open when the desk laptop is
switched on) and **Exit**; a Help menu holds **Check for Updates** (an
on-demand version of the same GitHub Releases check the app does on
launch, with feedback either way) and **About** (current version + a
one-line summary of the app). Light theme, set in Poppins (embedded in
the app, no need to have it installed on the church laptop). **Print** in
the header opens the guide as a printable page in the default browser, with
the print dialog already up.

It's built with [Avalonia](https://avaloniaui.net/) and compiled with .NET
Native AOT, so it opens almost instantly: there's no runtime to start or code
to JIT-compile at launch.

It also auto-updates itself: on launch it checks this repo's GitHub
Releases, and if a newer version has been published it shows a mandatory
"Update available" popup (no way to dismiss it — it must be applied before
the guide is usable again). Clicking **Update** downloads the new
installer, shows a small progress bar while it does, then runs the
installer fully silently, which closes the app, replaces it, and reopens
it automatically. If GitHub can't be reached (offline, no internet yet)
the check just fails silently and the guide opens normally — it never
blocks you from using the current version because of a failed check. See
[`docs/UPDATE-SYSTEM.md`](docs/UPDATE-SYSTEM.md) for how it works in detail.

## Project layout

- `src/SmithtonLivestreamGuide/` — the Avalonia (.NET 8, Native AOT) app.
- `src/SmithtonLivestreamGuide/MainWindow.axaml` — the guide itself.
- `src/SmithtonLivestreamGuide/MainWindow.Print.cs` — Print: turns the guide
  into a self-contained web page and opens the browser's print dialog
  (Avalonia has no printing support of its own).
- `src/SmithtonLivestreamGuide/UpdateChecker.cs` — polls the GitHub
  Releases API and compares the published tag against the running app's
  version. `CheckForUpdateAsync` is the silent startup check;
  `CheckForUpdateInteractiveAsync` is used by Help → Check for Updates and
  distinguishes "up to date" from "couldn't check".
- `src/SmithtonLivestreamGuide/UpdateInstaller.cs` — downloads the new
  installer and launches it silently.
- `src/SmithtonLivestreamGuide/UpdateWindow.axaml` — the mandatory update
  popup (prompt → progress → error/retry states).
- `src/SmithtonLivestreamGuide/SettingsWindow.axaml` — the File → Settings
  dialog (currently just the "Start with Windows" toggle).
- `src/SmithtonLivestreamGuide/AboutWindow.axaml` — the Help → About dialog
  (version, build date/time, summary, credit).
- `src/SmithtonLivestreamGuide/Fonts/` — the Poppins `.ttf` files, embedded
  into the app as Avalonia resources (SIL Open Font License, see `OFL.txt`).
- `installer/setup.iss` — Inno Setup script that packages the published app
  into a proper Windows installer (Start Menu shortcut, optional desktop
  icon, uninstaller).
- `.github/workflows/build-and-release.yml` — GitHub Actions workflow that
  builds the app and the installer. Run manually on main, it publishes a
  GitHub Release; on a push to any other branch it only uploads the
  installer as a test build, without releasing it.

## Getting a release

1. Go to the repo's **Actions** tab.
2. Select **Build and Release Windows Installer** in the left sidebar.
3. Click **Run workflow**, leave the branch as **main**, and run it.
   (Releases only happen from main.)
4. When it finishes, check the **Releases** page — the installer
   (`SmithtonLivestreamGuide-Setup-<version>.exe`) is attached there.
   Versions are date-based (e.g. `2026.08.27-3`), so every run produces a
   new, uniquely tagged release automatically.

Hand that installer `.exe` to whoever needs it on the church laptop; running
it installs the app properly (Start Menu entry, optional desktop icon,
clean uninstall via "Add or Remove Programs") rather than just leaving a
loose `.exe` to double-click.

> **Note on SmartScreen:** the installer isn't code-signed (that requires a
> paid certificate), so Windows SmartScreen may show an "unrecognized app"
> warning on first run. Clicking **More info → Run anyway** proceeds. If
> this is a problem, a code-signing certificate can be added to the
> workflow later.

> **Note on repo visibility:** the auto-update check calls GitHub's public
> Releases API (`api.github.com/repos/bobchomp/livestreamguide/releases/latest`)
> with no authentication, so this repository needs to stay **public** for
> update checks to work on the church laptop.

## Building locally (optional)

Requires the .NET 8 SDK, the Visual Studio "Desktop development with C++"
workload (Native AOT uses its linker) and Inno Setup 6, on Windows.

```powershell
dotnet publish src/SmithtonLivestreamGuide/SmithtonLivestreamGuide.csproj -c Release -r win-x64

& "C:\Program Files (x86)\Inno Setup 6\ISCC.exe" `
  /DMyAppVersion="1.0.0" `
  /DPublishDir="$PWD\src\SmithtonLivestreamGuide\bin\Release\net8.0\win-x64\publish" `
  installer\setup.iss
```

The installer is written to `dist\`.

For a quick look while editing, `dotnet run --project src/SmithtonLivestreamGuide`
works on Windows, macOS or Linux (without AOT; Start with Windows only works on
Windows).

## Updating the guide content

The guide text lives directly in
`src/SmithtonLivestreamGuide/MainWindow.axaml` as a series of `TextBlock`
entries. Each one's class sets its style: `section` for the big headings,
`sub` for the orange subheadings, and `l1`/`l2` for the two bullet levels.
Print uses the same classes, so the printout follows automatically. Edit it
there, commit, and run the Actions workflow on main to publish a new
installer.
