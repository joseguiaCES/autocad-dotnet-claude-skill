# Block References
> Work with block definitions, insertions, attributes, and nested blocks in AutoCAD .NET.

## When To Use
Blocks are AutoCAD's reusable component system. A block definition (`BlockTableRecord`) stores geometry once; block references (`BlockReference`) insert it into model space with position, rotation, and scale. Attributed blocks add data fields (title blocks, equipment tags, structural callouts). This pattern covers reading, inserting, and modifying blocks and their attributes.

## Core Patterns

### BlockTable, BlockTableRecord, and BlockReference Relationship

```
BlockTable (one per database)
  ├── *Model_Space  (BlockTableRecord — model space is a block record)
  ├── *Paper_Space  (BlockTableRecord — each layout is a block record)
  ├── "MY_BLOCK"    (BlockTableRecord — user-defined block definition)
  │     ├── Line, Circle, etc.       (geometry inside the definition)
  │     └── AttributeDefinition      (template for attribute fields)
  └── "TITLE_BLOCK" (BlockTableRecord — another definition)
```

A `BlockReference` in model space points to a `BlockTableRecord` definition. It carries its own position, scale, rotation, and `AttributeReference` values (instances of the definition's `AttributeDefinition` templates).

### Reading Block Definitions

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Runtime;

namespace AcadPlugin
{
    public class BlockReading
    {
        [CommandMethod("LISTBLOCKS")]
        public void ListAllBlockDefinitions()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(
                    db.BlockTableId, OpenMode.ForRead);

                foreach (ObjectId btrId in bt)
                {
                    BlockTableRecord btr = (BlockTableRecord)tr.GetObject(
                        btrId, OpenMode.ForRead);

                    // Skip model space, paper space, and anonymous blocks
                    if (btr.IsLayout || btr.IsAnonymous)
                        continue;

                    int entityCount = 0;
                    int attrDefCount = 0;
                    foreach (ObjectId entId in btr)
                    {
                        entityCount++;
                        Entity ent = (Entity)tr.GetObject(entId, OpenMode.ForRead);
                        if (ent is AttributeDefinition)
                            attrDefCount++;
                    }

                    ed.WriteMessage(
                        $"\n  {btr.Name}: {entityCount} entities, {attrDefCount} attributes");
                }

                tr.Commit();
            }
        }
    }
}
```

### Inserting a Block Reference

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

namespace AcadPlugin
{
    public class BlockInsertion
    {
        [CommandMethod("INSERTBLOCK")]
        public void InsertBlockReference()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            string blockName = "MY_BLOCK";

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(
                    db.BlockTableId, OpenMode.ForRead);

                // Verify the block definition exists
                if (!bt.Has(blockName))
                {
                    doc.Editor.WriteMessage($"\nBlock '{blockName}' not found.");
                    tr.Commit();
                    return;
                }

                ObjectId btrId = bt[blockName];

                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(
                    bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

                // Create the block reference
                BlockReference br = new BlockReference(
                    new Point3d(100, 200, 0),  // Insertion point
                    btrId);                     // Block definition ID

                br.ScaleFactors = new Scale3d(1.0, 1.0, 1.0);
                br.Rotation = 0.0; // Radians
                br.Layer = "0";

                ms.AppendEntity(br);
                tr.AddNewlyCreatedDBObject(br, true);

                // If the block has attributes, create AttributeReferences
                BlockTableRecord btr = (BlockTableRecord)tr.GetObject(
                    btrId, OpenMode.ForRead);

                if (btr.HasAttributeDefinitions)
                {
                    foreach (ObjectId entId in btr)
                    {
                        Entity ent = (Entity)tr.GetObject(entId, OpenMode.ForRead);
                        if (ent is AttributeDefinition attDef && !attDef.Constant)
                        {
                            AttributeReference attRef = new AttributeReference();
                            attRef.SetAttributeFromBlock(attDef, br.BlockTransform);
                            attRef.TextString = attDef.TextString; // Default value

                            br.AttributeCollection.AppendAttribute(attRef);
                            tr.AddNewlyCreatedDBObject(attRef, true);
                        }
                    }
                }

                tr.Commit();
            }
        }
    }
}
```

### Reading and Writing Attributes

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;

namespace AcadPlugin
{
    public class AttributeReadWrite
    {
        [CommandMethod("READATTRS")]
        public void ReadAttributesFromSelectedBlock()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;

            // Prompt user to select a block reference
            PromptEntityOptions opts = new PromptEntityOptions(
                "\nSelect a block reference: ");
            opts.SetRejectMessage("\nThat is not a block reference.");
            opts.AddAllowedClass(typeof(BlockReference), true);

            PromptEntityResult result = ed.GetEntity(opts);
            if (result.Status != PromptStatus.OK)
                return;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockReference br = (BlockReference)tr.GetObject(
                    result.ObjectId, OpenMode.ForRead);

