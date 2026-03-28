# Jig and DrawJig
> EntityJig for placing entities with live preview, DrawJig for custom drawing operations, and common placement patterns.

## When To Use
Use jigs when your plugin needs interactive placement with real-time visual feedback -- placing a block at cursor position, dragging a line to a specific length, or drawing a custom shape that follows the mouse. EntityJig works on a single entity; DrawJig handles custom graphics or multi-entity operations.

## Core Patterns

### EntityJig: Place a Circle Interactively

EntityJig requires three overrides: `Sampler()` to acquire input, `Update()` to modify the entity, and the entity passed to the base constructor.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.GraphicsInterface;
using Autodesk.AutoCAD.Runtime;

[assembly: CommandClass(typeof(MyPlugin.JigCommands))]

namespace MyPlugin
{
    public class CirclePlacementJig : EntityJig
    {
        private Point3d _center;
        private double _radius;
        private int _phase; // 0 = pick center, 1 = pick radius

        public CirclePlacementJig(Circle circle)
            : base(circle)
        {
            _center = circle.Center;
            _radius = circle.Radius;
            _phase = 0;
        }

        protected override SamplerStatus Sampler(JigPrompts prompts)
        {
            if (_phase == 0)
            {
                var opts = new JigPromptPointOptions(
                    "\nSpecify center point: ");
                opts.UserInputControls =
                    UserInputControls.Accept3dCoordinates;

                var result = prompts.AcquirePoint(opts);
                if (result.Status != PromptStatus.OK)
                    return SamplerStatus.Cancel;

                if (result.Value.IsEqualTo(_center))
                    return SamplerStatus.NoChange;

                _center = result.Value;
                return SamplerStatus.OK;
            }
            else
            {
                var opts = new JigPromptDistanceOptions(
                    "\nSpecify radius: ");
                opts.BasePoint = _center;
                opts.UseBasePoint = true;

                var result = prompts.AcquireDistance(opts);
                if (result.Status != PromptStatus.OK)
                    return SamplerStatus.Cancel;

                if (System.Math.Abs(result.Value - _radius) < 1e-6)
                    return SamplerStatus.NoChange;

                _radius = result.Value;
                return SamplerStatus.OK;
            }
        }

        protected override bool Update()
        {
            var circle = (Circle)Entity;
            circle.Center = _center;
            if (_phase == 1 && _radius > 0)
                circle.Radius = _radius;
            return true;
        }

        public void SetPhase(int phase)
        {
            _phase = phase;
        }
    }

    public class JigCommands
    {
        [CommandMethod("PLACECIRCLE")]
        public void PlaceCircle()
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            var db = doc.Database;
            var ed = doc.Editor;

            var circle = new Circle(Point3d.Origin, Vector3d.ZAxis, 1.0);
            circle.SetDatabaseDefaults();

            var jig = new CirclePlacementJig(circle);

            // Phase 1: pick center
            var result = ed.Drag(jig);
            if (result.Status != PromptStatus.OK) return;

            // Phase 2: pick radius
            jig.SetPhase(1);
            result = ed.Drag(jig);
            if (result.Status != PromptStatus.OK) return;

            using (var tr = db.TransactionManager.StartTransaction())
            {
                var bt = tr.GetObject(db.BlockTableId, OpenMode.ForRead)
                    as BlockTable;
                var ms = tr.GetObject(
                    bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite)
                    as BlockTableRecord;

                ms.AppendEntity(circle);
                tr.AddNewlyCreatedDBObject(circle, true);
                tr.Commit();
            }
        }
    }
}
```

### EntityJig: Place Block Reference at Cursor

```csharp
public class BlockPlacementJig : EntityJig
{
    private Point3d _position;

    public BlockPlacementJig(BlockReference blockRef)
        : base(blockRef)
    {
        _position = blockRef.Position;
    }

    protected override SamplerStatus Sampler(JigPrompts prompts)
    {
        var opts = new JigPromptPointOptions(
            "\nSpecify insertion point: ");
        opts.UserInputControls =
            UserInputControls.Accept3dCoordinates;

        var result = prompts.AcquirePoint(opts);
        if (result.Status != PromptStatus.OK)
            return SamplerStatus.Cancel;

        if (result.Value.IsEqualTo(_position))
            return SamplerStatus.NoChange;

        _position = result.Value;
        return SamplerStatus.OK;
    }

    protected override bool Update()
    {
        var blockRef = (BlockReference)Entity;
        blockRef.Position = _position;
        return true;
    }
}

