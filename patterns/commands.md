# Commands
> Register and configure custom commands, LISP functions, and programmatic command execution in AutoCAD .NET.

## When To Use
Every AutoCAD .NET plugin exposes functionality through commands. The `[CommandMethod]` attribute is the primary way to register commands. Understanding `CommandFlags`, LISP interop, and programmatic command invocation is essential for building production plugins.

## Core Patterns

### Basic Command Registration
Apply `[CommandMethod]` to a public instance method. AutoCAD discovers these at NETLOAD time through reflection. The method must take no parameters and return void.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Runtime;

namespace AcadPlugin
{
    public class BasicCommands
    {
        /// <summary>
        /// Registered as "HELLO" in AutoCAD. Type HELLO at the command line.
        /// </summary>
        [CommandMethod("HELLO")]
        public void HelloCommand()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            doc.Editor.WriteMessage("\nHello from .NET!");
        }

        /// <summary>
        /// With a group name. Registered as "MyTools.GREET" internally,
        /// but user types just "GREET" at the command line.
        /// </summary>
        [CommandMethod("MyTools", "GREET", CommandFlags.Modal)]
        public void GreetCommand()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            doc.Editor.WriteMessage("\nGreetings from the MyTools group.");
        }
    }
}
```

### CommandFlags Explained
`CommandFlags` controls how AutoCAD executes your command. Multiple flags combine with bitwise OR.

| Flag | Effect |
|------|--------|
| `Modal` | Default. Locks the active document. Cannot run while another modal command is active. |
| `Transparent` | Can run inside another command (prefix with `'` at command line, e.g., `'ZOOM`). Must not modify the database. |
| `UsePickSet` | Allows the command to receive a selection set made before the command started (noun-verb selection). |
| `Redraw` | Forces a screen redraw after the command completes. |
| `Session` | Runs at the application level, not tied to a specific document. You must explicitly lock any document you modify. |
| `NoPaperSpace` | Command is disabled when paper space is active. |
| `NoBlockEditor` | Command is disabled inside the block editor. |
| `NoTileMode` | Command is disabled when TILEMODE is on (model tab only). |
| `Interruptible` | Allows the command to be interrupted by transparent commands. |
| `NoHistory` | Command name is not recorded in the command history. |
| `NoUndoMarker` | Does not place an undo marker, so the command's changes are grouped with the previous command for undo purposes. |

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;

namespace AcadPlugin
{
    public class FlagExamples
    {
        /// <summary>
        /// Transparent command: can run mid-command. Must be read-only.
        /// User invokes with 'COUNTENTS (apostrophe prefix).
        /// </summary>
        [CommandMethod("COUNTENTS", CommandFlags.Transparent)]
        public void TransparentCount()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            int count = 0;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(
                    db.BlockTableId, OpenMode.ForRead);
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(
                    bt[BlockTableRecord.ModelSpace], OpenMode.ForRead);

                foreach (ObjectId id in ms)
                    count++;

                tr.Commit();
            }

            doc.Editor.WriteMessage($"\n{count} entities in model space.");
        }

        /// <summary>
        /// UsePickSet: receives objects selected before the command was invoked.
        /// Enables noun-verb workflow (select first, then run command).
        /// </summary>
        [CommandMethod("COLORSEL", CommandFlags.Modal | CommandFlags.UsePickSet)]
        public void ColorSelectedEntities()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;

            // Check for pre-selected objects (noun-verb)
            PromptSelectionResult ssResult = ed.SelectImplied();

            if (ssResult.Status != PromptStatus.OK)
            {
                // Nothing pre-selected; ask user to select
                ssResult = ed.GetSelection();
                if (ssResult.Status != PromptStatus.OK)
                    return;
            }

            // Clear the implied selection so it does not interfere later
            ed.SetImpliedSelection(new ObjectId[0]);

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in ssResult.Value.GetObjectIds())
                {
                    Entity ent = (Entity)tr.GetObject(id, OpenMode.ForWrite);
                    ent.ColorIndex = 1; // Red
                }

                tr.Commit();
            }

            ed.WriteMessage($"\nColored {ssResult.Value.Count} entities red.");
        }

        /// <summary>
        /// Session-level command: runs outside any document context.
        /// Must lock documents before modifying them.
        /// </summary>
        [CommandMethod("SESSIONDEMO", CommandFlags.Session)]
        public void SessionLevelCommand()
        {
            Editor ed = Application.DocumentManager.MdiActiveDocument?.Editor;

            int docCount = 0;
            foreach (Document d in Application.DocumentManager)
                docCount++;

            ed?.WriteMessage($"\n{docCount} documents are open.");
        }
    }
}
```

