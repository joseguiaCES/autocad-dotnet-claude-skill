# Events and Callbacks
> Subscribe to drawing, document, and editor events for reactive AutoCAD .NET plugins.

## When To Use

Use events when your plugin needs to react to user actions or drawing changes: validating modifications, logging activity, updating UI, synchronizing external data on save, or deferring work until AutoCAD is idle. Events are the backbone of plugins that go beyond simple commands.

## Core Patterns

### IExtensionApplication: Registering and Unregistering Events

All event subscriptions should happen in `IExtensionApplication.Initialize()` and be cleaned up in `Terminate()`. Failing to unsubscribe causes memory leaks and crashes after the DLL is unloaded.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Runtime;

[assembly: ExtensionApplication(typeof(AcadEventsDemo.PluginApp))]

namespace AcadEventsDemo
{
    public class PluginApp : IExtensionApplication
    {
        public void Initialize()
        {
            // Subscribe to application-level events
            Application.DocumentManager.DocumentActivated += OnDocActivated;
            Application.DocumentManager.DocumentCreated += OnDocCreated;
            Application.DocumentManager.DocumentToBeDestroyed += OnDocClosing;

            // Subscribe to events on the currently open document
            Document doc = Application.DocumentManager.MdiActiveDocument;
            if (doc != null)
            {
                AttachDocumentEvents(doc);
            }

            Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage(
                "\nAcadEventsDemo loaded. Event handlers registered.");
        }

        public void Terminate()
        {
            // Always unsubscribe to prevent crashes on unload
            Application.DocumentManager.DocumentActivated -= OnDocActivated;
            Application.DocumentManager.DocumentCreated -= OnDocCreated;
            Application.DocumentManager.DocumentToBeDestroyed -= OnDocClosing;

            // Detach from all open documents
            foreach (Document doc in Application.DocumentManager)
            {
                DetachDocumentEvents(doc);
            }
        }

        private void AttachDocumentEvents(Document doc)
        {
            doc.Database.ObjectModified += OnObjectModified;
            doc.Database.ObjectAppended += OnObjectAppended;
            doc.Database.ObjectErased += OnObjectErased;
            doc.BeginDocumentClose += OnBeginDocClose;
        }

        private void DetachDocumentEvents(Document doc)
        {
            doc.Database.ObjectModified -= OnObjectModified;
            doc.Database.ObjectAppended -= OnObjectAppended;
            doc.Database.ObjectErased -= OnObjectErased;
            doc.BeginDocumentClose -= OnBeginDocClose;
        }

        private void OnDocActivated(object sender, DocumentCollectionEventArgs e)
        {
            // Fires when user switches to a different open drawing
            if (e.Document != null)
            {
                AttachDocumentEvents(e.Document);
            }
        }

        private void OnDocCreated(object sender, DocumentCollectionEventArgs e)
        {
            if (e.Document != null)
            {
                AttachDocumentEvents(e.Document);
            }
        }

        private void OnDocClosing(object sender, DocumentCollectionEventArgs e)
        {
            if (e.Document != null)
            {
                DetachDocumentEvents(e.Document);
            }
        }

        private void OnBeginDocClose(object sender, DocumentBeginCloseEventArgs e)
        {
            // Fires before the document closes -- opportunity to save state
        }

        private void OnObjectModified(object sender, ObjectEventArgs e)
        {
            // See "Database Events" pattern below
        }

        private void OnObjectAppended(object sender, ObjectEventArgs e)
        {
            // Fires when a new entity is added to the database
        }

        private void OnObjectErased(object sender, ObjectErasedEventArgs e)
        {
            // Fires when an entity is erased (or un-erased during undo)
        }
    }
}
```

### Database Events: ObjectModified, ObjectAppended, ObjectErased

Database events fire during transactions. Be careful: you cannot start a new transaction inside most of these handlers.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Runtime;

namespace AcadEventsDemo
{
    public class DatabaseEventHandlers
    {
        /// <summary>
        /// Track which entities were modified. Use ObjectOpenedForModify
        /// if you need the BEFORE state, and ObjectModified for the AFTER state.
        /// </summary>
        public static void OnObjectModified(object sender, ObjectEventArgs e)
        {
            // Guard: skip events during undo/redo -- the database is in a
            // transitional state and reading objects can give stale data
            Database db = sender as Database;
            if (db != null && db.IsUndoingOrRedoing)
                return;

            // Check the object type without opening a full transaction
            if (e.DBObject is Entity ent)
            {
                // Log or react to the modification
                // WARNING: do NOT open a new transaction here.
                // You are already inside the calling transaction.
                string layer = ent.Layer;
                string type = ent.GetType().Name;

                System.Diagnostics.Debug.WriteLine(
                    $"Modified: {type} on layer '{layer}' " +
                    $"(Handle={ent.Handle})");
            }
        }

        /// <summary>
        /// ObjectErased fires for both erase and un-erase (undo of erase).
        /// Check e.Erased to distinguish.
        /// </summary>
        public static void OnObjectErased(object sender, ObjectErasedEventArgs e)
        {
            Database db = sender as Database;
            if (db != null && db.IsUndoingOrRedoing)
                return;

            if (e.DBObject is Entity ent)
            {
                if (e.Erased)
                {
                    System.Diagnostics.Debug.WriteLine(
                        $"Erased: {ent.GetType().Name} Handle={ent.Handle}");
                }
                else
                {
                    // Un-erased (undo of a deletion)
                    System.Diagnostics.Debug.WriteLine(
                        $"Un-erased: {ent.GetType().Name} Handle={ent.Handle}");
                }
            }
        }

        /// <summary>
        /// ObjectOpenedForModify fires BEFORE the modification happens.
        /// Useful for capturing the "before" snapshot.
        /// </summary>
        public static void OnObjectOpenedForModify(
            object sender, ObjectEventArgs e)
        {
            if (e.DBObject is Entity ent)
            {
                // Capture current state before the modification
                System.Diagnostics.Debug.WriteLine(
                    $"About to modify: {ent.GetType().Name} " +
                    $"on layer '{ent.Layer}'");
            }
        }
    }
}
```

