# Transactions
> Manage object access and modifications in AutoCAD through the Transaction framework.

## When To Use
Every read or write operation on AutoCAD database objects requires a Transaction. You cannot open, modify, or create drawing entities without one. Transactions provide atomicity (commit all changes or abort them all) and ensure objects are properly closed when you are done.

## Core Patterns

### Basic Transaction Lifecycle
A Transaction follows Start, Work, Commit, Dispose. Always use a `using` block so Dispose is called even if an exception occurs. If you do not call `Commit()`, the transaction aborts automatically on Dispose.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Runtime;

namespace AcadPlugin
{
    public class TransactionBasics
    {
        [CommandMethod("TXBASIC")]
        public void BasicTransaction()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                // Open the block table for read
                BlockTable bt = (BlockTable)tr.GetObject(
                    db.BlockTableId, OpenMode.ForRead);

                // Open model space for read
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(
                    bt[BlockTableRecord.ModelSpace], OpenMode.ForRead);

                int count = 0;
                foreach (ObjectId id in ms)
                {
                    count++;
                }

                doc.Editor.WriteMessage($"\nModel space contains {count} entities.");

                // Commit makes changes permanent. For read-only operations
                // it is still good practice to commit cleanly.
                tr.Commit();
            }
            // Dispose is called here automatically, closing all opened objects.
        }
    }
}
```

### StartTransaction vs StartOpenCloseTransaction
`StartTransaction()` keeps all opened objects in a resident set until commit. This is required when you need to open the same object multiple times or when modifications depend on reading other objects within the same scope.

`StartOpenCloseTransaction()` opens and closes each object immediately after `GetObject` returns. It is faster and uses less memory for simple, linear operations where you touch each object once.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

namespace AcadPlugin
{
    public class TransactionTypes
    {
        /// <summary>
        /// Use OpenCloseTransaction for fast, simple reads where each object
        /// is accessed once and not needed again within the same scope.
        /// </summary>
        [CommandMethod("TXOPENCLOSE")]
        public void FastReadWithOpenClose()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;

            using (OpenCloseTransaction tr = db.TransactionManager.StartOpenCloseTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(
                    db.BlockTableId, OpenMode.ForRead);

                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(
                    bt[BlockTableRecord.ModelSpace], OpenMode.ForRead);

                foreach (ObjectId id in ms)
                {
                    Entity ent = (Entity)tr.GetObject(id, OpenMode.ForRead);
                    if (ent is Line line)
                    {
                        double len = line.StartPoint.DistanceTo(line.EndPoint);
                        doc.Editor.WriteMessage($"\nLine length: {len:F2}");
                    }
                    // ent is closed immediately after this iteration
                }

                tr.Commit();
            }
        }

        /// <summary>
        /// Use full Transaction when you need to modify objects or re-access
        /// previously opened objects within the same scope.
        /// </summary>
        [CommandMethod("TXFULL")]
        public void ModifyWithFullTransaction()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(
                    db.BlockTableId, OpenMode.ForRead);

                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(
                    bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

                // Create a new line and add it
                Line newLine = new Line(
                    new Point3d(0, 0, 0),
                    new Point3d(100, 100, 0));

                ms.AppendEntity(newLine);
                tr.AddNewlyCreatedDBObject(newLine, true);

                // We can still access newLine here because the full
                // transaction keeps it in its resident set.
                newLine.ColorIndex = 1; // Red

                tr.Commit();
            }
        }
    }
}
```

### Nested Transactions
AutoCAD supports nested transactions. The inner transaction can be aborted independently without rolling back the outer transaction. This is useful when you want to attempt an operation that might fail.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

namespace AcadPlugin
{
    public class NestedTransactions
    {
        [CommandMethod("TXNESTED")]
        public void NestedTransactionExample()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;

            using (Transaction outerTr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)outerTr.GetObject(
                    db.BlockTableId, OpenMode.ForRead);

                BlockTableRecord ms = (BlockTableRecord)outerTr.GetObject(
                    bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

                // This line will persist regardless of the inner transaction
                Line baseLine = new Line(
                    new Point3d(0, 0, 0),
                    new Point3d(50, 0, 0));
                ms.AppendEntity(baseLine);
                outerTr.AddNewlyCreatedDBObject(baseLine, true);

                // Inner transaction: attempt something that might fail
                using (Transaction innerTr = db.TransactionManager.StartTransaction())
                {
                    try
                    {
                        Line riskyLine = new Line(
                            new Point3d(50, 0, 0),
                            new Point3d(100, 50, 0));
                        ms.AppendEntity(riskyLine);
                        innerTr.AddNewlyCreatedDBObject(riskyLine, true);

                        // Commit inner transaction only if everything succeeded
                        innerTr.Commit();
                    }
                    catch
                    {
                        // Inner transaction aborts on Dispose; outer is unaffected
                        doc.Editor.WriteMessage("\nInner operation failed, continuing.");
                    }
                }

                outerTr.Commit();
            }
        }
    }
}
```

### Read-Only Enumeration Pattern
When you only need to iterate and read, combine `OpenCloseTransaction` with `ForRead` for best performance.

```csharp
using System.Collections.Generic;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

