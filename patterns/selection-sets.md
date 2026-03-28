# Selection Sets and Entity Filtering
> Prompt users, filter entities by type and property, and process selected objects in AutoCAD .NET plugins.

## When To Use

Use selection sets whenever your command needs to operate on drawing entities chosen by the user or matched by criteria. This covers interactive picking, windowed selections, filtered queries across the entire drawing, and implied (pre-picked) selections.

## Core Patterns

### Basic User Selection with Filter

The most common pattern: prompt the user to select objects, optionally restricting what they can pick.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;

namespace AcadSelectionDemo
{
    public class SelectionCommands
    {
        [CommandMethod("SELECTLINES")]
        public void SelectLinesOnly()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;

            // Filter: only Line entities (DXF code 0 = entity type)
            TypedValue[] filterList = new TypedValue[]
            {
                new TypedValue((int)DxfCode.Start, "LINE")
            };
            SelectionFilter filter = new SelectionFilter(filterList);

            PromptSelectionOptions opts = new PromptSelectionOptions();
            opts.MessageForAdding = "\nSelect lines: ";
            opts.MessageForRemoval = "\nRemove lines: ";
            opts.AllowDuplicates = false;

            PromptSelectionResult result = ed.GetSelection(opts, filter);

            if (result.Status != PromptStatus.OK)
                return;

            SelectionSet ss = result.Value;
            ed.WriteMessage($"\nSelected {ss.Count} line(s).");

            using (Transaction tr = doc.Database.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in ss.GetObjectIds())
                {
                    Line line = tr.GetObject(id, OpenMode.ForRead) as Line;
                    if (line == null) continue;

                    ed.WriteMessage(
                        $"\n  Line from ({line.StartPoint.X:F2},{line.StartPoint.Y:F2}) " +
                        $"to ({line.EndPoint.X:F2},{line.EndPoint.Y:F2}), " +
                        $"Length={line.Length:F2}");
                }
                tr.Commit();
            }
        }
    }
}
```

### SelectAll with Compound Filter (AND / OR / NOT)

Logical operators use `DxfCode.Operator` with string tokens. The operators are prefix-style: place the operator before the group it applies to, then close with "AND>", "OR>", or "NOT>".

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;

namespace AcadSelectionDemo
{
    public class FilterCommands
    {
        [CommandMethod("FINDBEAMS")]
        public void FindCirclesOrArcsOnLayer()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;

            // Find all entities that are (CIRCLE or ARC) AND on layer "S-BEAM"
            TypedValue[] filterList = new TypedValue[]
            {
                // outer AND (implicit when multiple conditions, but explicit here)
                new TypedValue((int)DxfCode.Operator, "<AND"),
                    new TypedValue((int)DxfCode.LayerName, "S-BEAM"),
                    // inner OR: entity type is CIRCLE or ARC
                    new TypedValue((int)DxfCode.Operator, "<OR"),
                        new TypedValue((int)DxfCode.Start, "CIRCLE"),
                        new TypedValue((int)DxfCode.Start, "ARC"),
                    new TypedValue((int)DxfCode.Operator, "OR>"),
                new TypedValue((int)DxfCode.Operator, "AND>")
            };
            SelectionFilter filter = new SelectionFilter(filterList);

            PromptSelectionResult result = ed.SelectAll(filter);

            if (result.Status != PromptStatus.OK)
            {
                ed.WriteMessage("\nNo matching entities found.");
                return;
            }

            ed.WriteMessage($"\nFound {result.Value.Count} circle/arc entities on S-BEAM.");
        }

        [CommandMethod("FINDNOTFROZEN")]
        public void FindEntitiesNotOnFrozenLayers()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;

            // NOT operator example: find all LWPOLYLINEs NOT on layer "DEFPOINTS"
            TypedValue[] filterList = new TypedValue[]
            {
                new TypedValue((int)DxfCode.Start, "LWPOLYLINE"),
                new TypedValue((int)DxfCode.Operator, "<NOT"),
                    new TypedValue((int)DxfCode.LayerName, "DEFPOINTS"),
                new TypedValue((int)DxfCode.Operator, "NOT>")
            };
            SelectionFilter filter = new SelectionFilter(filterList);

            PromptSelectionResult result = ed.SelectAll(filter);
            int count = result.Status == PromptStatus.OK ? result.Value.Count : 0;
            ed.WriteMessage($"\nFound {count} polylines not on DEFPOINTS.");
        }
    }
}
```

### Wildcard and Comparison Filters

DXF string filters support wildcards (`*`, `?`, `#`, `@`, `.`, `~`, `[...]`). Numeric filters support relational operators.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;

namespace AcadSelectionDemo
{
    public class WildcardFilterCommands
    {
        [CommandMethod("FINDSTRUCLAYERS")]
        public void FindEntitiesOnStructuralLayers()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;

            // Wildcard: any layer starting with "S-" (structural)
            // Also filter for color index > 0 (not ByBlock) using relational operator
            TypedValue[] filterList = new TypedValue[]
            {
                new TypedValue((int)DxfCode.LayerName, "S-*"),
                // Relational test: color index != 0
                new TypedValue((int)DxfCode.Operator, "!="),
                new TypedValue((int)DxfCode.Color, 0)
            };
            SelectionFilter filter = new SelectionFilter(filterList);

