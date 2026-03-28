# Geometry

> Namespace: `Autodesk.AutoCAD.Geometry`  
> AutoCAD 2026 (net8.0)

## Large Classes (separate files)

- **[`Curve3d`](Geometry.Curve3d.md)** (60 members) — This .NET class wraps the AcGeCurve3d ObjectARX class.
- **[`Vector3d`](Geometry.Vector3d.md)** (54 members) — This .NET class wraps the AcGeVector3d ObjectARX class.

---

### `AugmentedPolylineCurve3d`
> This .NET class wraps the AcGeAugPolyline3d ObjectARX class.

**Constructors:**

- `AugmentedPolylineCurve3d(Curve3d, Double, Double, Double)` — Constructs polyline which approximates the input curve.
- `AugmentedPolylineCurve3d(Point3dCollection, Vector3dCollection)` — Constructs object representing a 3D polyline with attached vectors at each control point.
- `AugmentedPolylineCurve3d(KnotCollection, Point3dCollection, Vector3dCollection)` — Constructor.
- `AugmentedPolylineCurve3d()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ApproximateTolerance` | Returns tolerance that was used to construct polyline if polyline was constructed to approximate ... |
| `D1Vectors` | Returns list of tangent vectors at each point of the polyline. |
| `D2Vectors` | Returns list of second derivative vectors at each point of the polyline. |
| `Points` | Returns list of points that define the polyline. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetD2VectorAt(Int32)` | Returns second derivative vector at the specified index. |
| `GetPointAt(Int32)` | Returns the point at the specified index. |
| `GetVectorAt(Int32)` | Returns a vector at the specified index. |
| `SetD2VectorAt(Int32, Vector3d)` | Resets second derivative vector at the specified index to the input vector. |
| `SetPointAt(Int32, Point3d)` | Resets point at the specified index to the input point. |
| `SetVectorAt(Int32, Vector3d)` | Resets vector at the specified index to the input vector. |

---

### `BoundBlock2d`
> This .NET class wraps the AcGeBoundBlock2d ObjectARX class.

**Constructors:**

- `BoundBlock2d(Point2d, Vector2d, Vector2d)` — Constructs a parallelogram given a vertex and two sides.
- `BoundBlock2d(Point2d, Point2d)` — Constructs a box contracted to a segment between two points.
- `BoundBlock2d()` — Constructs a parallelogram contracted to the origin of the coordinates.

**Properties:**

| Property | Description |
|----------|-------------|
| `BasePoint` | Returns origin vertex, a corner of the bounding area. |
| `Direction1` | . |
| `Direction2` | Returns direction and size for second side of the bounding area. |
| `IsBox` | Returns true if the block is a coordinate box. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Contains(Point2d)` | Returns true if the point belongs to the block. |
| `Extend(Point2d)` | Extends the block to include the new point. |
| `GetMaximumPoint` | Returns the maximum point of the coordinate belonging to a block. |
| `GetMinimumPoint` | Returns the minimum point of the coordinate belonging to a block. |
| `IsDisjoint(BoundBlock2d)` | Returns true if the input block does not intersect with this block. |
| `Set(Point2d, Vector2d, Vector2d)` | Sets the block as a parallelogram with given vertex and sides. |
| `Set(Point2d, Point2d)` | Sets the block as a parallelogram contracted to a segment between two points. |
| `Swell(Double)` | Swells the block by moving the sides for the distance. |

---

### `BoundBlock3d`
> This .NET class wraps the AcGeBoundBlock3d ObjectARX class.

**Constructors:**

- `BoundBlock3d(Point3d, Vector3d, Vector3d, Vector3d)` — Constructs a parallelepiped given a vertex and two sides.
- `BoundBlock3d()` — Constructs a parallelepiped contracted to the origin of the coordinates.

**Properties:**

| Property | Description |
|----------|-------------|
| `BasePoint` | Returns origin vertex, a corner of the bounding area. |
| `Direction1` | Returns direction and size for first side of the bounding box. |
| `Direction2` | Returns the direction and size for second side of the bounding box. |
| `Direction3` | Returns the direction and size for third side of the bounding box. |
| `IsBox` | Returns true if the block is a coordinate box. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Contains(Point3d)` | Returns true if the point belongs to the block. |
| `Extend(Point3d)` | Extends the block to include the new point. |
| `GetMaximumPoint` | Returns the maximum point of the coordinate belonging to a block. |
| `GetMinimumPoint` | Returns the minimum point of the coordinate belonging to a block. |
| `IsDisjoint(BoundBlock3d)` | Returns true if the input block does not intersect with this block. |
| `Set(Point3d, Vector3d, Vector3d, Vector3d)` | Sets the block as a parallelepiped with given vertex and sides. |
| `Set(Point3d, Point3d)` | Sets the block as a parallelepiped contracted to a segment between two points. |
| `Swell(Double)` | Swells the block by moving the sides for the distance. |

---

### `BoundedPlane`
> This .NET class wraps the AcGeBoundedPlane ObjectARX class.

**Constructors:**

- `BoundedPlane(Point3d, Point3d, Point3d)` — Constructs a bounded planar surface defined by origin and two other points.
- `BoundedPlane(Point3d, Vector3d, Vector3d)` — Constructs a bounded planar surface defined by a point and two vectors.
- `BoundedPlane()` — Constructs a valid default infinite planar surface.

**Methods:**

| Method | Description |
|--------|-------------|
| `IntersectWith(BoundedPlane)` | This method calls BoundedPlane.IntersectWith(BoundedPlane plane, Tolerance tolerance) with tolera... |
| `IntersectWith(BoundedPlane, Tolerance)` | Returns flag indicating if there is any segment intersection. |
| `IntersectWith(Plane)` | This method calls BoundedPlane.IntersectWith(BoundedPlane plane, Tolerance tolerance) with tolera... |
| `IntersectWith(Plane, Tolerance)` | Returns flag indicating if a segment intersection takes place. |
| `Set(Point3d, Point3d, Point3d)` | Changes plane definition to the one specified by input data as per the origin point and the point... |
| `Set(Point3d, Vector3d, Vector3d)` | Changes plane definition to the one specified by input data, as per the origin point and input ve... |

---

### `CircularArc2d`
> This .NET class wraps the AcGeCircArc2d ObjectARX class.

**Constructors:**

- `CircularArc2d(Point2d, Point2d, Double, Boolean)` — Constructs an arc with the specified start and endpoints.
- `CircularArc2d(Point2d, Point2d, Point2d)` — Constructs an arc through three points.
- `CircularArc2d(Point2d, Double, Double, Double, Vector2d, Boolean)` — Constructs a circular arc with the specified center, radius, start angle, and end angle.
- `CircularArc2d(Point2d, Double)` — Constructs a full circle with the given center and radius.
- `CircularArc2d()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Center` | Returns the center point of the arc. |
| `EndAngle` | Angle of the endpoint of the arc with respect to the reference vector. |
| `EndPoint` | End point of the arc. |
| `IsClockWise` | Returns whether arc is oriented in a clockwise direction. |
| `Radius` | Accesses the radius of the arc. |
| `ReferenceVector` | Changes the reference vector of the arc to the specified vector. |
| `StartAngle` | Angle of the start point of the arc with respect to the reference vector. |
| `StartPoint` | Starting point of the arc. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetTangent(Point2d)` | This method calls CircularArc2d.GetTangent(Point2d point, Tolerance tolerance) with tolerance set... |
| `GetTangent(Point2d, Tolerance)` | This method calls CircularArc2d.GetTangent(Point2d point, Tolerance tolerance). |
| `IntersectWith(CircularArc2d)` | This method calls CircularArc2d.IntersectWith(CircularArc2d arc, Tolerance tolerance) with tolera... |
| `IntersectWith(CircularArc2d, Tolerance)` | Determines if the input arc intersects this arc within a specified tolerance. |
| `IntersectWith(LinearEntity2d)` | This method calls CircularArc2d.IntersectWith(LinearEntity2d line, Tolerance tolerance) with tole... |
| `IntersectWith(LinearEntity2d, Tolerance)` | Determines if the input line intersects the arc within a specified tolerance value. |
| `IsInside(Point2d)` | This method calls CircularArc2d.IsInside(Point2d point, Tolerance tolerance) with tolerance set t... |
| `IsInside(Point2d, Tolerance)` | This function treats the arc as a full circle even if it is bounded, and determines if the input ... |
| `Set(Curve2d, Curve2d, Curve2d, Double, Double, Double)` | Changes the definition of the arc to be tangent to the three input curves. |
| `Set(Curve2d, Curve2d, Double, Double, Double)` | Changes the definition of the arc to be tangent to the two input curves and have the specified ra... |
| `Set(Point2d, Point2d, Double, Boolean)` | Changes the definition of the arc to have the specified start point, endpoint, and bulge distance... |
| `Set(Point2d, Point2d, Point2d)` | Changes the definition of the arc to have the specified start and end points and pass through point. |
| `Set(Point2d, Double, Double, Double, Vector2d, Boolean)` | Changes the definition of the arc to have the specified center, radius, start angle, and end angl... |
| `Set(Point2d, Double)` | Changes the definition of the arc to have the specified center and radius. |
| `SetAngles(Double, Double)` | Changes the start and end points of the arc to have the specified angles. |
| `SetToComplement` | Reverses the direction of the arc while keeping the same start and end points. |

---

### `CircularArc3d`
> This .NET class wraps the AcGeCircArc3d ObjectARX class.

**Constructors:**

- `CircularArc3d(Point3d, Point3d, Point3d)` — Constructs an arc through three points.
- `CircularArc3d(Point3d, Vector3d, Vector3d, Double, Double, Double)` — Constructor.
- `CircularArc3d(Point3d, Vector3d, Double)` — Constructs a full circle with the given center, normal vector, and radius.
- `CircularArc3d()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Center` | Returns the center point of the arc. |
| `EndAngle` | Angle of the endpoint of the arc with respect to the reference vector. |
| `EndPoint` | Endpoint of the arc. |
| `Normal` | Returns the normal vector of the arc. |
| `Radius` | Accesses the radius of the arc. |
| `ReferenceVector` | Returns the reference vector of the arc. |
| `StartAngle` | Angle of the start point of the arc with respect to the reference vector. |
| `StartPoint` | Start point of the arc. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ClosestPointToPlane(PlanarEntity)` | This method calls CircularArc3d.ClosestPointToPlane(PlanarEntity plane, Tolerance tolerance) with... |
| `ClosestPointToPlane(PlanarEntity, Tolerance)` | Returns the point on this arc that is closest to the given plane. |
| `GetPlane` | Returns the infinite plane in which the arc lies. |
| `GetTangent(Point3d)` | This method calls CircularArc3d.GetTangent(Point3d pointValue, Tolerance tolerance) with toleranc... |
| `GetTangent(Point3d, Tolerance)` | This function returns true if the input point lies on the full circle of the arc; otherwise, it r... |
| `IntersectWith(PlanarEntity)` | This method calls CircularArc3d.IntersectWith(PlanarEntity plane, Tolerance tolerance) with toler... |
| `IntersectWith(PlanarEntity, Tolerance)` | Determines if the input plane intersects this arc. |
| `IntersectWith(CircularArc3d)` | This method calls CircularArc3d.IntersectWith(CircularArc3d arc, Tolerance tolerance) with tolera... |
| `IntersectWith(CircularArc3d, Tolerance)` | Determines if the input arc intersects this arc. |
| `IntersectWith(LinearEntity3d)` | This method calls CircularArc3d.IntersectWith(LinearEntity3d line, Tolerance tolerance) with tole... |
| `IntersectWith(LinearEntity3d, Tolerance)` | Determines if the input line intersects the arc. |
| `IsInside(Point3d)` | This method calls CircularArc3d.IsInside(Point3d pointValue, Tolerance tolerance) with tolerance ... |
| `IsInside(Point3d, Tolerance)` | Determines if the input point lies inside the arc. |
| `ProjectedIntersectWith(LinearEntity3d, Vector3d)` | This method calls CircularArc3d.ProjectedIntersectWith(LinearEntity3d line, Vector3d projectionDi... |
| `ProjectedIntersectWith(LinearEntity3d, Vector3d, Tolerance)` | Finds the points on the arc and line that project into the same point when projected onto a plane... |
| `Set(Curve3d, Curve3d, Curve3d, Double, Double, Double)` | Changes the definition of the arc to be tangent to the three input curves. |
| `Set(Curve3d, Curve3d, Double, Double, Double)` | Changes the definition of the arc to be tangent to the two input curves and have the specified ra... |
| `Set(Point3d, Point3d, Point3d)` | Changes the definition of the arc to have the specified start and endpoints and pass through poin... |
| `Set(Point3d, Vector3d, Vector3d, Double, Double, Double)` | Changes the definition of the arc to have the specified center, normal vector, radius, start angl... |
| `Set(Point3d, Vector3d, Double)` | Changes the arc definition to be a full circle with the given center, normal vector, and radius. |
| `SetAngles(Double, Double)` | Changes the start and end points of the arc to have the specified angles. |
| `SetAxes(Vector3d, Vector3d)` | Changes the normal vector and reference vector of the arc to the specified vectors. |

---

### `ClipBoundary2d`
> This .NET class wraps the AcGeClipBoundary2d ObjectARX class.

**Constructors:**

- `ClipBoundary2d(Point2dCollection)` — Constructs a n convex open or closed polyline clip boundary (one or more edges).
- `ClipBoundary2d(Point2d, Point2d)` — Constructs an ortho-aligned rectangular clip boundary.
- `ClipBoundary2d()` — Default constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `ClipPolygon(Point2dCollection)` | Clips the specified closed polygon against the clip boundary. |
| `ClipPolyline(Point2dCollection)` | Clips the specified closed polyline against the clip boundary. |
| `Set(Point2dCollection)` | Resets the object to an convex open or closed polyline clip boundary (one or more edges). |
| `Set(Point2d, Point2d)` | Resets the object to an ortho-aligned rectangular clip boundary. |

---

### `ClipBoundary2dData`
> This class contains data used by various ClipBoundary2d operations.

**Properties:**

| Property | Description |
|----------|-------------|
| `ClipCondition` | Returns the ClipCondition property value. |
| `ClippedSegmentSourceLabel` | Returns the ClippedSegmentSourceLabel property value. |
| `ClippedVertices` | Returns the ClippedVertices property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `IsEqualTo(ClipBoundary2dData)` | This method tests a against this object for equivalency. |
| `op_Equality(ClipBoundary2dData, ClipBoundary2dData)` | . |
| `op_Inequality(ClipBoundary2dData, ClipBoundary2dData)` | Returns true if a does not equal b. |

---

### `ClipCondition`
> This .NET enum wraps the AcGe::ClipCondition ObjectARX enum.

---

### `ClipError`
> This .NET enum wraps the AcGe::ClipError ObjectARX enum.

---

### `CompositeCurve2d`
> This .NET class wraps the AcGeCompositeCurve2d ObjectARX class.

**Constructors:**

- `CompositeCurve2d(Curve2d[])` — Constructs a composite curve from the list of input curves.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetCurves` | Returns the list of pointers to the component curves that make up the composite. |
| `GlobalToLocalParameter(Double)` | Takes a parameter value of a point on the composite and returns the parameter value of that same ... |
| `LocalToGlobalParameter(CompositeParameter)` | Takes a parameter value of a point on the component curve and returns the parameter value of that... |
| `SetCurves(Curve2d[])` | Resets the list of curves that make up the composite. |

---

### `CompositeCurve3d`
> This .NET class wraps the AcGeCompositeCurve3d ObjectARX class.

**Constructors:**

- `CompositeCurve3d(Curve3d[])` — Constructs a composite curve from the list of input curves.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetCurves` | Returns the list of pointers to the component curves which make up the composite. |
| `GlobalToLocalParameter(Double)` | Takes a parameter value of a point on the composite and returns the parameter value of that same ... |
| `LocalToGlobalParameter(CompositeParameter)` | Takes a parameter value of a point on the component curve specified by value and returns the para... |

---

### `CompositeParameter`
> This value type encapsulates the data that defines the parameter of a point on a composite curve.

**Constructors:**

- `CompositeParameter(Int32, Double)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `LocalParameter` | Returns LocalParameter property value. |
| `SegmentIndex` | Returns the SegmentIndex property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `IsEqualTo(CompositeParameter)` | This method calls CompositeParameter.IsEqualTo(CompositeParameter a, Tolerance tolerance) with to... |
| `IsEqualTo(CompositeParameter, Tolerance)` | This method tests a against this object for equivalency within the tolerance range specified by t... |
| `op_Equality(CompositeParameter, CompositeParameter)` | Returns true if a equals b. |
| `op_Inequality(CompositeParameter, CompositeParameter)` | Returns true if a does not equal b. |

---

### `Cone`
> This .NET class wraps the AcGeCone ObjectARX class.

**Constructors:**

