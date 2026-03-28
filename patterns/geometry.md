# Geometry and Transformations
> Work with points, vectors, matrices, coordinate systems, and geometric comparisons in AutoCAD .NET plugins.

## When To Use

Use these patterns whenever you compute positions, directions, distances, or transformations on drawing entities. Geometry code underpins nearly every CAD operation: placing entities, measuring distances, rotating objects, mirroring across axes, and converting between coordinate systems.

## Core Patterns

### Point3d and Point2d Basics

Points are immutable structs. Arithmetic operations return new instances.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

namespace AcadGeometryDemo
{
    public class PointCommands
    {
        [CommandMethod("POINTMATH")]
        public void PointMathDemo()
        {
            Editor ed = Application.DocumentManager.MdiActiveDocument.Editor;

            Point3d a = new Point3d(10, 20, 0);
            Point3d b = new Point3d(40, 60, 0);

            // Distance between two points
            double dist = a.DistanceTo(b);
            ed.WriteMessage($"\nDistance A to B: {dist:F4}");

            // Midpoint: use GetVectorTo and scale
            Point3d mid = a + (a.GetVectorTo(b) * 0.5);
            ed.WriteMessage($"\nMidpoint: ({mid.X:F2}, {mid.Y:F2})");

            // Subtract points to get a vector
            Vector3d direction = b - a;
            ed.WriteMessage($"\nDirection vector: ({direction.X:F2}, {direction.Y:F2})");

            // Add a vector to a point
            Vector3d offset = new Vector3d(5, 0, 0);
            Point3d shifted = a + offset;
            ed.WriteMessage($"\nA shifted +5 in X: ({shifted.X:F2}, {shifted.Y:F2})");

            // 2D point (for polyline vertices, UCS operations)
            Point2d p2d = new Point2d(10, 20);
            Point2d q2d = new Point2d(30, 40);
            double dist2d = p2d.GetDistanceTo(q2d);
            ed.WriteMessage($"\n2D distance: {dist2d:F4}");
        }
    }
}
```

### Vector3d Operations

Vectors represent direction and magnitude. Critical for computing normals, angles, offsets, and orientations.

```csharp
using System;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

namespace AcadGeometryDemo
{
    public class VectorCommands
    {
        [CommandMethod("VECTOROPS")]
        public void VectorOperationsDemo()
        {
            Editor ed = Application.DocumentManager.MdiActiveDocument.Editor;

            Vector3d v1 = new Vector3d(3, 4, 0);

            // Length (magnitude)
            double len = v1.Length;
            ed.WriteMessage($"\nLength of (3,4,0): {len:F4}"); // 5.0

            // Unit vector (normalize)
            Vector3d unit = v1.GetNormal();
            ed.WriteMessage(
                $"\nUnit: ({unit.X:F4}, {unit.Y:F4}), length={unit.Length:F4}");

            // Scale a vector
            Vector3d scaled = v1 * 2.5;
            ed.WriteMessage($"\nScaled: ({scaled.X:F2}, {scaled.Y:F2})");

            // Dot product: scalar projection, angle test
            Vector3d v2 = new Vector3d(1, 0, 0);
            double dot = v1.DotProduct(v2);
            ed.WriteMessage($"\nDot product v1 . X-axis: {dot:F4}"); // 3.0

            // Angle between vectors
            double angleRad = v1.GetAngleTo(v2);
            double angleDeg = angleRad * 180.0 / Math.PI;
            ed.WriteMessage($"\nAngle to X-axis: {angleDeg:F2} degrees");

            // Cross product: perpendicular vector (useful for normals)
            Vector3d v3 = new Vector3d(1, 0, 0);
            Vector3d v4 = new Vector3d(0, 1, 0);
            Vector3d cross = v3.CrossProduct(v4);
            ed.WriteMessage(
                $"\nX cross Y: ({cross.X:F0}, {cross.Y:F0}, {cross.Z:F0})"); // (0,0,1)

            // Perpendicular in 2D (rotate 90 degrees around Z)
            Vector3d perp = v1.RotateBy(Math.PI / 2, Vector3d.ZAxis);
            ed.WriteMessage($"\nPerp to v1: ({perp.X:F2}, {perp.Y:F2})");

            // Negate
            Vector3d neg = -v1;
            ed.WriteMessage($"\nNegated: ({neg.X:F2}, {neg.Y:F2})");
        }
    }
}
```

### Matrix3d Transformations

Matrices encode rotation, translation, scaling, and mirroring as a single operation. Apply with `Entity.TransformBy()` or `Point3d.TransformBy()`.

```csharp
using System;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

