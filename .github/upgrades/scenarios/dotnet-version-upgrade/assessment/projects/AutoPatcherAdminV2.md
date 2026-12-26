# AutoPatcherAdminV2\AutoPatcherAdminV2.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net8.0-windows7.0
- **Proposed Target Framework:** net10.0-windows
- **SDK-style**: True
- **Project Kind:** WinForms
- **Dependencies**: 0
- **Dependants**: 0
- **Number of Files**: 11
- **Number of Files with Incidents**: 8
- **Lines of Code**: 4222
- **Estimated LOC to modify**: 2458+ (at least 58.2% of the project)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["AutoPatcherAdminV2.csproj"]
        MAIN["<b>📦&nbsp;AutoPatcherAdminV2.csproj</b><br/><small>net8.0-windows7.0</small>"]
        click MAIN "../projects/AutoPatcherAdminV2.md"
    end

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 2215 | High - Require code changes |
| 🟡 Source Incompatible | 162 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 81 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 5050 |  |
| ***Total APIs Analyzed*** | ***7508*** |  |

## NuGet Package Issues

| Package | Current Version | Suggested Version | Severity | Issue |
| :--- | :---: | :---: | :---: | :--- |
| Microsoft.NET.ILLink.Tasks | 8.0.34 | 10.0.16 | 🟡 Potential | NuGet package upgrade is recommended |
| System.Security.Cryptography.ProtectedData | 8.0.0 | 10.0.16 | 🟡 Potential | NuGet package upgrade is recommended |

Every project affected by these packages, and the versions the repository settles on: [aggregate NuGet packages](../nuget/aggregate-packages.md).

## Project Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| Windows Forms Legacy Controls | 383 | 15.6% | Legacy Windows Forms controls that have been removed from .NET Core/5+ including StatusBar, DataGrid, ContextMenu, MainMenu, MenuItem, and ToolBar. These controls were replaced by more modern alternatives. Use ToolStrip, MenuStrip, ContextMenuStrip, and DataGridView instead. |
| GDI+ / System.Drawing | 151 | 6.1% | System.Drawing APIs for 2D graphics, imaging, and printing that are available via NuGet package System.Drawing.Common. Note: Not recommended for server scenarios due to Windows dependencies; consider cross-platform alternatives like SkiaSharp or ImageSharp for new code. |
| Windows Forms | 2215 | 90.1% | Windows Forms APIs for building Windows desktop applications with traditional Forms-based UI that are available in .NET on Windows. Enable Windows Desktop support: Option 1 (Recommended): Target net9.0-windows; Option 2: Add <UseWindowsDesktop>true</UseWindowsDesktop>; Option 3 (Legacy): Use Microsoft.NET.Sdk.WindowsDesktop SDK. |

