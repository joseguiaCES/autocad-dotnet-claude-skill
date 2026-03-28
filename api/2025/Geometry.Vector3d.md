# Geometry.Vector3d

> Namespace: `Autodesk.AutoCAD.Geometry`  
> AutoCAD 2025 (net8.0)  
> 54 members

### `Vector3d`
> This .NET class wraps the AcGeVector3d ObjectARX class.

**Constructors:**

- `Vector3d(PlanarEntity, Vector2d)` — Constructs a 3D vector by the formula uAxis * vector2d.x + vAxis * vector2d.y where 3D point p and 3D vectors uAxis and vAxis form a coordinate system in planar entity plane and can found by function call plane.get(p, uAxis, vAxis).
- `Vector3d(Double[])` — Creates a vector using the first three elements of the array.
- `Vector3d(Double, Double, Double)` — Constructs a 3D vector with coordinates x, y, and z correspondingly.

**Properties:**

| Property | Description |
|----------|-------------|
| `LargestElement` | Accesses. |
| `Length` | Returns the Euclidian length of this vector. |
| `LengthSqrd` | Returns the square of the Euclidian length of this vector. |
| `X` | Returns the X property value. |
| `XAxis` | Returns the XAxis property value. |
| `Y` | Returns the Y property value. |
| `YAxis` | Returns the YAxis property value. |
| `Z` | Returns the Z property value. |
| `ZAxis` | Returns the ZAxis property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(Vector3d)` | Adds this vector with v. |
| `AngleOnPlane(PlanarEntity)` | Returns the angle between the orthogonal projection of this vector into the plane through the ori... |
| `Convert2d(PlanarEntity)` | Returns 2D vector with the coordinates corresponding to the decomposition of this vector in the b... |
| `CrossProduct(Vector3d)` | Returns the cross product of this vector and vector vector. |
| `DivideBy(Double)` | Divides value by this vector. |
| `DotProduct(Vector3d)` | Returns the dot product of this vector and the vector v. |
| `Equals(Object)` | Returns true if this object is equal to the argument object. |
| `GetAngleTo(Vector3d, Vector3d)` | Returns the angle between this vector and the vector vector in the range [0, 2 x Pi]. |
| `GetAngleTo(Vector3d)` | Returns the angle between this vector and the vector vector in the range [0, Pi]. |
| `GetHashCode` | Returns the hash code for this object. |
| `GetNormal` | This method calls Vector3d.GetNormal(Tolerance tolerance) with tolerance set to Global. |
| `GetNormal(Tolerance)` | Returns the unit vector codirectional to this vector. |
| `GetPerpendicularVector` | Returns a vector orthogonal to this vector, namely the vector ( -y, x). |
| `IsCodirectionalTo(Vector3d)` | This method calls Vector3d.IsCodirectionalTo(Vector3d vector, Tolerance tolerance) with tolerance... |
| `IsCodirectionalTo(Vector3d, Tolerance)` | This function checks if this vector is codirectional to the vector. |
| `IsEqualTo(Vector3d)` | This method calls Vector3d.IsEqualTo(Vector3d vector, Tolerance tolerance) with tolerance set to ... |
| `IsEqualTo(Vector3d, Tolerance)` | Checks if this vector is within the distance tolerance.equalVector() from the vector vector. |
| `IsParallelTo(Vector3d)` | This method calls Vector3d.IsParallelTo(Vector3d vector, Tolerance tolerance) with tolerance set ... |
| `IsParallelTo(Vector3d, Tolerance)` | Checks if this vector is parallel to the vector vector. |
| `IsPerpendicularTo(Vector3d)` | This method calls Vector3d.IsPerpendicularTo(Vector3d vector, Tolerance tolerance) with tolerance... |
| `IsPerpendicularTo(Vector3d, Tolerance)` | Checks if this vector is perpendicular to the vector vector. |
| `IsUnitLength` | This method calls Vector3d.IsUnitLength(Tolerance tolerance) with tolerance set to Global. |
| `IsUnitLength(Tolerance)` | Returns true if this vector is equal to its normalization. |
| `IsZeroLength` | This method calls Vector3d.IsZeroLength(Tolerance tolerance) with tolerance set to Global. |
| `IsZeroLength(Tolerance)` | Returns true if this vector is equal to zero vector. |
| `Mirror(Vector3d)` | Returns the 3D vector which is the result of mirroring of this vector with respect to the plane w... |
| `MultiplyBy(Double)` | Multiplies this vector with value. |
| `Negate` | Negates this vector, namely sets it to be equal to the vector (-x, -y). |
| `op_Equality(Vector3d, Vector3d)` | Returns true if a equals b. |
| `op_Inequality(Vector3d, Vector3d)` | Returns true if a does not equal b. |
| `op_Multiply(Matrix3d, Vector3d)` | Transformation Function Returns the vector equal to the product of matrix a and vector b. |
| `op_Multiply(Double, Vector3d)` | Returns the vector equal to a multiplied by scale factor factor. |
| `op_Multiply(Vector3d, Double)` | Returns the vector equal to vector a multiplied by scale factor factor. |
| `OrthoProjectTo(Vector3d)` | Returns a 3D vector which is the result of the orthogonal projection of this point into the plane... |
| `ProjectTo(Vector3d, Vector3d)` | Returns the 3D vector that is the result of the parallel projection of this vector into the plane... |
| `RotateBy(Double, Vector3d)` | Returns 3D point which is the result of rotation of this vector around the line with axis passing... |
| `Subtract(Vector3d)` | Subtracts object v from this vector. |
| `ToArray` | Returns an array of type Double containing the X, Y and Z coordinate values for this vector. |
| `ToString(String, IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |
| `TransformBy(Matrix3d)` | Transform this pre-multiplying it the matrix leftSide. |

---

