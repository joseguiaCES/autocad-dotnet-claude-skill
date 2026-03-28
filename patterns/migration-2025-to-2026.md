# Migration Guide: AutoCAD 2025 → 2026
> How to update your plugin from AutoCAD 2025 to 2026.

## Overview

AutoCAD 2026 continues to target **.NET 8.0** — the same framework as AutoCAD 2025. There is **no TFM change** required. Migration is primarily a NuGet package version bump with minimal API surface changes.

## Migration Checklist

### 1. Update NuGet Packages

Both versions target `net8.0-windows`. Only the package versions change:

```xml
<!-- Before (2025) -->
<PackageReference Include="AutoCAD.NET" Version="25.0.1" ExcludeAssets="runtime" />

<!-- After (2026) -->
<PackageReference Include="AutoCAD.NET" Version="25.1.0" ExcludeAssets="runtime" />
```

All three packages must be updated together:
| Package | 2025 | 2026 |
|---------|------|------|
| `AutoCAD.NET` | 25.0.1 | 25.1.0 |
| `AutoCAD.NET.Core` | 25.0.0 | 25.1.0 |
| `AutoCAD.NET.Model` | 25.0.0 | 25.1.0 |

**Keep `ExcludeAssets="runtime"`** — AutoCAD provides these assemblies at runtime. You only need them at compile time.

### 2. No TFM Change Needed

Your `.csproj` keeps the same target:
```xml
<!-- Same for both 2025 and 2026 -->
<TargetFramework>net8.0-windows</TargetFramework>
```

### 3. Update Assembly Loading Paths

If your plugin loads dependencies from custom paths (e.g., `AssemblyResolve` handler), verify the paths point to the correct AutoCAD installation directory:

```csharp
// Update paths like:
// C:\Program Files\Autodesk\AutoCAD 2025\ → C:\Program Files\Autodesk\AutoCAD 2026\
```

### 4. Build and Test

```bash
# Build in Release
dotnet build -c Release

# Check for warnings — treat them seriously
# Any CS0618 (obsolete API) warnings may indicate deprecated members
```

## API Changes: 2025 → 2026

### New and Expanded Classes

The 2026 SDK (25.1.0) adds members to several existing classes:

| Class | 2025 Members | 2026 Members | Change |
|-------|-------------|-------------|--------|
| `Database` | 441 | 449 | +8 new members |
| `Table` | 184 | 224 | +40 new members |
| `Entity` | 71 | 80 | +9 new members |
| `MLeader` | 72 | 84 | +12 new members |
| `Surface` | <50 | 56 | Expanded significantly |
| `Dimension` | 122 | 128 | +6 new members |

### No Known Removed APIs

No public APIs were removed between 2025 and 2026. Existing code should compile without changes beyond the NuGet version update.

## Side-by-Side Development

Since both versions target `net8.0-windows`, side-by-side development is straightforward:

### Option A: Conditional Package References (Single Project)
```xml
<TargetFramework>net8.0-windows</TargetFramework>

<!-- Use MSBuild properties or Directory.Build.props to switch versions -->
<PropertyGroup Condition="'$(AutoCADYear)' == '2025'">
    <AutoCADVersion>25.0.1</AutoCADVersion>
</PropertyGroup>
<PropertyGroup Condition="'$(AutoCADYear)' == '2026'">
    <AutoCADVersion>25.1.0</AutoCADVersion>
</PropertyGroup>

<ItemGroup>
    <PackageReference Include="AutoCAD.NET" Version="$(AutoCADVersion)" ExcludeAssets="runtime" />
</ItemGroup>
```

Build with: `dotnet build -p:AutoCADYear=2026`

### Option B: Separate Projects with Shared Source
```
MyPlugin/
├── MyPlugin.2025/
│   └── MyPlugin.2025.csproj  (net8.0, AutoCAD.NET 25.0.1)
├── MyPlugin.2026/
│   └── MyPlugin.2026.csproj  (net8.0, AutoCAD.NET 25.1.0)
└── Shared/
    └── *.cs  (linked or shared via Directory.Build.props)
```

## Common Migration Issues

### Issue: Runtime Crashes After Migration
If your plugin crashes at runtime but compiled fine:
1. Check `AssemblyResolve` handlers for hardcoded paths referencing "AutoCAD 2025"
2. Verify all dependencies are in the expected locations for 2026
3. Check for `TypeLoadException` in AutoCAD's console — indicates a missing or version-mismatched dependency

### Issue: New Members Cause Ambiguity
If 2026 added an overload that creates ambiguity with your code, you may need to add explicit casts or parameter types to resolve it.

## Testing Your Migration

1. Update NuGet packages to 25.1.0
2. Build — should compile cleanly
3. NETLOAD in AutoCAD 2026
4. Run each command — verify no crashes
5. Test entity creation and modification
6. Test file I/O (read/write DWG)
7. Test XData roundtrip
8. Test palette/UI functionality
9. Test with drawings created in AutoCAD 2025 (forward compatibility)
