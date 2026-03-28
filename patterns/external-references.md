# External References
> Xref attach, detach, reload, bind, XrefGraph traversal, and event notifications.

## When To Use
Use the Xref API when your plugin needs to manage external references -- attaching floor plans to sheet layouts, reloading updated survey files, binding references for distribution, or walking the xref dependency tree for auditing.

## Core Patterns

### Attach an Xref

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

[assembly: CommandClass(typeof(MyPlugin.XrefCommands))]

namespace MyPlugin
{
    public class XrefCommands
    {
        [CommandMethod("ATTACHXREF")]
        public void AttachXref()
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            var db = doc.Database;
            var ed = doc.Editor;

            string xrefPath = @"C:\Projects\FloorPlan.dwg";

            using (var tr = db.TransactionManager.StartTransaction())
            {
                // AttachXref returns the new BlockTableRecord ObjectId
                ObjectId xrefId = db.AttachXref(xrefPath, "FloorPlan");

                if (xrefId.IsNull)
                {
                    ed.WriteMessage("\nFailed to attach xref.\n");
                    return;
                }

                // Insert a reference of the xref into model space
                var bt = tr.GetObject(db.BlockTableId, OpenMode.ForRead)
                    as BlockTable;
                var ms = tr.GetObject(
                    bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite)
                    as BlockTableRecord;

                var xrefRef = new BlockReference(
                    Point3d.Origin, xrefId);
                ms.AppendEntity(xrefRef);
                tr.AddNewlyCreatedDBObject(xrefRef, true);

                tr.Commit();
            }

            ed.WriteMessage("\nXref attached successfully.\n");
        }

        [CommandMethod("OVERLAYXREF")]
        public void OverlayXref()
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            var db = doc.Database;
            var ed = doc.Editor;

            string xrefPath = @"C:\Projects\SiteGrade.dwg";

            using (var tr = db.TransactionManager.StartTransaction())
            {
                // OverlayXref: does not propagate through nested hosts
                ObjectId xrefId = db.OverlayXref(xrefPath, "SiteGrade");

                if (xrefId.IsNull)
                {
                    ed.WriteMessage("\nFailed to overlay xref.\n");
                    return;
                }

                var bt = tr.GetObject(db.BlockTableId, OpenMode.ForRead)
                    as BlockTable;
                var ms = tr.GetObject(
                    bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite)
                    as BlockTableRecord;

                var xrefRef = new BlockReference(Point3d.Origin, xrefId);
                ms.AppendEntity(xrefRef);
                tr.AddNewlyCreatedDBObject(xrefRef, true);

                tr.Commit();
            }

