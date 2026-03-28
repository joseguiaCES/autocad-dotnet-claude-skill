# Layers and Properties
> Create, query, and manage layers, linetypes, and entity property overrides in AutoCAD .NET plugins.

## When To Use

Use these patterns whenever your plugin needs to organize entities onto specific layers, enforce drawing standards (colors, linetypes, lineweights), or read/write entity-level property overrides. Layer management is foundational to nearly every AutoCAD plugin.

## Core Patterns

### Safe Layer Creation (Check-Then-Create)

The standard pattern: check if a layer exists, create it only if missing. Always wrapped in a transaction.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Runtime;

namespace AcadLayerDemo
{
    public class LayerCommands
    {
        [CommandMethod("CREATELAYER")]
        public void CreateLayerSafe()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                LayerTable lt = tr.GetObject(
                    db.LayerTableId, OpenMode.ForRead) as LayerTable;

                string layerName = "S-BEAM-CTL";

                if (!lt.Has(layerName))
                {
                    // Upgrade LayerTable to write so we can add a record
                    lt.UpgradeOpen();

                    LayerTableRecord ltr = new LayerTableRecord();
                    ltr.Name = layerName;
                    ltr.Color = Color.FromColorIndex(ColorMethod.ByAci, 3); // green
                    ltr.LineWeight = LineWeight.LineWeight050;
                    ltr.Description = "Structural beam control lines";

                    // Assign a linetype (must already be loaded -- see next pattern)
                    LinetypeTable ltt = tr.GetObject(
                        db.LinetypeTableId, OpenMode.ForRead) as LinetypeTable;
                    if (ltt.Has("DASHED"))
                    {
                        ltr.LinetypeObjectId = ltt["DASHED"];
                    }

                    lt.Add(ltr);
                    tr.AddNewlyCreatedDBObject(ltr, true);
                }

                tr.Commit();
            }
        }

        /// <summary>
        /// Reusable helper: ensures a layer exists with the given properties.
        /// Call from inside an active transaction.
        /// </summary>
        public static ObjectId EnsureLayer(
            Transaction tr,
            Database db,
            string name,
            short colorIndex,
            LineWeight lineWeight = LineWeight.ByLineWeightDefault,
            string linetypeName = "Continuous")
        {
            LayerTable lt = tr.GetObject(
                db.LayerTableId, OpenMode.ForRead) as LayerTable;

            if (lt.Has(name))
                return lt[name];

            lt.UpgradeOpen();

            LayerTableRecord ltr = new LayerTableRecord();
            ltr.Name = name;
            ltr.Color = Color.FromColorIndex(ColorMethod.ByAci, colorIndex);
            ltr.LineWeight = lineWeight;

            // Resolve linetype
            LinetypeTable ltt = tr.GetObject(
                db.LinetypeTableId, OpenMode.ForRead) as LinetypeTable;
            if (ltt.Has(linetypeName))
            {
                ltr.LinetypeObjectId = ltt[linetypeName];
            }

            ObjectId layerId = lt.Add(ltr);
            tr.AddNewlyCreatedDBObject(ltr, true);

            return layerId;
        }
    }
}
```

### Loading Linetypes from acad.lin

Linetypes like DASHED, CENTER, and HIDDEN are not loaded by default. You must load them from the linetype definition file before assigning them.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Runtime;

namespace AcadLayerDemo
{
    public class LinetypeCommands
    {
        [CommandMethod("LOADLINETYPES")]
        public void LoadLinetypes()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;

            // Standard linetype file -- use "acadiso.lin" for metric drawings
            string ltFile = "acad.lin";

            string[] neededTypes = { "DASHED", "CENTER", "HIDDEN", "DASHDOT" };

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                LinetypeTable ltt = tr.GetObject(
                    db.LinetypeTableId, OpenMode.ForRead) as LinetypeTable;

                foreach (string ltName in neededTypes)
                {
                    if (!ltt.Has(ltName))
                    {
                        try
                        {
                            db.LoadLineTypeFile(ltName, ltFile);
                        }
                        catch (Autodesk.AutoCAD.Runtime.Exception ex)
                        {
                            // Common: linetype not found in file, or file not found
                            doc.Editor.WriteMessage(
                                $"\nFailed to load linetype '{ltName}': {ex.Message}");
                        }
                    }
                }

                tr.Commit();
            }

            doc.Editor.WriteMessage("\nLinetypes loaded.");
        }
    }
}
```