- `Cone(Double, Double, Point3d, Double, Vector3d, Vector3d, Interval, Double, Double)` — Constructs a conic segment defined by the input data.
- `Cone(Double, Double, Point3d, Double, Vector3d)` — Constructs a full circular cone defined by the input data.
- `Cone()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Apex` | Returns cone's vertex. |
| `AxisOfSymmetry` | Returns the axis of the cone. |
| `BaseCenter` | Returns the center of the base. |
| `BaseRadius` | Accesses the radius of the base for the cone. |
| `HalfAngle` | Returns angle between the axis and a generator. |
| `Height` | Computes a range of parameters on the axis corresponding to the points belonging to the cone. |
| `IsOuterNormal` | Returns a flag indicating if the cone's normal is pointing out towards the closed cone. |
| `ReferenceAxis` | Returns reference vector on the base circle. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetAngles` | Returns as parameters the start and end angles on the cone's base. |
| `GetHalfAngles` | Computes cosine and sine of the angle between the axis and a generator. |
| `GetHeightAt(Double)` | Computes a range of parameters on the axis corresponding to the points belonging to the cone. |
| `IntersectWith(LinearEntity3d)` | This method calls Cone.IntersectWith(LinearEntity3d linearEntity, Tolerance tolerance) with toler... |
| `IntersectWith(LinearEntity3d, Tolerance)` | Computes intersections between the cone and a linear entity. |
| `IsClosed` | This method calls Cone.IsClosed(Tolerance tolerance) with tolerance set to Global. |
| `IsClosed(Tolerance)` | Returns flag indicating if conic segment is a full circular cone with respect to the tolerance. |
| `Set(Double, Double, Point3d, Double, Vector3d, Vector3d, Interval, Double, Double)` | Resets cone's definition parameters to the ones specified by input data. |
| `Set(Double, Double, Point3d, Double, Vector3d)` | Resets cone's definition parameters to the ones specified by input data. |
| `SetAngles(Double, Double)` | Resets cone's definition parameters to the ones specified by input data. |

---

### `CoordinateSystem2d`
> This struct encapsulates the origin point and X- and Y-axis vectors that define a 2D coordinate system.

**Constructors:**

- `CoordinateSystem2d(Point2d, Vector2d, Vector2d)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Origin` | Returns the origin of the coordinate system. |
| `Xaxis` | Returns the vector defining the x axis of the coordinate system. |
| `Yaxis` | Returns the vector defining the y axis of the coordinate system. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `IsEqualTo(CoordinateSystem2d)` | This method calls CoordinateSystem2d.IsEqualTo(CoordinateSystem2d a, Tolerance tolerance) with to... |
| `IsEqualTo(CoordinateSystem2d, Tolerance)` | This method tests a against this object for equivalency within the tolerance range specified by t... |
| `op_Equality(CoordinateSystem2d, CoordinateSystem2d)` | Returns true if a equals b. |
| `op_Inequality(CoordinateSystem2d, CoordinateSystem2d)` | Returns true if a does not equal b. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |

---

### `CoordinateSystem3d`
> This struct encapsulates the origin point, and X-, Y-, and Z-axis vectors that define a 3D coordinate system.

**Constructors:**

- `CoordinateSystem3d(Point3d, Vector3d, Vector3d)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Origin` | Returns the origin of the coordinate system. |
| `Xaxis` | Returns the vector defining the x axis of the coordinate system. |
| `Yaxis` | Returns the vector defining the y axis of the coordinate system. |
| `Zaxis` | Returns the vector defining the z axis of the coordinate system. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `IsEqualTo(CoordinateSystem3d)` | This method calls CoordinateSystem3d.IsEqualTo(CoordinateSystem3d a, Tolerance tolerance) with to... |
| `IsEqualTo(CoordinateSystem3d, Tolerance)` | This method tests a against this object for equivalency within the tolerance range specified by t... |
| `op_Equality(CoordinateSystem3d, CoordinateSystem3d)` | Returns true if a equals b. |
| `op_Inequality(CoordinateSystem3d, CoordinateSystem3d)` | Returns true if a does not equal b. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |

---

### `CubicSplineCurve2d`
> This .NET class wraps the AcGeCubicSplineCurve2d ObjectARX class.

**Constructors:**

- `CubicSplineCurve2d(Curve2d, Double)` — Constructs a cubic interpolation spline approximating curve with the distance of epsilon.
- `CubicSplineCurve2d(Point2dCollection, Vector2d, Vector2d)` — Constructs an interpolation cubic spline going through the fit points.
- `CubicSplineCurve2d(Point2dCollection, Vector2d, Vector2d, Tolerance)` — Constructs an interpolation cubic spline going through the fit points within tolerance specified by the tolerance object.
- `CubicSplineCurve2d(Point2dCollection)` — Constructs an interpolation cubic spline going through the fit points.
- `CubicSplineCurve2d(Point2dCollection, Tolerance)` — Constructs an interpolation cubic spline going through the fit points within tolerance specified by the tol object.
- `CubicSplineCurve2d()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `NumFitPoints` | Returns number of the spline's fit points. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetFirstDerivativeAt(Int32)` | Returns the first derivative at the interpolation point specified by its index. |
| `GetFitPointAt(Int32)` | Resets the fit point at the specified index to the input value. |
| `SetFirstDerivativeAt(Int32, Vector2d)` | Resets the derivative at the specified index to the input value. |
| `SetFitPointAt(Int32, Point2d)` | Resets the fit point at the specified index to the input value. |

---

### `CubicSplineCurve3d`
> This .NET class wraps the AcGeCubicSplineCurve3d ObjectARX class.

**Constructors:**

- `CubicSplineCurve3d(Curve3d, Double)` — Constructs a cubic interpolation spline approximating curve with the distance of epsilon.
- `CubicSplineCurve3d(Point3dCollection, Vector3d, Vector3d)` — Constructs an interpolation cubic spline going through the fit points.
- `CubicSplineCurve3d(Point3dCollection, Vector3d, Vector3d, Tolerance)` — Constructs an interpolation cubic spline going through the fit points within tolerance specified by the tolerance object.
- `CubicSplineCurve3d(Point3dCollection)` — Constructs an interpolation cubic spline going through the fit points.
- `CubicSplineCurve3d(Point3dCollection, Tolerance)` — Constructs an interpolation cubic spline going through the fit points within tolerance specified by the tolerance object.
- `CubicSplineCurve3d()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `NumberOfFitPoints` | Returns number of the spline's fit points. |

**Methods:**

| Method | Description |
|--------|-------------|
| `FirstDerivativeAt(Int32)` | Returns the first derivative at the interpolation point specified by its index i. |
| `FitPointAt(Int32)` | Returns fitPoint at a given index i. |
| `SetFirstDerivativeAt(Int32, Vector3d)` | Resets the derivative at the specified index to the input value. |
| `SetFitPointAt(Int32, Point3d)` | Resets the fit point at the specified index i to the input value. |

---

### `Curve2d`
> This .NET class wraps the AcGeCurve2d ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `BoundBlock` | Returns the bounding box of the curve. |
| `EndPoint` | Returns the end point of the curve. |
| `HasEndPoint` | Returns true if the curve has an end point.A false means that the parametric interval of the curv... |
| `HasStartPoint` | Returns true if curve has a start point. |
| `OrthoBoundBlock` | Returns the bounding box of the curve. |
| `StartPoint` | Returns the start point of the curve. |

**Methods:**

| Method | Description |
|--------|-------------|
| `EvaluatePoint(Double)` | Returns the point on the curve that corresponds to the input parameter value. |
| `Explode(Interval)` | Explodes the curve into its individual components. |
| `GetArea(Double, Double)` | This method calls Curve2d.GetArea(Double startParameter, Double endParameter, Tolerance tolerance... |
| `GetArea(Double, Double, Tolerance)` | Returns the area of the interval of the curve defined by startParameter and endParameter. |
| `GetBoundBlockOf(Interval)` | Returns the bounding box of the specified sub-interval of the curve. |
| `GetClosestPointTo(Curve2d)` | This method calls Curve2d.GetClosestPointTo(Curve2d curve, Tolerance tolerance) with tolerance se... |
| `GetClosestPointTo(Curve2d, Tolerance)` | Finds the two closest points between this curve and the input curve. |
| `GetClosestPointTo(Point2d)` | This method calls Curve2d.GetClosestPointTo(Point2d curve, Tolerance tolerance) with tolerance se... |
| `GetClosestPointTo(Point2d, Tolerance)` | Returns the closest point on this curve to the input point. |
| `GetDistanceTo(Curve2d)` | This method calls Curve2d.GetDistanceTo(Curve2d curve, Tolerance tolerance) with tolerance set to... |
| `GetDistanceTo(Curve2d, Tolerance)` | Returns the distance between the closest points between this curve and the input curve. |
| `GetDistanceTo(Point2d)` | This method calls Curve2d.GetDistanceTo(Point2d point, Tolerance tolerance) with tolerance set to... |
| `GetDistanceTo(Point2d, Tolerance)` | Returns the distance between the input point and the closest point on this curve. |
| `GetInterval` | Returns the parametric range of the curve. |
| `GetLength(Double, Double)` | This method calls Curve2d.GetLength(Double fromParameter, Double toParameter, Tolerance tolerance... |
| `GetLength(Double, Double, Tolerance)` | Returns the arc length of the curve between the two parameter values. |
| `GetNormalPoint(Point2d)` | This method calls Curve2d.GetNormalPoint(Point2d point, Tolerance tolerance) with tolerance set t... |
| `GetNormalPoint(Point2d, Tolerance)` | Finds the point on the input curve whose normal passes through the input point. |
| `GetOrthoBoundBlockOf(Interval)` | Returns the bounding box of the specified sub-interval of the curve. |
| `GetParameterAtLength(Double, Double, Boolean)` | This method calls Curve2d.GetParameterAtLength(Double datumParameter, Double length, Boolean para... |
| `GetParameterAtLength(Double, Double, Boolean, Tolerance)` | Returns the parameter value of the point whose arc length distance (from the point with parameter... |
| `GetParameterOf(Point2d)` | This method calls Curve2d.GetParameterOf(Point2d point, Tolerance tolerance) with tolerance set t... |
| `GetParameterOf(Point2d, Tolerance)` | Returns the parameter value of point. |
| `GetReverseParameterCurve` | Reverses the parametric direction of the curve. |
| `GetSamplePoints(Int32)` | Returns the specified number of points on the curve. |
| `GetSamplePoints(Double, Double, Double)` | Returns a list of points on the curve between fromParameter and toParameter. |
| `GetSplitCurves(Double)` | Returns two segments that are obtained by splitting the curve at the input parameter value. |
| `GetTrimmedOffset(Double, OffsetCurveExtensionType)` | This method calls Curve2d.GetTrimmedOffset(Double distance, OffsetCurveExtensionType extensionTyp... |
| `GetTrimmedOffset(Double, OffsetCurveExtensionType, Tolerance)` | Returns one or more offset curves that represent the trimmed offset of the curve. |
| `IsClosed` | This method calls Curve2d.IsClosed(Tolerance tolerance) with tolerance set to Global. |
| `IsClosed(Tolerance)` | Determines if start point and endpoint of curve are the same. |
| `IsDegenerate(Entity2d)` | Determines if the curve is degenerate. |
| `IsDegenerate(Entity2d, Tolerance)` | Determines if the curve is degenerate with a tolerance. |
| `IsLinear(Line2d)` | Determines if curve is linear. |
| `IsLinear(Line2d, Tolerance)` | Determines if curve is linear. |
| `IsOn(Double)` | This method calls Curve2d.IsOn(Double parameter, Tolerance tolerance) with tolerance set to Global. |
| `IsOn(Double, Tolerance)` | Determines if input parameter value is within valid parametric range of curve. |
| `IsOn(Point2d, Double)` | Determines if input point lies on curve. |
| `IsOn(Point2d, Double, Tolerance)` | Determines if point lies on curve. |
| `IsOn(Point2d)` | This method calls Curve2d.IsOn(Point2d point, Tolerance tolerance) with tolerance set to Global. |
| `IsOn(Point2d, Tolerance)` | Determines if input point lies on curve. |
| `IsPeriodic(Double)` | Determines if the curve is periodic. |
| `SetInterval(Interval)` | Sets to domain of the curve as per value. |

---

### `Curve2dCollection`
> This class represents a collection of Curve2d objects.

**Constructors:**

- `Curve2dCollection()` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | Returns the number of objects in this collection. |
| `IsFixedSize` | Returns true if Curve2dCollection has fixed size; otherwise false. |
| `IsReadOnly` | Returns true if Curve2dCollection is read-only; otherwise false. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(Curve2d)` | Adds a curve to this collection. |
| `Clear` | Removes all objects from the collection. |
| `Contains(Curve2d)` | Returns a Boolean indicating whether value is contained in this collection. |
| `CopyTo(Curve2d[], Int32)` | Copies the elements of this collection into the provided array starting at the given index. |
| `GetEnumerator` | Returns an enumerator for this collection. |
| `IndexOf(Curve2d)` | Finds the index of an item in the collection. |
| `Insert(Int32, Curve2d)` | Inserts value in to the collection, at the index specified by index. |
| `Remove(Curve2d)` | This function removes value from the collection if it exists. |
| `RemoveAt(Int32)` | This function removes the item at the given index if one exists. |

---

### `Curve3dCollection`
> This class represents a collection of Curve3d objects.

**Constructors:**

- `Curve3dCollection()` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | Returns the number of objects in this collection. |
| `IsFixedSize` | Returns true if Curve3dCollection has fixed size; otherwise false. |
| `IsReadOnly` | Returns true if Curve3dCollection is read-only; otherwise false. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(Curve3d)` | Adds a curve to this collection. |
| `Clear` | Removes all objects from the collection. |
| `Contains(Curve3d)` | Returns a Boolean indicating whether value is contained in this collection. |
| `CopyTo(Curve3d[], Int32)` | Copies the elements of this collection into the provided array starting at the given index. |
| `GetEnumerator` | Returns an enumerator for this collection. |
| `IndexOf(Curve3d)` | Finds the index of an item in the collection based on value. |
| `Insert(Int32, Curve3d)` | Inserts value in to the collection, at the index specified by index. |
| `Remove(Curve3d)` | This function removes value from the collection if it exists. |
| `RemoveAt(Int32)` | This function removes the item at the given index if one exists. |

---

### `CurveBoundary`
> This .NET class wraps the AcGeCurveBoundary ObjectARX class.

**Constructors:**

- `CurveBoundary()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Contour` | This property yields the representation information concerning the curve boundary. |
| `DegenerateCurve` | Determines whether the curve boundary is degenerate to a single 3D space point. |
| `DegeneratePosition` | Returns 3D space point for a degenerate curve boundary. |
| `IsDegenerate` | Returns true if the curve boundary consists of a single element and it is degenerate to a single ... |
| `IsOwnerOfCurves` | Returns true if the curve boundary representation data is owned by this instance, else false. |
| `NumElements` | Returns the number of elements of the curve boundary. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Clone` | Returns a copy of this object. |
| `Set(Int32, Entity3d[], Curve2d[], Boolean, Boolean)` | Resets the definition of an instance of this class. If the current instance is not empty, and it ... |
| `SetToOwnCurves` | Forces this instance to own its definition data. |

---

### `CurveBoundaryData`
> This class contains data that defines a CurveBoundary object.

**Properties:**

