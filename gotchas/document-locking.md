# Document Locking
> The #1 source of mysterious failures in AutoCAD .NET plugins.

## Why Document Locking Exists

AutoCAD's document model prevents concurrent modification. When a command is running in a document, that document is "locked" to that command context. If you try to modify a document from outside its command context (palette buttons, modeless dialogs, timers, events), you get silent failures or crashes.

## When You Need to Lock

| Context | Needs Lock? | Why |
|---------|-------------|-----|
| Inside `[CommandMethod]` | No | Command context auto-locks |
| Palette button click | **Yes** | UI thread but no command context |
| Modeless dialog button | **Yes** | Separate UI context |
| Timer callback | **Yes** | No command context |
| Application.Idle handler | **Yes** | No command context |
| Another document's command | **Yes** | Different document |
| `[CommandMethod("", CommandFlags.Session)]` | **Yes** | Session commands don't auto-lock |

## The Lock Pattern

```csharp
var doc = Application.DocumentManager.MdiActiveDocument;
if (doc == null) return;

using (DocumentLock docLock = doc.LockDocument())
{
    using (Transaction tr = doc.Database.TransactionManager.StartTransaction())
    {
        // Safe to read and write entities
        tr.Commit();
    }
}
// Lock released here — document available for other operations
```

## Session Commands

Commands with `CommandFlags.Session` run at the application level, not tied to a specific document. You MUST lock any document you want to modify:

```csharp
[CommandMethod("MYGROUP", "SESSIONCMD", CommandFlags.Session)]
public void SessionCommand()
{
    // This command can access multiple documents
    foreach (Document doc in Application.DocumentManager)
    {
        using (doc.LockDocument())
        {
            using (var tr = doc.Database.TransactionManager.StartTransaction())
            {
                // Modify this document
                tr.Commit();
            }
        }
    }
}
```

## Common Failures

### 1. Silent Write Failure
```csharp
// From a palette button — no lock
var ent = (Entity)tr.GetObject(id, OpenMode.ForWrite);
ent.ColorIndex = 1;  // May silently do nothing, or throw eLockViolation
tr.Commit();
// Entity color unchanged — no error reported
```

### 2. eLockViolation Exception
```csharp
// Attempting to start a transaction on a locked document
// throws Autodesk.AutoCAD.Runtime.Exception with ErrorStatus.LockViolation
```
**Fix:** Wrap in try/catch and lock:
```csharp
try
{
    using (doc.LockDocument())
    using (var tr = doc.Database.TransactionManager.StartTransaction())
    {
        // work
        tr.Commit();
    }
}
catch (Autodesk.AutoCAD.Runtime.Exception ex) when (ex.ErrorStatus == ErrorStatus.LockViolation)
{
    ed.WriteMessage("\nCannot modify — document is locked by another operation.");
}
```

### 3. Nested Lock Deadlock
```csharp
// DEADLOCK: locking a document that's already locked by current context
// Rare but possible with recursive calls
using (doc.LockDocument())  // Lock 1
{
    SomeMethod();  // This method also calls doc.LockDocument() — works (reentrant)
    // AutoCAD's LockDocument IS reentrant, so this is actually safe
    // But external locks (COM calls) can cause real deadlocks
}
```

## Diagnostic Tip

If entity modifications silently fail (properties don't change, entities don't appear), the first thing to check is document locking. Add this diagnostic:

```csharp
ed.WriteMessage($"\nDocument locked: {doc.LockMode()}");
// If you see LockMode.None when trying to write, you need a lock
```

## Version Notes
Document locking behavior is consistent across AutoCAD 2025 and 2026. No changes.
