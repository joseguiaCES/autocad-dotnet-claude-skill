# Symbol Tables
> BlockTable, LayerTable, TextStyleTable, DimStyleTable, LinetypeTable, RegAppTable, ViewTable, ViewportTable, UcsTable -- iteration, lookup, and creation.

## When To Use
Use symbol tables when your plugin needs to work with named database objects: creating layers, loading linetypes, defining text styles, registering application names for xdata, or iterating block definitions. Every DWG file contains a fixed set of symbol tables accessed via the Database object.

## Core Patterns

### The SymbolTable / SymbolTableRecord Pattern

All symbol tables follow the same structure: a `SymbolTable` contains `SymbolTableRecord` entries. You iterate the table to get record ObjectIds, open each record to inspect or modify it, and add new records through the table.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Runtime;

[assembly: CommandClass(typeof(MyPlugin.TableCommands))]

namespace MyPlugin
{
    public class TableCommands
    {
        [CommandMethod("LISTLAYERS")]
        public void ListAllLayers()
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            var db = doc.Database;
            var ed = doc.Editor;

            using (var tr = db.TransactionManager.StartTransaction())
            {
                var layerTable = tr.GetObject(
                    db.LayerTableId, OpenMode.ForRead) as LayerTable;

                foreach (ObjectId layerId in layerTable)
                {
                    var layer = tr.GetObject(layerId, OpenMode.ForRead)
                        as LayerTableRecord;

                    ed.WriteMessage(
                        $"\n  {layer.Name}" +
                        $"  Color: {layer.Color.ColorIndex}" +
                        $"  Frozen: {layer.IsFrozen}" +
                        $"  Off: {layer.IsOff}");
                }

                tr.Commit();
            }
        }
    }
}
```

### Create a Layer

```csharp
[CommandMethod("CREATELAYER")]
public void CreateLayer()
{
    var doc = Application.DocumentManager.MdiActiveDocument;
    var db = doc.Database;
    var ed = doc.Editor;

    string layerName = "A-WALL-DEMO";

    using (var tr = db.TransactionManager.StartTransaction())
    {
        var layerTable = tr.GetObject(
            db.LayerTableId, OpenMode.ForRead) as LayerTable;

        if (layerTable.Has(layerName))
        {
            ed.WriteMessage($"\nLayer '{layerName}' already exists.\n");
            tr.Commit();
            return;
        }

        var newLayer = new LayerTableRecord
        {
            Name = layerName,
            Color = Color.FromColorIndex(ColorMethod.ByAci, 1),
            LineWeight = LineWeight.LineWeight050,
            IsPlottable = true
        };

        // Must upgrade to ForWrite before adding
        layerTable.UpgradeOpen();
        layerTable.Add(newLayer);
        tr.AddNewlyCreatedDBObject(newLayer, true);

        tr.Commit();
    }

    ed.WriteMessage($"\nCreated layer '{layerName}'.\n");
}
```

### Look Up by Name with Has()

Every symbol table has a `Has(string name)` method that checks existence without throwing.

```csharp
[CommandMethod("ENSURESTYLE")]
public void EnsureTextStyle()
{
    var doc = Application.DocumentManager.MdiActiveDocument;
    var db = doc.Database;

    using (var tr = db.TransactionManager.StartTransaction())
    {
        var textStyleTable = tr.GetObject(
            db.TextStyleTableId, OpenMode.ForRead)
            as TextStyleTable;

        string styleName = "MyNotes";

        if (!textStyleTable.Has(styleName))
        {
            textStyleTable.UpgradeOpen();

            var style = new TextStyleTableRecord
            {
                Name = styleName,
                FileName = "simplex.shx",
                TextSize = 0.0,  // 0 = use current TEXTSIZE
                XScale = 0.85
            };

            textStyleTable.Add(style);
            tr.AddNewlyCreatedDBObject(style, true);
        }

        tr.Commit();
    }
}
```

### Register Application Name (RegAppTable)

Required before you can write xdata to entities.

```csharp
public static void EnsureRegApp(Database db, Transaction tr,
    string appName)
{
    var regAppTable = tr.GetObject(
        db.RegAppTableId, OpenMode.ForRead) as RegAppTable;

    if (!regAppTable.Has(appName))
    {
        regAppTable.UpgradeOpen();

        var regApp = new RegAppTableRecord { Name = appName };
        regAppTable.Add(regApp);
        tr.AddNewlyCreatedDBObject(regApp, true);
    }
}
```

### Load a Linetype

```csharp
[CommandMethod("LOADLINETYPE")]
public void LoadLinetype()
{
    var doc = Application.DocumentManager.MdiActiveDocument;
    var db = doc.Database;
    var ed = doc.Editor;

    string ltName = "DASHED";

    using (var tr = db.TransactionManager.StartTransaction())
    {
        var ltTable = tr.GetObject(
            db.LinetypeTableId, OpenMode.ForRead)
            as LinetypeTable;

        if (!ltTable.Has(ltName))
        {
            // Load from the standard acad.lin file
            db.LoadLineTypeFile(ltName, "acad.lin");
            ed.WriteMessage($"\nLoaded linetype '{ltName}'.\n");
        }
        else
        {
            ed.WriteMessage(
                $"\nLinetype '{ltName}' already loaded.\n");
        }

        tr.Commit();
    }
}
```

### Iterate Block Definitions

```csharp
[CommandMethod("LISTBLOCKS")]
public void ListBlockDefinitions()
{
    var doc = Application.DocumentManager.MdiActiveDocument;
    var db = doc.Database;
    var ed = doc.Editor;

    using (var tr = db.TransactionManager.StartTransaction())
    {
        var bt = tr.GetObject(db.BlockTableId, OpenMode.ForRead)
            as BlockTable;

        foreach (ObjectId btrId in bt)
        {
            var btr = tr.GetObject(btrId, OpenMode.ForRead)
                as BlockTableRecord;

            // Skip model/paper space and anonymous blocks
            if (btr.IsLayout || btr.IsAnonymous)
                continue;

            // Skip xref definitions
            if (btr.IsFromExternalReference ||
                btr.IsFromOverlayReference)
                continue;

            int entityCount = 0;
            foreach (ObjectId entId in btr)
                entityCount++;

            ed.WriteMessage(
                $"\n  {btr.Name}: {entityCount} entities");
        }

        tr.Commit();
    }
}
```

### Name Validation with SymbolUtilityServices

```csharp
public static bool IsValidSymbolName(string name)
{
    try
    {
        SymbolUtilityServices.ValidateSymbolName(
            name, false); // false = allow vertical bar
        return true;
    }
    catch (Autodesk.AutoCAD.Runtime.Exception)
    {
        return false;
    }
}
```

### DimStyle Creation

```csharp
public static ObjectId EnsureDimStyle(
    Database db, Transaction tr, string styleName)
{
    var dimStyleTable = tr.GetObject(
        db.DimStyleTableId, OpenMode.ForRead)
        as DimStyleTable;

    if (dimStyleTable.Has(styleName))
        return dimStyleTable[styleName];

    dimStyleTable.UpgradeOpen();

    var dimStyle = new DimStyleTableRecord
    {
        Name = styleName,
        Dimtxt = 0.125,      // text height
        Dimasz = 0.125,      // arrow size
        Dimexe = 0.0625,     // extension line extension
        Dimexo = 0.0625,     // extension line offset
        Dimdle = 0.0,        // dimension line extension
        Dimtad = 1,          // text above dimension line
        Dimdec = 2           // decimal places
    };

    ObjectId styleId = dimStyleTable.Add(dimStyle);
    tr.AddNewlyCreatedDBObject(dimStyle, true);

    return styleId;
}
```

## Common Mistakes

1. **Forgetting UpgradeOpen** -- Symbol tables are typically opened ForRead. Before calling `.Add()`, you must call `UpgradeOpen()` on the table. Failure to do so throws `eNotOpenForWrite`.

2. **Not calling AddNewlyCreatedDBObject** -- After adding a new record with `.Add()`, you must call `tr.AddNewlyCreatedDBObject(record, true)`. Without this, the object is not tracked by the transaction and may be orphaned.

3. **Case sensitivity** -- Symbol table names in AutoCAD are case-insensitive. `Has("LAYER1")` and `Has("layer1")` return the same result. However, the stored name preserves the original case.

4. **Deleting records with references** -- You cannot erase a LayerTableRecord that still has entities on it, or a BlockTableRecord that still has references. Remove dependent objects first.

5. **Invalid characters in names** -- Names cannot contain `<>\/":;?,=*|'` or non-printable characters. Use `SymbolUtilityServices.ValidateSymbolName` before creating records.

## Version Notes

- **AutoCAD 2025 (.NET 8.0)**: All symbol table classes are in `Autodesk.AutoCAD.DatabaseServices`. The `Has()` method, iteration via `foreach`, and `UpgradeOpen()` pattern are stable across all recent versions.
- **AutoCAD 2026**: No changes to symbol table API.