            PromptSelectionResult result = ed.SelectAll(filter);
            int count = result.Status == PromptStatus.OK ? result.Value.Count : 0;
            ed.WriteMessage($"\nFound {count} entities on S-* layers with explicit color.");
        }
    }
}
```

### Crossing Window and Fence Selection

Programmatic selection by geometry -- useful for finding entities in a region without user interaction.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

namespace AcadSelectionDemo
{
    public class GeometricSelectionCommands
    {
        [CommandMethod("SELECTINREGION")]
        public void SelectInRegion()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;

            // Crossing window: anything that touches or is inside the rectangle
            Point3d corner1 = new Point3d(0, 0, 0);
            Point3d corner2 = new Point3d(100, 100, 0);

            // Optional filter: only block references
            TypedValue[] filterList = new TypedValue[]
            {
                new TypedValue((int)DxfCode.Start, "INSERT")
            };
            SelectionFilter filter = new SelectionFilter(filterList);

            PromptSelectionResult result = ed.SelectCrossingWindow(
                corner1, corner2, filter);

            if (result.Status == PromptStatus.OK)
            {
                ed.WriteMessage(
                    $"\nFound {result.Value.Count} block references in crossing window.");
            }

            // Fence selection: anything the polyline path crosses
            Point3dCollection fencePoints = new Point3dCollection();
            fencePoints.Add(new Point3d(0, 50, 0));
            fencePoints.Add(new Point3d(200, 50, 0));
            fencePoints.Add(new Point3d(200, 150, 0));

            PromptSelectionResult fenceResult = ed.SelectFence(fencePoints, filter);

            if (fenceResult.Status == PromptStatus.OK)
            {
                ed.WriteMessage(
                    $"\nFence crossed {fenceResult.Value.Count} block references.");
            }
        }
    }
}
```

### Single Entity Selection and Implied Selection (UsePickSet)

`PromptEntityOptions` for picking one entity. `CommandFlags.UsePickSet` to honor objects the user selected before running the command.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;

namespace AcadSelectionDemo
{
    public class SingleEntityCommands
    {
        [CommandMethod("PICKONE")]
        public void PickSingleEntity()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;

            PromptEntityOptions peo = new PromptEntityOptions(
                "\nSelect a polyline: ");
            peo.SetRejectMessage("\nThat is not a polyline.");
            peo.AddAllowedClass(typeof(Polyline), true);

            PromptEntityResult per = ed.GetEntity(peo);
            if (per.Status != PromptStatus.OK) return;

            using (Transaction tr = doc.Database.TransactionManager.StartTransaction())
            {
                Polyline pl = tr.GetObject(per.ObjectId, OpenMode.ForRead) as Polyline;
                if (pl != null)
                {
                    ed.WriteMessage(
                        $"\nPolyline on layer '{pl.Layer}', " +
                        $"{pl.NumberOfVertices} vertices, " +
                        $"Length={pl.Length:F2}");
                }
                tr.Commit();
            }
        }

        // UsePickSet: if user pre-selected objects, use those; otherwise prompt
        [CommandMethod("COUNTPICKED", CommandFlags.UsePickSet)]
        public void CountWithImpliedSelection()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;

            // Check for implied (pre-existing) selection first
            PromptSelectionResult result = ed.SelectImplied();

            if (result.Status != PromptStatus.OK)
            {
                // No implied selection -- prompt the user
                result = ed.GetSelection();
            }

            if (result.Status != PromptStatus.OK) return;

            SelectionSet ss = result.Value;
            ed.WriteMessage($"\nProcessing {ss.Count} entities.");

            // Clear the implied selection so grips disappear
            ed.SetImpliedSelection(new ObjectId[0]);

            using (Transaction tr = doc.Database.TransactionManager.StartTransaction())
            {
                int lineCount = 0, circleCount = 0, otherCount = 0;

                foreach (ObjectId id in ss.GetObjectIds())
                {
                    Entity ent = tr.GetObject(id, OpenMode.ForRead) as Entity;
                    if (ent is Line) lineCount++;
                    else if (ent is Circle) circleCount++;
                    else otherCount++;
                }

                ed.WriteMessage(
                    $"\n  Lines: {lineCount}, Circles: {circleCount}, Other: {otherCount}");
                tr.Commit();
            }
        }
    }
}
```

## Common Mistakes

**Forgetting to check `PromptStatus`** -- If the user presses Escape or the selection is empty, `result.Value` is null. Always check `result.Status == PromptStatus.OK` before accessing `result.Value`.

**Using wrong DXF codes** -- Entity type is `DxfCode.Start` (code 0), not `DxfCode.EntityType`. Layer is `DxfCode.LayerName` (code 8). Color index is `DxfCode.Color` (code 62). Block name for INSERT is `DxfCode.BlockName` (code 2).

**Operator nesting errors** -- Every `<AND` must have a matching `AND>`. Mismatched operators cause the filter to silently fail (returns nothing). An implicit AND applies when you list multiple conditions without operators, so explicit AND is only needed when combined with OR/NOT.

**Modifying entities opened ForRead** -- If you need to change selected entities, open them `OpenMode.ForWrite` inside the transaction. Opening ForRead and then writing causes an exception.

**SelectAll returning error on empty drawing** -- `SelectAll()` returns `PromptStatus.Error` when no entities match. This is not an exception, just an empty result. Always handle it gracefully.

## Version Notes

- **AutoCAD 2025 (.NET 8.0)**: All patterns above work as shown. The `Autodesk.AutoCAD.DatabaseServices` and `EditorInput` namespaces are stable.
- **AutoCAD 2026 (.NET 8.0)**: No breaking changes to selection APIs. Same target framework.
- **AutoCAD 2026 (.NET 10.0)**: Selection API surface is unchanged, but projects must retarget to `net8.0-windows`. NuGet package references update to the 2026 AutoCAD SDK.