            ed.WriteMessage("\nXref overlaid successfully.\n");
        }
    }
}
```

### Detach, Reload, and Unload

```csharp
[CommandMethod("MANAGEXREF")]
public void ManageXref()
{
    var doc = Application.DocumentManager.MdiActiveDocument;
    var db = doc.Database;
    var ed = doc.Editor;

    using (var tr = db.TransactionManager.StartTransaction())
    {
        var bt = tr.GetObject(db.BlockTableId, OpenMode.ForRead)
            as BlockTable;

        foreach (ObjectId btrId in bt)
        {
            var btr = tr.GetObject(btrId, OpenMode.ForRead)
                as BlockTableRecord;

            if (!btr.IsFromExternalReference)
                continue;

            ed.WriteMessage(
                $"\nXref: {btr.Name}, Path: {btr.PathName}");

            // Reload a specific xref
            if (btr.Name == "FloorPlan")
            {
                db.ReloadXrefs(new ObjectIdCollection(
                    new[] { btrId }));
                ed.WriteMessage("\n  -> Reloaded.");
            }

            // Unload (keeps definition, removes graphics)
            if (btr.Name == "OldSurvey")
            {
                db.UnloadXrefs(new ObjectIdCollection(
                    new[] { btrId }));
                ed.WriteMessage("\n  -> Unloaded.");
            }
        }

        // Detach removes the xref definition entirely
        // db.DetachXref(xrefBtrId);

        tr.Commit();
    }
}
```

### Bind Xrefs for Distribution

Binding converts an xref into a local block. `XrefBlockDefinition.Bind()` uses the standard bind mode (prefixes names with `blockname$0$`), while insert mode merges names without prefixes.

```csharp
[CommandMethod("BINDALLXREFS")]
public void BindAllXrefs()
{
    var doc = Application.DocumentManager.MdiActiveDocument;
    var db = doc.Database;
    var ed = doc.Editor;

    using (var tr = db.TransactionManager.StartTransaction())
    {
        var bt = tr.GetObject(db.BlockTableId, OpenMode.ForRead)
            as BlockTable;

        var xrefIds = new ObjectIdCollection();
        foreach (ObjectId btrId in bt)
        {
            var btr = tr.GetObject(btrId, OpenMode.ForRead)
                as BlockTableRecord;
            if (btr.IsFromExternalReference)
            {
                xrefIds.Add(btrId);
            }
        }

        if (xrefIds.Count > 0)
        {
            // true = insertBind (merge names without prefix)
            // false = standard bind (prefix with blockname$0$)
            db.BindXrefs(xrefIds, false);
            ed.WriteMessage(
                $"\nBound {xrefIds.Count} xref(s).\n");
        }
        else
        {
            ed.WriteMessage("\nNo xrefs to bind.\n");
        }

        tr.Commit();
    }
}
```

### XrefGraph Traversal

Walk the xref dependency tree to discover nested references, detect circular references, or audit the full xref structure.

```csharp
[CommandMethod("XREFAUDIT")]
public void AuditXrefTree()
{
    var doc = Application.DocumentManager.MdiActiveDocument;
    var db = doc.Database;
    var ed = doc.Editor;

    using (var tr = db.TransactionManager.StartTransaction())
    {
        var xrefGraph = db.GetHostDwgXrefGraph(true);

        ed.WriteMessage($"\nXref tree ({xrefGraph.NumNodes} nodes):");

        for (int i = 0; i < xrefGraph.NumNodes; i++)
        {
            var node = xrefGraph.GetXrefNode(i);
            string status = node.XrefStatus.ToString();
            string indent = i == 0 ? "" : "  ";

            ed.WriteMessage(
                $"\n{indent}[{i}] {node.Name} " +
                $"(Status: {status}, " +
                $"Nested: {node.IsNested})");

            // List what this node depends on
            for (int j = 0; j < node.NumOut; j++)
            {
                var child = node.Out(j) as XrefGraphNode;
                if (child != null)
                {
                    ed.WriteMessage(
                        $"\n    -> depends on: {child.Name}");
                }
            }
        }

        tr.Commit();
    }
}
```

### Xref Event Notifications

```csharp
public class XrefEventHandler : IExtensionApplication
{
    public void Initialize()
    {
        var db = HostApplicationServices.WorkingDatabase;
        db.XrefSubCommandAborted += OnXrefSubCommandAborted;

        Application.DocumentManager.DocumentLockModeChanged +=
            OnDocLockChanged;
    }

    public void Terminate()
    {
        var db = HostApplicationServices.WorkingDatabase;
        db.XrefSubCommandAborted -= OnXrefSubCommandAborted;
    }

    private void OnXrefSubCommandAborted(
        object sender, EventArgs e)
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        doc?.Editor.WriteMessage(
            "\nXref operation was aborted.\n");
    }

    private void OnDocLockChanged(
        object sender, DocumentLockModeChangedEventArgs e)
    {
        // Detect xref reload via command names
        if (e.GlobalCommandName.ToUpper() == "XREF")
        {
            // Xref dialog or command is active
        }
    }
}
```

## Common Mistakes

1. **Forgetting the BlockReference** -- `AttachXref` and `OverlayXref` only create the block table record definition. You must also insert a `BlockReference` into model space or paper space, or the xref exists in the database but is invisible.

2. **Overlay vs Attachment confusion** -- Attachments propagate through nesting (if Drawing A overlays B, and B attaches C, Drawing A sees C). Overlays do not propagate. Use overlay for background context that should not leak into other drawings.

3. **Path resolution** -- Xref paths can be absolute or relative. Use `btr.PathName` to get the stored path. For reliable cross-machine operation, consider using relative paths with `HostApplicationServices.FindFile`.

4. **Binding destroys xref-dependent layers** -- After bind, layers named `XrefName|LayerName` become `XrefName$0$LayerName` (standard) or just `LayerName` (insert). Code that references the original layer name will break after bind.

5. **Circular references** -- The `XrefGraph` will report circular dependency via node status. Always check `XrefStatus` before attempting reload or bind on a node.

## Version Notes

- **AutoCAD 2025 (.NET 8.0)**: `Database.AttachXref`, `OverlayXref`, `BindXrefs`, and `GetHostDwgXrefGraph` all stable. XrefGraphNode API unchanged.
- **AutoCAD 2026**: No breaking changes. Same xref management API surface.
