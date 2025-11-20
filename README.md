# File Explorer Action Bar Diagnostic Tool

## Purpose

This diagnostic tool helps identify the correct window class name for the File Explorer action bar in Windows 11. If Microsoft changes the control structure in future Windows updates, you can use this tool to find the new class name.

## Current Known Class Name

**Windows 11 (as of November 2025):**
```
Microsoft.UI.Content.DesktopChildSiteBridge
```

## When to Use This Tool

Use this diagnostic tool when:
- Windows updates cause the ActionBarBlocker to stop working
- The action bar becomes visible again after a system update
- You need to verify the correct control class name

## How to Use

1. **Open File Explorer** - Make sure at least one File Explorer window is open
2. **Run the diagnostic tool:**
   ```bash
   dotnet run
   ```
   or build and run the executable:
   ```bash
   dotnet build
   cd bin/Debug/net9.0
   ./ActionBarDiagnostic.exe
   ```

3. **Look for highlighted controls** - The tool will highlight (in green) any controls with these keywords:
   - Desktop
   - Bridge
   - UI
   - Content

4. **Identify the action bar control** - Look for:
   - **VISIBLE** status
   - Located near the top of the control hierarchy
   - Class name similar to `Microsoft.UI.Content.DesktopChildSiteBridge`

## Sample Output

```
================================================================================
  File Explorer Action Bar Diagnostic Tool
================================================================================

Current known class name: Microsoft.UI.Content.DesktopChildSiteBridge

╔══════════════════════════════════════════════════════════════════════════════╗
║ FOUND: Documents - File Explorer                                              ║
║ HWND: 0xE01B0                                                                 ║
╚══════════════════════════════════════════════════════════════════════════════╝

Enumerating ALL child controls (depth 3):

    ├─ [1] TITLE_BAR_SCAFFOLDING_WINDOW_CLASS (VISIBLE)
    ├─ [2] InputNonClientPointerSource (VISIBLE)
    ├─ [3] ShellTabWindowClass (VISIBLE)
>>> ├─ [4] Microsoft.UI.Content.DesktopChildSiteBridge (VISIBLE)  ← THIS ONE!
```

## Updating ActionBarBlocker

If you find a new class name:

1. Open `ActionBarBlocker\Program.cs`
2. Find this line (around line 90):
   ```csharp
   const string bridgeClass = "Microsoft.UI.Content.DesktopChildSiteBridge";
   ```
3. Replace with the new class name you discovered
4. Rebuild and test ActionBarBlocker

## Technical Details

- Uses standard Win32 APIs (user32.dll)
- Enumerates all child windows of File Explorer
- Scans 3 levels deep in the window hierarchy
- Highlights potential matches based on keywords

## Requirements

- .NET 9.0 or higher
- Windows 11 (for the action bar feature)
- File Explorer window must be open when running

## License

Part of the ActionBarBlocker project.