### LispFunction Attribute
`[LispFunction]` exposes a .NET method to AutoLISP. The method receives a `ResultBuffer` of arguments and returns a `TypedValue` or `ResultBuffer`.

```csharp
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Runtime;

namespace AcadPlugin
{
    public class LispInterop
    {
        /// <summary>
        /// Call from LISP: (add-numbers 10 20) returns 30.
        /// (add-numbers 10 20 30) returns 60.
        /// </summary>
        [LispFunction("add-numbers")]
        public TypedValue AddNumbers(ResultBuffer args)
        {
            if (args == null)
                return new TypedValue((int)LispDataType.Double, 0.0);

            double sum = 0.0;

            foreach (TypedValue tv in args)
            {
                if (tv.TypeCode == (int)LispDataType.Double)
                    sum += (double)tv.Value;
                else if (tv.TypeCode == (int)LispDataType.Int16)
                    sum += (short)tv.Value;
                else if (tv.TypeCode == (int)LispDataType.Int32)
                    sum += (int)tv.Value;
            }

            return new TypedValue((int)LispDataType.Double, sum);
        }

        /// <summary>
        /// Call from LISP: (entity-layer (car (entsel)))
        /// Returns the layer name of the selected entity.
        /// </summary>
        [LispFunction("entity-layer")]
        public TypedValue GetEntityLayer(ResultBuffer args)
        {
            if (args == null)
                return new TypedValue((int)LispDataType.Nil, null);

            TypedValue[] tvArray = args.AsArray();
            if (tvArray.Length == 0)
                return new TypedValue((int)LispDataType.Nil, null);

            // Expect an ObjectId (entity name in LISP terms)
            ObjectId entId;
            if (tvArray[0].TypeCode == (int)LispDataType.ObjectId)
                entId = (ObjectId)tvArray[0].Value;
            else
                return new TypedValue((int)LispDataType.Nil, null);

            Database db = entId.Database;
            string layerName;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                Entity ent = (Entity)tr.GetObject(entId, OpenMode.ForRead);
                layerName = ent.Layer;
                tr.Commit();
            }

            return new TypedValue((int)LispDataType.Text, layerName);
        }
    }
}
```

### Programmatic Command Execution
You can invoke built-in or custom commands from code. There are two approaches.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;

namespace AcadPlugin
{
    public class CommandExecution
    {
        /// <summary>
        /// SendStringToExecute queues a command string to run after the
        /// current command finishes. It does NOT execute synchronously.
        /// </summary>
        [CommandMethod("SENDZOOM")]
        public void SendZoomExtents()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;

            // The trailing space or \n acts as pressing Enter
            doc.SendStringToExecute("._ZOOM _E ", true, false, false);

            // Code here runs BEFORE the zoom actually executes.
            // SendStringToExecute is asynchronous.
        }

        /// <summary>
        /// Editor.Command executes synchronously (blocks until done).
        /// Available in AutoCAD 2015+ .NET API.
        /// Requires CommandFlags.NoHistory to avoid recursion issues.
        /// </summary>
        [CommandMethod("SYNCZOOM", CommandFlags.NoHistory)]
        public void SynchronousZoom()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;

            // Synchronous execution. Code pauses until ZOOM completes.
            ed.Command("._ZOOM", "_E");

