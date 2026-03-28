# Document, Database, and Editor
> Understand the three core gateway objects in the AutoCAD .NET API and when to use each.

## When To Use
Every AutoCAD .NET plugin interacts with drawings through three objects: `Document` (the open drawing window), `Database` (the drawing's data), and `Editor` (user interaction). Knowing which object to reach for and how to access it safely is foundational to every command you write.

## Core Patterns

### The Three Objects

| Object | Namespace | Purpose |
|--------|-----------|---------|
| `Document` | `Autodesk.AutoCAD.ApplicationServices` | Represents an open drawing tab. Provides document locking and access to Database and Editor. |
| `Database` | `Autodesk.AutoCAD.DatabaseServices` | Contains all drawing data: entities, layers, blocks, styles, xdata. This is the DWG file in memory. |
| `Editor` | `Autodesk.AutoCAD.EditorInput` | Handles command-line I/O, selection sets, point picking, and keyword prompts. |

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;

namespace AcadPlugin
{
    public class CoreObjects
    {
        [CommandMethod("SHOWCORE")]
        public void ShowCoreObjects()
        {
            // Document: the active drawing window
            Document doc = Application.DocumentManager.MdiActiveDocument;
            if (doc == null)
            {
                // No drawing is open. This CAN happen in automation scenarios.
                return;
            }

            // Database: the DWG data behind the document
            Database db = doc.Database;

            // Editor: user interaction for this document
            Editor ed = doc.Editor;

            ed.WriteMessage($"\nDrawing: {doc.Name}");
            ed.WriteMessage($"\nDatabase has {db.BlockTableId} block table.");
            ed.WriteMessage($"\nUsing Editor to write this message.");
        }
    }
}
```

### Safe Active Document Access
`Application.DocumentManager.MdiActiveDocument` can return `null` when no drawing is open or during certain automation contexts. Production plugins should guard against this. A common pattern is a static helper class.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;

namespace AcadPlugin
{
    /// <summary>
    /// Safe wrappers around the active document, database, and editor.
    /// Throws a descriptive exception instead of a NullReferenceException
    /// when no document is open.
    /// </summary>
    public static class Active
    {
        public static Document Document
        {
            get
            {
                Document doc = Application.DocumentManager.MdiActiveDocument;
                if (doc == null)
                    throw new System.InvalidOperationException(
                        "No active document. Open a drawing first.");
                return doc;
            }
        }

        public static Database Database => Document.Database;

        public static Editor Editor => Document.Editor;
    }
}
```

Usage in a command:

```csharp
using Autodesk.AutoCAD.Runtime;

namespace AcadPlugin
{
    public class SafeAccessDemo
    {
        [CommandMethod("SAFEACCESS")]
        public void SafeAccessExample()
        {
            try
            {
                // These throw a clear message instead of NullReferenceException
                var db = Active.Database;
                var ed = Active.Editor;

                ed.WriteMessage("\nSafe access succeeded.");
            }
            catch (System.InvalidOperationException ex)
            {
                System.Windows.MessageBox.Show(ex.Message, "No Document");
            }
        }
    }
}
```

### Document Locking
AutoCAD's multi-document architecture requires you to lock a document before modifying it. Commands with the default `CommandFlags.Modal` flag automatically lock the active document. However, if you access a document from a modeless dialog, palette, or background thread, you must lock explicitly.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

namespace AcadPlugin
{
    public class DocumentLocking
    {
        /// <summary>
        /// Called from a modeless palette or dialog. Must lock the document
        /// before making any changes.
        /// </summary>
        public void AddLineFromPalette()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            if (doc == null) return;

            // DocumentLock must be disposed after modifications are complete.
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
                        new Point3d(200, 0, 0));
                    ms.AppendEntity(line);
                    tr.AddNewlyCreatedDBObject(line, true);

                    tr.Commit();
                }
            }
        }

        /// <summary>
        /// Modal commands lock automatically. No explicit lock needed.
        /// </summary>
        [CommandMethod("NOLOCKREQUIRED")]
        public void ModalCommandExample()
        {
            Database db = Active.Database;
            // The Modal flag means this document is already locked.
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
```

### Working with a Non-Active (Background) Database
You can open and modify a DWG file that is not open in AutoCAD by creating a standalone `Database` object. This is useful for batch processing.

```csharp
using System.IO;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

namespace AcadPlugin
{
    public class BackgroundDatabase
    {
        [CommandMethod("BATCHADD")]
        public void AddLineToExternalDrawing()
        {
            string dwgPath = @"C:\Temp\target.dwg";
            if (!File.Exists(dwgPath))
            {
                Active.Editor.WriteMessage($"\nFile not found: {dwgPath}");
                return;
            }

            // Create a side database (not associated with any document)
            using (Database sideDb = new Database(false, true))
            {
                sideDb.ReadDwgFile(dwgPath, FileOpenMode.OpenForReadAndWriteNoShare, true, "");

                using (Transaction tr = sideDb.TransactionManager.StartTransaction())
                {
                    BlockTable bt = (BlockTable)tr.GetObject(
                        sideDb.BlockTableId, OpenMode.ForRead);
                    BlockTableRecord ms = (BlockTableRecord)tr.GetObject(
                        bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

                    Line line = new Line(
                        new Point3d(0, 0, 0),
                        new Point3d(100, 0, 0));
                    line.ColorIndex = 3; // Green
                    ms.AppendEntity(line);
                    tr.AddNewlyCreatedDBObject(line, true);

                    tr.Commit();
                }

                sideDb.SaveAs(dwgPath, DwgVersion.Current);
            }

            Active.Editor.WriteMessage($"\nModified: {dwgPath}");
        }
    }
}
```

### Multi-Document Iteration
You can iterate all open documents through `Application.DocumentManager`. Each document has its own Database. Always lock before modifying a non-active document.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Runtime;

namespace AcadPlugin
{
    public class MultiDocument
    {
        [CommandMethod("COUNTALL", CommandFlags.Session)]
        public void CountEntitiesInAllDocuments()
        {
            Editor ed = Active.Editor;

            foreach (Document doc in Application.DocumentManager)
            {
                Database db = doc.Database;
                int count = 0;

                // Lock the document before accessing it
                using (DocumentLock dl = doc.LockDocument())
                using (Transaction tr = db.TransactionManager.StartTransaction())
                {
                    BlockTable bt = (BlockTable)tr.GetObject(
                        db.BlockTableId, OpenMode.ForRead);
                    BlockTableRecord ms = (BlockTableRecord)tr.GetObject(
                        bt[BlockTableRecord.ModelSpace], OpenMode.ForRead);

                    foreach (ObjectId id in ms)
                    {
                        count++;
                    }

                    tr.Commit();
                }

                ed.WriteMessage($"\n{doc.Name}: {count} entities");
            }
        }
    }
}
```

### Editor Prompting
The `Editor` object provides typed prompt methods for getting input from the user. Each returns a `PromptResult` (or typed variant) that you must check before using.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

namespace AcadPlugin
{
    public class EditorPrompts
    {
        [CommandMethod("ASKUSER")]
        public void PromptExamples()
        {
            Editor ed = Active.Editor;

            // Prompt for a point
            PromptPointResult ptResult = ed.GetPoint("\nSelect a point: ");
            if (ptResult.Status != PromptStatus.OK)
                return;
            Point3d selectedPoint = ptResult.Value;

            // Prompt for a distance
            PromptDistanceOptions distOpts = new PromptDistanceOptions("\nEnter radius: ");
            distOpts.DefaultValue = 10.0;
            distOpts.UseDefaultValue = true;
            PromptDoubleResult distResult = ed.GetDistance(distOpts);
            if (distResult.Status != PromptStatus.OK)
                return;
            double radius = distResult.Value;

            // Prompt for a keyword
            PromptKeywordOptions kwOpts = new PromptKeywordOptions(
                "\nChoose shape [Circle/Square/Triangle]: ", "Circle Square Triangle");
            kwOpts.AllowNone = false;
            PromptResult kwResult = ed.GetKeywords(kwOpts);
            if (kwResult.Status != PromptStatus.OK)
                return;
            string shape = kwResult.StringResult;

            ed.WriteMessage($"\nPoint: {selectedPoint}, Radius: {radius}, Shape: {shape}");
        }
    }
}
```

## Common Mistakes

### Using MdiActiveDocument Without a Null Check
In automation, testing, or script contexts, `MdiActiveDocument` can be null. Always check or use a safe wrapper.

### Modifying a Document Without Locking
If your code runs from a modeless context (palette, WPF window, event handler), you must call `doc.LockDocument()` before starting a transaction that writes. Without the lock, AutoCAD throws an `eLockViolation` exception.

### Confusing Database and Document
A `Database` can exist without a `Document` (side databases, background processing). A `Document` always has a `Database`. Do not assume every `Database` has an associated editor or active window.

### Using CommandFlags.Session Without Document Locking
Commands marked `CommandFlags.Session` run outside any specific document context. You must explicitly lock whichever document you want to modify, including the active one.

## Version Notes
- **AutoCAD 2025 (.NET 8.0):** All patterns shown here are current and stable.
- **AutoCAD 2026 (.NET 8.0):** No changes to Document, Database, or Editor APIs.
- **AutoCAD 2026 (.NET 10.0):** Same APIs, new TFM target. The `Application.DocumentManager` collection behavior is unchanged.
