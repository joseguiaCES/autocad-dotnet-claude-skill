# Error Handling
> Exceptions vs error codes, ErrorStatus values, eLocked recovery, try/catch at command boundary, and silent failures.

## When To Use
Use these patterns any time you write AutoCAD .NET code. AutoCAD's error model mixes .NET exceptions with COM-style error codes and some operations that silently return without error. Understanding which pattern each API uses prevents data loss and crashes.

## Core Patterns

### Autodesk.AutoCAD.Runtime.Exception vs System.Exception

AutoCAD throws its own exception type that wraps an `ErrorStatus` enum. Always catch the specific AutoCAD exception first.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using AcRx = Autodesk.AutoCAD.Runtime;

[assembly: CommandClass(typeof(MyPlugin.ErrorCommands))]

namespace MyPlugin
{
    public class ErrorCommands
    {
        [CommandMethod("SAFEOPERATION")]
        public void SafeOperation()
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            var db = doc.Database;
            var ed = doc.Editor;

            try
            {
                using (var tr = db.TransactionManager
                    .StartTransaction())
                {
                    var entity = tr.GetObject(
                        ObjectId.Null, OpenMode.ForRead);
                    tr.Commit();
                }
            }
            catch (AcRx.Exception ex)
                when (ex.ErrorStatus == ErrorStatus.NullObjectId)
            {
                ed.WriteMessage(
                    "\nCannot open a null ObjectId.\n");
            }
            catch (AcRx.Exception ex)
                when (ex.ErrorStatus == ErrorStatus.WasErased)
            {
                ed.WriteMessage(
                    "\nEntity was erased and cannot be accessed.\n");
            }
            catch (AcRx.Exception ex)
            {
                ed.WriteMessage(
                    $"\nAutoCAD error: {ex.ErrorStatus} " +
                    $"- {ex.Message}\n");
            }
            catch (System.Exception ex)
            {
                ed.WriteMessage(
                    $"\nUnexpected error: {ex.Message}\n");
            }
        }
    }
}
```

### Common ErrorStatus Values and Their Meaning

```csharp
[CommandMethod("STATUSDEMO")]
public void ErrorStatusDemo()
{
    var doc = Application.DocumentManager.MdiActiveDocument;
    var db = doc.Database;
    var ed = doc.Editor;

    // ErrorStatus.NullObjectId
    // Thrown when: GetObject(ObjectId.Null, ...)
    // Fix: Check id.IsNull before calling GetObject

    // ErrorStatus.WasErased
    // Thrown when: Opening an entity that was erased
    // Fix: Check id.IsErased before opening

    // ErrorStatus.NotOpenForWrite
    // Thrown when: Modifying a ForRead object
    // Fix: Open with OpenMode.ForWrite or call UpgradeOpen()

    // ErrorStatus.OnLockedLayer
    // Thrown when: Modifying entity on a locked layer
    // Fix: Unlock layer first or skip the entity

    // ErrorStatus.InvalidInput
    // Thrown when: Bad parameter value (e.g., negative radius)
    // Fix: Validate inputs before passing to AutoCAD

    // ErrorStatus.DuplicateKey
    // Thrown when: Adding symbol table record with existing name
    // Fix: Check Has(name) before adding

    // ErrorStatus.FileNotFound
    // Thrown when: ReadDwgFile on missing file
    // Fix: Check File.Exists before calling

    using (var tr = db.TransactionManager.StartTransaction())
    {
        // Safe ObjectId check pattern
        var result = ed.GetEntity(
            new PromptEntityOptions("\nSelect entity: "));
        if (result.Status != PromptStatus.OK)
        {
            ed.WriteMessage("\nSelection cancelled.\n");
            return;
        }

        ObjectId id = result.ObjectId;

        // Guard against null and erased
        if (id.IsNull)
        {
            ed.WriteMessage("\nNull ObjectId.\n");
            return;
        }

        if (id.IsErased)
        {
            ed.WriteMessage("\nEntity was erased.\n");
            return;
        }

        try
        {
            var entity = tr.GetObject(id, OpenMode.ForWrite)
                as Entity;
            entity.ColorIndex = 3;
        }
        catch (AcRx.Exception ex)
            when (ex.ErrorStatus == ErrorStatus.OnLockedLayer)
        {
            ed.WriteMessage(
                "\nEntity is on a locked layer. " +
                "Unlock the layer first.\n");
        }

        tr.Commit();
    }
}
```

### eLocked Handling and Recovery

When a document is locked by another operation, modifications fail. Use document locking properly.

```csharp
[CommandMethod("LOCKSAFEMOD",
    CommandFlags.Session)]  // Session flag = runs outside doc lock