### Editor Events: Quiescent State and Selection

Editor events respond to user interaction patterns: idle states, selection changes, and point tracking.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;

namespace AcadEventsDemo
{
    public class EditorEventCommands
    {
        private static bool _isMonitoring = false;

        [CommandMethod("STARTMONITOR")]
        public void StartEditorMonitoring()
        {
            if (_isMonitoring) return;

            Document doc = Application.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;

            // EnteringQuiescentState: AutoCAD is idle, no command running.
            // Good place to do deferred updates.
            ed.EnteringQuiescentState += OnEnteringQuiescent;

            // LeavingQuiescentState: user started doing something
            ed.LeavingQuiescentState += OnLeavingQuiescent;

            // SelectionAdded: fires when entities are added to the
            // current selection (pickfirst or during a SELECT command)
            ed.SelectionAdded += OnSelectionAdded;

            _isMonitoring = true;
            ed.WriteMessage("\nEditor monitoring started.");
        }

        [CommandMethod("STOPMONITOR")]
        public void StopEditorMonitoring()
        {
            if (!_isMonitoring) return;

            Document doc = Application.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;

            ed.EnteringQuiescentState -= OnEnteringQuiescent;
            ed.LeavingQuiescentState -= OnLeavingQuiescent;
            ed.SelectionAdded -= OnSelectionAdded;

            _isMonitoring = false;
            ed.WriteMessage("\nEditor monitoring stopped.");
        }

        private static void OnEnteringQuiescent(object sender, System.EventArgs e)
        {
            // AutoCAD is idle -- safe to do lightweight UI updates
            // or process a queue of deferred work
            System.Diagnostics.Debug.WriteLine("AutoCAD is now idle.");
        }

        private static void OnLeavingQuiescent(object sender, System.EventArgs e)
        {
            System.Diagnostics.Debug.WriteLine("AutoCAD is no longer idle.");
        }

        private static void OnSelectionAdded(
            object sender, SelectionAddedEventArgs e)
        {
            // e.AddedObjects contains the newly selected entities
            if (e.AddedObjects != null)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Selection added: {e.AddedObjects.Count} entities.");
            }
        }
    }
}
```

### Save Events: BeginSave and EndSave

Process data before or after the drawing is saved. Common use: export metadata, validate data integrity, or stamp a last-modified timestamp.

```csharp
using System;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Runtime;

namespace AcadEventsDemo
{
    public class SaveEventCommands
    {
        private static bool _attached = false;

        [CommandMethod("ATTACHSAVE")]
        public void AttachSaveEvents()
        {
            if (_attached) return;

            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;

            db.BeginSave += OnBeginSave;
            db.SaveComplete += OnSaveComplete;

            _attached = true;
            doc.Editor.WriteMessage("\nSave event handlers attached.");
        }

        private static void OnBeginSave(object sender, DatabaseIOEventArgs e)
        {
            // Fires just before the file is written to disk.
            // e.FileName contains the target path.
            // This is the place to:
            //   - Export companion files (JSON, CSV)
            //   - Validate drawing integrity
            //   - Write timestamps to XData or XRecords

            string fileName = e.FileName;
            System.Diagnostics.Debug.WriteLine(
                $"BeginSave: {fileName} at {DateTime.Now:HH:mm:ss}");
        }

        private static void OnSaveComplete(object sender, DatabaseIOEventArgs e)
        {
            // Fires after the file has been written successfully.
            // Safe to read the file, compute checksums, notify external systems.

            string fileName = e.FileName;
            System.Diagnostics.Debug.WriteLine(
                $"SaveComplete: {fileName} at {DateTime.Now:HH:mm:ss}");
        }
    }
}
```

### Application.Idle for Deferred Work

`Application.Idle` fires when AutoCAD has no work to do. Use it for one-shot deferred tasks (subscribe, do work, immediately unsubscribe).

```csharp
using System;
using System.Collections.Concurrent;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Runtime;

