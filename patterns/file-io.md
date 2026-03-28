# File I/O
> Reading DWG files without UI, saving with version control, cloning between databases, and the side database pattern.

## When To Use
Use the Database file I/O API when your plugin needs to open drawings in the background (batch processing, extracting data), save drawings to specific DWG versions, copy entities between files, or import block definitions from external drawings.

## Core Patterns

### Side Database Pattern: Open, Read, Close

Open a DWG file into a separate `Database` instance to read data without affecting the active drawing. This is the foundational pattern for batch processing.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Runtime;
using System.Collections.Generic;
using System.IO;

[assembly: CommandClass(typeof(MyPlugin.FileIoCommands))]

namespace MyPlugin
{
    public class FileIoCommands
    {
        [CommandMethod("READEXTERNAL")]
        public void ReadExternalDrawing()
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            var ed = doc.Editor;

            string filePath = @"C:\Projects\FloorPlan.dwg";

            if (!File.Exists(filePath))
            {
                ed.WriteMessage($"\nFile not found: {filePath}\n");
                return;
            }

            // Create a side database -- do NOT dispose the active database
            using (var sideDb = new Database(false, true))
            {
                sideDb.ReadDwgFile(
                    filePath,
                    FileOpenMode.OpenForReadAndAllShare,
                    false,
                    null);

                using (var tr = sideDb.TransactionManager
                    .StartTransaction())
                {
                    var bt = tr.GetObject(
                        sideDb.BlockTableId, OpenMode.ForRead)
                        as BlockTable;
                    var ms = tr.GetObject(
                        bt[BlockTableRecord.ModelSpace], OpenMode.ForRead)
                        as BlockTableRecord;

                    int entityCount = 0;
                    foreach (ObjectId id in ms)
                    {
                        entityCount++;
                    }

                    ed.WriteMessage(
                        $"\n{filePath}: {entityCount} entities " +
                        $"in model space.\n");

                    tr.Commit();
                }
            }
            // sideDb is disposed here -- safe because it is not
            // the active document's database
        }
    }
}
```

### Save Database with DWG Version

```csharp
[CommandMethod("SAVEAS2018")]
public void SaveAsOlderVersion()
{
    var doc = Application.DocumentManager.MdiActiveDocument;
    var db = doc.Database;
    var ed = doc.Editor;

    string outputPath = Path.Combine(
        Path.GetDirectoryName(db.Filename),
        Path.GetFileNameWithoutExtension(db.Filename) + "_2018.dwg");

    db.SaveAs(outputPath, DwgVersion.AC1032);
    // AC1032 = AutoCAD 2018-2024 format
    // AC1036 = AutoCAD 2025+ format

    ed.WriteMessage($"\nSaved as 2018 format: {outputPath}\n");
}
```

### WblockCloneObjects: Copy Entities Between Databases

Clone specific entities from one database to another. This preserves all dependent objects (layers, linetypes, text styles).

```csharp
[CommandMethod("COPYFROMEXTERNAL")]
public void CopyEntitiesFromExternalDrawing()
{
    var doc = Application.DocumentManager.MdiActiveDocument;
    var db = doc.Database;
    var ed = doc.Editor;

    string sourcePath = @"C:\Projects\Details.dwg";

    using (var sourceDb = new Database(false, true))
    {
        sourceDb.ReadDwgFile(
            sourcePath,
            FileOpenMode.OpenForReadAndAllShare,
            false, null);

        var sourceIds = new ObjectIdCollection();

        using (var srcTr = sourceDb.TransactionManager
            .StartTransaction())
        {
            var srcBt = srcTr.GetObject(
                sourceDb.BlockTableId, OpenMode.ForRead)
                as BlockTable;
            var srcMs = srcTr.GetObject(
                srcBt[BlockTableRecord.ModelSpace], OpenMode.ForRead)
                as BlockTableRecord;

            foreach (ObjectId id in srcMs)
            {
                var ent = srcTr.GetObject(id, OpenMode.ForRead)
                    as Entity;
                // Filter: only copy entities on specific layer
                if (ent.Layer == "DETAILS")
                {
                    sourceIds.Add(id);
                }
            }

            srcTr.Commit();
        }

        if (sourceIds.Count == 0)
        {
            ed.WriteMessage("\nNo entities found on DETAILS layer.\n");
            return;
        }

        // Clone into the active database's model space
        using (var tr = db.TransactionManager.StartTransaction())
        {
            var bt = tr.GetObject(db.BlockTableId, OpenMode.ForRead)
                as BlockTable;
            var msId = bt[BlockTableRecord.ModelSpace];

            var idMap = new IdMapping();
            db.WblockCloneObjects(
                sourceIds,
                msId,
                idMap,
                DuplicateRecordCloning.Replace,
                false);

            tr.Commit();
        }

        ed.WriteMessage(
            $"\nCopied {sourceIds.Count} entities from {sourcePath}.\n");
    }
}
```

### Database.Insert: Import Block Definition

Import a block definition from an external file. The entire external file's model space becomes a block definition in the current database.

```csharp
[CommandMethod("IMPORTBLOCK")]
public void ImportBlockFromFile()
{
    var doc = Application.DocumentManager.MdiActiveDocument;
    var db = doc.Database;
    var ed = doc.Editor;

    string blockFilePath = @"C:\Blocks\TitleBlock.dwg";
    string blockName = "TitleBlock";

    using (var tr = db.TransactionManager.StartTransaction())
    {
        var bt = tr.GetObject(db.BlockTableId, OpenMode.ForRead)
            as BlockTable;

        if (bt.Has(blockName))
        {
            ed.WriteMessage(
                $"\nBlock '{blockName}' already exists.\n");
            tr.Commit();
            return;
        }

        using (var sourceDb = new Database(false, true))
        {
            sourceDb.ReadDwgFile(
                blockFilePath,
                FileOpenMode.OpenForReadAndAllShare,
                false, null);

            // Insert imports the source's model space as a block
            ObjectId blockId = db.Insert(
                blockName,
                sourceDb,
                false);

            if (!blockId.IsNull)
            {
                ed.WriteMessage(
                    $"\nImported block '{blockName}' from " +
                    $"{blockFilePath}.\n");
            }
        }

        tr.Commit();
    }
}
```

### Batch Process Multiple DWG Files

```csharp
[CommandMethod("BATCHAUDIT")]
public void BatchAuditDrawings()
{
    var doc = Application.DocumentManager.MdiActiveDocument;
    var ed = doc.Editor;

    string folder = @"C:\Projects\Drawings";
    var dwgFiles = Directory.GetFiles(folder, "*.dwg");

    var results = new List<string>();

    foreach (string filePath in dwgFiles)
    {
        try
        {
            using (var sideDb = new Database(false, true))
            {
                sideDb.ReadDwgFile(
                    filePath,
                    FileOpenMode.OpenForReadAndAllShare,
                    false, null);

                using (var tr = sideDb.TransactionManager
                    .StartTransaction())
                {
                    var bt = tr.GetObject(
                        sideDb.BlockTableId, OpenMode.ForRead)
                        as BlockTable;
                    var ms = tr.GetObject(
                        bt[BlockTableRecord.ModelSpace],
                        OpenMode.ForRead)
                        as BlockTableRecord;

                    int count = 0;
                    foreach (ObjectId id in ms)
                        count++;

                    results.Add(
                        $"{Path.GetFileName(filePath)}: " +
                        $"{count} entities");

                    tr.Commit();
                }
            }
        }
        catch (System.Exception ex)
        {
            results.Add(
                $"{Path.GetFileName(filePath)}: ERROR - {ex.Message}");
        }
    }

    foreach (string r in results)
        ed.WriteMessage($"\n{r}");

    ed.WriteMessage($"\n\nProcessed {dwgFiles.Length} files.\n");
}
```

## Common Mistakes

1. **Disposing the active database** -- Never call `Dispose()` on `doc.Database`. Only dispose `Database` objects you created with `new Database()`. Disposing the active database crashes AutoCAD.

2. **Wrong FileOpenMode** -- Use `FileOpenMode.OpenForReadAndAllShare` for read-only access to files that may be open in another AutoCAD session. Using `OpenTryForReadShare` can fail if the file has exclusive locks.

3. **DwgVersion mismatch** -- Saving with `DwgVersion.AC1032` (2018 format) loses features introduced in 2025. If you need to preserve all data, use the latest version constant or omit the version parameter.

4. **WblockCloneObjects source transaction** -- The source ObjectIds must come from a committed or active transaction on the source database. If you dispose the source transaction before cloning, the IDs become invalid.

5. **Database(false, true) constructor** -- The first `bool` is `buildDefaultDrawing` (false = empty database for reading into). The second is `noDocument` (true = this database is not attached to a Document). Getting these wrong can cause subtle corruption.

## Version Notes

- **AutoCAD 2025 (.NET 8.0)**: `DwgVersion.AC1036` is the native format. `ReadDwgFile`, `SaveAs`, `WblockCloneObjects`, and `Insert` are stable.
- **AutoCAD 2026**: Same API. New DWG version constant may be introduced for 2026-specific features but AC1036 remains readable and writable.