public void LockSafeModification()
{
    var doc = Application.DocumentManager.MdiActiveDocument;
    var db = doc.Database;
    var ed = doc.Editor;

    // Acquire document lock for session-context commands
    using (var docLock = doc.LockDocument())
    {
        using (var tr = db.TransactionManager.StartTransaction())
        {
            var bt = tr.GetObject(
                db.BlockTableId, OpenMode.ForRead) as BlockTable;
            var ms = tr.GetObject(
                bt[BlockTableRecord.ModelSpace], OpenMode.ForRead)
                as BlockTableRecord;

            foreach (ObjectId id in ms)
            {
                try
                {
                    var entity = tr.GetObject(
                        id, OpenMode.ForWrite) as Entity;
                    entity.ColorIndex = 7;
                }
                catch (AcRx.Exception ex)
                    when (ex.ErrorStatus == ErrorStatus.OnLockedLayer)
                {
                    // Skip entities on locked layers
                    continue;
                }
            }

            tr.Commit();
        }
    }
}
```

### Try/Catch at Command Boundary

Every `[CommandMethod]` should have a top-level try/catch. Unhandled exceptions crash AutoCAD.

```csharp
[CommandMethod("ROBUSTCOMMAND")]
public void RobustCommand()
{
    var doc = Application.DocumentManager.MdiActiveDocument;
    var ed = doc.Editor;

    try
    {
        DoActualWork(doc);
    }
    catch (AcRx.Exception ex)
    {
        ed.WriteMessage(
            $"\nAutoCAD error ({ex.ErrorStatus}): " +
            $"{ex.Message}\n");
    }
    catch (System.OperationCanceledException)
    {
        ed.WriteMessage("\nCommand cancelled.\n");
    }
    catch (System.Exception ex)
    {
        ed.WriteMessage(
            $"\nUnexpected error: {ex.GetType().Name}: " +
            $"{ex.Message}\n");
#if DEBUG
        ed.WriteMessage($"\n{ex.StackTrace}\n");
#endif
    }
}

private void DoActualWork(Document doc)
{
    var db = doc.Database;
    using (var tr = db.TransactionManager.StartTransaction())
    {
        // ... actual logic here
        tr.Commit();
    }
}
```

### Silent Failures That Return Without Error

Some AutoCAD API methods do not throw -- they silently do nothing or return a default value.

```csharp
[CommandMethod("SILENTPITFALLS")]
public void SilentFailurePitfalls()
{
    var doc = Application.DocumentManager.MdiActiveDocument;
    var db = doc.Database;
    var ed = doc.Editor;

    using (var tr = db.TransactionManager.StartTransaction())
    {
        var bt = tr.GetObject(
            db.BlockTableId, OpenMode.ForRead) as BlockTable;

        // SILENT FAILURE 1: BlockTable indexer returns
        // ObjectId.Null for missing names (no exception)
        ObjectId blockId = ObjectId.Null;
        if (bt.Has("NonExistentBlock"))
        {
            blockId = bt["NonExistentBlock"];
        }
        // Always check Has() first, or check .IsNull after

        // SILENT FAILURE 2: SelectAll with filter
        // returns PromptStatus.Error (not an exception)
        // when no entities match
        var filter = new SelectionFilter(new[]
        {
            new TypedValue(
                (int)DxfCode.LayerName, "NonExistentLayer")
        });
        var sel = ed.SelectAll(filter);
        if (sel.Status != PromptStatus.OK)
        {
            // No matching entities -- not an error, just empty
        }

        // SILENT FAILURE 3: Transaction.GetObject with
        // wrong type cast returns null (no exception)
        var ms = tr.GetObject(
            bt[BlockTableRecord.ModelSpace], OpenMode.ForRead)
            as BlockTableRecord;

        foreach (ObjectId id in ms)
        {
            // This cast returns null for non-Line entities
            var line = tr.GetObject(id, OpenMode.ForRead) as Line;
            if (line == null) continue;  // ALWAYS null-check casts
        }

        tr.Commit();
    }
}
```

### Validating ObjectId Before Use

```csharp
public static bool IsValidAndAccessible(ObjectId id)
{
    if (id.IsNull) return false;
    if (id.IsErased) return false;
    if (!id.IsValid) return false;
    if (id.Database == null) return false;
    return true;
}
```

## Common Mistakes

1. **Catching System.Exception only** -- `Autodesk.AutoCAD.Runtime.Exception` inherits from `System.Exception`, but catching only the base hides the `ErrorStatus` enum that tells you exactly what went wrong. Always catch the AutoCAD exception type first.

2. **No try/catch at command boundary** -- An unhandled exception in a `[CommandMethod]` crashes AutoCAD without warning. Every command entry point needs a top-level catch.

3. **Ignoring PromptStatus** -- Editor methods like `GetPoint`, `GetEntity`, and `GetSelection` return a `PromptResult` with a `Status` field. Check for `PromptStatus.OK` before using the value. `Cancel`, `Error`, `None`, and `Keyword` are all valid non-OK states.

4. **Assuming 'as' cast succeeded** -- `tr.GetObject(id, mode) as SomeType` returns null when the entity is a different type. Always null-check the result. A direct cast `(SomeType)tr.GetObject(...)` throws an `InvalidCastException` instead, which is easier to debug.

5. **Not handling WasErased** -- Entities can be erased between the time you collect their ObjectId and the time you open them. This is especially common in batch operations where earlier code in the same command erased some entities.

## Version Notes

- **AutoCAD 2025 (.NET 8.0)**: `ErrorStatus` enum and `Autodesk.AutoCAD.Runtime.Exception` are stable. The `when` clause pattern for filtering by ErrorStatus works correctly with .NET 8.
- **AutoCAD 2026**: No changes to error handling API. Same exception types and ErrorStatus values.