// Usage in a command:
// [CommandMethod("PLACEBLOCK")]
// public void PlaceBlock()
// {
//     var doc = Application.DocumentManager.MdiActiveDocument;
//     var db = doc.Database;
//     var ed = doc.Editor;
//
//     using (var tr = db.TransactionManager.StartTransaction())
//     {
//         var bt = tr.GetObject(db.BlockTableId, OpenMode.ForRead)
//             as BlockTable;
//         if (!bt.Has("MyBlock")) return;
//
//         var blockRef = new BlockReference(Point3d.Origin, bt["MyBlock"]);
//         blockRef.SetDatabaseDefaults();
//
//         var jig = new BlockPlacementJig(blockRef);
//         var result = ed.Drag(jig);
//         if (result.Status != PromptStatus.OK) return;
//
//         var ms = tr.GetObject(
//             bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite)
//             as BlockTableRecord;
//         ms.AppendEntity(blockRef);
//         tr.AddNewlyCreatedDBObject(blockRef, true);
//         tr.Commit();
//     }
// }
```

### DrawJig: Custom Graphics During Placement

DrawJig gives you a `WorldDraw` override for rendering arbitrary graphics that do not correspond to a single entity.

```csharp
public class LineLengthJig : DrawJig
{
    private Point3d _startPoint;
    private Point3d _endPoint;
    private bool _hasStart;

    public Point3d StartPoint => _startPoint;
    public Point3d EndPoint => _endPoint;

    public LineLengthJig()
    {
        _hasStart = false;
    }

    public void SetStartPoint(Point3d start)
    {
        _startPoint = start;
        _hasStart = true;
    }

    protected override SamplerStatus Sampler(JigPrompts prompts)
    {
        if (!_hasStart)
        {
            var opts = new JigPromptPointOptions(
                "\nSpecify start point: ");
            var result = prompts.AcquirePoint(opts);
            if (result.Status != PromptStatus.OK)
                return SamplerStatus.Cancel;

            _startPoint = result.Value;
            _hasStart = true;
            return SamplerStatus.OK;
        }
        else
        {
            var opts = new JigPromptPointOptions(
                "\nSpecify end point: ");
            opts.BasePoint = _startPoint;
            opts.UseBasePoint = true;

            var result = prompts.AcquirePoint(opts);
            if (result.Status != PromptStatus.OK)
                return SamplerStatus.Cancel;

            if (result.Value.IsEqualTo(_endPoint))
                return SamplerStatus.NoChange;

            _endPoint = result.Value;
            return SamplerStatus.OK;
        }
    }

    protected override bool WorldDraw(WorldDraw draw)
    {
        if (!_hasStart) return true;

        // Draw the line
        draw.Geometry.WorldLine(
            _startPoint, _endPoint);

        // Draw length text at midpoint
        double length = _startPoint.DistanceTo(_endPoint);
        var midPt = new Point3d(
            (_startPoint.X + _endPoint.X) / 2,
            (_startPoint.Y + _endPoint.Y) / 2,
            0);

        draw.Geometry.Text(
            midPt,
            Vector3d.ZAxis,
            Vector3d.XAxis,
            0.5,        // text height
            1.0,        // width factor
            0,          // oblique angle
            $"{length:F2}");

        return true;
    }
}
```

## Common Mistakes

1. **Returning SamplerStatus.OK when nothing changed** -- If the cursor has not moved, you must return `SamplerStatus.NoChange`. Returning OK causes flicker because AutoCAD re-renders the jig graphics every frame.

2. **Modifying entity outside Update()** -- All entity modifications during a jig must happen inside `Update()`. Changing the entity in `Sampler()` can cause display corruption.

3. **Forgetting SetDatabaseDefaults** -- Call `entity.SetDatabaseDefaults()` before passing an entity to the jig constructor. Without it, the entity may have null layer/linetype references that cause crashes during display.

4. **Not adding entity to database after jig** -- The jig only provides visual feedback. After `ed.Drag()` returns OK, you must still open a transaction, append the entity to model space, and call `AddNewlyCreatedDBObject`.

5. **DrawJig WorldDraw performance** -- `WorldDraw` is called on every mouse move. Keep it fast -- avoid creating new objects, querying the database, or performing complex calculations inside WorldDraw.

## Version Notes

- **AutoCAD 2025 (.NET 8.0)**: EntityJig and DrawJig are in `Autodesk.AutoCAD.EditorInput`. WorldDraw is in `Autodesk.AutoCAD.GraphicsInterface`. No changes from prior versions.
- **AutoCAD 2026**: Same jig API. No breaking changes.