                ed.WriteMessage($"\nBlock: {br.Name}");
                ed.WriteMessage($"\nPosition: {br.Position}");

                foreach (ObjectId attId in br.AttributeCollection)
                {
                    AttributeReference attRef = (AttributeReference)tr.GetObject(
                        attId, OpenMode.ForRead);

                    ed.WriteMessage($"\n  {attRef.Tag} = {attRef.TextString}");
                }

                tr.Commit();
            }
        }

        [CommandMethod("WRITEATTR")]
        public void WriteAttributeOnSelectedBlock()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;

            PromptEntityOptions opts = new PromptEntityOptions(
                "\nSelect a block reference: ");
            opts.SetRejectMessage("\nThat is not a block reference.");
            opts.AddAllowedClass(typeof(BlockReference), true);

            PromptEntityResult selResult = ed.GetEntity(opts);
            if (selResult.Status != PromptStatus.OK)
                return;

            PromptStringOptions tagOpts = new PromptStringOptions(
                "\nAttribute tag to write: ");
            tagOpts.AllowSpaces = false;
            PromptResult tagResult = ed.GetString(tagOpts);
            if (tagResult.Status != PromptStatus.OK)
                return;

            PromptStringOptions valOpts = new PromptStringOptions(
                "\nNew value: ");
            valOpts.AllowSpaces = true;
            PromptResult valResult = ed.GetString(valOpts);
            if (valResult.Status != PromptStatus.OK)
                return;

            string targetTag = tagResult.StringResult.ToUpperInvariant();

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockReference br = (BlockReference)tr.GetObject(
                    selResult.ObjectId, OpenMode.ForRead);

                bool found = false;
                foreach (ObjectId attId in br.AttributeCollection)
                {
                    AttributeReference attRef = (AttributeReference)tr.GetObject(
                        attId, OpenMode.ForRead);

                    if (attRef.Tag.ToUpperInvariant() == targetTag)
                    {
                        attRef.UpgradeOpen();
                        attRef.TextString = valResult.StringResult;
                        found = true;
                        break;
                    }
                }

                if (!found)
                    ed.WriteMessage($"\nAttribute '{targetTag}' not found.");
                else
                    ed.WriteMessage($"\nUpdated {targetTag}.");

                tr.Commit();
            }
        }
    }
}
```

### Nested Block Traversal
Blocks can contain other block references. To walk the full hierarchy, recurse into each `BlockReference` found inside a `BlockTableRecord`.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Runtime;

namespace AcadPlugin
{
    public class NestedBlocks
    {
        [CommandMethod("NESTWALK")]
        public void WalkNestedBlocks()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(
                    db.BlockTableId, OpenMode.ForRead);
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(
                    bt[BlockTableRecord.ModelSpace], OpenMode.ForRead);

                foreach (ObjectId id in ms)
                {
                    Entity ent = (Entity)tr.GetObject(id, OpenMode.ForRead);
                    if (ent is BlockReference br)
                    {
                        WalkBlock(tr, br, ed, 0);
                    }
                }

                tr.Commit();
            }
        }

        private void WalkBlock(Transaction tr, BlockReference br, Editor ed, int depth)
        {
            string indent = new string(' ', depth * 2);
            ed.WriteMessage($"\n{indent}Block: {br.Name} at {br.Position}");

            // Open the block definition to see what is inside
            BlockTableRecord btr = (BlockTableRecord)tr.GetObject(
                br.BlockTableRecord, OpenMode.ForRead);

            foreach (ObjectId entId in btr)
            {
                Entity ent = (Entity)tr.GetObject(entId, OpenMode.ForRead);

                if (ent is BlockReference nestedBr)
                {
                    // Recurse into nested block reference
                    WalkBlock(tr, nestedBr, ed, depth + 1);
                }
                else
                {
                    ed.WriteMessage(
                        $"\n{indent}  {ent.GetType().Name} ({ent.Layer})");
                }
            }
        }
    }
}
```

### Dynamic Blocks and Visibility States
Dynamic blocks use anonymous block table records (names starting with `*U`). The `BlockReference.DynamicBlockTableRecord` property gives you the original (named) definition. Visibility states are accessed through `DynamicBlockReferenceProperty`.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;

namespace AcadPlugin
{
    public class DynamicBlocks
    {
        [CommandMethod("DYNINFO")]
        public void ReadDynamicBlockProperties()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;

            PromptEntityOptions opts = new PromptEntityOptions(
                "\nSelect a dynamic block: ");
            opts.SetRejectMessage("\nNot a block reference.");
            opts.AddAllowedClass(typeof(BlockReference), true);

            PromptEntityResult result = ed.GetEntity(opts);
            if (result.Status != PromptStatus.OK) return;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockReference br = (BlockReference)tr.GetObject(
                    result.ObjectId, OpenMode.ForRead);