### Layer State Management (On/Off, Freeze/Thaw, Lock/Unlock)

Controlling layer visibility and editability. Important distinction: Off layers still regenerate (slower); Frozen layers skip regeneration entirely.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Runtime;

namespace AcadLayerDemo
{
    public class LayerStateCommands
    {
        [CommandMethod("TOGGLELAYERS")]
        public void ToggleLayerStates()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                LayerTable lt = tr.GetObject(
                    db.LayerTableId, OpenMode.ForRead) as LayerTable;

                foreach (ObjectId layerId in lt)
                {
                    LayerTableRecord ltr = tr.GetObject(
                        layerId, OpenMode.ForRead) as LayerTableRecord;

                    // Skip layer 0 -- it cannot be frozen or turned off safely
                    if (ltr.Name == "0") continue;

                    // Example: freeze all layers starting with "A-" (architectural)
                    if (ltr.Name.StartsWith("A-"))
                    {
                        ltr.UpgradeOpen();

                        // IsFrozen: entities are not regenerated at all
                        ltr.IsFrozen = true;

                        // IsOff: entities are regenerated but not displayed
                        // ltr.IsOff = true;

                        // IsLocked: entities visible but cannot be edited
                        // ltr.IsLocked = true;
                    }
                }

                tr.Commit();
            }
        }

        [CommandMethod("LAYERREPORT")]
        public void LayerReport()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            var ed = doc.Editor;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                LayerTable lt = tr.GetObject(
                    db.LayerTableId, OpenMode.ForRead) as LayerTable;

                ed.WriteMessage("\n--- Layer Report ---");

                foreach (ObjectId layerId in lt)
                {
                    LayerTableRecord ltr = tr.GetObject(
                        layerId, OpenMode.ForRead) as LayerTableRecord;

                    string state = "";
                    if (ltr.IsFrozen) state += " FROZEN";
                    if (ltr.IsOff) state += " OFF";
                    if (ltr.IsLocked) state += " LOCKED";
                    if (string.IsNullOrEmpty(state)) state = " active";

                    ed.WriteMessage(
                        $"\n  {ltr.Name,-30} Color={ltr.Color.ColorIndex,3}" +
                        $"  LW={ltr.LineWeight,-20}{state}");
                }

                tr.Commit();
            }
        }
    }
}
```

### Entity Property Overrides (ByLayer vs ByBlock vs Explicit)

Entities inherit color, linetype, and lineweight from their layer by default (ByLayer). You can override per-entity. Inside blocks, ByBlock means the entity inherits from the block reference insertion.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

namespace AcadLayerDemo
{
    public class PropertyCommands
    {
        [CommandMethod("PROPERTYOVERRIDES")]
        public void DemonstratePropertyOverrides()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTableRecord btr = tr.GetObject(
                    db.CurrentSpaceId, OpenMode.ForWrite) as BlockTableRecord;

                // Line 1: ByLayer (default) -- inherits everything from its layer
                Line lineByLayer = new Line(
                    new Point3d(0, 0, 0), new Point3d(100, 0, 0));
                lineByLayer.Layer = "0";
                // ColorIndex 256 = ByLayer (this is the default)
                lineByLayer.ColorIndex = 256;
                // Linetype "ByLayer" is the default
                lineByLayer.Linetype = "ByLayer";
                btr.AppendEntity(lineByLayer);
                tr.AddNewlyCreatedDBObject(lineByLayer, true);

                // Line 2: explicit color override (red, ignores layer color)
                Line lineRed = new Line(
                    new Point3d(0, 10, 0), new Point3d(100, 10, 0));
                lineRed.Layer = "0";
                lineRed.ColorIndex = 1; // red -- overrides layer color
                lineRed.LineWeight = LineWeight.LineWeight070; // explicit override
                btr.AppendEntity(lineRed);
                tr.AddNewlyCreatedDBObject(lineRed, true);

                // Line 3: ByBlock (for use inside block definitions)
                // ColorIndex 0 = ByBlock
                Line lineByBlock = new Line(
                    new Point3d(0, 20, 0), new Point3d(100, 20, 0));
                lineByBlock.ColorIndex = 0; // ByBlock
                lineByBlock.Linetype = "ByBlock";
                btr.AppendEntity(lineByBlock);
                tr.AddNewlyCreatedDBObject(lineByBlock, true);

                // Line 4: True Color (RGB) -- not an ACI index
                Line lineTrueColor = new Line(
                    new Point3d(0, 30, 0), new Point3d(100, 30, 0));
                lineTrueColor.Color = Color.FromRgb(64, 128, 255);
                btr.AppendEntity(lineTrueColor);
                tr.AddNewlyCreatedDBObject(lineTrueColor, true);

                tr.Commit();
            }

            ed.WriteMessage("\nCreated 4 lines with different property strategies.");
        }

        [CommandMethod("READPROPS")]
        public void ReadEntityProperties()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;

            PromptEntityResult per = ed.GetEntity(
                new PromptEntityOptions("\nSelect an entity: "));
            if (per.Status != PromptStatus.OK) return;

            using (Transaction tr = doc.Database.TransactionManager.StartTransaction())
            {
                Entity ent = tr.GetObject(per.ObjectId, OpenMode.ForRead) as Entity;
                if (ent == null) return;

                ed.WriteMessage($"\nType: {ent.GetType().Name}");
                ed.WriteMessage($"\nLayer: {ent.Layer}");
                ed.WriteMessage($"\nColor: {ent.Color}");
                ed.WriteMessage($"\nColorIndex: {ent.ColorIndex}");

                if (ent.ColorIndex == 256)
                    ed.WriteMessage(" (ByLayer)");
                else if (ent.ColorIndex == 0)
                    ed.WriteMessage(" (ByBlock)");

                ed.WriteMessage($"\nLinetype: {ent.Linetype}");
                ed.WriteMessage($"\nLineWeight: {ent.LineWeight}");
                ed.WriteMessage($"\nLinetypeScale: {ent.LinetypeScale:F2}");

                tr.Commit();
            }
        }
    }
}
```

