# Server.MirForms\Server.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net8.0-windows7.0
- **Proposed Target Framework:** net10.0-windows
- **SDK-style**: True
- **Project Kind:** WinForms
- **Dependencies**: 2
- **Dependants**: 0
- **Number of Files**: 139
- **Number of Files with Incidents**: 95
- **Lines of Code**: 59330
- **Estimated LOC to modify**: 74727+ (at least 126.0% of the project)

## Related Projects

**Depends on (2)** — projects this one references:

- [C:\Users\xpbs\source\repos\Crystal-Continuum-Dev\Server\Server.Library.csproj](../projects/Server.Library.md)
- [C:\Users\xpbs\source\repos\Crystal-Continuum-Dev\Shared\Shared.csproj](../projects/Shared.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["Server.csproj"]
        MAIN["<b>📦&nbsp;Server.csproj</b><br/><small>net8.0-windows7.0</small>"]
        click MAIN "../projects/Server.md"
    end
    subgraph downstream["Dependencies (2)"]
        P2["<b>📦&nbsp;Shared.csproj</b><br/><small>net8.0</small>"]
        P3["<b>📦&nbsp;Server.Library.csproj</b><br/><small>net8.0</small>"]
        click P2 "../projects/Shared.md"
        click P3 "../projects/Server.Library.md"
    end
    MAIN --> P2
    MAIN --> P3

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 73801 | High - Require code changes |
| 🟡 Source Incompatible | 926 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 61949 |  |
| ***Total APIs Analyzed*** | ***136676*** |  |

## Project Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| GDI+ / System.Drawing | 926 | 1.2% | System.Drawing APIs for 2D graphics, imaging, and printing that are available via NuGet package System.Drawing.Common. Note: Not recommended for server scenarios due to Windows dependencies; consider cross-platform alternatives like SkiaSharp or ImageSharp for new code. |
| Windows Forms Legacy Controls | 4172 | 5.6% | Legacy Windows Forms controls that have been removed from .NET Core/5+ including StatusBar, DataGrid, ContextMenu, MainMenu, MenuItem, and ToolBar. These controls were replaced by more modern alternatives. Use ToolStrip, MenuStrip, ContextMenuStrip, and DataGridView instead. |
| Windows Forms | 73801 | 98.8% | Windows Forms APIs for building Windows desktop applications with traditional Forms-based UI that are available in .NET on Windows. Enable Windows Desktop support: Option 1 (Recommended): Target net9.0-windows; Option 2: Add <UseWindowsDesktop>true</UseWindowsDesktop>; Option 3 (Legacy): Use Microsoft.NET.Sdk.WindowsDesktop SDK. |

