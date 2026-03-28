# Performance
> Large drawing strategies, regen control, progress meters, bulk operations, and display optimization.

## When To Use
Use these patterns when your plugin processes large drawings (50k+ entities), performs batch modifications, or needs to avoid visible lag during operations. Performance matters most when iterating model space, doing selection-heavy work, or modifying many entities in a loop.

## Core Patterns

### OpenCloseTransaction for Read-Only Iteration

`OpenCloseTransaction` is significantly faster than `Transaction` for read-only access because it skips the undo recording and change-tracking overhead. Use it when you only need to read entities.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using System.Collections.Generic;
using System.Diagnostics;

[assembly: CommandClass(typeof(MyPlugin.PerfCommands))]

namespace MyPlugin
{
    public class PerfCommands
    {
        [CommandMethod("FASTCOUNT")]
        public void FastEntityCount()
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            var db = doc.Database;
            var ed = doc.Editor;

            var sw = Stopwatch.StartNew();

            int lineCount = 0;
            int circleCount = 0;
            int otherCount = 0;

            // OpenCloseTransaction: faster for read-only sweeps
            using (var tr = db.TransactionManager
                .StartOpenCloseTransaction())
            {
                var bt = tr.GetObject(
                    db.BlockTableId, OpenMode.ForRead)
                    as BlockTable;
                var ms = tr.GetObject(
                    bt[BlockTableRecord.ModelSpace], OpenMode.ForRead)
                    as BlockTableRecord;

                foreach (ObjectId id in ms)
                {
                    var entity = tr.GetObject(id, OpenMode.ForRead)
                        as Entity;
                    if (entity is Line) lineCount++;
                    else if (entity is Circle) circleCount++;
                    else otherCount++;
                }

                tr.Commit();
            }

            sw.Stop();
            ed.WriteMessage(
                $"\nLines: {lineCount}, Circles: {circleCount}, " +
                $"Other: {otherCount}" +
                $"\nElapsed: {sw.ElapsedMilliseconds}ms\n");
        }
    }
}
```

### Minimize Transaction Scope

Keep transactions as short as possible. Open a transaction, do work, commit. Do not hold a transaction open while waiting for user input or doing expensive non-database computation.

```csharp
[CommandMethod("BATCHPROCESS")]
public void BatchProcessEfficiently()
{
    var doc = Application.DocumentManager.MdiActiveDocument;
    var db = doc.Database;
    var ed = doc.Editor;

    // Phase 1: Collect IDs (read-only, fast transaction)
    var targetIds = new List<ObjectId>();
    using (var tr = db.TransactionManager
        .StartOpenCloseTransaction())
    {
        var bt = tr.GetObject(
            db.BlockTableId, OpenMode.ForRead) as BlockTable;
        var ms = tr.GetObject(
            bt[BlockTableRecord.ModelSpace], OpenMode.ForRead)
            as BlockTableRecord;

        foreach (ObjectId id in ms)
        {
            var ent = tr.GetObject(id, OpenMode.ForRead) as Entity;
            if (ent is Line && ent.Layer == "STRUCTURE")
            {
                targetIds.Add(id);
            }
        }
        tr.Commit();
    }

    if (targetIds.Count == 0)
    {
        ed.WriteMessage("\nNo matching entities.\n");
        return;
    }

    // Phase 2: Do expensive computation OUTSIDE transaction
    var computedOffsets = new Dictionary<ObjectId, double>();
    foreach (var id in targetIds)
    {
        computedOffsets[id] = CalculateOffset(id);
    }

    // Phase 3: Apply modifications (write transaction, minimal scope)
    using (var tr = db.TransactionManager.StartTransaction())
    {
        foreach (var kvp in computedOffsets)
        {
            var line = tr.GetObject(
                kvp.Key, OpenMode.ForWrite) as Line;
            if (line == null) continue;

            line.StartPoint = new Autodesk.AutoCAD.Geometry.Point3d(
                line.StartPoint.X,
                line.StartPoint.Y + kvp.Value,
                line.StartPoint.Z);
        }
        tr.Commit();
    }

    ed.WriteMessage(
        $"\nProcessed {computedOffsets.Count} entities.\n");
}

