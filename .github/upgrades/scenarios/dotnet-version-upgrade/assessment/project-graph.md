# Projects Relationship Graph

[← Back to the assessment index](../assessment.md)

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart LR
    P1["<b>📦&nbsp;Client.csproj</b><br/><small>net8.0-windows7.0</small>"]
    P2["<b>📦&nbsp;Shared.csproj</b><br/><small>net8.0</small>"]
    P3["<b>📦&nbsp;Server.Library.csproj</b><br/><small>net8.0</small>"]
    P4["<b>📦&nbsp;Server.csproj</b><br/><small>net8.0-windows7.0</small>"]
    P5["<b>⚙️&nbsp;PatcherWebSite</b><br/><small>net48</small>"]
    P6["<b>📦&nbsp;AutoPatcherAdmin.csproj</b><br/><small>net8.0-windows7.0</small>"]
    P7["<b>📦&nbsp;CustomFormControl.csproj</b><br/><small>net8.0-windows7.0</small>"]
    P8["<b>📦&nbsp;LibraryEditor.csproj</b><br/><small>net8.0-windows7.0</small>"]
    P9["<b>📦&nbsp;LibraryViewer.csproj</b><br/><small>net8.0-windows7.0</small>"]
    P10["<b>📦&nbsp;AutoPatcherAdminV2.csproj</b><br/><small>net8.0-windows7.0</small>"]
    P11["<b>📦&nbsp;LocalizationScan.csproj</b><br/><small>net8.0</small>"]
    P12["<b>📦&nbsp;Launcher.csproj</b><br/><small>net8.0-windows7.0</small>"]
    P1 --> P2
    P3 --> P2
    P4 --> P2
    P4 --> P3
    P8 --> P2
    P8 --> P7
    P9 --> P7
    click P1 "projects/Client.md"
    click P2 "projects/Shared.md"
    click P3 "projects/Server.Library.md"
    click P4 "projects/Server.md"
    click P5 "projects/PatcherWebSite.md"
    click P6 "projects/AutoPatcherAdmin.md"
    click P7 "projects/CustomFormControl.md"
    click P8 "projects/LibraryEditor.md"
    click P9 "projects/LibraryViewer.md"
    click P10 "projects/AutoPatcherAdminV2.md"
    click P11 "projects/LocalizationScan.md"
    click P12 "projects/Launcher.md"

```

