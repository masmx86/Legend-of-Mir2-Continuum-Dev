# LibraryViewer\LibraryViewer.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net8.0-windows7.0
- **Proposed Target Framework:** net10.0-windows
- **SDK-style**: True
- **Project Kind:** WinForms
- **Dependencies**: 1
- **Dependants**: 0
- **Number of Files**: 8
- **Number of Files with Incidents**: 7
- **Lines of Code**: 1155
- **Estimated LOC to modify**: 910+ (at least 78.8% of the project)

## Related Projects

**Depends on (1)** — projects this one references:

- [C:\Users\xpbs\source\repos\Crystal-Continuum-Dev\Controls\FixedListViewControl\CustomFormControl.csproj](../projects/CustomFormControl.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["LibraryViewer.csproj"]
        MAIN["<b>📦&nbsp;LibraryViewer.csproj</b><br/><small>net8.0-windows7.0</small>"]
        click MAIN "../projects/LibraryViewer.md"
    end
    subgraph downstream["Dependencies (1)"]
        P7["<b>📦&nbsp;CustomFormControl.csproj</b><br/><small>net8.0-windows7.0</small>"]
        click P7 "../projects/CustomFormControl.md"
    end
    MAIN --> P7

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 881 | High - Require code changes |
| 🟡 Source Incompatible | 29 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 1283 |  |
| ***Total APIs Analyzed*** | ***2193*** |  |

## Project Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| GDI+ / System.Drawing | 29 | 3.2% | System.Drawing APIs for 2D graphics, imaging, and printing that are available via NuGet package System.Drawing.Common. Note: Not recommended for server scenarios due to Windows dependencies; consider cross-platform alternatives like SkiaSharp or ImageSharp for new code. |
| Windows Forms | 881 | 96.8% | Windows Forms APIs for building Windows desktop applications with traditional Forms-based UI that are available in .NET on Windows. Enable Windows Desktop support: Option 1 (Recommended): Target net9.0-windows; Option 2: Add <UseWindowsDesktop>true</UseWindowsDesktop>; Option 3 (Legacy): Use Microsoft.NET.Sdk.WindowsDesktop SDK. |