private double CalculateOffset(ObjectId id)
{
    // Simulate expensive computation
    return 1.5;
}
```

### ProgressMeter for Long Operations

Show a progress bar in the AutoCAD status bar during slow operations. Always dispose the meter when done.

```csharp
[CommandMethod("LONGOPERATION")]
public void LongOperationWithProgress()
{
    var doc = Application.DocumentManager.MdiActiveDocument;
    var db = doc.Database;
    var ed = doc.Editor;

    // Collect IDs first
    var ids = new List<ObjectId>();
    using (var tr = db.TransactionManager
        .StartOpenCloseTransaction())
    {
        var bt = tr.GetObject(
            db.BlockTableId, OpenMode.ForRead) as BlockTable;
        var ms = tr.GetObject(
            bt[BlockTableRecord.ModelSpace], OpenMode.ForRead)
            as BlockTableRecord;

        foreach (ObjectId id in ms)
            ids.Add(id);

        tr.Commit();
    }

    int total = ids.Count;
    if (total == 0) return;

    using (var progress = new ProgressMeter())
    {
        progress.Start($"Processing {total} entities...");
        progress.SetLimit(total);

        using (var tr = db.TransactionManager.StartTransaction())
        {
            int processed = 0;
            foreach (ObjectId id in ids)
            {
                var entity = tr.GetObject(
                    id, OpenMode.ForWrite) as Entity;
                if (entity != null)
                {
                    entity.ColorIndex = 7;
                }

                processed++;
                progress.MeterProgress();

                // Allow AutoCAD to process messages periodically
                if (processed % 500 == 0)
                {
                    System.Windows.Forms.Application.DoEvents();
                }
            }

            tr.Commit();
        }

        progress.Stop();
    }

    ed.WriteMessage($"\nDone. Processed {total} entities.\n");
}
```

### Regen Control

Suppress automatic regen during batch modifications. Force a single regen at the end.

```csharp
[CommandMethod("BATCHNOFLICKER")]
public void BatchModifyWithoutFlicker()
{
    var doc = Application.DocumentManager.MdiActiveDocument;
    var db = doc.Database;
    var ed = doc.Editor;

    // Disable screen updates during batch work
    short origRegenMode = (short)Application.GetSystemVariable("REGENMODE");
    Application.SetSystemVariable("REGENMODE", 0);

    try
    {
        using (var tr = db.TransactionManager.StartTransaction())
        {
            var bt = tr.GetObject(
                db.BlockTableId, OpenMode.ForRead) as BlockTable;
            var ms = tr.GetObject(
                bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite)
                as BlockTableRecord;

            // Add many entities without per-entity regen
            for (int i = 0; i < 1000; i++)
            {
                var line = new Line(
                    new Autodesk.AutoCAD.Geometry.Point3d(i, 0, 0),
                    new Autodesk.AutoCAD.Geometry.Point3d(i, 10, 0));
                line.SetDatabaseDefaults();
                ms.AppendEntity(line);
                tr.AddNewlyCreatedDBObject(line, true);
            }

            // Flush graphics once at the end
            tr.TransactionManager.QueueForGraphicsFlush();
            tr.Commit();
        }
    }
    finally
    {
        // Restore regen mode
        Application.SetSystemVariable("REGENMODE", origRegenMode);

        // Single regen for all changes
        ed.Regen();
    }
}
```

### ObjectIdCollection for Batch API Calls

Some AutoCAD API methods accept `ObjectIdCollection` for batch operations that are faster than one-at-a-time calls.

```csharp
[CommandMethod("BATCHERASE")]
public void BatchEraseByLayer()
{
    var doc = Application.DocumentManager.MdiActiveDocument;
    var db = doc.Database;
    var ed = doc.Editor;

    string targetLayer = "CONSTRUCTION";
    var idsToErase = new ObjectIdCollection();

    using (var tr = db.TransactionManager
        .StartOpenCloseTransaction())
    {
        var bt = tr.GetObject(
            db.BlockTableId, OpenMode.ForRead) as BlockTable;
        var ms = tr.GetObject(
            bt[BlockTableRecord.ModelSpace], OpenMode.ForRead)
            as BlockTableRecord;

        foreach (ObjectId id in ms)
        {
            var ent = tr.GetObject(id, OpenMode.ForRead) as Entity;
            if (ent?.Layer == targetLayer)
            {
                idsToErase.Add(id);
            }
        }
        tr.Commit();
    }

    if (idsToErase.Count == 0)
    {
        ed.WriteMessage("\nNo entities on target layer.\n");
        return;
    }

    using (var tr = db.TransactionManager.StartTransaction())
    {
        foreach (ObjectId id in idsToErase)
        {
            var ent = tr.GetObject(id, OpenMode.ForWrite) as Entity;
            ent?.Erase();
        }
        tr.Commit();
    }

    ed.WriteMessage(
        $"\nErased {idsToErase.Count} entities " +
        $"from layer '{targetLayer}'.\n");
}
```

### Disable Undo Recording for Bulk Imports

For large import operations where undo is not needed, disable undo recording temporarily. This significantly reduces memory usage and speeds up entity creation.

```csharp
[CommandMethod("BULKIMPORT")]
public void BulkImportNoUndo()
{
    var doc = Application.DocumentManager.MdiActiveDocument;
    var db = doc.Database;
    var ed = doc.Editor;

    // Disable undo recording
    int undoState = db.DisableUndoRecording(true) ? 1 : 0;

    try
    {
        using (var tr = db.TransactionManager.StartTransaction())
        {
            var bt = tr.GetObject(
                db.BlockTableId, OpenMode.ForRead) as BlockTable;
            var ms = tr.GetObject(
                bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite)
                as BlockTableRecord;

            for (int i = 0; i < 50000; i++)
            {
                var line = new Line(
                    new Autodesk.AutoCAD.Geometry.Point3d(
                        i * 0.1, 0, 0),
                    new Autodesk.AutoCAD.Geometry.Point3d(
                        i * 0.1, 1, 0));
                line.SetDatabaseDefaults();
                ms.AppendEntity(line);
                tr.AddNewlyCreatedDBObject(line, true);
            }

            tr.Commit();
        }
    }
    finally
    {
        // Always re-enable undo recording
        db.DisableUndoRecording(false);
    }

    ed.WriteMessage("\nBulk import complete.\n");
    ed.Regen();
}
```

## Common Mistakes

1. **Using Transaction for read-only sweeps** -- Standard `Transaction` tracks changes for undo. If you are only reading, `OpenCloseTransaction` is measurably faster on large drawings.

2. **Calling Regen inside a loop** -- Each `ed.Regen()` forces a full drawing regeneration. Call it once after all modifications, never per-entity.

3. **Holding transactions open during user input** -- A transaction locks the database. Prompting the user (GetPoint, GetEntity) while a write transaction is open blocks other operations and can cause deadlocks.

4. **DoEvents abuse** -- `Application.DoEvents()` lets AutoCAD process Windows messages (preventing "Not Responding"). But calling it too frequently (every iteration) is slower than calling it every 100-500 iterations.

5. **Forgetting to re-enable undo** -- If `DisableUndoRecording(true)` is called and the operation throws before `DisableUndoRecording(false)`, undo is permanently broken for the session. Always use try/finally.

6. **Not using ProgressMeter** -- Operations over 1-2 seconds with no feedback make users think AutoCAD crashed. Always show progress for batch operations.

## Version Notes

- **AutoCAD 2025 (.NET 8.0)**: `OpenCloseTransaction`, `ProgressMeter`, `QueueForGraphicsFlush`, and `DisableUndoRecording` are all available and stable.
- **AutoCAD 2026**: No performance API changes. Same transaction types and regen control mechanisms.
