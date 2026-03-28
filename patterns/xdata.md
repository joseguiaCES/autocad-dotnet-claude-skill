# XData (Extended Entity Data)
> Store and retrieve custom metadata on individual AutoCAD entities using registered application XData.

## When To Use

Use XData when you need to attach small amounts of custom data directly to drawing entities -- IDs, status flags, timestamps, classification tags, or compact JSON strings. XData travels with the entity through copy, move, and save operations. For larger datasets or drawing-wide data, consider XRecords in extension dictionaries instead.

## Core Patterns

### Register Application Name (Required Before Writing)

Every XData payload must begin with a registered application name (DXF group code 1001). You must register the application in the RegAppTable before writing XData.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Runtime;

namespace AcadXDataDemo
{
    public class RegAppCommands
    {
        /// <summary>
        /// Ensures a RegApp name exists. Call inside an active transaction.
        /// Returns the ObjectId of the RegApp record.
        /// </summary>
        public static ObjectId EnsureRegApp(Transaction tr, Database db, string appName)
        {
            RegAppTable rat = tr.GetObject(
                db.RegAppTableId, OpenMode.ForRead) as RegAppTable;

            if (rat.Has(appName))
                return rat[appName];

            rat.UpgradeOpen();

            RegAppTableRecord ratr = new RegAppTableRecord();
            ratr.Name = appName;
            ObjectId id = rat.Add(ratr);
            tr.AddNewlyCreatedDBObject(ratr, true);

            return id;
        }

        [CommandMethod("REGAPP")]
        public void RegisterApp()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                EnsureRegApp(tr, db, "MYAPP_DATA");
                tr.Commit();
            }

            doc.Editor.WriteMessage("\nRegistered application 'MYAPP_DATA'.");
        }
    }
}
```

### Writing XData to an Entity

Build a `ResultBuffer` of `TypedValue` entries. The first entry must be the RegApp name (code 1001). Subsequent entries use XData-specific DXF codes.

**XData DXF group codes:**
| Code | Type | Description |
|------|------|-------------|
| 1000 | string | ASCII string (max 255 chars per entry) |
| 1001 | string | Registered application name (must be first) |
| 1002 | string | Control string: "{" opens group, "}" closes group |
| 1010 | Point3d | 3D point (X, Y, Z) |
| 1040 | double | Real number |
| 1070 | short | 16-bit integer |
| 1071 | int | 32-bit integer |

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

namespace AcadXDataDemo
{
    public class WriteXDataCommands
    {
        [CommandMethod("WRITEXDATA")]
        public void WriteXDataToEntity()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;

            PromptEntityResult per = ed.GetEntity(
                new PromptEntityOptions("\nSelect entity to tag: "));
            if (per.Status != PromptStatus.OK) return;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                // Step 1: ensure RegApp exists
                RegAppCommands.EnsureRegApp(tr, db, "MYAPP_DATA");

                // Step 2: build the XData buffer
                ResultBuffer xdata = new ResultBuffer(
                    new TypedValue(1001, "MYAPP_DATA"),  // RegApp (must be first)
                    new TypedValue(1000, "beam-id-42"),   // string: identifier
                    new TypedValue(1070, (short)2),       // int16: ply count
                    new TypedValue(1040, 22.5),           // double: span in feet
                    new TypedValue(1000, "SYP #2"),       // string: species/grade
                    new TypedValue(1010, new Point3d(10.0, 20.0, 0.0)) // point: origin
                );

                // Step 3: attach to entity
                Entity ent = tr.GetObject(per.ObjectId, OpenMode.ForWrite) as Entity;
                ent.XData = xdata;

                xdata.Dispose();
                tr.Commit();
            }

            ed.WriteMessage("\nXData written to entity.");
        }
    }
}
```

### Reading XData from an Entity

Use `Entity.GetXDataForApplication()` to retrieve data for a specific registered app. Returns null if no XData exists for that app.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

namespace AcadXDataDemo
{
    public class ReadXDataCommands
    {
        [CommandMethod("READXDATA")]
        public void ReadXDataFromEntity()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;

