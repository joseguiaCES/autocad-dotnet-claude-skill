# Entity Creation
> Add geometric and text entities to AutoCAD drawings through the .NET API.

## When To Use
Any time you need to draw lines, circles, arcs, polylines, or text in a drawing. Entity creation always follows the same three-step pattern: create the object, append it to a block table record (model space or paper space), and register it with the transaction.

## Core Patterns

### The Three-Step Pattern
Every entity creation follows: (1) instantiate, (2) `AppendEntity`, (3) `AddNewlyCreatedDBObject`.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

namespace AcadPlugin
{
    public class EntityCreationBasics
    {
        [CommandMethod("ADDLINE")]
        public void AddSingleLine()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(
                    db.BlockTableId, OpenMode.ForRead);

                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(
                    bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

                // Step 1: Create the entity
                Line line = new Line(
                    new Point3d(0, 0, 0),
                    new Point3d(120, 60, 0));

                // Set properties before or after appending (both work)
                line.ColorIndex = 1; // Red
                line.Layer = "0";

                // Step 2: Append to model space
                ObjectId lineId = ms.AppendEntity(line);

                // Step 3: Register with transaction
                tr.AddNewlyCreatedDBObject(line, true);

                tr.Commit();
            }
        }
    }
}
```

### Common Entity Types

```csharp
using System;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

namespace AcadPlugin
{
    public class CommonEntities
    {
        [CommandMethod("DRAWSHAPES")]
        public void CreateCommonEntities()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(
                    db.BlockTableId, OpenMode.ForRead);
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(
                    bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

                // --- Line ---
                Line line = new Line(
                    new Point3d(0, 0, 0),
                    new Point3d(100, 0, 0));
                ms.AppendEntity(line);
                tr.AddNewlyCreatedDBObject(line, true);

                // --- Circle ---
                Circle circle = new Circle();
                circle.Center = new Point3d(50, 50, 0);
                circle.Radius = 25.0;
                ms.AppendEntity(circle);
                tr.AddNewlyCreatedDBObject(circle, true);

                // --- Arc ---
                // Arc(center, radius, startAngle, endAngle) in radians
                Arc arc = new Arc(
                    new Point3d(150, 50, 0),
                    30.0,
                    0.0,                           // 0 degrees
                    Math.PI);                      // 180 degrees
                ms.AppendEntity(arc);
                tr.AddNewlyCreatedDBObject(arc, true);

                // --- Lightweight Polyline ---
                Polyline pline = new Polyline();
                pline.AddVertexAt(0, new Point2d(200, 0), 0, 0, 0);
                pline.AddVertexAt(1, new Point2d(250, 0), 0, 0, 0);
                pline.AddVertexAt(2, new Point2d(250, 50), 0, 0, 0);
                pline.AddVertexAt(3, new Point2d(200, 50), 0, 0, 0);
                pline.Closed = true;
                ms.AppendEntity(pline);
                tr.AddNewlyCreatedDBObject(pline, true);

                // --- DBText (single-line text) ---
                DBText dbText = new DBText();
                dbText.Position = new Point3d(0, -20, 0);
                dbText.TextString = "Hello AutoCAD";
                dbText.Height = 5.0;
                ms.AppendEntity(dbText);
                tr.AddNewlyCreatedDBObject(dbText, true);

                // --- MText (multi-line / formatted text) ---
                MText mText = new MText();
                mText.Location = new Point3d(0, -40, 0);
                mText.Contents = "Line 1\\PLine 2";  // \\P = paragraph break
                mText.TextHeight = 5.0;
                mText.Width = 100.0; // Text wraps within this width
                ms.AppendEntity(mText);
                tr.AddNewlyCreatedDBObject(mText, true);

                tr.Commit();
            }
        }
    }
}
```

### Setting Properties: Color, Layer, Linetype
Properties can be set at any point before `Commit()`. Setting them before `AppendEntity` or after both work because the full transaction keeps the object open.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

namespace AcadPlugin
{
    public class EntityProperties
    {
        [CommandMethod("PROPLINE")]
        public void CreateStyledLine()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                // Ensure the target layer exists
                LayerTable lt = (LayerTable)tr.GetObject(
                    db.LayerTableId, OpenMode.ForRead);

                if (!lt.Has("MY_LAYER"))
                {
                    lt.UpgradeOpen();
                    LayerTableRecord newLayer = new LayerTableRecord();
                    newLayer.Name = "MY_LAYER";
                    newLayer.Color = Color.FromColorIndex(
                        ColorMethod.ByAci, 5); // Blue
                    lt.Add(newLayer);
                    tr.AddNewlyCreatedDBObject(newLayer, true);
                }

                // Ensure the linetype is loaded
                LinetypeTable ltt = (LinetypeTable)tr.GetObject(
                    db.LinetypeTableId, OpenMode.ForRead);

                if (!ltt.Has("DASHED"))
                {
                    db.LoadLineTypeFile("DASHED", "acad.lin");
                }

                // Get model space
                BlockTable bt = (BlockTable)tr.GetObject(
                    db.BlockTableId, OpenMode.ForRead);
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(
                    bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

                // Create line with full styling
                Line line = new Line(
                    new Point3d(0, 0, 0),
                    new Point3d(200, 100, 0));

                line.Layer = "MY_LAYER";
                line.Color = Color.FromRgb(255, 128, 0);   // Orange (true color)
                line.Linetype = "DASHED";
                line.LinetypeScale = 2.0;
                line.LineWeight = LineWeight.LineWeight050;  // 0.50mm

                ms.AppendEntity(line);
                tr.AddNewlyCreatedDBObject(line, true);

                tr.Commit();
            }
        }
    }
}
```

