# Shared\Shared.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net8.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 0
- **Dependants**: 4
- **Number of Files**: 28
- **Number of Files with Incidents**: 13
- **Lines of Code**: 20249
- **Estimated LOC to modify**: 186+ (at least 0.9% of the project)

## Related Projects

**Depended on by (4)** — projects that reference this one:

- [C:\Users\xpbs\source\repos\Crystal-Continuum-Dev\Client\Client.csproj](../projects/Client.md)
- [C:\Users\xpbs\source\repos\Crystal-Continuum-Dev\LibraryEditor\LibraryEditor.csproj](../projects/LibraryEditor.md)
- [C:\Users\xpbs\source\repos\Crystal-Continuum-Dev\Server.MirForms\Server.csproj](../projects/Server.md)
- [C:\Users\xpbs\source\repos\Crystal-Continuum-Dev\Server\Server.Library.csproj](../projects/Server.Library.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (4)"]
        P1["<b>📦&nbsp;Client.csproj</b><br/><small>net8.0-windows7.0</small>"]
        P3["<b>📦&nbsp;Server.Library.csproj</b><br/><small>net8.0</small>"]
        P4["<b>📦&nbsp;Server.csproj</b><br/><small>net8.0-windows7.0</small>"]
        P8["<b>📦&nbsp;LibraryEditor.csproj</b><br/><small>net8.0-windows7.0</small>"]
        click P1 "../projects/Client.md"
        click P3 "../projects/Server.Library.md"
        click P4 "../projects/Server.md"
        click P8 "../projects/LibraryEditor.md"
    end
    subgraph current["Shared.csproj"]
        MAIN["<b>📦&nbsp;Shared.csproj</b><br/><small>net8.0</small>"]
        click MAIN "../projects/Shared.md"
    end
    P1 --> MAIN
    P3 --> MAIN
    P4 --> MAIN
    P8 --> MAIN

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 2 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 184 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 18067 |  |
| ***Total APIs Analyzed*** | ***18253*** |  |

## Project Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| Deprecated Remoting & Serialization | 2 | 1.1% | Legacy .NET Remoting, BinaryFormatter, and related serialization APIs that are deprecated and removed for security reasons. Remoting provided distributed object communication but had significant security vulnerabilities. Migrate to gRPC, HTTP APIs, or modern serialization (System.Text.Json, protobuf). |