namespace AcadGeometryDemo
{
    public class TransformCommands
    {
        [CommandMethod("TRANSFORMDEMO")]
        public void TransformDemo()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;

            // Select an entity to transform
            PromptEntityResult per = ed.GetEntity(
                new PromptEntityOptions("\nSelect entity to transform: "));
            if (per.Status != PromptStatus.OK) return;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                Entity ent = tr.GetObject(per.ObjectId, OpenMode.ForWrite) as Entity;
                if (ent == null) { tr.Commit(); return; }

                // --- Translation: move 50 units in X, 25 in Y ---
                Matrix3d translateMat = Matrix3d.Displacement(
                    new Vector3d(50, 25, 0));

                // --- Rotation: 45 degrees around a base point ---
                Point3d basePoint = new Point3d(0, 0, 0);
                double angle = 45.0 * Math.PI / 180.0;
                Matrix3d rotateMat = Matrix3d.Rotation(
                    angle, Vector3d.ZAxis, basePoint);

                // --- Scaling: 2x from a base point ---
                Matrix3d scaleMat = Matrix3d.Scaling(2.0, basePoint);

                // --- Mirroring: across the X-axis (Y=0 line) ---
                Point3d mirrorPt1 = new Point3d(0, 0, 0);
                Point3d mirrorPt2 = new Point3d(1, 0, 0);
                Line3d mirrorLine = new Line3d(mirrorPt1, mirrorPt2);
                Matrix3d mirrorMat = Matrix3d.Mirroring(mirrorLine);

                // Compose: apply translation then rotation (multiply order matters)
                // The rightmost matrix is applied first
                Matrix3d combined = rotateMat * translateMat;

                // Apply the transformation
                ent.TransformBy(combined);

                tr.Commit();
            }

            ed.WriteMessage("\nTransformation applied.");
        }

        [CommandMethod("ROTATEPOINT")]
        public void RotatePointAroundCenter()
        {
            Editor ed = Application.DocumentManager.MdiActiveDocument.Editor;

            // Rotate a point 90 degrees around another point
            Point3d center = new Point3d(50, 50, 0);
            Point3d original = new Point3d(100, 50, 0);
            double angle = Math.PI / 2; // 90 degrees

            Matrix3d mat = Matrix3d.Rotation(angle, Vector3d.ZAxis, center);
            Point3d rotated = original.TransformBy(mat);

            ed.WriteMessage(
                $"\nOriginal: ({original.X:F2}, {original.Y:F2})");
            ed.WriteMessage(
                $"\nRotated 90 around ({center.X:F2},{center.Y:F2}): " +
                $"({rotated.X:F2}, {rotated.Y:F2})");
            // Expected: (50, 100) -- point moved from 3-o'clock to 12-o'clock
        }
    }
}
```

### Coordinate System Conversions (WCS / UCS / DCS)

AutoCAD has three coordinate systems: World (WCS), User (UCS), and Display (DCS). Entity geometry is stored in WCS. User input and display are in UCS. You must convert between them.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

namespace AcadGeometryDemo
{
    public class CoordinateCommands
    {
        [CommandMethod("COORDCONVERT")]
        public void CoordinateConversion()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;

            // Get the UCS-to-WCS transformation matrix
            Matrix3d ucsToWcs = ed.CurrentUserCoordinateSystem;
            Matrix3d wcsToUcs = ucsToWcs.Inverse();

            // Prompt for a point -- AutoCAD returns the point in UCS
            PromptPointResult ppr = ed.GetPoint(
                new PromptPointOptions("\nPick a point: "));
            if (ppr.Status != PromptStatus.OK) return;

            Point3d ucsPoint = ppr.Value;

            // Convert UCS point to WCS for entity creation
            Point3d wcsPoint = ucsPoint.TransformBy(ucsToWcs);

            ed.WriteMessage(
                $"\nUCS point: ({ucsPoint.X:F4}, {ucsPoint.Y:F4}, {ucsPoint.Z:F4})");
            ed.WriteMessage(
                $"\nWCS point: ({wcsPoint.X:F4}, {wcsPoint.Y:F4}, {wcsPoint.Z:F4})");

            // When reading entity geometry (stored in WCS) and displaying to user,
            // convert WCS to UCS:
            Point3d someEntityPoint = new Point3d(100, 200, 0); // WCS
            Point3d displayPoint = someEntityPoint.TransformBy(wcsToUcs);
            ed.WriteMessage(
                $"\nEntity WCS ({someEntityPoint.X:F0},{someEntityPoint.Y:F0}) " +
                $"= UCS ({displayPoint.X:F4},{displayPoint.Y:F4})");
        }

        /// <summary>
        /// Coordinate system identifiers for Editor.PointToWorld / PointToUcs
        /// (alternative conversion approach).
        /// </summary>
        [CommandMethod("DCSCONVERT")]
        public void DisplayCoordinateConversion()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;

            // DCS (Display Coordinate System) is what you see on screen.
            // Needed when positioning viewport-dependent objects or
            // computing screen-space distances.

            // CoordinateSystem3d from the current viewport:
            ViewTableRecord view = ed.GetCurrentView();
            Point3d viewCenter = new Point3d(
                view.CenterPoint.X, view.CenterPoint.Y, 0);
            double viewHeight = view.Height;
            double viewWidth = view.Width;

            ed.WriteMessage(
                $"\nView center: ({viewCenter.X:F2}, {viewCenter.Y:F2})");
            ed.WriteMessage(
                $"\nView size: {viewWidth:F2} x {viewHeight:F2}");

            view.Dispose();
        }
    }
}
```

