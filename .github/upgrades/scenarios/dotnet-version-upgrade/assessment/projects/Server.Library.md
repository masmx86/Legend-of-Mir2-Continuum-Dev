# Server\Server.Library.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net8.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 1
- **Dependants**: 1
- **Number of Files**: 350
- **Number of Files with Incidents**: 21
- **Lines of Code**: 100987
- **Estimated LOC to modify**: 111+ (at least 0.1% of the project)

## Related Projects

**Depends on (1)** — projects this one references:

- [C:\Users\xpbs\source\repos\Crystal-Continuum-Dev\Shared\Shared.csproj](../projects/Shared.md)

**Depended on by (1)** — projects that reference this one:

- [C:\Users\xpbs\source\repos\Crystal-Continuum-Dev\Server.MirForms\Server.csproj](../projects/Server.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (1)"]
        P4["<b>📦&nbsp;Server.csproj</b><br/><small>net8.0-windows7.0</small>"]
        click P4 "../projects/Server.md"
    end
    subgraph current["Server.Library.csproj"]
        MAIN["<b>📦&nbsp;Server.Library.csproj</b><br/><small>net8.0</small>"]
        click MAIN "../projects/Server.Library.md"
    end
    subgraph downstream["Dependencies (1)"]
        P2["<b>📦&nbsp;Shared.csproj</b><br/><small>net8.0</small>"]
        click P2 "../projects/Shared.md"
    end
    P4 --> MAIN
    MAIN --> P2

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 2 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 109 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 85265 |  |
| ***Total APIs Analyzed*** | ***85376*** |  |