| Property | Description |
|----------|-------------|
| `Orientation2d` | Returns the logical orientation of parameter space curves. |
| `Orientation3d` | Returns logical orientation of 3dGeometry. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetCurve2ds` | This method returns the array of 2D curves for this object. |
| `GetCurve3ds` | This method returns the array of 3D curves for this object. |
| `GetHashCode` | Returns the hash code for this object. |
| `IsEqualTo(CurveBoundaryData)` | This method compares the 2D and 3D orientations and 2D and 3D curves of this boundary to those of a. |
| `op_Equality(CurveBoundaryData, CurveBoundaryData)` | Returns true if a equals b. |
| `op_Inequality(CurveBoundaryData, CurveBoundaryData)` | Returns true if a does not equal b. |

---

### `CurveCurveIntersector2d`
> This .Net class wraps AcGeCurveCurveInt2d ObjectARX class.

**Constructors:**

- `CurveCurveIntersector2d(Curve2d, Curve2d, Interval, Interval)` — Constructs an object that represents the intersection of the two input curves.
- `CurveCurveIntersector2d(Curve2d, Curve2d)` — Constructs an object that represents the intersection of the two input curves.
- `CurveCurveIntersector2d()` — This default constructor would typically be used as a placeholder where the curves would be specified by a subsequent call to one of the Set() functions.

**Properties:**

| Property | Description |
|----------|-------------|
| `Curve1` | Returns a pointer to the first curve. |
| `Curve2` | Returns a pointer to the second curve. |
| `NumberOfIntersectionPoints` | Returns the number of intersection points between the two curves. |
| `OverlapCount` | Returns the number of intervals of overlap between the two curves. |
| `OverlapDirection` | Returns true if the two curves are oriented in the same direction where they overlap and false if... |
| `Tolerance` | Returns the tolerance that will be used when intersecting the two curves. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ChangeCurveOrder` | Reverses the order of the two curves. |
| `GetIntersectionParameters(Int32)` | Returns the parameter values on each curve of the specified intersection point. |
| `GetIntersectionPoint(Int32)` | Returns the specified intersection point. |
| `GetIntersectionPointTolerance(Int32)` | Returns the tolerance that was used to find the specified intersection point. |
| `GetIntersectionRanges` | Returns the two intervals for which intersection points and overlap will be returned. |
| `GetOverlapRanges(Int32)` | Returns the intervals of overlap of each curve of the specified overlap. |
| `GetPointOnCurve1(Int32)` | Returns the specified intersection point as an PointOnCurve2d object of the first curve. |
| `GetPointOnCurve2(Int32)` | Returns the specified intersection point as an PointOnCurve2d object of the second curve. |
| `IsTangential(Int32)` | Returns whether the specified intersection point is a tangential intersection. |
| `IsTransversal(Int32)` | Returns whether the specified intersection point is a transversal intersection. |
| `OrderWithRegardsTo1` | Reorders intersection points so that they will be returned in increasing parameter values with re... |
| `OrderWithRegardsTo2` | Reorders intersection points so that they will be returned in increasing parameter values with re... |
| `Set(Curve2d, Curve2d, Interval, Interval)` | This method calls CurveCurveIntersector2d.Set(Curve2d curve1, Curve2d curve2, Interval range1, In... |
| `Set(Curve2d, Curve2d)` | This method calls CurveCurveIntersector2d.Set(Curve2d curve1, Curve2d curve2, Tolerance tolerance... |

---

### `CurveCurveIntersector3d`
> This .NET class wraps AcGeCurveCurveInt3d ObjectARX class.

**Constructors:**

- `CurveCurveIntersector3d(Curve3d, Curve3d, Interval, Interval, Vector3d)` — Constructs an object that represents the intersection of the two input curves, curve1 and curve2.
- `CurveCurveIntersector3d(Curve3d, Curve3d, Vector3d)` — Constructs an object that represents the intersection of the two input curves.
- `CurveCurveIntersector3d()` — This default constructor is used as a placeholder where the curves are specified by a subsequent call to one of the set() functions.

**Properties:**

| Property | Description |
|----------|-------------|
| `Curve1` | Returns a pointer to the first curve. |
| `Curve2` | Returns a pointer to the second curve. |
| `NumberOfIntersectionPoints` | Returns the number of intersection points between the two curves. |
| `PlaneNormal` | Returns the plane normal that getIntConfigs() uses to compute the configurations at an intersecti... |
| `Tolerance` | Returns the tolerance used when intersecting the two curves. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ChangeCurveOrder` | Reverses the order of the two curves. |
| `GetIntersectionParameters(Int32)` | Returns the parameter values on each curve of the specified intersection point. |
| `GetIntersectionPoint(Int32)` | Returns the intersection points between the two curves. |
| `GetIntersectionPointTolerance(Int32)` | Returns the tolerance that was used to find the specified intersection point. |
| `GetIntersectionRanges` | Returns the two intervals for which intersection points and overlap occur. |
| `GetOverlapRanges(Int32)` | Returns the intervals of overlap of each curve of the specified overlap. |
| `GetPointOnCurve1(Int32)` | Returns the specified intersection point intersection as an PointOnCurve3d object of the first cu... |
| `GetPointOnCurve2(Int32)` | Returns the specified intersection point intersection as an PointOnCurve3d object of the second c... |
| `IsTangential(Int32)` | Returns whether the specified intersection point is a tangential intersection. |
| `IsTransversal(Int32)` | Returns whether the specified intersection point is a transversal intersection. |
| `OrderWithRegardsTo1` | Reorders intersection points so that they are returned in increasing parameter values with respec... |
| `OrderWithRegardsTo2` | Reorders intersection points so that they are returned in increasing parameter values with respec... |
| `OverlapCount` | Returns the number of intervals of overlap between the two curves. |
| `OverlapDirection` | Returns true if the two curves are oriented in the same direction where they overlap and false if... |
| `Set(Curve3d, Curve3d, Interval, Interval, Vector3d)` | This method calls CurveCurveIntersector3d.Set(Curve3d curve1, Curve3d curve2, Interval range1, In... |
| `Set(Curve3d, Curve3d, Vector3d)` | Resets the two curves, curve1 and curve2, that are to be intersected. |

---

### `Cylinder`
> This .NET class wraps the AcGeCylinder ObjectARX class.

**Constructors:**

- `Cylinder(Double, Point3d, Vector3d, Vector3d, Interval, Double, Double)` — Constructs a bounded cylinder defined by the input data.
- `Cylinder(Double, Point3d, Vector3d)` — Constructs an infinite cylinder defined by the input data.
- `Cylinder()` — Constructs a valid infinite default cylinder.

**Properties:**

| Property | Description |
|----------|-------------|
| `AxisOfSymmetry` | Returns vector indicating the rotation axis. |
| `Height` | Computes interval on the axis parameterized by the origin and the axis vector. |
| `IsOuterNormal` | Returns flag indicating if the surface normal is pointing outwards. |
| `Origin` | Returns origin of the cylinder. |
| `Radius` | Accesses the radius of the cylinder. |
| `ReferenceAxis` | Returns reference vector on the base circle. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetAngles` | Computes start and end angles on the base circle. |
| `GetHeightAt(Double)` | Returns the input parameter converted into the parameterization defined by the origin and the axi... |
| `IntersectWith(LinearEntity3d)` | This method calls Cylinder.IntersectWith(LinearEntity3d linearEntity, Tolerance tolerance) with t... |
| `IntersectWith(LinearEntity3d, Tolerance)` | Computes the intersections with a linear entity. |
| `IsClosed` | This method calls Cylinder.IsClosed(Tolerance tolerance) with tolerance set to Global. |
| `IsClosed(Tolerance)` | Returns flag indicating if cylindrical segment is a full circular cylinder with respect to the to... |
| `Set(Double, Point3d, Vector3d, Vector3d, Interval, Double, Double)` | Changes cylinder definition to satisfy the input data. |
| `Set(Double, Point3d, Vector3d)` | Changes cylinder definition to satisfy the input data. |
| `SetAngles(Double, Double)` | Changes cylinder definition to satisfy the input data. |

---

### `EllipticalArc2d`
> This .NET class wraps the AcGeEllipArc2d ObjectARX class.

**Constructors:**

- `EllipticalArc2d(Point2d, Vector2d, Vector2d, Double, Double, Double, Double)` — Constructs an ellipse with the specified center, major and minor axes, major and minor radii, and start and end angles.
- `EllipticalArc2d(Point2d, Vector2d, Vector2d, Double, Double)` — Constructs a full ellipse with the specified center, major and minor axes, and major and minor radii.
- `EllipticalArc2d(CircularArc2d)` — Constructs a 2D ellipse that is identical to the input circular arc.
- `EllipticalArc2d()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Center` | Returns the center point of the ellipse. |
| `EndAngle` | Returns the angle of the endpoint of the ellipse. |
| `EndPoint` | Returns the endpoint of the ellipse. |
| `IsClockWise` | Determines if the orientation of an ellipse is clockwise or counterclockwise. |
| `MajorAxis` | Returns the major axis vector of the ellipse. |
| `MajorRadius` | Accesses the major radius of the ellipse. |
| `MinorAxis` | Returns the minor axis vector of the ellipse. |
| `MinorRadius` | Accesses the minor radius of the ellipse. |
| `StartAngle` | Returns the angle of the ellipse start point. |
| `StartPoint` | Returns the start point of the ellipse. |

**Methods:**

| Method | Description |
|--------|-------------|
| `IntersectWith(LinearEntity2d)` | This method calls EllipticalArc2d.IntersectWith(LinearEntity2d line, Tolerance tolerance) with to... |
| `IntersectWith(LinearEntity2d, Tolerance)` | Determines if the input line intersects the ellipse. |
| `IsCircular` | This method calls EllipticalArc2d.IsCircular(Tolerance tolerance) with tolerance set to Global. |
| `IsCircular(Tolerance)` | Determines if an ellipse is a circular arc. |
| `IsInside(Point2d)` | This method calls EllipticalArc2d.IsInside(Point2d point, Tolerance tolerance) with tolerance set... |
| `IsInside(Point2d, Tolerance)` | Determines whether the input point lies inside the ellipse. |
| `Set(CircularArc2d)` | Changes the definition of the ellipse to be identical to the input circular arc. |
| `Set(Point2d, Vector2d, Vector2d, Double, Double, Double, Double)` | Changes the definition of the ellipse to have the specified center, major and minor axes, major a... |
| `Set(Point2d, Vector2d, Vector2d, Double, Double)` | Changes the definition of the ellipse to a full ellipse with the specified center, major and mino... |
| `SetAngles(Double, Double)` | Changes the start point and endpoint of the ellipse by resetting the angles of the start point an... |
| `SetAxes(Vector2d, Vector2d)` | Resets the major and minor axes of the ellipse. |

---

### `EllipticalArc3d`
> This .NET class wraps the AcGeEllipArc3d ObjectARX class.

**Constructors:**

- `EllipticalArc3d(Point3d, Vector3d, Vector3d, Double, Double, Double, Double)` — Constructs an ellipse with the specified center, major and minor axes, major and minor radii, and start and end angles.
- `EllipticalArc3d(Point3d, Vector3d, Vector3d, Double, Double)` — Constructs a full ellipse with the specified center, major and minor axes, and major and minor radii.
- `EllipticalArc3d()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Center` | Returns the center point of the ellipse. |
| `EndAngle` | Returns the angle of the endpoint of the ellipse. |
| `EndPoint` | Returns the endpoint of the ellipse. |
| `MajorAxis` | Returns the major axis vector of the ellipse. |
| `MajorRadius` | Accesses the major radius of the ellipse. |
| `MinorAxis` | Returns the minor axis vector of the ellipse. |
| `MinorRadius` | Accesses the minor radius of the ellipse. |
| `Normal` | Returns the normal vector of the ellipse. |
| `StartAngle` | Returns the angle of the ellipse start point. |
| `StartPoint` | Returns the start point of the ellipse. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ClosestPointToPlane(PlanarEntity)` | This method calls EllipticalArc3d.ClosestPointToPlane(PlanarEntity plane, Tolerance tolerance) wi... |
| `ClosestPointToPlane(PlanarEntity, Tolerance)` | Returns the point on this ellipse that is closest to the given plane. |
| `GetPlane` | Returns the infinite plane in which the ellipse lies. |
| `IntersectWith(PlanarEntity)` | This method calls EllipticalArc3d.IntersectWith(PlanarEntity plane, Tolerance tolerance) with tol... |
| `IntersectWith(PlanarEntity, Tolerance)` | Determines if the input plane intersects the ellipse. |
| `IntersectWith(LinearEntity3d)` | This method calls EllipticalArc3d.IntersectWith(LinearEntity3d line, Tolerance tolerance) with to... |
| `IntersectWith(LinearEntity3d, Tolerance)` | Determines if the input line intersects the ellipse. |
| `IsCircular` | This method calls EllipticalArc3d.IsCircular(Tolerance tolerance) with tolerance set to Global. |
| `IsCircular(Tolerance)` | Determines if ellipse is a circular arc. |
| `IsInside(Point3d)` | This method calls EllipticalArc3d.IsInside(Point3d pointValue, Tolerance tolerance) with toleranc... |
| `IsInside(Point3d, Tolerance)` | Determines whether the input point lies inside the ellipse. |
| `ProjectedIntersectWith(LinearEntity3d, Vector3d)` | This method calls EllipticalArc3d.ProjectedIntersectWith(LinearEntity3d line, Vector3d projection... |
| `ProjectedIntersectWith(LinearEntity3d, Vector3d, Tolerance)` | Finds the points on the ellipse and line that projects to the same point when projected onto a pl... |
| `Set(Point3d, Vector3d, Vector3d, Double, Double, Double, Double)` | Changes the definition of the ellipse to have the specified center, major and minor axes, major a... |
| `Set(Point3d, Vector3d, Vector3d, Double, Double)` | Changes the definition of the ellipse to be a full ellipse with the specified center, major and m... |
| `SetAngles(Double, Double)` | Changes the start point and endpoint of the ellipse by resetting the angles of the start point an... |
| `SetAxes(Vector3d, Vector3d)` | Resets the major and minor axes of the ellipse. |

---

### `Entity2d`
> This .NET class wraps the AcGeEntity2d ObjectARX class.

**Methods:**

| Method | Description |
|--------|-------------|
| `Clone` | Returns a copy of this object. |
| `IsEqualTo(Entity2d)` | This method calls Entity2d.IsEqualTo(Entity2d entity, Tolerance tolerance) with tolerance set to ... |
| `IsEqualTo(Entity2d, Tolerance)` | Determines if two entities are equal to each other. |
| `IsOn(Point2d)` | This method calls Entity2d.IsOn(Point2d point, Tolerance tolerance) with tolerance set to Global. |
| `IsOn(Point2d, Tolerance)` | Returns true if point lies on entity; otherwise, returns false. |
| `Mirror(Line2d)` | Transforms the entity by mirroring it across the input line. |
| `RotateBy(Double, Point2d)` | Rotates the entity about the input point by the input angle. |
| `ScaleBy(Double, Point2d)` | Scales the entity about the input point by the input scale factor. |
| `TransformBy(Matrix2d)` | Transforms the entity by applying the input matrix. |
| `TranslateBy(Vector2d)` | Translates the entity by the input vector. |

---

### `Entity3d`
> This .NET class wraps the AcGeEntity3d ObjectARX class.

**Methods:**

| Method | Description |
|--------|-------------|
| `Clone` | Returns a copy of this object. |
| `IsEqualTo(Entity3d)` | This method calls Entity3d.IsEqualTo(Entity3d entity, Tolerance tolerance) with tolerance set to ... |
| `IsEqualTo(Entity3d, Tolerance)` | Determines if two entities are equal to each other. |
| `IsOn(Point3d)` | This method calls Entity3d.IsOn(Point3d point, Tolerance tolerance) with tolerance set to Global. |
| `IsOn(Point3d, Tolerance)` | Returns true if point lies on entity; otherwise, returns false. |
| `Mirror(Plane)` | Transforms the entity by mirroring it across the input plane. |
| `RotateBy(Double, Vector3d, Point3d)` | Rotates the entity by the input angle about the line defined by the input point and vector. |
| `ScaleBy(Double, Point3d)` | Scales the entity about the input point by the input scale factor. |
| `TransformBy(Matrix3d)` | Transforms the entity by applying the input matrix. |
| `TranslateBy(Vector3d)` | Translates the entity by the input vector. |

---

### `ErrorCondition`
> This .NET class wraps the AcGe::ErrorCondition ObjectARX class.

---

### `ExternalBoundedSurface`
> This .NET class wraps the AcGeExternalBoundedSurface ObjectARX class.

**Constructors:**

- `ExternalBoundedSurface()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `BaseSurface` | Provides access to the unbounded surface geometry (that is, unbounded other than by the parametri... |
| `ExternalBaseSurface` | Access to the external entity in its native form. |
| `ExternalSurfaceDefinition` | Accesses the external surface definition associated with this object. |
| `ExternalSurfaceKind` | Provides information concerning the native system in which the external bounded surface definitio... |
| `IsCone` | Determines the type of the unbounded base surface. |
| `IsCylinder` | Determines the type of the unbounded base surface. |
| `IsDefined` | Determines whether the instance is empty. |
| `IsExternalSurface` | Determines the type of the unbounded base surface. |
| `IsNurbs` | Determines the type of the unbounded base surface. |
| `IsOwnerOfSurface` | Determines whether this instance owns its definition data. |
| `IsPlane` | Determines the type of the unbounded base surface. |
| `IsSphere` | Determines the type of the unbounded base surface. |
| `IsTorus` | Determines the type of the unbounded base surface. |
| `NumContours` | Returns the number of curve boundaries on this surface. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetContours` | Provides access to the curve boundary geometry for the boundaries on the surface. |
| `Set(IntPtr, ExternalEntityKind)` | Resets the definition of an instance of this class. |
| `SetToOwnSurface` | Forces this instance to own its definition data. |

---

### `ExternalCurve2d`
> This .NET class wraps the AcGeExternalCurve2d ObjectARX class.

**Constructors:**

- `ExternalCurve2d()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ExternalCurve` | Provides access to the external entity in its native form. |
| `ExternalCurveKind` | Provides information concerning the native system in which the external curve definition was crea... |
| `IsDefined` | Determines whether the instance is empty. |
| `IsNurbCurve` | Determines whether the external curve instance can be represented by a curve definition that is n... |
| `IsOwnerOfCurve` | Determines whether this instance owns its definition data. |
| `NurbCurve` | Returns gelib native representation for the external curve. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Set(IntPtr, ExternalEntityKind)` | Method to reset the definition of an instance of this class. |
| `SetToOwnCurve` | Forces this instance to own its definition data. |

---

### `ExternalCurve3d`
> This .NET class wraps the AcGeExternalCurve3d ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `ExternalCurveKind` | Provides information concerning the native system in which the external curve definition was crea... |
| `IsCircularArc` | Determines whether the external curve instance can be represented by a curve definition that is n... |
| `IsDefined` | Determines whether the instance is empty. |
| `IsEllipticalArc` | Determines whether the external curve instance can be represented by a curve definition that is n... |
| `IsLine` | Determines whether the external curve instance can be represented by a curve definition that is n... |
| `IsLineSegment` | Determines whether the external curve instance can be represented by a curve definition that is n... |
| `IsNativeCurve` | Certain external curve definition may have corresponding native gelib representations. |
| `IsNurbCurve` | Determines whether the external curve instance can be represented by a curve definition that is n... |
| `IsRay` | Assesses if the curve is a ray. |
| `NativeCurve` | Returns gelib native representation for the external curve. |

---

### `ExternalEntityKind`
> This .NET enum wraps the AcGe::ExternalEntityKind ObjectARX enum.

---

### `ExternalSurface`
> This .NET class wraps the AcGeExternalSurface ObjectARX class.

**Constructors:**

- `ExternalSurface()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ExternalSurfaceDefiniton` | Returns the pointer to the external bounded surface definition. |
| `ExternalSurfaceKind` | Provides information concerning the native system in which the external bounded surface definitio... |
| `IsCone` | Returns true if the external surface is a cone, else false. |
| `IsCylinder` | Returns true if the external surface is a cylinder, else false. |
| `IsDefined` | Determines whether the instance is empty. |
| `IsNativeSurface` | Allows the caller to obtain native gelib representations for an instance of external surface. |
| `IsNurbSurface` | Determines whether the external surface instance can be represented by a surface definition that ... |
| `IsOwnerOfSurface` | Determines whether this instance owns its definition data. |
| `IsPlane` | Determines whether the external surface instance can be represented by a surface definition that ... |
| `IsSphere` | Returns true if the external surface is a sphere, else false. |
| `IsTorus` | Returns true if the external surface is a torus, else false. |
| `nativeSurface` | Allows the caller to obtain native gelib representations for an instance of external surface. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Set(IntPtr, ExternalEntityKind)` | Resets the definition of an instance of this class. |
| `SetToOwnSurface` | Forces this instance to own its definition data. |

---

### `Interval`
> This .NET class wraps the AcGeInterval ObjectARX class.

**Constructors:**

- `Interval(Interval)` — Copy constructor.
- `Interval(Boolean, Double, Double)` — Constructor that creates an interval with the upper bound equal to bound.
- `Interval(Double, Double, Double)` — Constructor that creates the finite interval with the lower bound equal to lower and the upper bound equal to upper.
- `Interval(Double)` — Constructor that creates the infinite (in both directions) interval and sets the boundary tolerance to the value tolerance.

**Properties:**

| Property | Description |
|----------|-------------|
| `Element` | . |
| `IsBounded` | Returns true if this interval is bounded in both directions. |
| `IsBoundedAbove` | Returns true if this interval is bounded above. |
| `IsBoundedBelow` | Returns true if this interval is bounded below. |
| `IsSingleton` | Returns true if this interval is bounded and the lower bound is equal to the upper bound within t... |
| `IsUnbounded` | Returns true, if this interval is unbounded in either one of two directions. |
| `Length` | Returns the length of this interval if it is bounded and -1 otherwise. |
| `LowerBound` | Returns the lower bound of this interval, which is meaningful only if this interval is bounded be... |
| `Tolerance` | Returns the boundary tolerance of this interval. |
| `Unbounded` | Interval unbounded in either one of two directions. |
| `UpperBound` | Returns the upper bound of this interval. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Contains(Double)` | Returns true if the value value belongs to this interval with the boundary tolerance of this inte... |
| `Contains(Interval)` | Returns true if the interval otherInterval belongs to this interval with the boundary tolerance o... |
| `GetBounds` | Returns lower and upper bounds of this interval. |
| `GetMerge(Interval)` | The output argument result returns the smallest interval that contains both this interval and the... |
| `IntersectWith(Interval)` | Returns true and the intersection of this interval and the interval otherInterval in the output a... |
| `IsContinuousAtUpper(Interval)` | Returns true if this interval is bounded above, the interval otherInterval is bounded below, and ... |
| `IsDisjoint(Interval)` | Returns true, if this interval does not intersect the interval otherInterval is bounded within th... |
| `IsEqualAtLower(Double)` | Returns true if this interval is bounded below and its lower bound is equal to the value within t... |
| `IsEqualAtLower(Interval)` | Returns true if both this interval and the interval otherInterval are either unbounded below or b... |
| `IsEqualAtUpper(Double)` | Returns true if this interval is bounded above and its upper bound is equal to the value within t... |
| `IsEqualAtUpper(Interval)` | Returns true if both this interval and the interval otherInterval are either unbounded above or b... |
| `IsOverlapAtUpper(Interval, Interval)` | Returns true if this interval is bounded above, the interval otherInterval is bounded below, both... |
| `IsPeriodicallyOn(Double, Double)` | Returns true if there exists an integer N such that this interval contains the value val + N * pe... |
| `Subtract(Interval)` | The empty result is indicated by a return value of 0. |

---

### `KnotCollection`
> Represents a collection of Knots.

**Constructors:**

- `KnotCollection()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | Returns the number of items in the collection. |
| `EndParameter` | Returns end parameter of the collection. |
| `NumberOfIntervals` | Returns the number of interval associated with the collection. |
| `StartParameter` | Returns end parameter of the collection. |
| `Tolerance` | Returns the Tolerance property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(Double)` | Adds the object represented by value to this collection. |
| `Clear` | Removes all objects from the collection. |
| `Contains(Double)` | Returns a value indicating whether the collection contains an object that matches value. |
| `CopyTo(Double[], Int32)` | Copies objects in array to this collection. |
| `GetDistinctKnots` | Computes a sequence of all knot values from this collection without repetitions. |
| `GetEnumerator` | Returns an enumerator object for this collection. |
| `GetInterval(Int32, Double, Interval)` | Returns the non-zero length intervals between knots. |
| `GetMultiplicityAt(Int32)` | Returns knot multiplicity of the knot value specified by index i. |
| `Insert(Int32, Double)` | Inserts value at position index in the collection. |
| `IsOn(Double)` | Returns true if knot is a knot value of this knot collection to its tolerance. |
| `RemoveAt(Int32)` | Removes the object whose index in the collection is index. |
| `Reverse` | Performs a linear transformation on the knot sequence so the first knot is mapped to the maximal ... |
| `SetRange(Double, Double)` | Sets the range of collection between lower and upper parameter. |
| `Split(Double, Int32, Int32)` | Splits knot sequence at the specified parameter value. |

---

### `KnotParameterizationEnum`
> This wraps the ObjectARX KnotParameterization enumeration.

---

### `Line2d`
> This .NET class wraps the AcGeLine2d ObjectARX class.

**Constructors:**

- `Line2d(Point2d, Point2d)` — Constructs an unbounded line that passes through point1 and point2.
- `Line2d(Point2d, Vector2d)` — Constructs an unbounded line that passes through point and has a direction of vector.
- `Line2d()` — Default constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `Set(Point2d, Point2d)` | Changes the definition of the line to pass through point1 and point2. |
| `Set(Point2d, Vector2d)` | Changes the definition of the line to pass through point in the direction of vector. |

---

### `Line2dCollection`
> This class provides a container for Autodesk.AutoCAD.Geometry.Line2d objects.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | Returns the number of objects in this collection. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(Line2d)` | Adds the object represented by value to this collection. |
| `Clear` | Removes all objects from the collection. |
| `Contains(Line2d)` | Returns a value indicating whether the collection contains an object that matches value. |
| `CopyTo(Line2d[], Int32)` | Copies objects in array to this collection starting from index. |
| `GetEnumerator` | Returns an enumerator object for this collection. |
| `IndexOf(Line2d)` | Returns the 0-based index of the collection item that matches value. |
| `Insert(Int32, Line2d)` | Inserts value at position index in the collection. |
| `Remove(Line2d)` | Removes the object represented by value from this collection. |
| `RemoveAt(Int32)` | Removes the object whose index in the collection is index. |

---

### `Line3d`
> This .NET class wraps the AcGeLine3d ObjectARX class.

**Constructors:**

- `Line3d(Point3d, Point3d)` — Constructs an unbounded line that passes through point1 and point2.
- `Line3d(Point3d, Vector3d)` — Constructs an unbounded line that passes through pnt and has a direction of vec.
- `Line3d()` — Default constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `Set(Point3d, Point3d)` | Changes the definition of the line to pass through point1 and point2. |
| `Set(Point3d, Vector3d)` | Changes the definition of the line to pass through point in the direction of vector. |

---

### `LinearEntity2d`
> This .NET class wraps the AcGeLinearEnt2d ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Direction` | Returns direction vector of line. |
| `PointOnLine` | Returns an arbitrary point on the line. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetLine` | Returns an infinite line that is coincident with this line. |
| `GetPerpendicularLine(Point2d)` | Returns a line that is perpendicular to this line and passes through the input point. |
| `IntersectWith(LinearEntity2d)` | This method calls LinearEnt2d.IntersectWith(LinearEntity2d line, Tolerance tolerance) with tolera... |
| `IntersectWith(LinearEntity2d, Tolerance)` | Determines if two lines intersect and if so returns their intersection point. |
| `IsColinearTo(LinearEntity2d)` | This method calls LinearEnt2d.IsColinearTo(LinearEntity2d line, Tolerance tolerance) with toleran... |
| `IsColinearTo(LinearEntity2d, Tolerance)` | Determines if two lines are colinear. |
| `IsParallelTo(LinearEntity2d)` | This method calls LinearEnt2d.IsParallelTo(LinearEntity2d line, Tolerance tolerance) with toleran... |
| `IsParallelTo(LinearEntity2d, Tolerance)` | Determines if two lines are parallel. |
| `IsPerpendicularTo(LinearEntity2d)` | This method calls LinearEnt2d.IsPerpendicularTo(LinearEntity2d line, Tolerance tolerance) with to... |
| `IsPerpendicularTo(LinearEntity2d, Tolerance)` | Determines if two lines are perpendicular to each other. |
| `Overlap(LinearEntity2d)` | Overloads for the LinearEntity2d.Overlap method. |
| `Overlap(LinearEntity2d, Tolerance)` | Determines if two lines overlap and if so returns the line that coincides with their region of ov... |

---

### `LinearEntity3d`
> This .NET class wraps the AcGeLinearEnt3d ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Direction` | Returns direction vector of line. |
| `PointOnLine` | Returns an arbitrary point on the line. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetLine` | Returns an infinite line that is coincident with this line. |
| `GetPerpendicularPlane(Point3d)` | Returns a plane that is perpendicular to this line and passes through the input point. |
| `IntersectWith(PlanarEntity)` | This method calls LinearEntity3d.IntersectWith(PlanarEntity plane, Tolerance tolerance) with tole... |
| `IntersectWith(PlanarEntity, Tolerance)` | Determines if line intersects input plane and if so returns their intersection point. |
| `IntersectWith(LinearEntity3d)` | This method calls LinearEntity3d.IntersectWith(LinearEntity3d line, Tolerance tolerance) with tol... |
| `IntersectWith(LinearEntity3d, Tolerance)` | Determines if two lines intersect and if so returns their intersection point. |
| `IsColinearTo(LinearEntity3d)` | This method calls LinearEntity3d.IsColinearTo(LinearEntity3d line, Tolerance tolerance) with tole... |
| `IsColinearTo(LinearEntity3d, Tolerance)` | Determines if two lines are colinear. |
| `IsOn(Plane)` | This method calls LinearEntity3d.IsOn(Plane plane, Tolerance tolerance) with tolerance set to Glo... |
| `IsOn(Plane, Tolerance)` | Determines if line lies on input plane. |
| `IsParallelTo(PlanarEntity)` | This method calls LinearEntity3d.IsParallelTo(PlanarEntity plane, Tolerance tolerance) with toler... |
| `IsParallelTo(PlanarEntity, Tolerance)` | Determines if line is parallel to input plane. |
| `IsParallelTo(LinearEntity3d)` | This method calls LinearEntity3d.IsParallelTo(LinearEntity3d line, Tolerance tolerance) with tole... |
| `IsParallelTo(LinearEntity3d, Tolerance)` | Determines if two lines are parallel. |
| `IsPerpendicularTo(PlanarEntity)` | Determines if two lines are perpendicular. |
| `IsPerpendicularTo(PlanarEntity, Tolerance)` | Determines if line is perpendicular to input plane. |
| `IsPerpendicularTo(LinearEntity3d)` | This method calls LinearEntity3d.IsPerpendicularTo(LinearEntity3d line, Tolerance tolerance) with... |
| `IsPerpendicularTo(LinearEntity3d, Tolerance)` | Determines if two lines are perpendicular. |
| `Overlap(LinearEntity3d)` | This method calls LinearEntity3d.Overlap(LinearEntity3d line, Tolerance tolerance) with tolerance... |
| `Overlap(LinearEntity3d, Tolerance)` | Determines if two lines overlap and if so returns the line that coincides with their region of ov... |
| `ProjectedIntersectWith(LinearEntity3d, Vector3d)` | This method calls LinearEntity3d.ProjectedIntersectWith(LinearEntity3d line, Vector3d projectionD... |
| `ProjectedIntersectWith(LinearEntity3d, Vector3d, Tolerance)` | Finds the points on the two lines which project into the same point when projected onto a plane w... |

---

### `LineSegment2d`
> This .NET class wraps the AcGeLineSeg2d ObjectARX class.

**Constructors:**

- `LineSegment2d(Point2d, Vector2d)` — Constructs a line segment whose start point is point and whose endpoint is point+vector.
- `LineSegment2d(Point2d, Point2d)` — Constructs a line segment between point1 and point2.
- `LineSegment2d()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `EndPoint` | Returns the endpoint of the line segment. |
| `Length` | Returns the length of the line segment (the distance between the start point and endpoint). |
| `MidPoint` | Returns the midpoint of the line segment. |
| `StartPoint` | Returns the start point of the line segment. |

**Methods:**

| Method | Description |
|--------|-------------|
| `BaryComb(Double)` | Returns the point that is the weighted average of the start point and endpoint of the line segment. |
| `GetBisector` | Sets the input line to the unbounded line that is perpendicular to the line segment and passes th... |
| `GetSegmentLength(Double, Double)` | This method calls LineSegment2d.GetSegmentLength(Double fromParameter, Double toParameter, Tolera... |
| `GetSegmentLength(Double, Double, Tolerance)` | Returns the segment length based on the staring and ending point parameter. |
| `Set(Curve2d, Point2d, Double)` | Changes the definition of the line segment so that the line segment passes through the input poin... |
| `Set(Curve2d, Curve2d, Double, Double)` | Changes the definition of the line segment so that the line segment is tangent to the two input c... |
| `Set(Point2d, Point2d)` | Changes the definition of the line segment so that the start point is point1 and the endpoint is ... |
| `Set(Point2d, Vector2d)` | Changes the definition of the line segment so that the start point is point and the endpoint is p... |

---

### `LineSegment3d`
> This .NET class wraps the AcGeLineSeg3d ObjectARX class.

**Constructors:**

- `LineSegment3d(Point3d, Point3d)` — Constructs a line segment between point1 and point2.
- `LineSegment3d(Point3d, Vector3d)` — Constructs a line segment whose start point is point and whose endpoint is point+vector.
- `LineSegment3d()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `EndPoint` | Returns the endpoint of the line segment. |
| `Length` | Returns the length of the line segment (the distance between the start point and endpoint). |
| `MidPoint` | Returns the midpoint of the line segment. |
| `StartPoint` | Returns the start point of the line segment. |

**Methods:**

| Method | Description |
|--------|-------------|
| `BaryComb(Double)` | Returns the point that is the weighted average of the start and end points of the line segment. |
| `GetBisector` | Sets the input plane to the unbounded plane that is perpendicular to the line segment and passes ... |
| `Set(Curve3d, Point3d, Double)` | Changes the definition of the line segment so that the line segment passes through the input poin... |
| `Set(Curve3d, Curve3d, Double, Double)` | Changes the definition of the line segment so that the line segment is tangent to the two input c... |
| `Set(Point3d, Point3d)` | Changes the definition of the line segment so that the start point is point1 and the endpoint is ... |
| `Set(Point3d, Vector3d)` | Changes the definition of the line segment so that the start point is point and the endpoint is p... |

---

### `Matrix2d`
> This .NET class wraps the AcGeMatrix2d ObjectARX class.

**Constructors:**

- `Matrix2d(Double[])` — This constructor creates a 2D matrix based on values in an array.

**Properties:**

| Property | Description |
|----------|-------------|
| `CoordinateSystem2d` | This function returns the origin and axes of the coordinate system to which this matrix maps the ... |
| `Translation` | Returns the translation part of this matrix. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AlignCoordinateSystem(Point2d, Vector2d, Vector2d, Point2d, Vector2d, Vector2d)` | Returns matrix that maps the coordinate system with the origin fromOrigin and the axes fromE0 and... |
| `Displacement(Vector2d)` | Returns the displacement vector. |
| `Equals(Object)` | Returns true if each column of this matrix is equal to the corresponding object matrix column. |
| `GetDeterminant` | Returns the determinant of the matrix. |
| `GetHashCode` | Returns the hash code for this object. |
| `GetScale` | Returns scale factor of matrix. |
| `Inverse` | Returns inverse of this matrix. |
| `IsConformal(Matrix2dInfo)` | Returns true if the columns of the linear part of this matrix are perpendicular to each other as ... |
| `IsEqualTo(Matrix2d)` | This method calls Matrix2d.IsEqualTo(Matrix2d a, Tolerance tolerance) with tolerance set to Global. |
| `IsEqualTo(Matrix2d, Tolerance)` | Returns true if each column of this matrix is equal to the corresponding column of the matrix mat... |
| `IsScaledOrtho` | This method calls Matrix2d.IsScaledOrtho(Tolerance tolerance) with tolerance set to Global. |
| `IsScaledOrtho(Tolerance)` | Returns true if the columns of the linear part of this matrix are perpendicular to each other as ... |
| `IsSingular` | This method calls Matrix2d.IsSingular(Tolerance tolerance) with tolerance set to Global. |
| `IsSingular(Tolerance)` | Returns true if either of the vectors e0, e1 returned by the function getCoordSystem(origin,e0,e1... |
| `IsUniscaledOrtho` | This method calls Matrix2d.IsUniscaledOrtho(Tolerance tolerance) with tolerance set to Global. |
| `IsUniscaledOrtho(Tolerance)` | Returns true if the columns of the linear part of this matrix are perpendicular to each other as ... |
| `Mirroring(Line2d)` | Returns the matrix of mirroring with respect to line. |
| `Mirroring(Point2d)` | Returns the matrix of mirroring with respect to point. |
| `Multiply(Matrix2d)` | Multiplies this object with Matrix2d object. |
| `op_Equality(Matrix2d, Matrix2d)` | Returns true if a equals b. |
| `op_Inequality(Matrix2d, Matrix2d)` | Returns true if a does not equal b. |
| `op_Multiply(Matrix2d, Matrix2d)` | Returns matrices a times b. |
| `PostMultiplyBy(Matrix2d)` | Sets this matrix to the product (this matrix) * rightSide. |
| `PreMultiplyBy(Matrix2d)` | Sets this matrix to the product leftSide * (this matrix). |
| `Rotation(Double, Point2d)` | Returns the matrix of the rotation by angle angle around the point center. |
| `Scaling(Double, Point2d)` | Returns the matrix of uniform scaling by scale factor scaleAll with respect to the point center. |
| `ToArray` | This method returns this matrix as a 1-dimensional array containing 9 elements of type System.Dou... |
| `ToString(String, IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |
| `Transpose` | Returns the matrix that is the result of transposition of this matrix. |

---

### `Matrix2dBuilder`
> This class is required to build instances of Autodesk.AutoCAD.Geometry.Matrix2d , which is an immutable value type.

**Constructors:**

- `Matrix2dBuilder(Matrix2d)` — Constructs a new builder based on an existing matrix.
- `Matrix2dBuilder()` — Default constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `ToMatrix2d` | Returns the Matrix2d object built using this object. |

---

### `Matrix2dInfo`
> This value type encapsulates the data returned by the Matrix2d.IsConformal() ObjectARX function.

**Properties:**

| Property | Description |
|----------|-------------|
| `Angle` | Returns the Angle property value. |
| `IsMirror` | Returns the IsMirror property value. |
| `Reflex` | Returns the Reflex property value. |
| `Scale` | Returns scale factor of matrix. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `IsEqualTo(Matrix2dInfo)` | Compares this object to other object and returns true if they are equal. |
| `IsEqualTo(Matrix2dInfo, Tolerance)` | This method tests a against this object for equivalency within the tolerance range specified by t... |
| `op_Equality(Matrix2dInfo, Matrix2dInfo)` | Returns true if a is equal to b. |
| `op_Inequality(Matrix2dInfo, Matrix2dInfo)` | Returns true if a does not equal b. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |

---

### `Matrix3d`
> This .Net class wraps AcGeMatrix3d ObjectARX class.

**Constructors:**

- `Matrix3d(Double[])` — This constructor creates a 3D matrix based on values in an array.

**Properties:**

| Property | Description |
|----------|-------------|
| `CoordinateSystem3d` | Returns this matrix to the matrix which maps the standard coordinate system with the origin (0, 0... |
| `Identity` | Returns the reference to identity matrix. |
| `Normal` | Takes the absolute value of each element of the upper 3x3 of the matrix and returns the absolute ... |
| `Translation` | Returns the matrix of the translation by the vector that defines the translation. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AlignCoordinateSystem(Point3d, Vector3d, Vector3d, Vector3d, Point3d, Vector3d, Vector3d, Vector3d)` | Returns matrix that maps coordinate system with the origin fromOrigin and the axes fromXAxis, fro... |
| `Displacement(Vector3d)` | Returns the displacement vector. |
| `Equals(Object)` | Returns true if this matrix is equal to the corresponding column of the object matrix. |
| `GetDeterminant` | Gets the determinant of the matrix. |
| `GetHashCode` | Returns the hash code for this object. |
| `GetScale` | Returns scale factor of matrix. |
| `Inverse` | Returns inverse matrix. |
| `IsEqualTo(Matrix3d)` | This method calls Matrix3d.IsEqualTo(Matrix3d mat, Tolerance tolerance) with tolerance set to Glo... |
| `IsEqualTo(Matrix3d, Tolerance)` | Returns true if each column of this matrix is equal to the corresponding column of the matrix mat... |
| `IsInverse(Matrix3d)` | This method calls Matrix3d.IsInverse(Matrix3d inv, Tolerance tolerance) with tolerance set to Glo... |
| `IsInverse(Matrix3d, Tolerance)` | Returns true if the matrix is an inverse matrix. |
| `IsScaledOrtho` | This method calls Matrix3d.IsScaledOrtho(Tolerance tolerance) with tolerance set to Global. |
| `IsScaledOrtho(Tolerance)` | Returns true if the columns of the linear part of this matrix are perpendicular to each other as ... |
| `IsSingular` | This method calls Matrix3d.IsSingular(Tolerance tolerance) with tolerance set to Global. |
| `IsSingular(Tolerance)` | Returns true if either of the vectors e0, e1, e2 returned by the function getCoordSystem(origin,e... |
| `IsUniscaledOrtho` | This method calls Matrix3d.IsUniscaledOrtho(Tolerance tolerance) with tolerance set to Global. |
| `IsUniscaledOrtho(Tolerance)` | Returns true if the columns of the linear part of this matrix are perpendicular to each other as ... |
| `Mirroring(Point3d)` | Returns the matrix of mirroring with respect to pointValue. |
| `Mirroring(Plane)` | Returns the matrix of mirroring with respect to plane. |
| `Mirroring(Line3d)` | Returns the matrix of mirroring with respect to line. |
| `op_Equality(Matrix3d, Matrix3d)` | Returns true if a equals b. |
| `op_Inequality(Matrix3d, Matrix3d)` | Returns true if a does not equal b. |
| `op_Multiply(Matrix3d, Matrix3d)` | Returns matrices a times b. |
| `PlaneToWorld(Vector3d)` | Returns the matrix transformation from plane to world coordinates, using the normal to the plane. |
| `PlaneToWorld(Plane)` | Returns the matrix transformation from plane to world coordinates. |
| `PostMultiplyBy(Matrix3d)` | Sets this matrix to the product (this matrix) * rightSide. |
| `PreMultiplyBy(Matrix3d)` | Sets this matrix to the product leftSide * (this matrix). |
| `Projection(Plane, Vector3d)` | Returns the matrix of the parallel projection into the plane projectionPlane. |
| `Rotation(Double, Vector3d, Point3d)` | Returns the matrix of the rotation by angle angle around the axis with vector axis passing throug... |
| `Scaling(Double, Point3d)` | Returns the matrix of uniform scaling by scale factor scaleAll with respect to the point center. |
| `ToArray` | This method returns this matrix as a 1-dimensional array containing 16 elements of type System.Do... |
| `ToString(String, IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |
| `Transpose` | Returns the matrix that is the result of transposition of this matrix. |
| `WorldToPlane(Vector3d)` | Creates a transformation matrix to transform points from WCS to plane coordinate system. |
| `WorldToPlane(Plane)` | Creates a transformation matrix to transform points from WCS to plane coordinate system. |

---

### `Matrix3dBuilder`
> This class is required to build instances of Autodesk.AutoCAD.Geometry.Matrix3d , which is an immutable value type.

**Constructors:**

- `Matrix3dBuilder(Matrix3d)` — Constructs a new builder based on an existing matrix.
- `Matrix3dBuilder()` — Default constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `ToMatrix3d` | Returns the Matrix3d object built using this object. |

---

### `NurbCurve2d`
> This .NET class wraps AcGeNurbCurve2d ObjectARX class.

**Constructors:**

- `NurbCurve2d(LineSegment2d)` — Constructs spline representing a line segment.
- `NurbCurve2d(EllipticalArc2d)` — Constructs spline geometrically identical to an elliptic arc.
- `NurbCurve2d(Point2dCollection)` — Constructs a 2D polynomial spline interpolating a given array if 2D points within a global tolerance.
- `NurbCurve2d(Point2dCollection, Tolerance)` — Constructs a 2D polynomial spline interpolating a given array if 2D points within given tolerance.
- `NurbCurve2d(Point2dCollection, Vector2d, Vector2d, Boolean, Boolean, KnotParameterizationEnum)` — This wraps AcGeNurbCurve2d::AcGeNurbCurve2d (const AcGePoint2dArray&amp; fitPoints, const AcGeVector2d&amp; startTangent, const AcGeVector2d&amp; endTangent, Adesk::Boolean startTangentDefined = Adesk::kTrue, Adesk::Boolean endTangentDefined = Adesk::kTrue, const AcGeTol&amp; fitTolerance = AcGeContext::gTol) method.
- `NurbCurve2d(Point2dCollection, Vector2d, Vector2d, Boolean, Boolean, KnotParameterizationEnum, Tolerance)` — This wraps AcGeNurbCurve2d::AcGeNurbCurve2d (const AcGePoint2dArray&amp; fitPoints, const AcGeVector2d&amp; startTangent, const AcGeVector2d&amp; endTangent, Adesk::Boolean startTangentDefined = Adesk::kTrue, Adesk::Boolean endTangentDefined = Adesk::kTrue, const AcGeTol&amp; fitTolerance = AcGeContext::gTol) method.
- `NurbCurve2d(Int32, KnotCollection, Point2dCollection, DoubleCollection, Boolean)` — Constructs a 2D rational spline by a knot vector, control points, and weights.
- `NurbCurve2d(Int32, KnotCollection, Point2dCollection, Boolean)` — This .NET method wraps the ObjectARX method.
- `NurbCurve2d()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `DefinitionData` | Returns all data that defines the spline. |
| `EvalMode` | Returns state of the current evaluation mode. |
| `FitData` | Returns all fit data used to construct the spline. |
| `FitKnotParameterization` | This wraps AcGeNurbCurve2d::getFitKnotParameterization and AcGeNurbCurve2d::setFitKnotParameteriz... |
| `FitTolerance` | Returns the fit tolerance used to construct the spline. |
| `NumFitPoints` | Returns the number of fit points used to construct the spline. |
| `NumWeights` | Returns number of weights for the spline. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddControlPointAt(Double, Point2d, Double)` | This wraps AcGeNurbCurve2d::addControlPointAt(double newKnot, const AcGePoint2d&amp; point, doubl... |
| `AddFitPointAt(Int32, Point2d)` | If spline was not created with fit data, this function returns false. |
| `AddKnot(Double)` | Adds new knot to the spline knot sequence. |
| `DeleteControlPointAt(Int32)` | This wraps AcGeNurbCurve2d::deleteControlPointAt(int index) method. |
| `DeleteFitPointAt(Int32)` | If spline was not created with fit data, this function returns false. |
| `ElevateDegree(Int32)` | The degree of the spline is increased by the specified amount. |
| `GetFitPointAt(Int32)` | Returns the fit point corresponding to the specified index. |
| `GetFitTangents` | Returns the fit tangents of spline. |
| `GetParametersOfC1Discontinuity` | This method calls NurbCurve2d.GetParametersOfC1Discontinuity(Tolerance tolerance) with tolerance ... |
| `GetParametersOfC1Discontinuity(Tolerance)` | Returns parameter values of all points on the spline where the tangent vector is not continuous. |
| `GetParametersOfG1Discontinuity` | This method calls NurbCurve2d.GetParametersOfG1Discontinuity(Tolerance tolerance) with tolerance ... |
| `GetParametersOfG1Discontinuity(Tolerance)` | Returns parameter values of all points on the spline where the tangent vector is not continuous. |
| `GetWeightAt(Int32)` | Resets the weight of the specified control point. |
| `HardTrimByParams(Double, Double)` | Trims the spline to the new start and end parameters. |
| `InsertKnot(Double)` | Adds new knot to the spline knot sequence. |
| `JoinWith(NurbCurve2d)` | Recomputes spline by joining input spline to this spline. |
| `MakeClosed` | If the spline is not already closed, it is made closed by creating a periodic spline defined by t... |
| `MakeNonPeriodic` | Make a periodic spline non-periodic. |
| `MakeOpen` | If the spline is closed and if, 1) the spline is created by fit points, it is made open by removi... |
| `MakePeriodic` | Make a spline into a periodic spline. |
| `MakeRational(Double)` | If the spline is not already rational, then it is made rational and each control point is assigne... |
| `PurgeFitData` | Deletes all fit data used to construct the spline. |
| `SetEvaluateMode(Boolean)` | Resets the state of the evaluation mode in order turn the internal optimization on or off. |
| `SetFitData(Int32, Point2dCollection)` | This method calls NurbCurve2d.SetFitData(Int32 degree, Point2dCollection fitPoints, Tolerance fit... |
| `SetFitData(Int32, Point2dCollection, Tolerance)` | Recomputes the spline from the input fit points and makes it of the specified degree. |
| `SetFitData(KnotCollection, Point2dCollection, Vector2d, Vector2d, Boolean)` | This method calls NurbCurve2d.SetFitData(KnotCollection fitKnots, Point2dCollection fitPoints, Ve... |
| `SetFitData(KnotCollection, Point2dCollection, Vector2d, Vector2d, Tolerance, Boolean)` | Recomputes the spline from the input fit points, start and end tangents, and fit tolerance. The f... |
| `SetFitData(Point2dCollection, Vector2d, Vector2d, KnotParameterizationEnum, Tolerance)` | This wraps the AcGeNurbCurve2d::setFitData(const AcGePoint2dArray&amp; fitPoints, const AcGeVecto... |
| `SetFitData(Point2dCollection, Vector2d, Vector2d)` | This method calls NurbCurve2d.SetFitData(Point2dCollection fitPoints, Vector2d startTangent, Vect... |
| `SetFitData(Point2dCollection, Vector2d, Vector2d, Tolerance)` | Recomputes the spline from the input fit points, start and end tangents, and fit tolerance. |
| `SetFitPointAt(Int32, Point2d)` | If spline was not created with fit data, this function returns false. |
| `SetFitTangents(Vector2d, Vector2d)` | If spline was not created with fit data, this function returns false. |
| `SetWeightAt(Int32, Double)` | Resets the weight of the specified control point. |

---

### `NurbCurve2dData`
> This class contains data that defines a NurbCurve2d object.

**Properties:**

| Property | Description |
|----------|-------------|
| `ControlPoints` | Returns the ControlPoints property value. |
| `Degree` | Returns the Degree property value. |
| `Knots` | Returns the Knots property value. |
| `Periodic` | Returns the Periodic property value. |
| `Rational` | Returns the Rational property value. |
| `Weights` | Returns the Weights property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `IsEqualTo(NurbCurve2dData)` | Compares this object to a and returns true if they are equal. |
| `op_Equality(NurbCurve2dData, NurbCurve2dData)` | Returns true if a equals b. |
| `op_Inequality(NurbCurve2dData, NurbCurve2dData)` | Returns true if a does not equal b. |

---

### `NurbCurve2dFitData`
> This class contains the data returned by the NurbCurve2d.FitData property.

**Properties:**

| Property | Description |
|----------|-------------|
| `Degree` | Returns the Degree property value. |
| `EndTangent` | Returns the EndTangent property value. |
| `FitPoints` | Returns the FitPoints property value. |
| `FitTolerance` | Returns the FitTolerance property value. |
| `StartTangent` | Returns the StartTangent property value. |
| `TangentsExist` | Returns the TangentsExist property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `IsEqualTo(NurbCurve2dFitData)` | Compares this object to a and returns true if they are equal. |
| `op_Equality(NurbCurve2dFitData, NurbCurve2dFitData)` | Returns true if a equals b. |
| `op_Inequality(NurbCurve2dFitData, NurbCurve2dFitData)` | Returns true if a does not equal b. |

---

### `NurbCurve3d`
> This class represents non-uniform rational B-spline in 3D space.

**Constructors:**

- `NurbCurve3d(LineSegment3d)` — Constructs spline representing a line segment.
- `NurbCurve3d(EllipticalArc3d)` — Constructs spline geometrically identical to an elliptic arc.
- `NurbCurve3d(Point3dCollection)` — Constructs a 3d polynomial spline interpolating a given array if 3d points within a global tolerance.
- `NurbCurve3d(Point3dCollection, Tolerance)` — Constructs a 3d polynomial spline interpolating a given array if 3d points within given tolerance.
- `NurbCurve3d(Point3dCollection, Vector3d, Vector3d, Boolean, Boolean, KnotParameterizationEnum)` — This wraps the AcGeNurbCurve3d::AcGeNurbCurve3d (const AcGePoint3dArray&amp; fitPoints, const AcGeVector3d&amp; startTangent, const AcGeVector3d&amp; endTangent, Adesk::Boolean startTangentDefined = Adesk::kTrue, Adesk::Boolean endTangentDefined = Adesk::kTrue, AcGe::KnotParameterization knotParam = kChord, const AcGeTol&amp; fitTolerance = AcGeContext::gTol) method.
- `NurbCurve3d(Point3dCollection, Vector3d, Vector3d, Boolean, Boolean, KnotParameterizationEnum, Tolerance)` — This wraps the AcGeNurbCurve3d::AcGeNurbCurve3d (const AcGePoint3dArray&amp; fitPoints, const AcGeVector3d&amp; startTangent, const AcGeVector3d&amp; endTangent, Adesk::Boolean startTangentDefined = Adesk::kTrue, Adesk::Boolean endTangentDefined = Adesk::kTrue, AcGe::KnotParameterization knotParam = kChord, const AcGeTol&amp; fitTolerance = AcGeContext::gTol) method.
- `NurbCurve3d(Int32, KnotCollection, Point3dCollection, DoubleCollection, Boolean)` — Constructs a 3D rational spline by a knot vector, control points, and weights.
- `NurbCurve3d(Int32, KnotCollection, Point3dCollection, Boolean)` — This .NET method wraps the ObjectARX method.
- `NurbCurve3d()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `DefinitionData` | Returns all data that defines the spline. |
| `EvalMode` | Returns state of the current evaluation mode. |
| `FitData` | Returns all fit data used to construct the spline. |
| `FitKnotParameterization` | This wraps AcGeNurbCurve3d::getFitKnotParameterization and AcGeNurbCurve3d::setFitKnotParameteriz... |
| `FitTolerance` | Returns the fit tolerance used to construct the spline. |
| `NumFitPoints` | Returns the number of fit points used to construct the spline. |
| `NumWeights` | Returns number of weights for the spline. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddControlPointAt(Double, Point3d, Double)` | This wraps AcGeNurbCurve3d::addControlPointAt(double newKnot, const AcGePoint3d&amp; point, doubl... |
| `AddFitPointAt(Int32, Point3d)` | If spline was not created with fit data, this function returns false. |
| `AddKnot(Double)` | Adds new knot to the spline knot sequence. |
| `DeleteControlPointAt(Int32)` | This wraps AcGeNurbCurve3d::deleteControlPointAt(int index) method. |
| `DeleteFitPointAt(Int32)` | If spline was not created with fit data, this function returns false. |
| `ElevateDegree(Int32)` | The degree of the spline is increased by the specified amount. |
| `GetFitPointAt(Int32)` | Returns the fit point corresponding to the specified index. |
| `GetFitTangents` | Returns the fit tangents of spline. |
| `GetParametersOfC1Discontinuity` | This method calls NurbCurve3d.GetParametersOfC1Discontinuity(Tolerance tolerance) with tolerance ... |
| `GetParametersOfC1Discontinuity(Tolerance)` | Returns parameter values of all points on the spline where the tangent vector is not continuous. |
| `GetParametersOfG1Discontinuity` | This method calls NurbCurve3d.GetParametersOfG1Discontinuity(Tolerance tolerance) with tolerance ... |
| `GetParametersOfG1Discontinuity(Tolerance)` | Returns parameter values of all points on the spline where the tangent vector is not continuous. |
| `GetWeightAt(Int32)` | Resets the weight of the specified control point. |
| `HardTrimByParams(Double, Double)` | Trims the spline to the new start and end parameters. |
| `InsertKnot(Double)` | Adds new knot to the spline knot sequence. |
| `JoinWith(NurbCurve3d)` | Recomputes spline by joining input spline to this spline. |
| `MakeClosed` | If the spline is not already closed, it is made closed by creating a periodic spline defined by t... |
| `MakeNonPeriodic` | Make a periodic spline non-periodic. |
| `MakeOpen` | If the spline is closed and if, 1) the spline is created by fit points, it is made open by removi... |
| `MakePeriodic` | Make a spline into a periodic spline. |
| `MakeRational(Double)` | If the spline is not already rational, then it is made rational and each control point is assigne... |
| `PurgeFitData` | Deletes all fit data used to construct the spline. |
| `SetEvaluateMode(Boolean)` | Resets the state of the evaluation mode in order turn the internal optimization on or off. |
| `SetFitData(Int32, Point3dCollection)` | This method calls NurbCurve3d.SetFitData(Int32 degree, Point3dCollection fitPoints, Tolerance fit... |
| `SetFitData(Int32, Point3dCollection, Tolerance)` | Recomputes the spline from the input fit points and makes it of the specified degree. |
| `SetFitData(KnotCollection, Point3dCollection, Vector3d, Vector3d, Boolean)` | This method calls NurbCurve3d.SetFitData(KnotCollection fitKnots, Point3dCollection fitPoints, Ve... |
| `SetFitData(KnotCollection, Point3dCollection, Vector3d, Vector3d, Tolerance, Boolean)` | Recomputes the spline from the input fit points, start and end tangents, and fit tolerance. The f... |
| `SetFitData(Point3dCollection, Vector3d, Vector3d, KnotParameterizationEnum, Tolerance)` | This wraps the AcGeNurbCurve3d::setFitData(const AcGePoint3dArray&amp; fitPoints, const AcGeVecto... |
| `SetFitData(Point3dCollection, Vector3d, Vector3d)` | This method calls NurbCurve3d.SetFitData(Point3dCollection fitPoints, Vector3d startTangent, Vect... |
| `SetFitData(Point3dCollection, Vector3d, Vector3d, Tolerance)` | Recomputes the spline from the input fit points, start and end tangents, and fit tolerance. |
| `SetFitPointAt(Int32, Point3d)` | If spline was not created with fit data, this function returns false. |
| `SetFitTangents(Vector3d, Vector3d)` | If spline was not created with fit data, this function returns false. |
| `SetWeightAt(Int32, Double)` | Resets the weight of the specified control point. |

---

### `NurbCurve3dData`
> This class contains data that defines a NurbCurve3d object.

**Properties:**

| Property | Description |
|----------|-------------|
| `ControlPoints` | Returns the ControlPoints property value. |
| `Degree` | Returns the Degree property value. |
| `Knots` | Returns the Knots property value. |
| `Periodic` | Returns the Periodic property value. |
| `Rational` | Returns the Rational property value. |
| `Weights` | Returns the Weights property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `IsEqualTo(NurbCurve3dData)` | Compares this object to a and returns true if they are equal. |
| `op_Equality(NurbCurve3dData, NurbCurve3dData)` | Returns true if a equals b. |
| `op_Inequality(NurbCurve3dData, NurbCurve3dData)` | Returns true if a does not equal b. |

---

### `NurbCurve3dFitData`
> This class contains the data returned by the NurbCurve3.FitData property.

**Properties:**

| Property | Description |
|----------|-------------|
| `Degree` | Returns the Degree property value. |
| `EndTangent` | Returns the EndTangent property value. |
| `FitPoints` | Returns the FitPoints property value. |
| `FitTolerance` | Returns the FitTolerance property value. |
| `StartTangent` | Returns the StartTangent property value. |
| `TangentsExist` | Returns the TangentsExist property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `IsEqualTo(NurbCurve3dFitData)` | Compares this object to a and returns true if they are equal. |
| `op_Equality(NurbCurve3dFitData, NurbCurve3dFitData)` | Returns true if a is equal to b. |
| `op_Inequality(NurbCurve3dFitData, NurbCurve3dFitData)` | Returns true if a does not equal b. |

---

### `NurbSurface`
> This .NET class wraps the AcGeNurbSurface ObjectARX class.

**Constructors:**

- `NurbSurface(Int32, Int32, Int32, Int32, Int32, Int32, Point3dCollection, DoubleCollection, KnotCollection, KnotCollection)` — Constructs a NURB surface defined by input data.
- `NurbSurface(Int32, Int32, Int32, Int32, Int32, Int32, Point3dCollection, DoubleCollection, KnotCollection, KnotCollection, Tolerance)` — Constructs a NURB surface defined by input data.
- `NurbSurface()` — Constructs an empty surface that can be used as a placeholder only.

**Properties:**

| Property | Description |
|----------|-------------|
| `ControlPoints` | Computes array of surface's control points. |
| `DegreeInU` | Return U degree of surface. |
| `DegreeInV` | Return V degree of surface. |
| `IsPeriodicInU` | Returns flag indicating if surface is a periodic surface in U direction. |
| `IsPeriodicInV` | Returns flag indicating if surface is a periodic surface in V direction. |
| `IsRationalInU` | Returns flag indicating if surface is a non-polynomial surface in U direction. |
| `IsRationalInV` | Returns flag indicating if surface is a non-polynomial surface in V direction. |
| `NumControlPointsInU` | Returns U dimension of control array. |
| `NumControlPointsInV` | Returns V dimension of control array. |
| `NumKnotsInU` | Returns U dimension of knot array. |
| `NumKnotsInV` | Returns V dimension of knot array. |
| `PeriodicInU` | Returns flag indicating if surface is a periodic surface in U direction. |
| `PeriodicInV` | Returns flag indicating if surface is a periodic surface in V direction. |
| `SingularityInU` | Returns an integer which is one of the .NurbSurfaceProperties values. |
| `SingularityInV` | Returns an integer which is one of the NurbSurfaceProperties values. |
| `UKnots` | Computes array of the U knots. |
| `VKnots` | Computes array of the V knots. |
| `Weights` | Computes array of the weights. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetDefinition` | Computes the surface definition data. |
| `Set(Int32, Int32, Int32, Int32, Int32, Int32, Point3dCollection, DoubleCollection, KnotCollection, KnotCollection)` | This method calls NurbSurface.Set(Int32 degreeU, Int32 degreeV, Int32 propsInU, Int32 propsInV, I... |
| `Set(Int32, Int32, Int32, Int32, Int32, Int32, Point3dCollection, DoubleCollection, KnotCollection, KnotCollection, Tolerance)` | Changes surface definition to one specified by input data. |

---

### `NurbSurfaceDefinition`
> This class contains the data returned by the NurbSurface.GetDefinition method.

**Properties:**

| Property | Description |
|----------|-------------|
| `ControlPoints` | Computes array of surface's control points. |
| `DegreeInU` | Return U degree of surface. |
| `DegreeInV` | Return V degree of surface. |
| `NumberOfControlPointsInU` | Returns U dimension of control array. |
| `NumberOfControlPointsInV` | Returns V dimension of control array. |
| `PropertiesInU` | Returns the PropertiesInU property value. |
| `PropertiesInV` | Returns the PropertiesInV property value. |
| `UKnots` | Computes array of the U knots. |
| `VKnots` | Computes array of the V knots. |
| `Weights` | Computes array of the weights. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `IsEqualTo(NurbSurfaceDefinition)` | Compares this object to a and returns true if they are equal. |
| `op_Equality(NurbSurfaceDefinition, NurbSurfaceDefinition)` | Returns true if a equals b. |
| `op_Inequality(NurbSurfaceDefinition, NurbSurfaceDefinition)` | Returns true if a does not equal b. |

---

### `OffsetCurve2d`
> This .NET class wraps the AcGeOffsetCurve2d ObjectARX class.

**Constructors:**

- `OffsetCurve2d(Curve2d, Double)` — Constructs an offset curve that is an exact offset of the specified base curve.

**Properties:**

| Property | Description |
|----------|-------------|
| `Curve` | Returns the base curve of which this curve is an offset. |
| `OffsetDistance` | Returns the signed distance that this curve is offset from the base curve. |
| `ParameterDirection` | Returns 1 if this curve has the same parameter direction as the base curve, 0 if this curve has a... |
| `Transformation` | Returns transformation matrix that was applied to this curve by calling transformBy(). |

---

### `OffsetCurve3d`
> This .NET class wraps the AcGeOffsetCurve3d ObjectARX class.

**Constructors:**

- `OffsetCurve3d(Curve3d, Vector3d, Double)` — Constructs an offset curve that is an exact offset of the specified base curve.

**Properties:**

| Property | Description |
|----------|-------------|
| `Curve` | Returns the base curve of which this curve is an offset. |
| `Normal` | Returns Normal property value. |
| `OffsetDistance` | Returns the signed distance that this curve is offset from the base curve. |
| `ParameterDirection` | Returns 1 if this curve has the same parameter direction as the base curve, 0 if this curve has a... |
| `Transformation` | Returns transformation matrix that was applied to this curve by calling transformBy(). |

---

### `OffsetCurveExtensionType`
> This enum gives the type of extension used in offset curve.

---

### `OffsetSurface`
> This .NET class wraps the AcGeOffsetSurface ObjectARX class.

**Constructors:**

- `OffsetSurface(Surface, Double)` — Constructs an offset object defined by input data.
- `OffsetSurface()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ConstructionSurface` | Accesses the base surface. |
| `IsBoundedPlane` | Returns flag indicating if offset is a bounded plane. |
| `IsCone` | Returns flag indicating if offset is a cone surface. |
| `IsCylinder` | Returns flag indicating if offset is a cylinder surface. |
| `IsPlane` | Returns flag indicating if offset is a plane. |
| `IsSphere` | Returns flag indicating if offset is a sphere. |
| `IsTorus` | Returns flag indicating if offset is a torus. |
| `OffsetDist` | Returns offset distance. |
| `OriginalSurface` | Computes pointer to the original surface. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Set(Surface, Double)` | Changes offset definition to the one specified by input data. |

---

### `PlanarEntity`
> This .NET class wraps the AcGePlanarEnt ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Coefficients` | Evaluates the coefficients of the equation of the plane containing this planar entity, namely a*x... |
| `Normal` | Returns the unit normal to the plane of this planar entity. |
| `PointOnPlane` | Returns originOfPlanarEntity. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ClosestPointToLinearEntity(LinearEntity3d)` | This method calls PlanarEntity.ClosestPointToLinearEntity(LinearEntity3d line, Tolerance toleranc... |
| `ClosestPointToLinearEntity(LinearEntity3d, Tolerance)` | Evaluates the pair of closest points between this planar entity and the linear entity line. |
| `ClosestPointToPlanarEntity(PlanarEntity)` | This method calls PlanarEntity.ClosestPointToPlanarEntity(PlanarEntity otherPlane, Tolerance tole... |
| `ClosestPointToPlanarEntity(PlanarEntity, Tolerance)` | Evaluates the pair of closest points between this planar entity and the planar entity otherPlane. |
| `GetCoordinateSystem` | Evaluates the canonical coordinate system of this planar entity and returns it in the output coor... |
| `IntersectWith(LinearEntity3d)` | This method calls PlanarEntity.IntersectWith(LinearEntity3d linearEntity, Tolerance tolerance) wi... |
| `IntersectWith(LinearEntity3d, Tolerance)` | Returns true if this planar entity intersects the linear entity linearEntity. |
| `IsCoplanarTo(PlanarEntity)` | This method calls PlanarEntity.IsCoplanarTo(PlanarEntity otherPlaneEntity, Tolerance tolerance) w... |
| `IsCoplanarTo(PlanarEntity, Tolerance)` | Returns true if the plane of this planar entity and the plane of the planar entity otherPlanarEnt... |
| `IsParallelTo(PlanarEntity)` | This method calls PlanarEntity.IsParallelTo(PlanarEntity otherPlanarEntity, Tolerance tolerance) ... |
| `IsParallelTo(PlanarEntity, Tolerance)` | Returns true if the plane of this planar entity and the plane of the planar entity otherPlanarEnt... |
| `IsParallelTo(LinearEntity3d)` | This method calls PlanarEntity.IsParallelTo(LinearEntity3d linearEntity, Tolerance tolerance) wit... |
| `IsParallelTo(LinearEntity3d, Tolerance)` | Overloads for the PlanarEntity.IsParallelTo method. |
| `IsPerpendicularTo(PlanarEntity)` | This method calls PlanarEntity.IsPerpendicularTo(PlanarEntity linearEntity, Tolerance tolerance) ... |
| `IsPerpendicularTo(PlanarEntity, Tolerance)` | Returns true, if the plane of this planar entity and linear entity linearEntity are perpendicular... |
| `IsPerpendicularTo(LinearEntity3d)` | This method calls PlanarEntity.IsPerpendicularTo(LinearEntity3d linearEntity, Tolerance tolerance... |
| `IsPerpendicularTo(LinearEntity3d, Tolerance)` | Returns true, if the plane of this planar entity and the plane of the planar entity linearEntity ... |

---

### `PlanarEquationCoefficients`
> This class encapsulates the data returned by the PlanarEnt.getCoefficients() ObjectARX function.

**Constructors:**

- `PlanarEquationCoefficients(Double, Double, Double, Double)` — Constructor overloads used to create an instance of the PlanarEquationCoefficients.PlanarEquationCoefficients class.

**Properties:**

| Property | Description |
|----------|-------------|
| `A` | Returns output coefficient A. |
| `B` | Returns output coefficient B. |
| `C` | Returns output coefficient C. |
| `D` | Returns output coefficient D. |

---

### `Plane`
> This .NET class wraps the AcGePlane ObjectARX class.

**Constructors:**

- `Plane(Double, Double, Double, Double)` — Constructor.
- `Plane(Point3d, Vector3d, Vector3d)` — Constructs the plane with origin=or, uAxis=v1, and vAxis=v2.
- `Plane(Point3d, Point3d, Point3d)` — Constructs the plane with origin=or, uAxis=v1, and vAxis=v2.
- `Plane(Point3d, Vector3d)` — Constructs the plane with origin=pnt, uAxis= normal.perpVector(), and vAxis=normal.crossProduct(uAxis).
- `Plane(Plane)` — Copy constructor.
- `Plane()` — Constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetSignedDistanceTo(Point3d)` | Returns the signed distance from the point pointValue to this plane. |
| `IntersectWith(BoundedPlane)` | This method calls Plane.IntersectWith(BoundedPlane boundPlane, Tolerance tolerance) with toleranc... |
| `IntersectWith(BoundedPlane, Tolerance)` | Returns true if this plane and the bounded plane boundPlane are non-parallel. |
| `IntersectWith(Plane)` | This method calls Plane.IntersectWith(Plane otherPlane, Tolerance tolerance) with tolerance set t... |
| `IntersectWith(Plane, Tolerance)` | Returns true if this plane and the plane otherPlane are non-parallel. |
| `Set(Point3d, Vector3d, Vector3d)` | Sets this plane to the plane with origin, U axis u, and V axis v. |
| `Set(Double, Double, Double, Double)` | Sets this plane to the plane satisfying the equation a*x + b*y + c*z + d = 0 The parameterization... |
| `Set(Point3d, Point3d, Point3d)` | Sets this plane to the plane with origin, uAxis=v1, and vAxis=v2. |
| `Set(Point3d, Vector3d)` | Sets this plane to the plane with origin=pointValue, u= normal.perpVector() and v=normal.crossPro... |

---

### `Point2d`
> This class wraps AcGePoint2d ObjectARX class.

**Constructors:**

- `Point2d(Double[])` — Constructs 2d-point with coordinates taken from the first two elements of the input array.
- `Point2d(Double, Double)` — Constructs 2d-point with coordinates x and y.

**Properties:**

| Property | Description |
|----------|-------------|
| `Origin` | Returns the origin of point 2D space. |
| `X` | Returns the X coordinate axis. |
| `Y` | Returns the Y coordinate axis. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(Vector2d)` | Returns the 2D point which is the result of adding this point to 2D vector value. |
| `DivideBy(Double)` | Returns the 2D point which is the result of diving this point by value. |
| `Equals(Object)` | Returns true if this object is equal to obj. |
| `GetAsVector` | Converts 2D point into 2D vector with the same set of coordinates. |
| `GetDistanceTo(Point2d)` | Evaluates and returns distance from this point to the point point. |
| `GetHashCode` | Returns the hash code for this object. |
| `GetVectorTo(Point2d)` | Evaluates and returns the vector with respect to the point point. |
| `IsEqualTo(Point2d)` | This method calls Point2d.IsEqualTo(Point2d a, Tolerance tolerance) with tolerance set to Global. |
| `IsEqualTo(Point2d, Tolerance)` | Checks if this point is within the distance tolerance.equalPoint() from the point a. |
| `Mirror(Line2d)` | Returns the 2D point which is the result of mirroring of this point with respect to 2D line line ... |
| `MultiplyBy(Double)` | Returns 2D point which is the result of multiplying this point with value. |
| `op_Equality(Point2d, Point2d)` | Returns true if a equals b. |
| `op_Inequality(Point2d, Point2d)` | Returns true if a does not equal b. |
| `op_Multiply(Matrix2d, Point2d)` | Multiplies mat and b. |
| `op_Multiply(Double, Point2d)` | Multiplies a and b. |
| `op_Multiply(Point2d, Double)` | Multiplies a and value. |
| `RotateBy(Double, Point2d)` | Returns 2D point which is the result of rotation of this point around the origin. |
| `ScaleBy(Double, Point2d)` | Returns 2d point that is the result of scaling this point with respect to the input point by the ... |
| `Subtract(Vector2d)` | Returns 2D point which is the result of subtracting value from this point. |
| `ToArray` | This method returns an array containing the X and Y coordinate values for this point. |
| `ToString(String, IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |
| `TransformBy(Matrix2d)` | Transforms this pre-multiplying it by the matrix leftSide. |

---

### `Point3d`
> This class wraps AcGePoint3d ObjectARX class.

**Constructors:**

- `Point3d(PlanarEntity, Point2d)` — Constructs 3D point by the formula p + uAxis * point.x + vAxis * point.y, where 3D point p and 3D vectors uAxis and vAxis form the coordinate system in planar entity plane and can found by function call plane.get(p, uAxis, vAxis).
- `Point3d(Double[])` — Constructs 3D point with coordinates taken from the first three array elements.
- `Point3d(Double, Double, Double)` — Constructs a 3D point with coordinates x, y, and z.

**Properties:**

| Property | Description |
|----------|-------------|
| `Origin` | Returns the origin of point 3D space. |
| `X` | Returns the X coordinate axis. |
| `Y` | Returns the Y coordinate axis. |
| `Z` | Returns the Z coordinate axis. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(Vector3d)` | Returns the 3D point which is the result of adding this point to 3D vector value. |
| `Convert2d(PlanarEntity)` | Returns 2D point with the coordinates corresponding to the decomposition of the vector *this - p ... |
| `DistanceTo(Point3d)` | Evaluates and returns distance from this point to the point point. |
| `DivideBy(Double)` | Returns the 3D point which is the result of diving this point by value. |
| `Equals(Object)` | Returns true if this object is equal to obj. |
| `GetAsVector` | Converts 3D point into 3D vector with the same set of coordinates. |
| `GetHashCode` | Returns the hash code for this object. |
| `GetVectorTo(Point3d)` | Evaluates and returns the vector with respect to the point point. |
| `IsEqualTo(Point3d)` | This method calls Point3d.IsEqualTo(Point3d a, Tolerance tolerance) with tolerance set to Global. |
| `IsEqualTo(Point3d, Tolerance)` | Checks if this point is within the distance tolerance.equalPoint() from the point a. |
| `Mirror(Plane)` | Returns the 3D point which is the result of mirroring of this point with respect to 3D line line ... |
| `MultiplyBy(Double)` | Returns 3D point which is the result of multiplying this point with value. |
| `op_Equality(Point3d, Point3d)` | Returns true if a equals b. |
| `op_Inequality(Point3d, Point3d)` | Returns true if a does not equal b. |
| `op_Multiply(Matrix3d, Point3d)` | Multiplies mat and b. |
| `op_Multiply(Double, Point3d)` | Multiplies value and a. |
| `op_Multiply(Point3d, Double)` | Multiplies a and value. |
| `OrthoProject(Plane)` | Projects the 3D point with respect to the plane without direction vector. |
| `Project(Plane, Vector3d)` | Projects the 3D point with respect to the plane and direction vector vector. |
| `RotateBy(Double, Vector3d, Point3d)` | Rotates the entity by the input angle about the line defined by the input point and vector. |
| `ScaleBy(Double, Point3d)` | Returns 3d point that is the result of scaling this point with respect to the input point by the ... |
| `Subtract(Vector3d)` | Returns 3D point which is the result of subtracting value from this point. |
| `ToArray` | This method returns an array containing the X, Y, and Z coordinate values for this point. |
| `ToString(String, IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |
| `TransformBy(Matrix3d)` | Transforms this pre-multiplying it by the matrix leftSide. |

---

### `Point3dCollection`
> This .NET class wraps the AcGePoint3dArray ObjectARX class.

**Constructors:**

- `Point3dCollection(Point3d[])` — Constructs a collection from an array.
- `Point3dCollection()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | Returns the number of objects in this collection. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(Point3d)` | Adds the object represented by value to this collection. |
| `Clear` | Removes all objects from the collection. |
| `Contains(Point3d)` | Returns a value indicating whether the collection contains an object that matches value. |
| `CopyTo(Point3d[], Int32)` | Copies objects in array to this collection from theindex point. |
| `GetEnumerator` | Returns an enumerator object for this collection. |
| `IndexOf(Point3d)` | Returns the 0-based index of the collection item that matches value. |
| `Insert(Int32, Point3d)` | Inserts value at position index in the collection. |
| `Remove(Point3d)` | Removes the object represented by value from this collection. |
| `RemoveAt(Int32)` | Removes the object whose index in the collection is index. |

---

### `PointEntity2d`
> This .NET class wraps the AcGePointEnt2d ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Point` | Returns 2D coordinates of point entity. |

---

### `PointEntity3d`
> This .NET class wraps the AcGePointEnt3d ObjectARX class.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetPoint` | Returns 3D coordinates of point entity. |

---

### `PointOnCurve2d`
> This .NET class wraps the AcGePointOnCurve2d ObjectARX class.

**Constructors:**

- `PointOnCurve2d(Curve2d, Double)` — Constructs a point on the input curve at the specified parameter value.
- `PointOnCurve2d(Curve2d)` — Constructs a point on the input curve at the parameter value 0.0.
- `PointOnCurve2d()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Curve` | Returns the curve on which the point lies. |
| `Parameter` | Returns the parameter value of the point on curve. |
| `Point` | Returns the coordinates of the point on curve. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetDerivative(Int32, Curve2d, Double)` | Returns the derivative of the specified order on the input curve at the specified parameter value. |
| `GetDerivative(Int32, Double)` | Returns the derivative of the specified order at the specified parameter value. |
| `GetDerivative(Int32)` | Returns the derivative of the specified order. |
| `GetPointAtParameter(Double)` | Returns the coordinates of the point on curve at the specified parameter value. |
| `GetPointOnCurve(Curve2d, Double)` | Returns the curve on which the point lies. |

---

### `PointOnCurve3d`
> This .NET class wraps the AcGePointOnCurve3d ObjectARX class.

**Constructors:**

- `PointOnCurve3d(Curve3d, Double)` — Constructs a point on the input curve at the specified parameter value.
- `PointOnCurve3d()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Curve` | Returns the curve on which the point lies. |
| `Parameter` | Returns the parameter value of the point on curve. |
| `Point` | Returns the coordinates of the point on curve. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetCurvature(Double)` | Computes the curvature of the curve at the point on the curve at the specified parameter value. |
| `GetCurvature` | Computes the curvature of the curve at the point on the curve. |
| `GetDerivative(Int32, Curve3d, Double)` | Returns the derivative of the specified order on the input curve at the specified parameter value. |
| `GetDerivative(Int32, Double)` | Returns the derivative of the specified order at the specified parameter value. |
| `GetDerivative(Int32)` | Returns the derivative of the specified order. |
| `GetPointAtParameter(Double)` | Returns the coordinates of the point on curve at the specified parameter value. |
| `GetPointOnCurve(Curve3d, Double)` | Returns the coordinates of the point on the input curve at the specified parameter value. |
| `IsSingular` | Determines if first derivative vector is zero-length. |
| `IsSingular(Tolerance)` | Determines if first derivative vector is zero-length. |

---

### `PointOnSurface`
> This .NET class wraps the AcGePointOnSurface ObjectARX class.

**Constructors:**

- `PointOnSurface()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Parameter` | Returns the parameter value of the point on surface. |
| `Surface` | Returns the surface on which the point lies. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetInverseTangentVector(Vector3d, Point2d)` | Projects the input vector onto the tangent plane at the specified point and returns the 2D parame... |
| `GetInverseTangentVector(Vector3d)` | Projects the input vector onto the tangent plane at the point on surface and returns the 2D param... |
| `GetMixedPartial(Point2d)` | Returns the mixed partial at the specified point. |
| `GetMixedPartial` | Returns the mixed partial at the point on surface. |
| `GetNormal(Point2d)` | Returns the normal vector at the specified point. |
| `GetNormal` | Returns the normal vector at the point on surface. |
| `GetPoint(Point2d)` | Returns the coordinates of the point on surface at the specified point. |
| `GetTangentVector(Vector2d, Point2d)` | Maps the input tangent vector to the tangent plane at the specified parameter value. |
| `GetTangentVector(Vector2d)` | Maps the input tangent vector to the tangent plane at the point on surface. |
| `GetUDerivative(Int32, Point2d)` | Returns the U-partial derivative at the specified point. |
| `GetUDerivative(Int32)` | Returns the U-partial derivative of the specified order. |
| `GetVDerivative(Int32, Point2d)` | Returns the V-partial derivative at the specified parameter value. |
| `GetVDerivative(Int32)` | Returns the V-partial derivative of the specified order. |

---

### `PolylineCurve2d`
> This .NET class wraps the AcGePolyline2d ObjectARX class.

**Constructors:**

- `PolylineCurve2d(Curve2d, Double)` — Constructs a polyline approximating a curve within the specified epsilon.
- `PolylineCurve2d(KnotCollection, Point2dCollection)` — Constructs a polyline with the knots and point values established.
- `PolylineCurve2d(Point2dCollection)` — Constructs a polyline with the specified fit points.
- `PolylineCurve2d()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `NumberOfFitPoints` | Returns number of fit points. |

**Methods:**

| Method | Description |
|--------|-------------|
| `FitPointAt(Int32)` | Returns fit point at the specified index i. |
| `SetFitPointAt(Int32, Point2d)` | Sets the fit point at the specified index i. |

---

### `PolylineCurve3d`
> This .NET class wraps the AcGePolyline3d ObjectARX class.

**Constructors:**

- `PolylineCurve3d(Curve3d, Double)` — Constructs a polyline approximating a curve within the specified epsilon.
- `PolylineCurve3d(KnotCollection, Point3dCollection)` — Constructs a polyline with the knots and point values established.
- `PolylineCurve3d(Point3dCollection)` — Constructs a polyline with the specified fit points.
- `PolylineCurve3d()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `NumberOfFitPoints` | Returns number of fit points. |

**Methods:**

| Method | Description |
|--------|-------------|
| `FitPointAt(Int32)` | Returns fit point at the specified index i. |
| `SetFitPointAt(Int32, Point3d)` | Sets the fit point at the specified index i. |

---

### `Position2d`
> This .NET class wraps the AcGePosition2d ObjectARX class.

**Constructors:**

- `Position2d(Double, Double)` — Constructs a 2D position object that has the specified coordinates.
- `Position2d(Point2d)` — Constructs a 2D position object with the same coordinates as the input point.
- `Position2d()` — Default constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `Set(Double, Double)` | Changes the coordinates of the 2D position object to the input coordinates. |
| `Set(Point2d)` | Changes the coordinates of the 2D position object to have the same coordinates as the input point. |

---

### `Position3d`
> This .NET class wraps the AcGePosition3d ObjectARX class.

**Constructors:**

- `Position3d(Double, Double, Double)` — Constructs a 3D position object that has the specified coordinates.
- `Position3d(Point3d)` — Constructs a 3D position object with the same coordinates as the input point.
- `Position3d()` — Default constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `Set(Double, Double, Double)` | Changes the coordinates of the 2D position object to the input coordinates. |
| `Set(Point3d)` | Changes the coordinates of the 3D position object to have the same coordinates as the input point. |

---

### `Ray2d`
> This .NET class wraps the AcGeRay2d ObjectARX class.

**Constructors:**

- `Ray2d(Point2d, Point2d)` — Constructs a ray whose start point is point1 and passes through point2.
- `Ray2d(Point2d, Vector2d)` — Constructs a ray whose start point is point and whose direction is vector.
- `Ray2d()` — Default constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `Set(Point2d, Point2d)` | Changes the definition of the ray so that the start point is point1 and it passes through point2. |
| `Set(Point2d, Vector2d)` | Changes the definition of the ray so the start point is point and the direction of the ray is vec... |

---

### `Ray3d`
> This .NET class wraps the AcGeRay3d ObjectARX class.

**Constructors:**

- `Ray3d(Point3d, Point3d)` — Constructs a ray whose start point is point1 and passes through point2.
- `Ray3d(Point3d, Vector3d)` — Constructs a ray whose start point is point and whose direction is vector.
- `Ray3d()` — Default constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `Set(Point3d, Point3d)` | Changes the definition of the ray so that the start point is point1 and it passes through point2. |
| `Set(Point3d, Vector3d)` | Changes the definition of the ray so the start point is point and the direction of the ray is vec... |

---

### `Scale2d`
> This .NET class wraps AcGeScale2d ObjectARX class.

**Constructors:**

- `Scale2d(Double[])` — Constructs a scale from the first two parameters of an array.
- `Scale2d(Double, Double)` — Constructs scale transformation with scale factors.
- `Scale2d(Double)` — Constructs the uniform scale transformation with scale factor factor.

**Properties:**

| Property | Description |
|----------|-------------|
| `X` | Returns the X direction scale. |
| `Y` | Returns the Y direction scale. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `ExtractScale(Matrix2d)` | The function returns scale vector with scale factors equal to the lengths of the vectors forming ... |
| `GetHashCode` | Returns the hash code for this object. |
| `GetMatrix` | Returns in the output parameter mat the matrix that corresponds to the same scaling transformatio... |
| `Inverse` | Returns the scale vector with the inverse scale factors. |
| `IsEqualTo(Scale2d)` | This method calls Scale2d.IsEqualTo(Scale2d a, Tolerance tolerance) with tolerance set to Global. |
| `IsEqualTo(Scale2d, Tolerance)` | Returns true if the matrix of scaling corresponding to this scale vector is equal to the matrix s... |
| `IsProportional` | This method calls Scale2d.IsProportional(Tolerance tolerance) with tolerance set to Global. |
| `IsProportional(Tolerance)` | Returns true if the matrix of scaling corresponding to this scale vector isUniScaledOrtho(). |
| `MultiplyBy(Double)` | Returns the scale vector that is the product of the input scale vector and input scale factor. |
| `op_Equality(Scale2d, Scale2d)` | Returns true if a equals b. |
| `op_Inequality(Scale2d, Scale2d)` | Returns true if a does not equal b. |
| `op_Multiply(Double, Scale2d)` | Multiplies factor and a. |
| `op_Multiply(Scale2d, Double)` | Multiplies a and factor. |
| `op_Multiply(Scale2d, Scale2d)` | Multiplies a and b. |
| `PostMultiplyBy(Scale2d)` | Sets this scale vector to the product of itself and the scale vector rightSide. |
| `PreMultiplyBy(Scale2d)` | Sets this scale vector to the product of itself and the scale vector leftSide. |
| `RemoveScale(Matrix2d)` | For each index i is less than 2, this function sets the i-th scale factor of this scale vector to... |
| `ToArray` | This method returns an array containing the coordinates of this scale vector. |
| `ToString(String, IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |

---

### `Scale3d`
> This .NET class wraps the AcGeScale3d ObjectARX class.

**Constructors:**

- `Scale3d(Double[])` — Constructs a scale from the first two parameters of an array.
- `Scale3d(Double, Double, Double)` — Constructs scale transformation with scale factors.
- `Scale3d(Double)` — Constructs the uniform scale transformation with scale factor factor.

**Properties:**

| Property | Description |
|----------|-------------|
| `X` | Returns the X direction scale. |
| `Y` | Returns the Y direction scale. |
| `Z` | Returns the Z direction scale. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `ExtractScale(Matrix3d)` | The function returns scale vector with scale factors equal to the lengths of the vectors forming ... |
| `GetHashCode` | Returns the hash code for this object. |
| `GetMatrix` | Returns in the output parameter mat the matrix that corresponds to the same scaling transformatio... |
| `Inverse` | Returns the scale vector with the inverse scale factors. |
| `IsEqualTo(Scale3d)` | This method calls Scale3d.IsEqualTo(Scale3d a, Tolerance tolerance) with tolerance set to Global. |
| `IsEqualTo(Scale3d, Tolerance)` | Returns true if the matrix of scaling corresponding to this scale vector is equal to the matrix s... |
| `IsProportional` | This method calls Scale3d.IsProportional(Tolerance tolerance) with tolerance set to Global. |
| `IsProportional(Tolerance)` | Returns true if the matrix of scaling corresponding to this scale vector isUniScaledOrtho(). |
| `MultiplyBy(Double)` | Returns the scale vector that is the product of the input scale vector and input scale factor s. |
| `op_Equality(Scale3d, Scale3d)` | Returns true if a is equal to b. |
| `op_Inequality(Scale3d, Scale3d)` | Returns true if a does not equal b. |
| `op_Multiply(Double, Scale3d)` | Multiplies factor and a. |
| `op_Multiply(Scale3d, Double)` | Multiplies a and factor. |
| `op_Multiply(Scale3d, Scale3d)` | Multiplies a and b. |
| `PostMultiplyBy(Scale3d)` | Sets this scale vector to the product of itself and the scale vector rightSide. |
| `PreMultiplyBy(Scale3d)` | Sets this scale vector to the product of itself and the scale vector leftSide. |
| `RemoveScale(Matrix3d)` | For each index i is less than 2, this function sets the i-th scale factor of this scale vector to... |
| `ToArray` | This method returns an array containing the coordinates of this scale vector. |
| `ToString(String, IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |

---

### `Sphere`
> This .NET class wraps the AcGeSphere ObjectARX class.

**Constructors:**

- `Sphere(Double, Point3d, Vector3d, Vector3d, Double, Double, Double, Double)` — Constructs a spherical segment defined by the input data.
- `Sphere(Double, Point3d)` — Constructs a sphere with the input radius centered at the input center.
- `Sphere()` — Constructs a valid default sphere.

**Properties:**

| Property | Description |
|----------|-------------|
| `Center` | Returns sphere's center. |
| `IsOuterNormal` | Returns flag indicating if the sphere normal is pointing outwards. |
| `NorthAxis` | Returns direction to the north pole. |
| `NorthPole` | Returns position of the north pole. |
| `Radius` | Returns the radius of the sphere. |
| `ReferenceAxis` | Returns direction to the zero meridian. |
| `SouthPole` | Returns position of the south pole. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetAnglesInU` | Computes start and end longitudes. |
| `GetAnglesInV` | Computes start and end latitudes. |
| `IntersectWith(LinearEntity3d)` | This method calls Sphere.IntersectWith(LinearEntity3d linearEntity, Tolerance tolerance) with tol... |
| `IntersectWith(LinearEntity3d, Tolerance)` | Computes intersections with a linear entity. |
| `IsClosed` | This method calls CircularArc2d.IsClosed(Tolerance tolerance) with tolerance set to Global. |
| `IsClosed(Tolerance)` | Returns flag indicating if spherical segment is a full circular belt with respect to the toleranc... |
| `Set(Double, Point3d, Vector3d, Vector3d, Double, Double, Double, Double)` | Changes sphere definition to satisfy the input data. |
| `Set(Double, Point3d)` | Changes sphere definition to satisfy the input data. |
| `SetAnglesInU(Double, Double)` | Changes sphere definition to satisfy the input data. |
| `SetAnglesInV(Double, Double)` | Changes sphere definition to satisfy the input data. |

---

### `SplineEntity2d`
> This .NET class wraps the AcGeSplineEnt2d ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Degree` | Returns the degree of spline. |
| `EndParameter` | Returns the maximal parameter on the spline. |
| `EndPoint` | Returns the point on the spline at the maximal parametric value. |
| `HasFitData` | Returns true if the spline is constructed by using any interpolating fit data. |
| `IsRational` | Returns a flag indicating if the spline is a polynomial or rational. |
| `Knots` | Return the spline's knot vector. |
| `NumControlPoints` | Returns the number of control points in the control array. |
| `NumKnots` | Returns the number of knots in the knot vector. |
| `Order` | Returns spline's order. |
| `StartParameter` | Returns the minimal parameter on the curve. |
| `StartPoint` | Returns the point on the curve at the minimal parameter value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetContinuityAtKnot(Int32)` | Returns the degree of the highest derivative that is continuous at a knot. |
| `GetContinuityAtKnot(Int32, Tolerance)` | Returns the degree of the highest derivative that is continuous at a knot. |
| `GetControlPointAt(Int32)` | Returns a control point from the array of the spline's control points. |
| `GetKnotAt(Int32)` | Returns a knot value from the spline's knot vector. |
| `SetControlPointAt(Int32, Point2d)` | Resets a control point from the spline's control array. |
| `SetKnotAt(Int32, Double)` | Resets the value of a knot at a given index. |

---

### `SplineEntity3d`
> This .NET class wraps AcGeSplineEnt3d ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Degree` | Returns the degree of spline. |
| `EndParameter` | Returns the maximal parameter on the spline. |
| `EndPoint` | Returns the point on the spline at the maximal parametric value. |
| `HasFitData` | Returns true if the spline is constructed by using any interpolating fit data. |
| `IsRational` | Returns a flag indicating if the spline is a polynomial or rational. |
| `Knots` | Return the spline's knot vector. |
| `NumberOfControlPoints` | Returns the number of control points in the control array. |
| `NumberOfKnots` | Returns the number of knots in the knot vector. |
| `Order` | Returns spline's order. |
| `StartParameter` | Returns the minimal parameter on the curve. |
| `StartPoint` | Returns the point on the curve at the minimal parameter value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ControlPointAt(Int32)` | Returns a control point from the array of spline's control points. |
| `GetContinuityAtKnot(Int32)` | Returns the degree of the highest derivative that is continuous at a knot. |
| `GetContinuityAtKnot(Int32, Tolerance)` | Returns the degree of the highest derivative that is continuous at a knot. |
| `KnotAt(Int32)` | Returns a knot value from the spline's knot vector. |
| `SetControlPointAt(Int32, Point3d)` | Resets a control point from the spline's control array. |
| `SetKnotAt(Int32, Double)` | Resets the value of a knot at a given index i. |

---

### `Surface`
> This .NET class wraps the AcGeSurface ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsNormalReversed` | Returns true if the normal to the surface is evaluated as - partialU.crossProduct(partialV).norma... |
| `ReverseNormal` | The normal to the surface is evaluated either by formula + partialU.crossProduct(partialV).normal... |

**Methods:**

| Method | Description |
|--------|-------------|
| `ClosestPointTo(Point3d)` | This method calls Surface.ClosestPointTo(Point3d point, Tolerance tolerance) with tolerance set t... |
| `ClosestPointTo(Point3d, Tolerance)` | Returns the point on this surface that is closest to the point point. |
| `DistanceTo(Point3d)` | This method calls Surface.DistanceTo(Point3d point, Tolerance tolerance) with tolerance set to Gl... |
| `DistanceTo(Point3d, Tolerance)` | Returns the minimal distance between this surface and the point point. |
| `EvaluatePoint(Point2d)` | Evaluator. |
| `GetClosestPointTo(Point3d)` | This method calls Surface.GetClosestPointTo(Point3d point, Tolerance tolerance) with tolerance se... |
| `GetClosestPointTo(Point3d, Tolerance)` | Returns in the output argument result the point on this surface that is closest to the point point. |
| `GetEnvelope` | Returns the minimal pair of intervals such that the corresponding rectangle in parameter space co... |
| `IsClosedInU` | This method calls Surface.IsClosedInU(Tolerance tolerance) with tolerance set to Global. |
| `IsClosedInU(Tolerance)` | Indicates whether the surface is closed in the u direction or not. |
| `IsClosedInV` | This method calls Surface.IsClosedInV(Tolerance tolerance) with tolerance set to Global. |
| `IsClosedInV(Tolerance)` | Indicates whether the surface is closed in the v direction or not. |
| `IsOn(Point3d, Point2d)` | This method calls Surface.IsOn(Point3d point, Point2d parameterPoint, Tolerance tolerance) with t... |
| `IsOn(Point3d, Point2d, Tolerance)` | Returns true if the point point is on the surface within tolerance. |
| `ParameterOf(Point3d)` | This method calls Surface.ParameterOf(Point3d point, Tolerance tolerance) with tolerance set to G... |
| `ParameterOf(Point3d, Tolerance)` | Inverse evaluator. |

---

### `SurfaceSurfaceIntersector`
> This .NET class wraps the AcGeSurfSurfInt ObjectARX class.

**Constructors:**

- `SurfaceSurfaceIntersector(Surface, Surface)` — The intersection class constructor references surface objects, but the intersection object does not own them.
- `SurfaceSurfaceIntersector()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `NumResults` | Counts the number of intersection results of any dimension. |
| `Surface1` | Returns the first surface object. |
| `Surface2` | Returns the second surface object. |
| `Tolerance` | Returns the tolerance value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetDimension(Int32)` | Returns the dimension of surface intersection. |
| `GetIntersectionConfigurations(Int32)` | Returns the configuration data required for intersection. |
| `GetIntersectPointParameters(Int32)` | Returns the point parameters required for intersection. |
| `GetType(Int32)` | Returns the type of the intersection at the index. |
| `IntersectCurve(Int32, Boolean)` | Returns NULL if the dimension of this intersection is not 1. |
| `IntersectParameterCurve(Int32, Boolean, Boolean)` | Returns NULL if the dimension of this intersection is not 1. If isFirst is true, returns paramete... |
| `IntersectPoint(Int32)` | Invalid return if the dimension of this intersection is not 0. |
| `Set(Surface, Surface)` | This method calls Set(Surface surface1, Surface surface2, Tolerance tolerance) with tolerance set... |

---

### `SurfaceSurfaceIntersectorConfiguration`
> This .NET enum wraps the AcGe::ssiConfig ObjectARX enum.

---

### `SurfaceSurfaceIntersectorConfigurations`
> This class contains SurfaceSurfaceIntersectorConfiguration objects that describe the left and right surface configuration data for each of two intersecting surfaces.

**Properties:**

| Property | Description |
|----------|-------------|
| `Dimension` | Returns the Dimension property value. |
| `IntersectionType` | Returns the type of intersection. |
| `Surface1Left` | Returns the Surface1Left property value. |
| `Surface1Right` | Returns the Surface1Right property value. |
| `Surface2Left` | Returns the Surface2Left property value. |
| `Surface2Right` | Returns the Surface2Right property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `IsEqualTo(SurfaceSurfaceIntersectorConfigurations)` | Compares this object with a and returns true if they are equal. |
| `op_Equality(SurfaceSurfaceIntersectorConfigurations, SurfaceSurfaceIntersectorConfigurations)` | Returns true if a is equal to b. |
| `op_Inequality(SurfaceSurfaceIntersectorConfigurations, SurfaceSurfaceIntersectorConfigurations)` | Returns true if a does not equal b. |

---

### `SurfaceSurfaceIntersectorType`
> This .NET enum wraps the AcGe::ssiType ObjectARX enum.

---

### `Tolerance`
> This .NET class wraps AcGeTol ObjectARX class.

**Constructors:**

- `Tolerance(Double, Double)` — Constructs an object with the given vector and point.

**Properties:**

| Property | Description |
|----------|-------------|
| `EqualPoint` | Returns EqualPoint tolerance. |
| `EqualVector` | Returns equalVector tolerance. |
| `Global` | Returns the Global property value. |

---

### `Torus`
> This .NET class wraps the AcGeTorus ObjectARX class.

**Constructors:**

- `Torus(Double, Double, Point3d, Vector3d, Vector3d, Double, Double, Double, Double)` — Constructor.
- `Torus(Double, Double, Point3d, Vector3d)` — Constructs a full torus defined by input data.
- `Torus()` — Constructs a valid default torus.

**Properties:**

| Property | Description |
|----------|-------------|
| `AxisOfSymmetry` | Return the axis of rotation. |
| `Center` | Returns the center of the torus. |
| `IsApple` | Returns true when the major radius is less than the minor radius but greater than zero, producing... |
| `IsDegenerate` | Returns true when the minor radius is less than or equal to zero or when the major radius is less... |
| `IsDoughnut` | Returns true when the major radius is greater than the minor radius, producing a solid with a hol... |
| `IsHollow` | Returns true when the major radius is greater than the minor radius, producing a solid with a hol... |
| `IsLemon` | Returns true when the major radius is less than zero but the absolute value is not as large as th... |
| `IsOuterNormal` | Returns a flag indicating if the surface normal is pointing outside the closed torus. |
| `IsVortex` | Returns true when the major radius is equal to the minor radius. |
| `MajorRadius` | Accesses the major radius of the torus. |
| `MinorRadius` | Accesses the minor radius of the torus. |
| `ReferenceAxis` | Returns the direction to the zero meridian. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetAnglesInU` | Computes start and end longitudes. |
| `GetAnglesInV` | Computes start and end latitudes. |
| `IntersectWith(LinearEntity3d)` | This method calls Torus.IntersectWith(LinearEntity3d linearEntity, Tolerance tolerance) with tole... |
| `IntersectWith(LinearEntity3d, Tolerance)` | Computes intersections with a linear entity. |
| `Set(Double, Double, Point3d, Vector3d, Vector3d, Double, Double, Double, Double)` | Changes torus definition to the input data. |
| `Set(Double, Double, Point3d, Vector3d)` | Changes torus definition to the input data. |
| `SetAnglesInU(Double, Double)` | Changes start and end longitudes to the input data. |
| `SetAnglesInV(Double, Double)` | Changes start and end latitudes to the input data. |

---

### `Vector2d`
> This .NET class wraps the AcGeVector2d ObjectARX class.

**Constructors:**

- `Vector2d(Double[])` — Creates a vector at the origin.
- `Vector2d(Double, Double)` — Constructs a 2D vector with coordinates x and y correspondingly.

**Properties:**

| Property | Description |
|----------|-------------|
| `Angle` | Returns the angle between this vector and X axis in the range [0, 2 * Pi]. |
| `Length` | Returns the Euclidian length of this vector. |
| `LengthSqrd` | Returns the square of the Euclidian length of this vector. |
| `X` | Returns the X property value. |
| `XAxis` | Returns the XAxis property value. |
| `Y` | Returns the Y property value. |
| `YAxis` | Returns the YAxis property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(Vector2d)` | Adds this vector with v. |
| `DivideBy(Double)` | Divides value by this vector. |
| `DotProduct(Vector2d)` | Returns the dot product of this vector and the vector v. |
| `Equals(Object)` | Returns true if this object is equal to the argument object. |
| `GetAngleTo(Vector2d)` | Returns the angle between this vector and the vector vector in the range [0, Pi]. |
| `GetHashCode` | Returns the hash code for this object. |
| `GetNormal` | This method calls Vector2d.GetNormal(Tolerance tolerance) with tolerance set to Global. |
| `GetNormal(Tolerance)` | Returns the unit vector codirectional to this vector. |
| `GetPerpendicularVector` | Returns a vector orthogonal to this vector, namely the vector ( -y, x). |
| `IsCodirectionalTo(Vector2d)` | This method calls Vector2d.IsCodirectionalTo(Vector2d vector, Tolerance tolerance) with tolerance... |
| `IsCodirectionalTo(Vector2d, Tolerance)` | This function checks if this vector is codirectional to the vectorv vec. |
| `IsEqualTo(Vector2d)` | This method calls Vector2d.IsEqualTo(Vector2d vector, Tolerance tolerance) with tolerance set to ... |
| `IsEqualTo(Vector2d, Tolerance)` | Checks if this vector is within the distance tolerance.equalVector() from the vector vector. |
| `IsParallelTo(Vector2d)` | This method calls Vector2d.IsParallelTo(Vector2d vector, Tolerance tolerance) with tolerance set ... |
| `IsParallelTo(Vector2d, Tolerance)` | Checks if this vector is parallel to the vector vector. |
| `IsPerpendicularTo(Vector2d)` | This method calls Vector2d.IsPerpendicularTo(Vector2d vector, Tolerance tolerance) with tolerance... |
| `IsPerpendicularTo(Vector2d, Tolerance)` | Checks if this vector is perpendicular to the vector vector. |
| `IsUnitLength` | This method calls Vector2d.IsUnitLength(Tolerance tolerance) with tolerance set to Global. |
| `IsUnitLength(Tolerance)` | Returns true if this vector is equal to its normalization. |
| `IsZeroLength` | This method calls Vector2d.IsZeroLength(Tolerance tolerance) with tolerance set to Global. |
| `IsZeroLength(Tolerance)` | Returns true if this vector is equal to zero vector. |
| `Mirror(Vector2d)` | Returns the 2D vector which is the result of mirroring of this vector with respect to 2D line lin... |
| `MultiplyBy(Double)` | Overloads for the Vector2d.MultiplyBy method. |
| `Negate` | Negates this vector, namely sets it to be equal to the vector (-x, -y). |
| `op_Equality(Vector2d, Vector2d)` | Returns true if a equals b. |
| `op_Inequality(Vector2d, Vector2d)` | Returns true if a does not equal b. |
| `op_Multiply(Matrix2d, Vector2d)` | Transformation Function Returns the vector equal to the product of matrix a and vector b. |
| `op_Multiply(Double, Vector2d)` | Returns the vector equal to a multiplied by scale factor factor. |
| `op_Multiply(Vector2d, Double)` | Returns the vector equal to vector a multiplied by scale factor factor. |
| `RotateBy(Double)` | Returns 2D vector which is the result of rotation of this vector. |
| `Subtract(Vector2d)` | Subtracts object v from this vector. |
| `ToArray` | Returns an array of type System.Double containing the X and Y coordinate values for this vector. |
| `ToString(String, IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |
| `TransformBy(Matrix2d)` | Transform this pre-multiplying it the matrix leftSide. |

---