### ObjectId Lifecycle
`AppendEntity` returns an `ObjectId`. This is a persistent handle to the entity in the database. It remains valid for the lifetime of the drawing (across save/reload). Store ObjectIds, not entity references, when you need to find objects later.

```csharp
using System.Collections.Generic;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

namespace AcadPlugin
{
    public class ObjectIdLifecycle
    {
        // Store ObjectIds to find entities later
        private static List<ObjectId> _createdIds = new List<ObjectId>();

        [CommandMethod("CREATETRACK")]
        public void CreateAndTrackEntities()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;

            _createdIds.Clear();

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(
                    db.BlockTableId, OpenMode.ForRead);
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(
                    bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

                for (int i = 0; i < 5; i++)
                {
                    Circle c = new Circle();
                    c.Center = new Point3d(i * 30, 0, 0);
                    c.Radius = 10.0;

                    ObjectId id = ms.AppendEntity(c);
                    tr.AddNewlyCreatedDBObject(c, true);

                    _createdIds.Add(id); // Store the ObjectId, not the Circle
                }

                tr.Commit();
            }

            doc.Editor.WriteMessage($"\nCreated {_createdIds.Count} circles.");
        }

        [CommandMethod("COLORTRACK")]
        public void RecolorTrackedEntities()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;

            if (_createdIds.Count == 0)
            {
                doc.Editor.WriteMessage("\nNo tracked entities. Run CREATETRACK first.");
                return;
            }

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in _createdIds)
                {
                    // Validate the ObjectId is still valid (entity not erased)
                    if (id.IsNull || id.IsErased || !id.IsValid)
                        continue;

                    Entity ent = (Entity)tr.GetObject(id, OpenMode.ForWrite);
                    ent.ColorIndex = 1; // Red
                }

                tr.Commit();
            }

            doc.Editor.WriteMessage($"\nRecolored {_createdIds.Count} entities.");
        }
    }
}
```

### Bulk Entity Creation
When creating many entities, minimize overhead by opening model space once and reusing the same transaction. Avoid creating a new transaction per entity.

```csharp
using System;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

namespace AcadPlugin
{
    public class BulkCreation
    {
        [CommandMethod("BULKLINES")]
        public void CreateManyLines()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            int count = 1000;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(
                    db.BlockTableId, OpenMode.ForRead);
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(
                    bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

                for (int i = 0; i < count; i++)
                {
                    double y = i * 2.0;
                    Line line = new Line(
                        new Point3d(0, y, 0),
                        new Point3d(100, y, 0));

                    ms.AppendEntity(line);
                    tr.AddNewlyCreatedDBObject(line, true);
                }

                // Single commit for all entities
                tr.Commit();
            }

            doc.Editor.WriteMessage($"\nCreated {count} lines in one transaction.");
        }
    }
}
```

### Adding to Paper Space
The pattern is identical to model space. Use `BlockTableRecord.PaperSpace` instead of `BlockTableRecord.ModelSpace` to target the current layout's paper space.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

namespace AcadPlugin
{
    public class PaperSpaceCreation
    {
        [CommandMethod("ADDTOPS")]
        public void AddCircleToPaperSpace()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(
                    db.BlockTableId, OpenMode.ForRead);

                BlockTableRecord ps = (BlockTableRecord)tr.GetObject(
                    bt[BlockTableRecord.PaperSpace], OpenMode.ForWrite);

                Circle circle = new Circle();
                circle.Center = new Point3d(4.25, 5.5, 0); // Paper units (inches)
                circle.Radius = 1.0;

                ps.AppendEntity(circle);
                tr.AddNewlyCreatedDBObject(circle, true);

                tr.Commit();
            }
        }
    }
}
```

## Common Mistakes

### Forgetting AddNewlyCreatedDBObject
This is the single most common bug. `AppendEntity` adds the entity to the block record, but the transaction does not know about it. If the transaction aborts, the entity is orphaned. Always call `tr.AddNewlyCreatedDBObject(entity, true)` immediately after `AppendEntity`.

### Creating One Transaction Per Entity in a Loop
Starting and committing a transaction has overhead (undo recording, object tracking). Wrapping a loop of 1000 entity creations in 1000 transactions is orders of magnitude slower than one transaction around the whole loop.

### Setting Properties on a Disposed Entity
After `tr.Commit()` and `tr.Dispose()`, the entity object is closed. Setting properties on it throws an exception. Set all properties inside the transaction scope.

### Using Point2d Where Point3d Is Expected (and Vice Versa)
`Line`, `Circle`, `Arc`, and `MText` use `Point3d`. `Polyline.AddVertexAt` uses `Point2d`. Mixing them up causes compile errors. Pay attention to which geometry type each entity method expects.

## Version Notes
- **AutoCAD 2025 (.NET 8.0):** All entity creation APIs shown here are current.
- **AutoCAD 2026 (.NET 8.0):** No changes to entity creation patterns. `Polyline` continues to be the lightweight polyline; `Polyline2d` and `Polyline3d` remain available but rarely needed.
- **AutoCAD 2026 (.NET 8.0):** Same APIs, new TFM target (`net8.0-windows`). Entity creation patterns are unchanged.