            PromptEntityResult per = ed.GetEntity(
                new PromptEntityOptions("\nSelect entity to read XData from: "));
            if (per.Status != PromptStatus.OK) return;

            using (Transaction tr = doc.Database.TransactionManager.StartTransaction())
            {
                Entity ent = tr.GetObject(per.ObjectId, OpenMode.ForRead) as Entity;

                ResultBuffer xdata = ent.GetXDataForApplication("MYAPP_DATA");

                if (xdata == null)
                {
                    ed.WriteMessage("\nNo XData found for 'MYAPP_DATA'.");
                    tr.Commit();
                    return;
                }

                TypedValue[] values = xdata.AsArray();

                ed.WriteMessage($"\nXData entries ({values.Length}):");

                foreach (TypedValue tv in values)
                {
                    switch (tv.TypeCode)
                    {
                        case 1001:
                            ed.WriteMessage($"\n  RegApp: {tv.Value}");
                            break;
                        case 1000:
                            ed.WriteMessage($"\n  String: {tv.Value}");
                            break;
                        case 1070:
                            ed.WriteMessage($"\n  Int16:  {tv.Value}");
                            break;
                        case 1040:
                            ed.WriteMessage($"\n  Double: {tv.Value}");
                            break;
                        case 1010:
                            Point3d pt = (Point3d)tv.Value;
                            ed.WriteMessage(
                                $"\n  Point:  ({pt.X:F2}, {pt.Y:F2}, {pt.Z:F2})");
                            break;
                        default:
                            ed.WriteMessage(
                                $"\n  Code {tv.TypeCode}: {tv.Value}");
                            break;
                    }
                }

                xdata.Dispose();
                tr.Commit();
            }
        }
    }
}
```

### Complete Read/Write Roundtrip with JSON

A production pattern: store a JSON string as XData, read it back and deserialize. Useful for complex data that changes structure over time.

```csharp
using System.Text.Json;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;

namespace AcadXDataDemo
{
    public class BeamTag
    {
        public string Id { get; set; } = "";
        public string Size { get; set; } = "";
        public double SpanFt { get; set; }
        public int Plies { get; set; }
        public string Origin { get; set; } = "Unknown";
    }

    public class JsonXDataCommands
    {
        private const string AppName = "BEAM_JSON";

        [CommandMethod("WRITEBEAMTAG")]
        public void WriteBeamTag()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;

            PromptEntityResult per = ed.GetEntity(
                new PromptEntityOptions("\nSelect beam entity: "));
            if (per.Status != PromptStatus.OK) return;

            BeamTag tag = new BeamTag
            {
                Id = "BM-042",
                Size = "(2) 2x12 SYP #2",
                SpanFt = 18.75,
                Plies = 2,
                Origin = "Strut"
            };

            string json = JsonSerializer.Serialize(tag);

            // XData strings are limited to 255 chars each.
            // For longer JSON, split across multiple 1000 entries.
            // This example assumes the JSON fits in one entry.
            if (json.Length > 255)
            {
                ed.WriteMessage("\nJSON too long for single XData string. " +
                    "Split into chunks or use XRecord instead.");
                return;
            }

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                RegAppCommands.EnsureRegApp(tr, db, AppName);

                ResultBuffer xdata = new ResultBuffer(
                    new TypedValue(1001, AppName),
                    new TypedValue(1000, json)
                );

                Entity ent = tr.GetObject(per.ObjectId, OpenMode.ForWrite) as Entity;
                ent.XData = xdata;
                xdata.Dispose();

                tr.Commit();
            }

