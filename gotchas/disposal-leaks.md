# Disposal and Memory Leaks
> ObjectId vs DBObject lifetime, transaction scope, and what leaks when.

## The Core Concept

In AutoCAD .NET, there are two ways to reference database objects:

- **ObjectId** — A lightweight handle. Safe to store long-term. Doesn't hold the object in memory.
- **DBObject** — The actual object in memory. Only valid within the transaction that opened it.

```csharp
// ObjectId is safe to store
ObjectId lineId = line.ObjectId;  // Store this — lightweight, survives transactions

// DBObject is NOT safe to store beyond its transaction
Entity entity = (Entity)tr.GetObject(lineId, OpenMode.ForRead);
// 'entity' is only valid while 'tr' is alive
```

## What Leaks

### 1. Entities Not Added to Database
```csharp
// LEAK: entity created but never added to a BlockTableRecord
var line = new Line(pt1, pt2);
// If you don't call btr.AppendEntity(line) + tr.AddNewlyCreatedDBObject(line, true),
// this entity floats in memory until GC collects it.
// Not a crash, but wastes memory.
```

### 2. ResultBuffer Not Disposed
```csharp
// LEAK: ResultBuffer wraps unmanaged memory
var rb = entity.GetXDataForApplication("MYAPP");
// rb holds unmanaged memory — dispose it!
// Best: use 'using'
using (var rb2 = entity.GetXDataForApplication("MYAPP"))
{
    if (rb2 != null)
    {
        // Process XData
    }
}
```

### 3. Side Database Not Disposed
```csharp
// LEAK: Database created with 'new' must be disposed
var db = new Database(false, true);
db.ReadDwgFile(path, FileOpenMode.OpenForReadAndReadShare, true, null);
// If you don't dispose 'db', unmanaged memory leaks
// Always: using (var db = new Database(false, true)) { ... }
```

### 4. Storing DBObjects Beyond Transaction Scope
```csharp
Entity savedEntity;
using (var tr = db.TransactionManager.StartTransaction())
{
    savedEntity = (Entity)tr.GetObject(id, OpenMode.ForRead);
    tr.Commit();
}
// savedEntity is now INVALID — transaction disposed, object closed
// Accessing savedEntity.StartPoint here may crash or return garbage
```
**Fix:** Store the ObjectId, re-open in a new transaction:
```csharp
ObjectId savedId;
using (var tr = db.TransactionManager.StartTransaction())
{
    var ent = (Entity)tr.GetObject(id, OpenMode.ForRead);
    savedId = ent.ObjectId;  // Store the ID, not the object
    tr.Commit();
}
// Later, in a new transaction:
using (var tr2 = db.TransactionManager.StartTransaction())
{
    var ent = (Entity)tr2.GetObject(savedId, OpenMode.ForRead);
    // Safe — freshly opened in new transaction
}
```

## Safe Patterns

### Pattern: Read-and-Extract
```csharp
// Extract data, don't hold objects
double length;
int colorIndex;
using (var tr = db.TransactionManager.StartTransaction())
{
    var line = (Line)tr.GetObject(lineId, OpenMode.ForRead);
    length = line.Length;
    colorIndex = line.ColorIndex;
    tr.Commit();
}
// Use length and colorIndex freely — they're plain values, not DB references
```

### Pattern: ObjectId Collections for Deferred Work
```csharp
// Collect IDs during one pass, process in another
var idsToProcess = new ObjectIdCollection();
using (var tr = db.TransactionManager.StartTransaction())
{
    var btr = (BlockTableRecord)tr.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(db), OpenMode.ForRead);
    foreach (ObjectId id in btr)
    {
        var ent = (Entity)tr.GetObject(id, OpenMode.ForRead);
        if (ent.Layer == "TARGET_LAYER")
            idsToProcess.Add(id);
    }
    tr.Commit();
}

// Process in separate transaction
using (var tr = db.TransactionManager.StartTransaction())
{
    foreach (ObjectId id in idsToProcess)
    {
        var ent = (Entity)tr.GetObject(id, OpenMode.ForWrite);
        ent.ColorIndex = 1;
    }
    tr.Commit();
}
```

## Version Notes
No changes to disposal/lifetime behavior between AutoCAD 2025 and 2026.
