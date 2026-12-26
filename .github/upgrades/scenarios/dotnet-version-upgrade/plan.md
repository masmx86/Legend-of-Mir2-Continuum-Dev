# .NET 8.0 to .NET 10.0 Upgrade Plan

## Overview
Upgrade all 12 projects in Crystal-Continuum-Dev from .NET 8.0 to .NET 10.0 (LTS — Support ends Nov 2028).

## Execution Strategy

### Phase 1: Upgrade NuGet Packages (2 packages)
Two packages require version updates to support .NET 10.0:
- `Microsoft.NET.ILLink.Tasks`: 8.0.34 → 10.0.16 (AutoPatcherAdminV2)
- `System.Security.Cryptography.ProtectedData`: 8.0.0 → 10.0.16 (AutoPatcherAdminV2)

### Phase 2: Update Target Frameworks (12 projects)
Update TargetFramework property in all 12 .csproj files:
- Projects with `net8.0`: Update to `net10.0` (3 projects: Server.Library, Shared, LocalizationScan)
- Projects with `net8.0-windows7.0`: Update to `net10.0-windows7.0` (9 projects)

### Phase 3: Validation and Testing
- Build entire solution to verify all projects compile
- Run unit tests if present
- Test all GUI applications for Windows Forms compatibility

## Project Upgrade Map

| Project | Current TFM | New TFM | Type | Package Updates |
|---------|-------------|---------|------|-----------------|
| Client.csproj | net8.0-windows7.0 | net10.0-windows7.0 | WinForms | None |
| Shared.csproj | net8.0 | net10.0 | Library | None |
| Server.Library.csproj | net8.0 | net10.0 | Library | None |
| Server.csproj | net8.0-windows7.0 | net10.0-windows7.0 | WinForms | None |
| AutoPatcherAdmin.csproj | net8.0-windows7.0 | net10.0-windows7.0 | WinForms | None |
| CustomFormControl.csproj | net8.0-windows7.0 | net10.0-windows7.0 | Library | None |
| LibraryEditor.csproj | net8.0-windows7.0 | net10.0-windows7.0 | WinForms | None |
| LibraryViewer.csproj | net8.0-windows7.0 | net10.0-windows7.0 | WinForms | None |
| AutoPatcherAdminV2.csproj | net8.0-windows7.0 | net10.0-windows7.0 | WinForms | 2 packages |
| LocalizationScan.csproj | net8.0 | net10.0 | Console App | None |
| Launcher.csproj | net8.0-windows7.0 | net10.0-windows7.0 | WinForms | None |
| PatcherWebSite | net48 | net48 | .NET Framework | No change (not upgrading legacy) |

## Expected Outcomes

✅ All .NET Core/5+ projects upgraded to .NET 10.0
✅ NuGet packages compatible with .NET 10.0
✅ Solution builds successfully with no errors
✅ Windows Forms applications remain functional
✅ No breaking API changes (Windows Desktop support pre-configured)

## Notes

- **Windows Forms Support**: All projects already have `<UseWindowsForms>true</UseWindowsForms>`, so Windows Forms APIs will be available
- **Global.json**: Update if present to ensure .NET 10.0 SDK is used during build
- **Binding Redirects**: PatcherWebSite (.NET Framework) may need binding redirect configuration
- **Post-Upgrade**: Comprehensive testing recommended for all GUI applications