            ed.WriteMessage($"\nBeam tag written: {tag.Size}");
        }

        [CommandMethod("READBEAMTAG")]
        public void ReadBeamTag()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;

            PromptEntityResult per = ed.GetEntity(
                new PromptEntityOptions("\nSelect beam entity: "));
            if (per.Status != PromptStatus.OK) return;

            using (Transaction tr = doc.Database.TransactionManager.StartTransaction())
            {
                Entity ent = tr.GetObject(per.ObjectId, OpenMode.ForRead) as Entity;
                ResultBuffer xdata = ent.GetXDataForApplication(AppName);

                if (xdata == null)
                {
                    ed.WriteMessage("\nNo beam tag found on this entity.");
                    tr.Commit();
                    return;
                }

                TypedValue[] values = xdata.AsArray();
                string json = null;

                // Find the first 1000-code string after the 1001 RegApp entry
                for (int i = 0; i < values.Length; i++)
                {
                    if (values[i].TypeCode == 1000)
                    {
                        json = values[i].Value as string;
                        break;
                    }
                }

                xdata.Dispose();

                if (json == null)
                {
                    ed.WriteMessage("\nXData present but no JSON string found.");
                    tr.Commit();
                    return;
                }

                BeamTag tag = JsonSerializer.Deserialize<BeamTag>(json);

                ed.WriteMessage($"\n  ID:     {tag.Id}");
                ed.WriteMessage($"\n  Size:   {tag.Size}");
                ed.WriteMessage($"\n  Span:   {tag.SpanFt:F2} ft");
                ed.WriteMessage($"\n  Plies:  {tag.Plies}");
                ed.WriteMessage($"\n  Origin: {tag.Origin}");

                tr.Commit();
            }
        }
    }
}
```

### Removing XData from an Entity

To remove XData for a specific app, set XData to a buffer containing only the RegApp name with no additional entries.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;

namespace AcadXDataDemo
{
    public class RemoveXDataCommands
    {
        [CommandMethod("CLEARXDATA")]
        public void ClearXData()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;

            PromptEntityResult per = ed.GetEntity(
                new PromptEntityOptions("\nSelect entity to clear XData from: "));
            if (per.Status != PromptStatus.OK) return;

            using (Transaction tr = doc.Database.TransactionManager.StartTransaction())
            {
                Entity ent = tr.GetObject(per.ObjectId, OpenMode.ForWrite) as Entity;

                // A buffer with ONLY the regapp name removes all data for that app
                ResultBuffer clearBuffer = new ResultBuffer(
                    new TypedValue(1001, "MYAPP_DATA")
                );

                ent.XData = clearBuffer;
                clearBuffer.Dispose();

                tr.Commit();
            }

            ed.WriteMessage("\nXData cleared for 'MYAPP_DATA'.");
        }
    }
}
```

## Common Mistakes

**Forgetting to register the application first** -- Writing XData with an unregistered app name throws `eRegappIdNotFound`. Always call `EnsureRegApp()` before writing.

**Exceeding the 16 KB limit** -- Each entity has a 16 KB XData limit per registered application. Long JSON strings or many data points can hit this. For larger data, use XRecords attached to the entity's extension dictionary instead.

**String length over 255 characters** -- A single DXF code 1000 string entry cannot exceed 255 characters. For longer strings, split across multiple 1000 entries and reassemble on read.

**Not disposing ResultBuffer** -- `ResultBuffer` is disposable. Always dispose after use to avoid unmanaged memory leaks, especially in loops processing many entities.

**Overwriting existing XData unintentionally** -- Setting `Entity.XData` replaces ALL XData for that registered app. If you need to update one field, read the existing XData first, modify the array, and write it back as a complete buffer.

**Using wrong type codes** -- Code 1010 expects `Point3d`, code 1040 expects `double`, code 1070 expects `short` (not `int`). Type mismatches cause runtime exceptions. Cast explicitly: `new TypedValue(1070, (short)42)`.

## Version Notes

- **AutoCAD 2025 (.NET 8.0)**: All patterns above are current. `System.Text.Json` is available in .NET 8.0 without additional NuGet packages.
- **AutoCAD 2026 (.NET 8.0)**: No changes to XData APIs.
- XData has been part of the DXF specification since AutoCAD R11 and the API surface has been stable for over a decade. The DXF group codes (1000-1071) are unlikely to change.
