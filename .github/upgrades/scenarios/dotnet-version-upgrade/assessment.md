# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v10.0.

Detailed findings live alongside this file in `assessment/`. This page is the index: read it first, then open only the documents you need.

## Table of Contents

- [Executive Summary](#executive-summary)
  - [Highlevel Metrics](#highlevel-metrics)
  - [Projects Compatibility](#projects-compatibility)
  - [Package Compatibility](#package-compatibility)
  - [API Compatibility](#api-compatibility)
  - [Binding Redirect Configuration](#binding-redirect-configuration)
- [Top API Migration Challenges](#top-api-migration-challenges)
  - [Technologies and Features](#technologies-and-features)
  - [Most Frequent API Issues](#most-frequent-api-issues)
- [Detailed Reports](#detailed-reports)
  - [Projects Relationship Graph](assessment/project-graph.md)
  - [Aggregate NuGet packages details](assessment/nuget/aggregate-packages.md)
  - [Most Frequent API Issues (complete list)](assessment/api-issues/most-frequent-api-issues.md)
  - [Project Details](#project-details)

## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 12 | All require upgrade |
| Total NuGet Packages | 32 | 2 need upgrade |
| Total Code Files | 651 |  |
| Total Code Files with Incidents | 243 |  |
| Total Lines of Code | 273551 |  |
| Total Number of Issues | 90098 |  |
| Proposed Target Framework | net10.0, net10.0--windows7.0, net10.0-windows |  |
| Estimated LOC to modify | 90083+ | at least 32.9% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Package Issues | API Issues | Binding Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :--- |
| [AutoPatcherAdmin\AutoPatcherAdmin.csproj](assessment/projects/AutoPatcherAdmin.md) | net8.0-windows7.0 | 🟡 Medium | 0 | 678 | 0 | 678+ | WinForms, Sdk Style = True |
| [AutoPatcherAdminV2\AutoPatcherAdminV2.csproj](assessment/projects/AutoPatcherAdminV2.md) | net8.0-windows7.0 | 🟡 Medium | 2 | 2458 | 0 | 2458+ | WinForms, Sdk Style = True |
| [Client\Client.csproj](assessment/projects/Client.md) | net8.0-windows7.0 | 🟡 Medium | 0 | 5146 | 0 | 5146+ | WinForms, Sdk Style = True |
| [Controls\FixedListViewControl\CustomFormControl.csproj](assessment/projects/CustomFormControl.md) | net8.0-windows7.0 | 🟡 Medium | 0 | 118 | 0 | 118+ | ClassLibrary, Sdk Style = True |
| [Launcher\Launcher.csproj](assessment/projects/Launcher.md) | net8.0-windows7.0 | 🟡 Medium | 0 | 2126 | 0 | 2126+ | WinForms, Sdk Style = True |
| [LibraryEditor\LibraryEditor.csproj](assessment/projects/LibraryEditor.md) | net8.0-windows7.0 | 🟡 Medium | 0 | 3622 | 0 | 3622+ | WinForms, Sdk Style = True |
| [LibraryViewer\LibraryViewer.csproj](assessment/projects/LibraryViewer.md) | net8.0-windows7.0 | 🟡 Medium | 0 | 910 | 0 | 910+ | WinForms, Sdk Style = True |
| [PatcherWebSite](assessment/projects/PatcherWebSite.md) | net48 | 🟢 Low | 0 | 0 | 1 |  | ClassicClassLibrary, Sdk Style = False |
| [Server.MirForms\Server.csproj](assessment/projects/Server.md) | net8.0-windows7.0 | 🟡 Medium | 0 | 74727 | 0 | 74727+ | WinForms, Sdk Style = True |
| [Server\Server.Library.csproj](assessment/projects/Server.Library.md) | net8.0 | 🟢 Low | 0 | 111 | 0 | 111+ | ClassLibrary, Sdk Style = True |
| [Shared\Shared.csproj](assessment/projects/Shared.md) | net8.0 | 🟢 Low | 0 | 186 | 0 | 186+ | ClassLibrary, Sdk Style = True |
| [tools\LocalizationScan\LocalizationScan.csproj](assessment/projects/LocalizationScan.md) | net8.0 | 🟢 Low | 0 | 1 | 0 | 1+ | DotNetCoreApp, Sdk Style = True |

### Package Compatibility

| Status | Count | Percentage |
| :--- | :---: | :---: |
| ✅ Compatible | 30 | 93.8% |
| ⚠️ Incompatible | 0 | 0.0% |
| 🔄 Upgrade Recommended | 2 | 6.3% |
| ***Total NuGet Packages*** | ***32*** | ***100%*** |

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 86823 | High - Require code changes |
| 🟡 Source Incompatible | 2847 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 413 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 264762 |  |
| ***Total APIs Analyzed*** | ***354845*** |  |

### Binding Redirect Configuration

| Severity | Count | Description |
| :--- | :---: | :--- |
| 🟡Potential | 1 | May cause issues in certain scenarios |
| ***Total Binding Issues*** | ***1*** | ***Across 1 project(s)*** |

## Top API Migration Challenges

### Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| Windows Forms | 86823 | 96.4% | Windows Forms APIs for building Windows desktop applications with traditional Forms-based UI that are available in .NET on Windows. Enable Windows Desktop support: Option 1 (Recommended): Target net9.0-windows; Option 2: Add <UseWindowsDesktop>true</UseWindowsDesktop>; Option 3 (Legacy): Use Microsoft.NET.Sdk.WindowsDesktop SDK. |
| Windows Forms Legacy Controls | 4964 | 5.5% | Legacy Windows Forms controls that have been removed from .NET Core/5+ including StatusBar, DataGrid, ContextMenu, MainMenu, MenuItem, and ToolBar. These controls were replaced by more modern alternatives. Use ToolStrip, MenuStrip, ContextMenuStrip, and DataGridView instead. |
| GDI+ / System.Drawing | 2831 | 3.1% | System.Drawing APIs for 2D graphics, imaging, and printing that are available via NuGet package System.Drawing.Common. Note: Not recommended for server scenarios due to Windows dependencies; consider cross-platform alternatives like SkiaSharp or ImageSharp for new code. |
| Deprecated Remoting & Serialization | 2 | 0.0% | Legacy .NET Remoting, BinaryFormatter, and related serialization APIs that are deprecated and removed for security reasons. Remoting provided distributed object communication but had significant security vulnerabilities. Migrate to gRPC, HTTP APIs, or modern serialization (System.Text.Json, protobuf). |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |
| T:System.Windows.Forms.Label | 8073 | 9.0% | Binary Incompatible |
| T:System.Windows.Forms.TextBox | 7126 | 7.9% | Binary Incompatible |
| T:System.Windows.Forms.CheckBox | 2543 | 2.8% | Binary Incompatible |
| T:System.Windows.Forms.TabPage | 2385 | 2.6% | Binary Incompatible |
| T:System.Windows.Forms.Button | 2311 | 2.6% | Binary Incompatible |
| T:System.Windows.Forms.Control.ControlCollection | 2303 | 2.6% | Binary Incompatible |
| P:System.Windows.Forms.Control.Controls | 2302 | 2.6% | Binary Incompatible |
| M:System.Windows.Forms.Control.ControlCollection.Add(System.Windows.Forms.Control) | 2227 | 2.5% | Binary Incompatible |
| P:System.Windows.Forms.Control.Name | 2203 | 2.4% | Binary Incompatible |
| P:System.Windows.Forms.Control.Size | 2189 | 2.4% | Binary Incompatible |

The table above is the top 10. See [the complete list](assessment/api-issues/most-frequent-api-issues.md) for every affected API.

## Detailed Reports

- [Projects Relationship Graph](assessment/project-graph.md)
- [Aggregate NuGet packages details](assessment/nuget/aggregate-packages.md)
- [Most Frequent API Issues (complete list)](assessment/api-issues/most-frequent-api-issues.md)

### Project Details

- [AutoPatcherAdmin\AutoPatcherAdmin.csproj](assessment/projects/AutoPatcherAdmin.md)
- [AutoPatcherAdminV2\AutoPatcherAdminV2.csproj](assessment/projects/AutoPatcherAdminV2.md)
- [Client\Client.csproj](assessment/projects/Client.md)
- [Controls\FixedListViewControl\CustomFormControl.csproj](assessment/projects/CustomFormControl.md)
- [Launcher\Launcher.csproj](assessment/projects/Launcher.md)
- [LibraryEditor\LibraryEditor.csproj](assessment/projects/LibraryEditor.md)
- [LibraryViewer\LibraryViewer.csproj](assessment/projects/LibraryViewer.md)
- [PatcherWebSite](assessment/projects/PatcherWebSite.md)
- [Server.MirForms\Server.csproj](assessment/projects/Server.md)
- [Server\Server.Library.csproj](assessment/projects/Server.Library.md)
- [Shared\Shared.csproj](assessment/projects/Shared.md)
- [tools\LocalizationScan\LocalizationScan.csproj](assessment/projects/LocalizationScan.md)