### Tolerance Class for Geometric Comparisons

Floating-point arithmetic means geometric values are never exactly equal. AutoCAD provides the `Tolerance` class for safe comparisons.

```csharp
using System;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

namespace AcadGeometryDemo
{
    public class ToleranceCommands
    {
        [CommandMethod("TOLERANCEDEMO")]
        public void ToleranceDemo()
        {
            Editor ed = Application.DocumentManager.MdiActiveDocument.Editor;

            Point3d p1 = new Point3d(10.0, 20.0, 0.0);
            Point3d p2 = new Point3d(10.0000001, 20.0000002, 0.0);

            // WRONG: never compare points with ==
            // p1 == p2 returns false even though they are effectively the same

            // RIGHT: use Tolerance for comparison
            Tolerance tol = new Tolerance(1e-6, 1e-6);
            // First arg: equal-point tolerance
            // Second arg: equal-vector tolerance

            bool areEqual = p1.IsEqualTo(p2, tol);
            ed.WriteMessage($"\nPoints equal within 1e-6? {areEqual}"); // true

            // Global tolerance (AutoCAD default)
            Tolerance globalTol = Tolerance.Global;
            ed.WriteMessage(
                $"\nGlobal EqualPoint: {globalTol.EqualPoint}");
            ed.WriteMessage(
                $"\nGlobal EqualVector: {globalTol.EqualVector}");

            // Custom tight tolerance for precision work
            Tolerance tightTol = new Tolerance(1e-10, 1e-10);
            bool tightEqual = p1.IsEqualTo(p2, tightTol);
            ed.WriteMessage(
                $"\nPoints equal within 1e-10? {tightEqual}"); // false

            // Vector comparison with tolerance
            Vector3d v1 = new Vector3d(1.0, 0.0, 0.0);
            Vector3d v2 = new Vector3d(1.0 + 1e-8, 0.0, 0.0);
            bool vecEqual = v1.IsEqualTo(v2, tol);
            ed.WriteMessage($"\nVectors equal within 1e-6? {vecEqual}"); // true

            // Distance-based check (often more intuitive)
            double distance = p1.DistanceTo(p2);
            double threshold = 0.001; // 0.001 drawing units
            bool closeEnough = distance < threshold;
            ed.WriteMessage(
                $"\nDistance: {distance:E3}, within 0.001? {closeEnough}");
        }

        /// <summary>
        /// Check if a point lies on a line segment within tolerance.
        /// </summary>
        public static bool IsPointOnSegment(
            Point3d testPt, Point3d segStart, Point3d segEnd, double tolerance)
        {
            double segLen = segStart.DistanceTo(segEnd);
            if (segLen < tolerance) return testPt.DistanceTo(segStart) < tolerance;

            double d1 = testPt.DistanceTo(segStart);
            double d2 = testPt.DistanceTo(segEnd);

            // If point is on the segment, d1 + d2 == segLen (within tolerance)
            return Math.Abs((d1 + d2) - segLen) < tolerance;
        }
    }
}
```

### Common Compound Transformations