namespace AcadEventsDemo
{
    public class IdleEventCommands
    {
        // Thread-safe queue for work that must happen on the main thread
        private static readonly ConcurrentQueue<Action> _deferredActions
            = new ConcurrentQueue<Action>();

        private static bool _idleHooked = false;

        /// <summary>
        /// Enqueue an action to run the next time AutoCAD is idle.
        /// Can be called from any thread (background tasks, async callbacks).
        /// </summary>
        public static void RunOnIdle(Action action)
        {
            _deferredActions.Enqueue(action);

            if (!_idleHooked)
            {
                Application.Idle += OnApplicationIdle;
                _idleHooked = true;
            }
        }

        private static void OnApplicationIdle(object sender, EventArgs e)
        {
            // Process all queued actions
            while (_deferredActions.TryDequeue(out Action action))
            {
                try
                {
                    action();
                }
                catch (System.Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(
                        $"Deferred action failed: {ex.Message}");
                }
            }

            // Unsubscribe when the queue is empty to avoid continuous firing
            if (_deferredActions.IsEmpty)
            {
                Application.Idle -= OnApplicationIdle;
                _idleHooked = false;
            }
        }

        [CommandMethod("TESTDEFER")]
        public void TestDeferredExecution()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;

            RunOnIdle(() =>
            {
                doc.Editor.WriteMessage(
                    "\nThis message was deferred until idle.");
            });

            doc.Editor.WriteMessage(
                "\nQueued a deferred message. It will appear when AutoCAD goes idle.");
        }
    }
}
```

### Document Events: Activation and Deactivation

Track when the user switches between open drawings. Useful for updating palettes, refreshing data panels, or saving per-document state.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Runtime;

namespace AcadEventsDemo
{
    public class DocumentSwitchCommands
    {
        private static bool _tracking = false;

        [CommandMethod("TRACKDOCS")]
        public void TrackDocumentSwitches()
        {
            if (_tracking) return;

            DocumentCollection dm = Application.DocumentManager;

            dm.DocumentActivated += OnDocumentActivated;
            dm.DocumentToBeDeactivated += OnDocumentToBeDeactivated;
            dm.DocumentBecameCurrent += OnDocumentBecameCurrent;

            _tracking = true;
            dm.MdiActiveDocument.Editor.WriteMessage(
                "\nDocument switch tracking enabled.");
        }

        private static void OnDocumentActivated(
            object sender, DocumentCollectionEventArgs e)
        {
            // The document is now the active document
            if (e.Document != null)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Activated: {e.Document.Name}");
            }
        }

        private static void OnDocumentToBeDeactivated(
            object sender, DocumentCollectionEventArgs e)
        {
            // The document is about to lose focus
            // Save any per-document UI state here
            if (e.Document != null)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Deactivating: {e.Document.Name}");
            }
        }

        private static void OnDocumentBecameCurrent(
            object sender, DocumentCollectionEventArgs e)
        {
            // Similar to Activated but fires in a different sequence.
            // Use this for palette/UI updates that depend on the active doc.
            if (e.Document != null)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Now current: {e.Document.Name}");
            }
        }
    }
}
```

## Common Mistakes

**Not unsubscribing in Terminate()** -- If your `IExtensionApplication.Terminate()` does not remove all event handlers, AutoCAD may crash when it fires an event targeting a disposed handler. Always mirror every `+=` with a corresponding `-=`.

**Starting transactions inside Database events** -- `ObjectModified`, `ObjectAppended`, and `ObjectErased` fire inside the active transaction. Starting a new `StartTransaction()` inside these handlers causes nested transaction issues or deadlocks. If you need a transaction, defer the work to `Application.Idle`.

**Ignoring undo/redo** -- Database events fire during undo and redo operations. An `ObjectErased` event with `e.Erased = false` means the entity was un-erased (undo of delete). Always check `Database.IsUndoingOrRedoing` if your handler assumes forward-only operations.

**Infinite event loops** -- If your `ObjectModified` handler modifies another entity, that triggers another `ObjectModified` event. Use a boolean guard flag or a `HashSet<ObjectId>` to prevent re-entrancy.

**Heavy work in event handlers** -- Event handlers run synchronously on the main AutoCAD thread. Long-running operations freeze the UI. Queue heavy work to `Application.Idle` or a background thread (then marshal results back with `Application.Idle`).

**Subscribing to events on the wrong Database** -- Each open drawing has its own `Database`. If you subscribe to `doc.Database.ObjectModified` on one drawing and the user switches to another, you will not receive events from the new drawing. Subscribe per-document, typically in `DocumentActivated`.

## Version Notes

- **AutoCAD 2025 (.NET 8.0)**: All event patterns above are current. The `IExtensionApplication` interface and event signatures are stable.
- **AutoCAD 2026 (.NET 8.0)**: No changes to event APIs. The `DocumentCollection`, `Database`, and `Editor` event surfaces are unchanged.
- `Application.Idle` has been available since AutoCAD 2010 and remains the recommended way to defer work. There is no Task-based or async/await alternative in the AutoCAD API -- all entity operations must happen on the main thread.