### Setting the Current Layer

When creating entities programmatically, they go onto the current layer (CLAYER) unless you explicitly set the `Layer` property. You can change CLAYER through the database.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Runtime;

namespace AcadLayerDemo
{
    public class CurrentLayerCommands
    {
        [CommandMethod("SETCURRENTLAYER")]
        public void SetCurrentLayer()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                LayerTable lt = tr.GetObject(
                    db.LayerTableId, OpenMode.ForRead) as LayerTable;

                string targetLayer = "S-BEAM";

                if (lt.Has(targetLayer))
                {
                    db.Clayer = lt[targetLayer];
                    doc.Editor.WriteMessage($"\nCurrent layer set to '{targetLayer}'.");
                }
                else
                {
                    doc.Editor.WriteMessage(
                        $"\nLayer '{targetLayer}' does not exist.");
                }

                tr.Commit();
            }
        }
    }
}
```

## Common Mistakes

**Creating duplicate layers** -- Always check `LayerTable.Has(name)` before creating. Attempting to add a duplicate throws an exception.

**Forgetting `tr.AddNewlyCreatedDBObject()`** -- Every new `LayerTableRecord` (or any new DBObject) must be registered with the transaction. Without this call, the object is orphaned and the drawing may corrupt.

**Trying to delete or freeze the current layer** -- AutoCAD does not allow freezing or deleting the active layer (CLAYER). Check `db.Clayer` before modifying.

**Loading linetypes that do not exist in the .lin file** -- `db.LoadLineTypeFile()` throws if the linetype name is not found. Always wrap in try/catch.

**Confusing Off vs Frozen** -- `IsOff = true` hides entities but they still participate in regen (performance cost). `IsFrozen = true` skips regen entirely (better performance, but entities also excluded from SELECTALL and other queries).

**Setting color on entities inside blocks** -- If you set an explicit color (not ByBlock/ByLayer) on entities inside a block definition, that color cannot be overridden by the block reference. Use `ColorIndex = 0` (ByBlock) if you want the block reference to control color.

## Version Notes

- **AutoCAD 2025 (.NET 8.0)**: All patterns above are current. The `Color.FromColorIndex()` and `Color.FromRgb()` static factories are the standard way to set colors.
- **AutoCAD 2026 (.NET 8.0)**: No changes to layer or property APIs.
- The `LineWeight` enum values have not changed across recent versions. The available weights range from `LineWeight005` (0.05mm) through `LineWeight211` (2.11mm), plus `ByLayer`, `ByBlock`, and `ByLineWeightDefault`.
