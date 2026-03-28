# Geometry.Curve3d

> Namespace: `Autodesk.AutoCAD.Geometry`  
> AutoCAD 2025 (net8.0)  
> 60 members

### `Curve3d`
> This .NET class wraps the AcGeCurve3d ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `BoundBlock` | Returns the bounding box of the curve. |
| `EndPoint` | Returns the end point of the curve. |
| `HasEndPoint` | Returns true if curve has an endpoint. |
| `HasStartPoint` | Returns true if curve has a start point. |
| `OrthoBoundBlock` | Returns the bounding box of the curve. |
| `StartPoint` | Returns the start point of the curve. |

**Methods:**

| Method | Description |
|--------|-------------|
| `EvaluatePoint(Double)` | Returns the point on the curve that corresponds to the input parameter value. |
| `Explode(Interval)` | Explodes the curve into its individual components. |
| `GetArea(Double, Double)` | This method calls Curve3d.GetArea(Double startParameter, Double endParameter, Tolerance tolerance... |
| `GetArea(Double, Double, Tolerance)` | Returns the area of the interval of the curve defined by startingParameter and endingParameter. |
| `GetBoundBlockOf(Interval)` | Returns the bounding box of the specified sub-interval of the curve. |
| `GetClosestPointTo(Curve3d)` | This method calls Curve3d.GetClosestPointTo(Curve3d curve, Tolerance tolerance) with tolerance se... |
| `GetClosestPointTo(Curve3d, Tolerance)` | Finds the closest points between this curve and the input curve. |
| `GetClosestPointTo(Point3d)` | This method calls Curve3d.GetClosestPointTo(Point3d curve, Tolerance tolerance) with tolerance se... |
| `GetClosestPointTo(Point3d, Tolerance)` | Finds the closest point on this curve to the input point. |
| `GetDistanceTo(Curve3d)` | This method calls Curve3d.GetDistanceTo(Curve3d curve, Tolerance tolerance) with tolerance set to... |
| `GetDistanceTo(Curve3d, Tolerance)` | Returns the distance between the closest points between this curve and the input curve. |
| `GetDistanceTo(Point3d)` | This method calls Curve3d.GetDistanceTo(Point3d point, Tolerance tolerance) with tolerance set to... |
| `GetDistanceTo(Point3d, Tolerance)` | Returns the distance between the input point and the closest point on this curve. |
| `GetInterval` | Returns the parametric range of the curve. |
| `GetLength(Double, Double, Double)` | Returns the arc length of the curve between the two parameter values. |
| `GetNewSamplePoints(Double, Double, Double)` | Returns a list of points on the curve. |
| `GetNormalPoint(Point3d)` | This method calls Curve3d.GetNormalPoint(Point3d point, Tolerance tolerance) with tolerance set t... |
| `GetNormalPoint(Point3d, Tolerance)` | Finds the point on the input curve whose normal passes through the input point. |
| `GetOrthoBoundBlockOf(Interval)` | Returns the bounding box of the specified sub-interval of the curve. |
| `GetOrthoProjectEntity(Plane)` | This method calls Curve3d.GetOrthoProjectEntity(Plane projectionPlane, Tolerance tolerance) with ... |
| `GetOrthoProjectEntity(Plane, Tolerance)` | Returns the entity that is the orthogonal projection of the curve onto the projection plane. |
| `GetParameterAtLength(Double, Double, Boolean, Double)` | Returns the parameter value of the point whose arc length distance (from the point with parameter... |
| `GetParameterOf(Point3d)` | This method calls Curve3d.GetParameterOf(Point3d point, Tolerance tolerance) with tolerance set t... |
| `GetParameterOf(Point3d, Tolerance)` | Returns the parameter value of point. |
| `GetProjectedClosestPointTo(Curve3d, Vector3d)` | This method calls Curve3d.GetProjectedClosestPointTo(Curve3d curve, Vector3d projectDirection, To... |
| `GetProjectedClosestPointTo(Curve3d, Vector3d, Tolerance)` | Finds the points on the two curves which when projected onto a plane whose normal is projectDirec... |
| `GetProjectedClosestPointTo(Point3d, Vector3d)` | This method calls Curve3d.GetProjectedClosestPointTo(Point3d curve, Vector3d projectDirection, To... |
| `GetProjectedClosestPointTo(Point3d, Vector3d, Tolerance)` | Returns the point on the curve which when projected onto a plane whose normal is projectDirection... |
| `GetProjectedEntity(Plane, Vector3d)` | This method calls Curve3d.GetProjectedEntity(Plane projectionPlane, Vector3d projectDirection, To... |
| `GetProjectedEntity(Plane, Vector3d, Tolerance)` | Returns the entity that is the projection of the curve onto the projection plane in the specified... |
| `GetReverseParameterCurve` | Reverses the parametric direction of the curve. |
| `GetSamplePoints(Int32)` | Returns the specified number of points on the curve. |
| `GetSamplePoints(Double, Double, Double)` | Returns a list of points on the curve between fromParameter and toParameter. |
| `GetSplitCurves(Double)` | Returns two segments which are obtained by splitting the curve at the input parameter value. |
| `GetTrimmedOffset(Double, Vector3d, OffsetCurveExtensionType)` | This method calls Curve3d.GetTrimmedOffset(Double distance, Vector3d planeNormal, OffsetCurveExte... |
| `GetTrimmedOffset(Double, Vector3d, OffsetCurveExtensionType, Tolerance)` | Returns one or more offset curves that represent the trimmed offset of the curve. |
| `IsClosed` | This method calls Curve3d.IsClosed(Tolerance tolerance) with tolerance set to Global. |
| `IsClosed(Tolerance)` | Determines if start point and endpoint of curve are the same. |
| `IsCoplanarWith(Curve3d, Plane)` | Returns true if both curve are planar and lie in the same plane. |
| `IsCoplanarWith(Curve3d, Plane, Tolerance)` | Returns true if both curve are planar and lie in the same plane. |
| `IsDegenerate(Entity3d)` | Determines if the curve is degenerate and if so returns the entity which the curve degenerates into. |
| `IsDegenerate(Entity3d, Tolerance)` | Determines if the curve is degenerate and if so returns the entity which the curve degenerates into. |
| `IsLinear(Line3d)` | Determines if curve is linear. |
| `IsLinear(Line3d, Tolerance)` | Determines if curve is linear. |
| `IsOn(Double)` | This method calls Curve3d.IsOn(Double value, Tolerance tolerance) with tolerance set to Global. |
| `IsOn(Double, Tolerance)` | Determines if input parameter value is within valid parametric range of curve. |
| `IsOn(Point3d, Double)` | Determines if the point lies on curve. |
| `IsOn(Point3d, Double, Tolerance)` | Determines if point lies on curve. |
| `IsOn(Point3d)` | This method calls Curve3d.IsOn(Point3d point, Tolerance tolerance) with tolerance set to Global. |
| `IsOn(Point3d, Tolerance)` | Determines if input point lies on curve. |
| `IsPeriodic(Double)` | Determines if the curve is periodic. |
| `IsPlanar(Plane)` | Determines if curve is planar. |
| `IsPlanar(Plane, Tolerance)` | Determines if curve is planar. |
| `SetInterval(Interval)` | Sets the parametric range of the curve based on the parametric value. |

---