                // IsDynamicBlock checks if this reference is from a dynamic definition
                if (!br.IsDynamicBlock)
                {
                    ed.WriteMessage("\nNot a dynamic block.");
                    tr.Commit();
                    return;
                }

                // Get the real block name (not the anonymous *U name)
                BlockTableRecord dynBtr = (BlockTableRecord)tr.GetObject(
                    br.DynamicBlockTableRecord, OpenMode.ForRead);
                ed.WriteMessage($"\nDynamic block: {dynBtr.Name}");

                // Read dynamic properties (visibility states, distances, etc.)
                DynamicBlockReferencePropertyCollection props =
                    br.DynamicBlockReferencePropertyCollection;

                foreach (DynamicBlockReferenceProperty prop in props)
                {
                    ed.WriteMessage(
                        $"\n  {prop.PropertyName} = {prop.Value} ({prop.PropertyTypeCode})");
                }

                tr.Commit();
            }
        }

        [CommandMethod("SETVIS")]
        public void SetVisibilityState()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;

            PromptEntityOptions opts = new PromptEntityOptions(
                "\nSelect a dynamic block: ");
            opts.AddAllowedClass(typeof(BlockReference), true);
            PromptEntityResult selResult = ed.GetEntity(opts);
            if (selResult.Status != PromptStatus.OK) return;

            PromptStringOptions strOpts = new PromptStringOptions(
                "\nVisibility state name: ");
            PromptResult strResult = ed.GetString(strOpts);
            if (strResult.Status != PromptStatus.OK) return;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockReference br = (BlockReference)tr.GetObject(
                    selResult.ObjectId, OpenMode.ForWrite);

                foreach (DynamicBlockReferenceProperty prop in
                    br.DynamicBlockReferencePropertyCollection)
                {
                    if (prop.PropertyName == "Visibility" ||
                        prop.PropertyName == "Visibility1")
                    {
                        prop.Value = strResult.StringResult;
                        ed.WriteMessage(
                            $"\nSet visibility to: {strResult.StringResult}");
                        break;
                    }
                }

                tr.Commit();
            }
        }
    }
}
```

### Importing Block Definitions from External DWG
Use `Database.Insert` to import a block definition from an external file into the current drawing.

```csharp
using System.IO;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Runtime;

namespace AcadPlugin
{
    public class BlockImport
    {
        [CommandMethod("IMPORTBLOCK")]
        public void ImportBlockFromFile()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            string sourcePath = @"C:\Blocks\equipment.dwg";

            if (!File.Exists(sourcePath))
            {
                doc.Editor.WriteMessage($"\nFile not found: {sourcePath}");
                return;
            }

            string blockName = "PUMP_SYMBOL";

            using (Database sourceDb = new Database(false, true))
            {
                sourceDb.ReadDwgFile(sourcePath, FileOpenMode.OpenForReadAndAllShare, true, "");

                // Insert imports the source model space as a named block definition
                // into the target database.
                ObjectId newBtrId = db.Insert(
                    blockName,      // Name for the new block definition
                    sourceDb,       // Source database
                    false);         // false = do not preserve source database

                if (newBtrId.IsNull)
                {
                    doc.Editor.WriteMessage("\nFailed to import block.");
                    return;
                }

                doc.Editor.WriteMessage(
                    $"\nImported '{blockName}' from {sourcePath}");
            }
        }
    }
}
```

## Common Mistakes

### Confusing BlockTableRecord ID and DynamicBlockTableRecord
For dynamic blocks, `br.BlockTableRecord` returns the anonymous `*U` record. Use `br.DynamicBlockTableRecord` to get the original named definition. Comparing `br.Name` with the expected block name may fail for dynamic blocks because `Name` returns the anonymous name.

### Forgetting to Create AttributeReferences After Inserting
Inserting a `BlockReference` whose definition has `AttributeDefinition` objects does not automatically create `AttributeReference` instances on the reference. You must iterate the definition's entities, find each `AttributeDefinition`, create a matching `AttributeReference`, and append it to the block reference's `AttributeCollection`.

### Not Calling SetAttributeFromBlock
`SetAttributeFromBlock` positions and transforms the attribute reference to match the block reference's insertion point, scale, and rotation. Without it, attributes appear at the origin with no transformation applied.

### Modifying Block Definitions Instead of References
Changing geometry in a `BlockTableRecord` affects every insertion of that block in the entire drawing. To change a single insertion's appearance, modify the `BlockReference` properties (position, scale, rotation, attribute values) or use dynamic block properties.

## Version Notes
- **AutoCAD 2025 (.NET 8.0):** All block APIs shown here are current. `DynamicBlockReferencePropertyCollection` remains the way to access dynamic properties.
- **AutoCAD 2026 (.NET 8.0):** No breaking changes to block or attribute APIs.
- **AutoCAD 2026 (.NET 8.0):** Same APIs under `net8.0-windows` TFM. Block import via `Database.Insert` is unchanged.
