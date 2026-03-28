# Version Quirks
> Per-version behavior differences and undocumented changes.

## AutoCAD 2025 → 2026

### Same TFM — Both .NET 8.0
- **2025:** `net8.0-windows` (.NET 8.0)
- **2026:** `net8.0-windows` (.NET 8.0)
- No TFM retargeting needed. Both versions target the same .NET runtime.

### NuGet Package Versions
| Package | 2025 | 2026 |
|---------|------|------|
| AutoCAD.NET | 25.0.1 | 25.1.0 |
| AutoCAD.NET.Core | 25.0.0 | 25.1.0 |
| AutoCAD.NET.Model | 25.0.0 | 25.1.0 |

### API Additions in 2026
- `DatabaseServices.Surface` class expanded significantly (gained its own split file: 56 members vs sub-50 in 2025)
- `DatabaseServices.Table` grew from 184 to 224 members
- `DatabaseServices.Entity` grew from 71 to 80 members
- `DatabaseServices.MLeader` expanded from 72 to 84 members
- `Runtime` namespace grew from 55 to 64 types
- `Ribbon` namespace: 39 → 42 types (new ribbon controls)
- 23 new types, 306 new members overall

### Behavioral Quirks Across Versions

#### ReadDwgFile Silent Version Handling
`Database.ReadDwgFile()` silently handles DWG version differences. A 2018-format DWG opens fine in 2025 and 2026. But saving as current version is one-way — you can't save back to an older format without explicitly using `DwgVersion` enum.

#### Selection Filter Case Sensitivity
Layer name filters in `SelectionFilter` (`TypedValue(8, "layername")`) are case-insensitive in both 2025 and 2026, but this is not documented. Don't rely on it — use consistent casing.

#### PaletteSet Visibility Persistence
PaletteSet state persistence (`PaletteSetStyles.ShowAutoHideButton | PaletteSetStyles.ShowCloseButton`) works identically in both versions, but the default docking positions may differ between 2025 and 2026 on first run.

## Known Issues (Both Versions)

### Editor.GetSelection with Crossing Window
`Editor.SelectCrossingWindow()` returns entities that are merely touched by the window boundary, not fully contained. This is by design but often surprises developers expecting containment semantics. Use `SelectWindow()` for containment.

### Transaction.GetObject Type Casting
`GetObject()` returns `DBObject`. Casting to the wrong type throws `InvalidCastException`, not an AutoCAD-specific error. Always check the type or use `is`/`as`:
```csharp
var dbObj = tr.GetObject(id, OpenMode.ForRead);
if (dbObj is Line line)
{
    // Safe to use line
}
```

### BlockReference.AttributeCollection Ordering
The order of attributes in `BlockReference.AttributeCollection` is not guaranteed to match the order of `AttributeDefinition`s in the source `BlockTableRecord`. Always look up attributes by tag name, never by index.

## Future Versions

This file will be updated as new AutoCAD SDK versions ship.
