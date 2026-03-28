# Thread Safety
> What MUST run on the main thread and how to safely do background work in AutoCAD plugins.

## The Rule

**Almost everything in the AutoCAD .NET API is main-thread-only.** The API is built on COM/ObjectARX which is apartment-threaded. Calling API methods from a background thread will crash AutoCAD or corrupt data silently.

## What MUST Be On The Main Thread

- All `Transaction` operations (GetObject, AddNewlyCreatedDBObject, Commit)
- All `Database` read/write operations
- All `Editor` methods (GetSelection, WriteMessage, prompts)
- All `Document` operations
- All entity creation and modification
- All UI operations (dialogs, palettes, ribbon)
- `Application.DocumentManager` access
- `HostApplicationServices.WorkingDatabase`

## What CAN Run on Background Threads

- Pure computation (math, string processing, data transformation)
- File I/O that doesn't touch AutoCAD files
- Network requests (HTTP calls, database queries)
- Parsing external data (JSON, XML, CSV)

## Safe Background Work Pattern

```csharp
[CommandMethod("ASYNCWORK")]
public void AsyncWorkCommand()
{
    var doc = Application.DocumentManager.MdiActiveDocument;
    var ed = doc.Editor;

    // Collect data on main thread
    var data = CollectDataFromDrawing(doc);

    // Process on background thread
    ed.WriteMessage("\nProcessing...");

    Task.Run(() =>
    {
        var results = HeavyComputation(data);  // Pure computation, no API calls

        // Marshal results back to main thread via Idle event
        Application.Idle += ApplyResultsOnce;

        void ApplyResultsOnce(object s, EventArgs e)
        {
            Application.Idle -= ApplyResultsOnce;
            ApplyResultsToDrawing(doc, results);  // Now safe — on main thread
        }
    });
}
```

## Document Locking for Background Access

If you need to modify a document from a context that isn't the document's command context (e.g., from a palette button click or timer), you MUST lock the document:

```csharp
// From a palette button handler (runs on UI thread but not in document command context)
var doc = Application.DocumentManager.MdiActiveDocument;
using (var docLock = doc.LockDocument())
{
    using (var tr = doc.Database.TransactionManager.StartTransaction())
    {
        // Safe to modify entities here
        tr.Commit();
    }
}
```

## Common Mistakes

### Forgetting to Lock from Palette Context
Palette button clicks run on the UI thread but NOT in a document command context. You must lock.

### Using async/await Naively
```csharp
// DANGEROUS: after await, you may be on a thread pool thread
[CommandMethod("BAD")]
public async void BadCommand()
{
    var data = GetData();
    var result = await Task.Run(() => Process(data));
    // WARNING: This line may NOT be on the main thread!
    ed.WriteMessage($"\nResult: {result}");  // Potential crash
}
```
**Fix:** Don't use `async void` commands. If you must use async, use `Application.Idle` to marshal back.

### Timer Callbacks
`System.Timers.Timer` fires on a thread pool thread. Use `System.Windows.Forms.Timer` (fires on UI thread) or marshal via `Idle`.

## Version Notes
No significant threading model changes between AutoCAD 2025 and 2026. The core rule remains: API calls on main thread only.
