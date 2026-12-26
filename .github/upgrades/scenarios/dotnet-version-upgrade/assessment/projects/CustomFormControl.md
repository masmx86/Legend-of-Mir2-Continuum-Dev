# Controls\FixedListViewControl\CustomFormControl.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net8.0-windows7.0
- **Proposed Target Framework:** net10.0--windows7.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 0
- **Dependants**: 2
- **Number of Files**: 2
- **Number of Files with Incidents**: 3
- **Lines of Code**: 234
- **Estimated LOC to modify**: 118+ (at least 50.4% of the project)

## Related Projects

**Depended on by (2)** — projects that reference this one:

- [C:\Users\xpbs\source\repos\Crystal-Continuum-Dev\LibraryEditor\LibraryEditor.csproj](../projects/LibraryEditor.md)
- [C:\Users\xpbs\source\repos\Crystal-Continuum-Dev\LibraryViewer\LibraryViewer.csproj](../projects/LibraryViewer.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (2)"]
        P8["<b>📦&nbsp;LibraryEditor.csproj</b><br/><small>net8.0-windows7.0</small>"]
        P9["<b>📦&nbsp;LibraryViewer.csproj</b><br/><small>net8.0-windows7.0</small>"]
        click P8 "../projects/LibraryEditor.md"
        click P9 "../projects/LibraryViewer.md"
    end
    subgraph current["CustomFormControl.csproj"]
        MAIN["<b>📦&nbsp;CustomFormControl.csproj</b><br/><small>net8.0-windows7.0</small>"]
        click MAIN "../projects/CustomFormControl.md"
    end
    P8 --> MAIN
    P9 --> MAIN

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 118 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 85 |  |
| ***Total APIs Analyzed*** | ***203*** |  |

## Project Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| Windows Forms | 118 | 100.0% | Windows Forms APIs for building Windows desktop applications with traditional Forms-based UI that are available in .NET on Windows. Enable Windows Desktop support: Option 1 (Recommended): Target net9.0-windows; Option 2: Add <UseWindowsDesktop>true</UseWindowsDesktop>; Option 3 (Legacy): Use Microsoft.NET.Sdk.WindowsDesktop SDK. |