namespace AcadPlugin
{
    public class ReadOnlyPattern
    {
        [CommandMethod("TXREADONLY")]
        public void CollectAllLineEndpoints()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;

            List<Point3d> endpoints = new List<Point3d>();

            using (OpenCloseTransaction tr = db.TransactionManager.StartOpenCloseTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(
                    db.BlockTableId, OpenMode.ForRead);

                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(
                    bt[BlockTableRecord.ModelSpace], OpenMode.ForRead);

                foreach (ObjectId id in ms)
                {
                    if (id.ObjectClass.DxfName == "LINE")
                    {
                        Line line = (Line)tr.GetObject(id, OpenMode.ForRead);
                        endpoints.Add(line.StartPoint);
                        endpoints.Add(line.EndPoint);
                    }
                }

                tr.Commit();
            }

            doc.Editor.WriteMessage($"\nCollected {endpoints.Count} endpoints.");
        }
    }
}
```

## Common Mistakes

### Forgetting AddNewlyCreatedDBObject
When you create a new entity and call `AppendEntity`, you must also call `Transaction.AddNewlyCreatedDBObject()`. Without it, the entity is appended to the block table record but the transaction does not track it. On abort, the entity becomes orphaned and corrupts the drawing.

```csharp
// WRONG: Missing AddNewlyCreatedDBObject
Line line = new Line(new Point3d(0, 0, 0), new Point3d(10, 0, 0));
ms.AppendEntity(line);
// line is now in an inconsistent state
tr.Commit();

// CORRECT: Always pair AppendEntity with AddNewlyCreatedDBObject
Line line = new Line(new Point3d(0, 0, 0), new Point3d(10, 0, 0));
ms.AppendEntity(line);
tr.AddNewlyCreatedDBObject(line, true); // true = the entity should be erased on abort
tr.Commit();
```

### Accessing Objects Outside Transaction Scope
Once a Transaction is disposed, all objects opened through it become invalid. Storing a reference to a `DBObject` and using it after the transaction ends will throw an `eNotOpenForRead` or `eNotOpenForWrite` exception.

```csharp
// WRONG: Using entity after transaction is disposed
Line savedLine;
using (Transaction tr = db.TransactionManager.StartTransaction())
{
    BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
    BlockTableRecord ms = (BlockTableRecord)tr.GetObject(
        bt[BlockTableRecord.ModelSpace], OpenMode.ForRead);

    foreach (ObjectId id in ms)
    {
        Entity ent = (Entity)tr.GetObject(id, OpenMode.ForRead);
        if (ent is Line line)
        {
            savedLine = line; // Storing a reference to a transaction-bound object
            break;
        }
    }
    tr.Commit();
}
// savedLine is now invalid; accessing savedLine.StartPoint throws an exception.

// CORRECT: Copy the data you need before the transaction closes
Point3d start;
Point3d end;
using (Transaction tr = db.TransactionManager.StartTransaction())
{
    // ... open and find the line ...
    start = line.StartPoint;
    end = line.EndPoint;
    tr.Commit();
}
// start and end are plain structs, safe to use anywhere.
```

### Opening an Object ForWrite When You Only Read
Opening an object `ForWrite` places a write lock and marks the object as modified, which triggers undo recording overhead. Always open `ForRead` unless you actually need to modify the object. If you later discover you need to write, call `UpgradeOpen()`.

```csharp
// Preferred: Open ForRead, upgrade only if needed
Entity ent = (Entity)tr.GetObject(id, OpenMode.ForRead);
if (ent.Layer == "OLD_LAYER")
{
    ent.UpgradeOpen();
    ent.Layer = "NEW_LAYER";
}
```

## Version Notes
- **AutoCAD 2025 (.NET 8.0):** Transaction API is stable and unchanged from previous versions.
- **AutoCAD 2026 (.NET 8.0):** No breaking changes to the Transaction API. The `StartOpenCloseTransaction()` method continues to be the recommended path for high-throughput read operations.
- **AutoCAD 2026 (.NET 8.0):** Both versions target .NET 8.0. The Transaction API surface remains the same. Update your TFM from `net8.0-windows` to `net8.0-windows`.