            ed.WriteMessage("\nZoom completed synchronously.");
        }
    }
}
```

### IExtensionApplication for Load-Time Initialization
Implement `IExtensionApplication` to run code when your DLL is loaded via NETLOAD. Use this for one-time setup: registering event handlers, loading configuration, or initializing resources.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Runtime;

[assembly: ExtensionApplication(typeof(AcadPlugin.PluginInitializer))]

namespace AcadPlugin
{
    public class PluginInitializer : IExtensionApplication
    {
        public void Initialize()
        {
            // Runs once when the DLL is loaded via NETLOAD
            Document doc = Application.DocumentManager.MdiActiveDocument;
            doc?.Editor.WriteMessage("\nMyPlugin loaded successfully.");

            // Register event handlers, load config, etc.
            Application.DocumentManager.DocumentCreated += OnDocumentCreated;
        }

        public void Terminate()
        {
            // Runs when AutoCAD shuts down. Clean up resources here.
            Application.DocumentManager.DocumentCreated -= OnDocumentCreated;
        }

        private void OnDocumentCreated(object sender, DocumentCollectionEventArgs e)
        {
            e.Document.Editor.WriteMessage("\nNew document created.");
        }
    }
}
```

### Command Context and Document Locking Requirements

| Context | Document Lock | Notes |
|---------|--------------|-------|
| `CommandFlags.Modal` | Automatic | Default. Document is locked for you. |
| `CommandFlags.Session` | Manual required | Must call `doc.LockDocument()` before modifying. |
| Modeless dialog/palette | Manual required | UI runs outside command context. |
| Event handler | Manual required | Events fire outside command context. |
| `CommandFlags.Transparent` | Automatic (read-only) | Must not modify the database. |

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

namespace AcadPlugin
{
    public class ContextExamples
    {
        /// <summary>
        /// Session command that modifies the active document.
        /// Must lock explicitly.
        /// </summary>
        [CommandMethod("SESSIONADD", CommandFlags.Session)]
        public void SessionAddLine()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            if (doc == null) return;

            using (DocumentLock dl = doc.LockDocument())
            {
                Database db = doc.Database;
                using (Transaction tr = db.TransactionManager.StartTransaction())
                {
                    BlockTable bt = (BlockTable)tr.GetObject(
                        db.BlockTableId, OpenMode.ForRead);
                    BlockTableRecord ms = (BlockTableRecord)tr.GetObject(
                        bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

                    Line line = new Line(
                        new Point3d(0, 0, 0),
                        new Point3d(50, 50, 0));
                    ms.AppendEntity(line);
                    tr.AddNewlyCreatedDBObject(line, true);

                    tr.Commit();
                }
            }
        }
    }
}
```

## Common Mistakes

### Command Name Conflicts
If two plugins register the same command name, the second one silently overwrites the first. Use a group name to namespace your commands: `[CommandMethod("ACME", "DRAW", CommandFlags.Modal)]`. Users still type `DRAW` but the internal registration is `ACME.DRAW`.

### Expecting SendStringToExecute To Be Synchronous
`SendStringToExecute` queues the command string. It does not execute it immediately. Any code after the call runs before the queued command starts. Use `Editor.Command()` if you need synchronous execution, and be aware that `Editor.Command` cannot be called from within a command that already has a transaction open.

### Missing Trailing Space or Newline in SendStringToExecute
The command string must end with a space or `\n` to simulate pressing Enter. Without it, the command sits at the prompt waiting for input: `doc.SendStringToExecute("._ZOOM _E\n", true, false, false);`

### Using Transparent Flag for Commands That Modify the Database
Transparent commands must be read-only. If your transparent command opens objects `ForWrite` or creates new entities, AutoCAD throws an error or the modifications are silently lost.

### Forgetting ExtensionApplication Assembly Attribute
`IExtensionApplication.Initialize()` only runs if you also add the assembly-level attribute: `[assembly: ExtensionApplication(typeof(YourClass))]`. Without it, AutoCAD loads the DLL and finds commands via reflection, but never calls `Initialize()`.

## Version Notes
- **AutoCAD 2025 (.NET 8.0):** All command registration and execution patterns shown here are current. `Editor.Command()` for synchronous execution is fully supported.
- **AutoCAD 2026 (.NET 8.0):** No changes to command registration or `CommandFlags`. The `[LispFunction]` attribute continues to bridge .NET and AutoLISP seamlessly.
- **AutoCAD 2026 (.NET 8.0):** Same attribute-based command registration under `net8.0-windows`. Verify that any NuGet package references for AutoCAD interop assemblies are updated to the 2026 versions. The command API surface is unchanged.
