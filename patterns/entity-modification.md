# Entity Modification
> Opening entities for write, modifying geometry and visual properties, batch operations, and entity protocols.

## When To Use
Use entity modification patterns when your plugin needs to change existing drawing content -- moving objects, changing colors, editing polyline vertices, updating text, or batch-modifying entities by selection or filter.

## Core Patterns

### Open Entity for Write and Modify Properties

The fundamental pattern: open with `OpenMode.ForWrite` inside a transaction, modify properties, commit.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using System;

[assembly: CommandClass(typeof(MyPlugin.ModifyCommands))]

namespace MyPlugin
{
    public class ModifyCommands
    {
        [CommandMethod("CHANGECOLOR")]
        public void ChangeEntityColor()
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            var db = doc.Database;
            var ed = doc.Editor;

            var result = ed.GetEntity(
                new PromptEntityOptions("\nSelect entity: "));
            if (result.Status != PromptStatus.OK) return;

            using (var tr = db.TransactionManager.StartTransaction())
            {
                var entity = tr.GetObject(
                    result.ObjectId, OpenMode.ForWrite) as Entity;

                // Change color to red (ACI index 1)
                entity.ColorIndex = 1;

                // Or use true color
                entity.Color = Color.FromRgb(255, 128, 0);

                // Change layer
                entity.Layer = "0";

                // Change linetype (must be loaded)
                entity.Linetype = "DASHED";

                // Change lineweight
                entity.LineWeight = LineWeight.LineWeight050;

                tr.Commit();
            }
        }
    }
}
```

### Modify Geometric Properties by Entity Type

```csharp
[CommandMethod("MODIFYGEOM")]
public void ModifyGeometry()
{
    var doc = Application.DocumentManager.MdiActiveDocument;
    var db = doc.Database;
    var ed = doc.Editor;

    var result = ed.GetEntity(
        new PromptEntityOptions("\nSelect entity to modify: "));
    if (result.Status != PromptStatus.OK) return;

    using (var tr = db.TransactionManager.StartTransaction())
    {
        var entity = tr.GetObject(
            result.ObjectId, OpenMode.ForWrite) as Entity;

        switch (entity)
        {
            case Line line:
                // Move the endpoint
                line.EndPoint = new Point3d(
                    line.EndPoint.X + 10,
                    line.EndPoint.Y,
                    line.EndPoint.Z);
                break;

            case Circle circle:
                // Scale the radius
                circle.Radius *= 1.5;
                // Move center
                circle.Center = new Point3d(
                    circle.Center.X, circle.Center.Y + 5, 0);
                break;

            case Arc arc:
                arc.Radius *= 2.0;
                arc.StartAngle = 0;
                arc.EndAngle = Math.PI;
                break;

            case DBText text:
                text.TextString = "MODIFIED";
                text.Height = 0.25;
                text.Rotation = Math.PI / 4;
                break;

            case MText mtext:
                mtext.Contents = "Updated\\Ptext content";
                mtext.TextHeight = 0.1875;
                mtext.Width = 5.0;
                break;

            case BlockReference blockRef:
                blockRef.ScaleFactors = new Scale3d(2, 2, 1);
                blockRef.Rotation = Math.PI / 6;
                break;

            default:
                ed.WriteMessage(
                    $"\nUnhandled type: {entity.GetType().Name}");
                break;
        }

        tr.Commit();
    }
}
```

### Polyline Vertex Modification

```csharp
[CommandMethod("EDITPOLYLINE")]
public void EditPolylineVertices()
{
    var doc = Application.DocumentManager.MdiActiveDocument;
    var db = doc.Database;
    var ed = doc.Editor;

    var opts = new PromptEntityOptions(
        "\nSelect polyline: ");
    opts.SetRejectMessage("\nMust be a polyline.");
    opts.AddAllowedClass(typeof(Polyline), true);

    var result = ed.GetEntity(opts);
    if (result.Status != PromptStatus.OK) return;

    using (var tr = db.TransactionManager.StartTransaction())
    {
        var pline = tr.GetObject(
            result.ObjectId, OpenMode.ForWrite) as Polyline;

        int vertexCount = pline.NumberOfVertices;
        ed.WriteMessage($"\nPolyline has {vertexCount} vertices.");

        // Offset all vertices by (1, 1)
        for (int i = 0; i < vertexCount; i++)
        {
            var pt = pline.GetPoint2dAt(i);
            pline.SetPointAt(i,
                new Point2d(pt.X + 1.0, pt.Y + 1.0));
        }

        // Add a new vertex at the end
        pline.AddVertexAt(
            vertexCount,
            new Point2d(100, 100),
            0,    // bulge (0 = straight)
            0,    // start width
            0);   // end width

        // Remove second vertex (0-indexed)
        if (vertexCount > 2)
        {
            pline.RemoveVertexAt(1);
        }

        tr.Commit();
    }
}
```

### Batch Modify by Selection Set

```csharp
[CommandMethod("BATCHMOVE")]
public void BatchMoveEntities()
{
    var doc = Application.DocumentManager.MdiActiveDocument;
    var db = doc.Database;
    var ed = doc.Editor;

    // Prompt for selection
    var selResult = ed.GetSelection();
    if (selResult.Status != PromptStatus.OK) return;

    // Prompt for displacement
    var ptResult1 = ed.GetPoint(
        new PromptPointOptions("\nBase point: "));
    if (ptResult1.Status != PromptStatus.OK) return;

    var ptResult2 = ed.GetPoint(
        new PromptPointOptions("\nSecond point: "));
    if (ptResult2.Status != PromptStatus.OK) return;

    var displacement = ptResult2.Value - ptResult1.Value;
    var moveMatrix = Matrix3d.Displacement(displacement);

    using (var tr = db.TransactionManager.StartTransaction())
    {
        foreach (SelectedObject selObj in selResult.Value)
        {
            if (selObj == null) continue;

            var entity = tr.GetObject(
                selObj.ObjectId, OpenMode.ForWrite) as Entity;
            if (entity == null) continue;

            entity.TransformBy(moveMatrix);
        }

        tr.Commit();
    }

    ed.WriteMessage(
        $"\nMoved {selResult.Value.Count} entities.\n");
}
```

### Batch Modify by Filtered Selection

Use `SelectionFilter` to modify only entities matching specific criteria without prompting the user.

```csharp
[CommandMethod("FREEZEBYCOLOR")]
public void FreezeEntitiesByColor()
{
    var doc = Application.DocumentManager.MdiActiveDocument;
    var db = doc.Database;
    var ed = doc.Editor;

    // Select all red entities (ACI 1) on layer "TEMP"
    var filter = new SelectionFilter(new[]
    {
        new TypedValue((int)DxfCode.Color, 1),
        new TypedValue((int)DxfCode.LayerName, "TEMP")
    });

    var selResult = ed.SelectAll(filter);
    if (selResult.Status != PromptStatus.OK)
    {
        ed.WriteMessage("\nNo matching entities found.\n");
        return;
    }

    using (var tr = db.TransactionManager.StartTransaction())
    {
        int count = 0;
        foreach (SelectedObject selObj in selResult.Value)
        {
            if (selObj == null) continue;

            var entity = tr.GetObject(
                selObj.ObjectId, OpenMode.ForWrite) as Entity;
            if (entity == null) continue;

            entity.Visible = false;
            count++;
        }

        tr.Commit();
        ed.WriteMessage($"\nHid {count} entities.\n");
    }
}
```

### Entity Highlight and Unhighlight

```csharp
[CommandMethod("HIGHLIGHTPICK")]
public void HighlightEntity()
{
    var doc = Application.DocumentManager.MdiActiveDocument;
    var db = doc.Database;
    var ed = doc.Editor;

    var result = ed.GetEntity(
        new PromptEntityOptions("\nSelect entity to highlight: "));
    if (result.Status != PromptStatus.OK) return;

    using (var tr = db.TransactionManager.StartTransaction())
    {
        var entity = tr.GetObject(
            result.ObjectId, OpenMode.ForRead) as Entity;

        // Highlight (shows dashed blue outline)
        entity.Highlight();

        ed.GetString(
            new PromptStringOptions("\nPress Enter to unhighlight..."));

        // Unhighlight (restore normal display)
        entity.Unhighlight();

        tr.Commit();
    }
}
```

### Modify Block Attribute Values

```csharp
[CommandMethod("UPDATEATTRIBUTE")]
public void UpdateBlockAttribute()
{
    var doc = Application.DocumentManager.MdiActiveDocument;
    var db = doc.Database;
    var ed = doc.Editor;

    var opts = new PromptEntityOptions(
        "\nSelect block reference: ");
    opts.SetRejectMessage("\nMust be a block reference.");
    opts.AddAllowedClass(typeof(BlockReference), true);

    var result = ed.GetEntity(opts);
    if (result.Status != PromptStatus.OK) return;

    using (var tr = db.TransactionManager.StartTransaction())
    {
        var blockRef = tr.GetObject(
            result.ObjectId, OpenMode.ForRead) as BlockReference;

        foreach (ObjectId attId in blockRef.AttributeCollection)
        {
            var attRef = tr.GetObject(attId, OpenMode.ForRead)
                as AttributeReference;

            if (attRef.Tag.Equals(
                "TITLE", StringComparison.OrdinalIgnoreCase))
            {
                attRef.UpgradeOpen();
                attRef.TextString = "New Title Value";
                ed.WriteMessage(
                    "\nUpdated TITLE attribute.\n");
            }
        }

        tr.Commit();
    }
}
```

## Common Mistakes

1. **Opening ForRead then modifying** -- You must open with `OpenMode.ForWrite` or call `UpgradeOpen()` before changing any property. Modifying a read-only object throws `eNotOpenForWrite`.

2. **Missing TransformBy for complex moves** -- For operations like rotate, scale, or mirror, use `entity.TransformBy(matrix)` rather than setting individual properties. The matrix approach handles all entity types uniformly.

3. **Polyline index out of range** -- `RemoveVertexAt` and `SetPointAt` throw if the index exceeds `NumberOfVertices - 1`. Always bounds-check before modifying vertices.

4. **Attribute vs AttributeDefinition** -- `AttributeReference` (on a BlockReference) holds instance values. `AttributeDefinition` (in a BlockTableRecord) holds the template. Modifying the definition does not update existing references.

5. **Forgetting to commit** -- If you open entities ForWrite but do not call `tr.Commit()`, all changes are rolled back silently. This is AutoCAD's undo safety, not a bug.

## Version Notes

- **AutoCAD 2025 (.NET 8.0)**: `Entity.TransformBy`, `UpgradeOpen`, `Highlight`/`Unhighlight` are stable. All entity types in `Autodesk.AutoCAD.DatabaseServices`.
- **AutoCAD 2026**: No breaking changes to entity modification API.
