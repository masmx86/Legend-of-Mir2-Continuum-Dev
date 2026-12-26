# Client\Client.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net8.0-windows7.0
- **Proposed Target Framework:** net10.0-windows
- **SDK-style**: True
- **Project Kind:** WinForms
- **Dependencies**: 1
- **Dependants**: 0
- **Number of Files**: 111
- **Number of Files with Incidents**: 65
- **Lines of Code**: 76000
- **Estimated LOC to modify**: 5146+ (at least 6.8% of the project)

## Related Projects

**Depends on (1)** — projects this one references:

- [C:\Users\xpbs\source\repos\Crystal-Continuum-Dev\Shared\Shared.csproj](../projects/Shared.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["Client.csproj"]
        MAIN["<b>📦&nbsp;Client.csproj</b><br/><small>net8.0-windows7.0</small>"]
        click MAIN "../projects/Client.md"
    end
    subgraph downstream["Dependencies (1)"]
        P2["<b>📦&nbsp;Shared.csproj</b><br/><small>net8.0</small>"]
        click P2 "../projects/Shared.md"
    end
    MAIN --> P2

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 4052 | High - Require code changes |
| 🟡 Source Incompatible | 1088 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 6 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 80127 |  |
| ***Total APIs Analyzed*** | ***85273*** |  |

## Project Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| GDI+ / System.Drawing | 1087 | 21.1% | System.Drawing APIs for 2D graphics, imaging, and printing that are available via NuGet package System.Drawing.Common. Note: Not recommended for server scenarios due to Windows dependencies; consider cross-platform alternatives like SkiaSharp or ImageSharp for new code. |
| Windows Forms | 4052 | 78.7% | Windows Forms APIs for building Windows desktop applications with traditional Forms-based UI that are available in .NET on Windows. Enable Windows Desktop support: Option 1 (Recommended): Target net9.0-windows; Option 2: Add <UseWindowsDesktop>true</UseWindowsDesktop>; Option 3 (Legacy): Use Microsoft.NET.Sdk.WindowsDesktop SDK. |