Real-world patterns: rotate an entity around its own center, mirror across an arbitrary line, scale from a base point that is not the origin.

```csharp
using System;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

namespace AcadGeometryDemo
{
    public class CompoundTransformCommands
    {
        [CommandMethod("MIRRORACROSS")]
        public void MirrorAcrossArbitraryLine()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;

            PromptEntityResult per = ed.GetEntity(
                new PromptEntityOptions("\nSelect entity to mirror: "));
            if (per.Status != PromptStatus.OK) return;

            PromptPointResult pp1 = ed.GetPoint(
                new PromptPointOptions("\nFirst point of mirror line: "));
            if (pp1.Status != PromptStatus.OK) return;

            PromptPointResult pp2 = ed.GetPoint(
                new PromptPointOptions("\nSecond point of mirror line: "));
            if (pp2.Status != PromptStatus.OK) return;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                Entity original = tr.GetObject(
                    per.ObjectId, OpenMode.ForRead) as Entity;

                // Clone and mirror (keeps original)
                Entity mirrored = original.Clone() as Entity;

                Line3d mirrorAxis = new Line3d(pp1.Value, pp2.Value);
                Matrix3d mirrorMat = Matrix3d.Mirroring(mirrorAxis);
                mirrored.TransformBy(mirrorMat);

                BlockTableRecord btr = tr.GetObject(
                    db.CurrentSpaceId, OpenMode.ForWrite) as BlockTableRecord;
                btr.AppendEntity(mirrored);
                tr.AddNewlyCreatedDBObject(mirrored, true);

                tr.Commit();
            }

            ed.WriteMessage("\nEntity mirrored.");
        }

        [CommandMethod("SCALEENTITY")]
        public void ScaleFromBasePoint()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;

            PromptEntityResult per = ed.GetEntity(
                new PromptEntityOptions("\nSelect entity to scale: "));
            if (per.Status != PromptStatus.OK) return;

            PromptPointResult ppr = ed.GetPoint(
                new PromptPointOptions("\nBase point for scaling: "));
            if (ppr.Status != PromptStatus.OK) return;

            PromptDoubleResult pdr = ed.GetDouble(
                new PromptDoubleOptions("\nScale factor: "));
            if (pdr.Status != PromptStatus.OK) return;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                Entity ent = tr.GetObject(
                    per.ObjectId, OpenMode.ForWrite) as Entity;

                // Scale around the user-specified base point
                Matrix3d scaleMat = Matrix3d.Scaling(
                    pdr.Value, ppr.Value);
                ent.TransformBy(scaleMat);

                tr.Commit();
            }

            ed.WriteMessage($"\nScaled by factor {pdr.Value:F2}.");
        }
    }
}
```

## Common Mistakes

**Comparing doubles with `==`** -- Floating-point arithmetic means `10.0 / 3.0 * 3.0 != 10.0`. Always use `Tolerance` or a distance threshold. This is the most common source of "works sometimes" geometry bugs.

**Wrong matrix multiplication order** -- `Matrix3d` multiplication applies the right matrix first. `rotateMat * translateMat` translates first, then rotates. If you want to rotate first and then translate, use `translateMat * rotateMat`.

**Forgetting Z coordinate** -- `Point3d` requires three components. Omitting Z or using `Point2d` where `Point3d` is expected causes compiler errors. When working in 2D, always pass `0` for Z.

**Modifying Point3d in place** -- Points are immutable structs. `pt.X = 5;` does not compile. Create a new point: `pt = new Point3d(5, pt.Y, pt.Z)`.

**Not converting UCS to WCS before creating entities** -- Entity coordinates are stored in WCS. If the user picks a point (returned in UCS) and you create an entity with that raw value while a rotated UCS is active, the entity appears in the wrong location.

**Using `Vector3d.GetNormal()` on zero-length vectors** -- Normalizing a zero vector throws an exception. Always check `vector.Length > Tolerance.Global.EqualVector` before normalizing.

## Version Notes

- **AutoCAD 2025 (.NET 8.0)**: All geometry types (`Point3d`, `Vector3d`, `Matrix3d`, `Tolerance`) are in `Autodesk.AutoCAD.Geometry`. No changes from 2024.
- **AutoCAD 2026 (.NET 8.0)**: Same geometry API. No breaking changes.
- The `Geometry` namespace has been stable for many versions. `Matrix3d` factory methods (`Rotation`, `Displacement`, `Scaling`, `Mirroring`) are the standard approach and are not expected to change.
