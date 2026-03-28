# BoundaryRepresentation

> Namespace: `Autodesk.AutoCAD.BoundaryRepresentation`  
> AutoCAD 2026 (net8.0)

---

### `BoundaryLoop`
> This class wraps the AcBrLoop ObjectARX class.

**Constructors:**

- `BoundaryLoop(FullSubentityPath)` — Constructs a boundary loop from the given path.

**Properties:**

| Property | Description |
|----------|-------------|
| `Edges` | Accesses all the edges associated with this object. |
| `Face` | Accesses the face associated with this object. |
| `LoopType` | Accesses the type of loop associated with this object. |
| `Vertices` | Accesses all the vertices associated with this object. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetEdgesStartingFrom(Edge)` | Returns a collection of the edges from a starting point. |

---

### `Brep`
> This .NET class wraps the AcBrBrep ObjectARX class.

**Constructors:**

- `Brep(FullSubentityPath)` — Constructs a brep from the given path.
- `Brep(Entity)` — Creates a brep object from another entity.

**Properties:**

| Property | Description |
|----------|-------------|
| `Complexes` | Accesses all the complexes associated with this object. |
| `Edges` | Accesses all the edges associated with this object. |
| `Faces` | Accesses all the faces associated with this object. |
| `Shells` | Accesses all the shells associated with this object. |
| `Solid` | Accesses the solid associated with this object. |
| `Vertices` | Accesses all the vertices associated with this object. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetComplexsStartingFrom(Complex)` | Returns a collection of complexes starting from a starting point. |
| `GetEdgesStartingFrom(Edge)` | Returns a collection of edges starting from a starting point. |
| `GetShellsStartingFrom(Shell)` | Returns a collection of shells starting from a starting point. |

---

### `BrepComplexCollection`
> This class represents a collection of complexes corresponding to the Brep.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetEnumerator` | Returns an enumeration of this collection. |

---

### `BrepComplexEnumerator`
> This class represents an enumeration of complexes corresponding to the Brep.

**Properties:**

| Property | Description |
|----------|-------------|
| `Current` | Accesses the current item in the enumeration. |

---

### `BrepEdgeCollection`
> This class represents a collection of edges corresponding to the Brep.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetEnumerator` | Returns an enumeration of this collection. |

---

### `BrepEdgeEnumerator`
> This class represents an enumeration of edges corresponding to the Brep.

**Properties:**

| Property | Description |
|----------|-------------|
| `Current` | Accesses the current item in the enumeration. |

---

### `BrepEntity`
> This .NET class wraps the AcBrEntity ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `BoundBlock` | Accesses the model space bounding box for the current topology object. |
| `BoundBlock` | Accesses the model space bounding box for the current topology object. |
| `Brep` | Accesses the brep that is at the top of the current topological hierarchy. |
| `Brep` | Accesses the brep that is at the top of the current topological hierarchy. |
| `IsBrepChanged` | Assesses whether the associated AutoCAD object has changed since this topology object was last set. |
| `IsBrepChanged` | Assesses whether the associated AutoCAD object has changed since this topology object was last set. |
| `IsNull` | Assesses if the object is uninitialized or invalidated (that is, empty). |
| `IsNull` | Assesses if the object is uninitialized or invalidated (that is, empty). |
| `SubentityPath` | Accesses the full subentity path in AutoCAD for the current object. |
| `SubentityPath` | Accesses the full subentity path in AutoCAD for the current object. |
| `ValidationLevel` | Accesses the validation level currently being used by this topology object. |
| `ValidationLevel` | Accesses the validation level currently being used by this topology object. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CheckEntity` | Checks the entity's topology, geometry and data structure for errors. |
| `CheckEntity` | Checks the entity's topology, geometry and data structure for errors. |
| `Equals(Object)` | Returns true if the two objects are equal. |
| `Equals(Object)` | Returns true if the two objects are equal. |
| `GetHashCode` | Returns the hash code for this object. |
| `GetHashCode` | Returns the hash code for this object. |
| `GetLineContainment(LinearEntity3d, Int32)` | Determines whether a line lies inside or outside the current object's topological boundary. |
| `GetLineContainment(LinearEntity3d, Int32)` | Determines whether a line lies inside or outside the current object's topological boundary. |
| `GetMassProperties` | Returns the mass properties contributed by this topology object, with an entire chain of transfor... |
| `GetMassProperties(Double)` | Returns the mass properties contributed by this topology object, with an entire chain of transfor... |
| `GetMassProperties(Double, Double)` | Returns the mass properties contributed by this topology object, with an entire chain of transfor... |
| `GetMassProperties(Double, Double, Double)` | Returns the mass properties contributed by this topology object, with an entire chain of transfor... |
| `GetMassProperties` | Returns the mass properties contributed by this topology object, with an entire chain of transfor... |
| `GetMassProperties(Double)` | Returns the mass properties contributed by this topology object, with an entire chain of transfor... |
| `GetMassProperties(Double, Double)` | Returns the mass properties contributed by this topology object, with an entire chain of transfor... |
| `GetMassProperties(Double, Double, Double)` | Returns the mass properties contributed by this topology object, with an entire chain of transfor... |
| `GetPerimeterLength` | This function returns the perimeter length of this topology object, with the maximum scale factor... |
| `GetPerimeterLength(Double)` | This function returns the perimeter length of this topology object, with the maximum scale factor... |
| `GetPerimeterLength(Double, Double)` | This function returns the perimeter length of this topology object, with the maximum scale factor... |
| `GetPerimeterLength` | This function returns the perimeter length of this topology object, with the maximum scale factor... |
| `GetPerimeterLength(Double)` | This function returns the perimeter length of this topology object, with the maximum scale factor... |
| `GetPerimeterLength(Double, Double)` | This function returns the perimeter length of this topology object, with the maximum scale factor... |
| `GetSurfaceArea` | This function returns the surface area of this topology object as a double, with the maximum scal... |
| `GetSurfaceArea(Double)` | This function returns the surface area of this topology object as a double, with the maximum scal... |
| `GetSurfaceArea(Double, Double)` | This function returns the surface area of this topology object as a double, with the maximum scal... |
| `GetSurfaceArea` | This function returns the surface area of this topology object as a double, with the maximum scal... |
| `GetSurfaceArea(Double)` | This function returns the surface area of this topology object as a double, with the maximum scal... |
| `GetSurfaceArea(Double, Double)` | This function returns the surface area of this topology object as a double, with the maximum scal... |
| `GetVolume` | This function returns the volume of this topology object as a double, with the maximum scale fact... |
| `GetVolume(Double)` | This function returns the volume of this topology object as a double, with the maximum scale fact... |
| `GetVolume(Double, Double)` | This function returns the volume of this topology object as a double, with the maximum scale fact... |
| `GetVolume` | This function returns the volume of this topology object as a double, with the maximum scale fact... |
| `GetVolume(Double)` | This function returns the volume of this topology object as a double, with the maximum scale fact... |
| `GetVolume(Double, Double)` | This function returns the volume of this topology object as a double, with the maximum scale fact... |

---

### `BrepFaceCollection`
> This class represents a collection of faces corresponding to the Brep.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetEnumerator` | Returns an enumeration of this collection. |

---

### `BrepFaceEnumerator`
> This class represents an enumeration of faces corresponding to the Brep.

**Properties:**

| Property | Description |
|----------|-------------|
| `Current` | Accesses the current item in the enumeration. |

---

### `BrepShellCollection`
> This class represents a collection of shells corresponding to the Brep.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetEnumerator` | Returns an enumeration of this collection. |

---

### `BrepShellEnumerator`
> This class represents an enumeration of shells corresponding to the Brep.

**Properties:**

| Property | Description |
|----------|-------------|
| `Current` | Accesses the current item in the enumeration. |

---

### `BrepVertexCollection`
> This class represents a collection of vertices corresponding to the Brep.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetEnumerator` | Returns an enumeration of this collection. |

---

### `BrepVertexEnumerator`
> This class represents an enumeration of vertices corresponding to the Brep.

**Properties:**

| Property | Description |
|----------|-------------|
| `Current` | Accesses the current item in the enumeration. |

---

### `Complex`
> This .NET class wraps the AcBrComplex ObjectARX class.

**Constructors:**

- `Complex(FullSubentityPath)` — Constructs a complex from the given path.

**Properties:**

| Property | Description |
|----------|-------------|
| `Shells` | Accesses all the shells. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetShellsStartingFrom(Shell)` | Returns a collection of shells starting from a starting point. |

---

### `ComplexShellCollection`
> This class represents a collection of shells corresponding to the complex.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetEnumerator` | Returns an enumeration of this collection. |

---

### `ComplexShellEnumerator`
> This class represents an enumeration of shells corresponding to the complex.

**Properties:**

| Property | Description |
|----------|-------------|
| `Current` | Accesses the current item in the enumeration. |

---

### `Edge`
> This .NET class wraps the AcBrEdge ObjectARX class.

**Constructors:**

- `Edge(FullSubentityPath)` — Constructs an edge from the given path.

**Properties:**

| Property | Description |
|----------|-------------|
| `Curve` | Accesses the curve of the edge object. |
| `IsOrientToCurve` | Assesses if the edge is oriented to a curve. |
| `Loops` | Accesses all the loops. |
| `Vertex1` | Accesses the start vertex of the edge in its natural orientation from vertex1 to vertex2. |
| `Vertex2` | Accesses the end vertex of the edge in its natural orientation from vertex1 to vertex2. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetCurveAsNurb` | This function returns the the edge's underlying curve. |
| `GetCurveAsNurb(Double)` | This function returns the the edge's underlying curve. |
| `GetCurveAsNurb(Double, Double)` | This function returns the the edge's underlying curve. |
| `GetLoopsStartingFrom(BoundaryLoop)` | Returns a collection of loops starting from a starting point. |

---

### `EdgeLoopCollection`
> This class represents a collection of loops corresponding to the edge.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetEnumerator` | Returns an enumeration of this collection. |

---

### `EdgeLoopEnumerator`
> This class represents an enumeration of loops corresponding to the edge.

**Properties:**

| Property | Description |
|----------|-------------|
| `Current` | Accesses the current item in the enumeration. |

---

### `Element`
> This .NET class wraps the AcBrElement ObjectARX class.

---

### `Element2d`
> This .NET class wraps the AcBrElement2d ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Nodes` | Accesses all the nodes. |
| `Normal` | Accesses the normalized model space normal vector computed on the plane defined by the element no... |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetNodesStartingFrom(Node)` | Returns a collection of nodes starting from a starting point. |

---

### `Element2dNodeCollection`
> This class represents a collection of nodes corresponding to an Element2d object.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetEnumerator` | Returns an enumeration of this collection. |

---

### `Element2dNodeEnumerator`
> This class represents an enumeration of nodes corresponding to an Element2d object.

**Properties:**

| Property | Description |
|----------|-------------|
| `Current` | Accesses the current item in the enumeration. |

---

### `Element2dShape`
> This enum defines the shapes of the 2D elements.

---

### `EnumeratorBase`
> This .NET class wraps the AcBrTraverser ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `BrepChanged` | Assesses whether the associated AutoCAD object has changed since this topology object was last set. |
| `IsNull` | Assesses if the object is uninitialized or invalidated (that is, empty). |
| `ValidationLevel` | Accesses the validation level to be used in all data queries that require access to the associate... |

**Methods:**

| Method | Description |
|--------|-------------|
| `MoveNext` | This method advances one item forward. |
| `Reset` | This method resets the enumeration to point to the beginning. |

---

### `ErrorStatus`
> The ErrorStatus enumerated values are used by all BREP functions.

---

### `Exception`
> This class provides a container for BREP errors.

**Constructors:**

- `Exception(ErrorStatus, String)` — This constructor sets an error status to be thrown, with an error message.
- `Exception(ErrorStatus)` — This constructor sets an error status to be thrown.
- `Exception()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ErrorStatus` | Returns the ErrorStatus property value. |

---

### `Face`
> This .NET class wraps the AcBrFace ObjectARX class.

**Constructors:**

- `Face(FullSubentityPath)` — Constructs a face from the given path.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsOrientToSurface` | Assesses if the outside of the face is in the direction of the surface normal. |
| `Loops` | Accesses all the loops associated with this object. |
| `Shell` | Accesses the shell associated with this object. |
| `Surface` | Accesses the surface associated with this object. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetArea` | This function calculates the area of the face. |
| `GetArea(Double)` | This function calculates the area of the face. |
| `GetArea(Double, Double)` | This function calculates the area of the face. |
| `GetLoopsStartingFrom(BoundaryLoop)` | Returns a collection of loops starting from a starting point. |
| `GetSurfaceAsNurb` | This function returns this face's underlying surface as a subset NurbSurface, with the entire cha... |
| `GetSurfaceAsNurb(Double)` | This function returns this face's underlying surface as a subset NurbSurface, with the entire cha... |
| `GetSurfaceAsNurb(Double, Double)` | This function returns this face's underlying surface as a subset NurbSurface, with the entire cha... |
| `GetSurfaceAsTrimmedNurbs` | The GetSurfaceAsTrimmedNurbs() model space trimmed surface query converts this face's underlying ... |

---

### `FaceLoopCollection`
> This class represents a collection of loops corresponding to the face.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetEnumerator` | Returns an enumeration of this collection. |

---

### `FaceLoopEnumerator`
> This class represents an enumeration of loops corresponding to the face.

**Properties:**

| Property | Description |
|----------|-------------|
| `Current` | Accesses the current item in the enumeration. |

---

### `Hit`
> This .NET class wraps the AcBrHit ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `EntityAssociated` | Accesses the topology object whose line containment test generated this hit object. |
| `EntityEntered` | Accesses the dimensionally lowest topological entity that contains the segment along the original... |
| `EntityHit` | Accesses the dimensionally lowest topological entity that contains this hit. |
| `IsBrepChanged` | Assesses whether the associated AutoCAD object has changed since this topology object was last set. |
| `IsNull` | Assesses if this object is null. |
| `Point` | Accesses the point for the hit object. |
| `ValidationLevel` | Accesses the validation level to be used in all data queries that require access to the associate... |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if the two objects are equal. |
| `GetHashCode` | Returns the hash code for this object. |

---

### `LoopEdgeCollection`
> This class represents a collection of edges corresponding to the loop.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetEnumerator` | Returns an enumeration of this collection. |

---

### `LoopEdgeEnumerator`
> This class represents an enumeration of edges corresponding to the loop.

**Properties:**

| Property | Description |
|----------|-------------|
| `Current` | Accesses the current item in the enumeration. |

---

### `LoopType`
> The LoopType enum classifies a loop as interior, exterior, and so on.

---

### `LoopVertexCollection`
> This class represents a collection of vertices corresponding to the loop.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetEnumerator` | Returns an enumeration of this collection. |

---

### `LoopVertexEnumerator`
> This class represents an enumeration of vertices corresponding to the loop.

**Properties:**

| Property | Description |
|----------|-------------|
| `Current` | Accesses the current item in the enumeration. |

---

### `MassProperties`
> This .NET class wraps the AcBrMassProps ObjectARX struct.

**Properties:**

| Property | Description |
|----------|-------------|
| `Centroid` | Accesses the centroid value. |
| `Mass` | Accesses the mass value. |
| `MomentsOfIntertia` | Accesses the rigid body's moment vector of inertia. |
| `PrincipalMoments` | Accesses the principal moment vector at the centroid. |
| `ProductsOfIntertia` | Accesses the vector product of inertia. |
| `RadiiOfGyration` | Accesses the radii of gyration. |
| `Volume` | Accesses the volume. |

---

### `Mesh`
> This .NET class wraps the AcBrMesh ObjectARX class.

---

### `Mesh2d`
> This .NET class wraps the AcBrMesh2d ObjectARX class.

**Constructors:**

- `Mesh2d(Mesh2dFilter)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Element2ds` | Accesses all the Mesh2d elements. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetElement2dsStartingFrom(Element2d)` | Returns a collection of Mesh2d elements starting from a starting point. |

---

### `Mesh2dControl`
> This .NET class wraps the AcBrMesh2dControl ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `ElementShape` | Accesses the element's shape. |
| `MaxAspectRatio` | Accesses the maximum aspect ratio as a double. |

---

### `Mesh2dElement2dCollection`
> This class represents a collection of Element2d objects corresponding to the Mesh2d object.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetEnumerator` | Returns an enumeration of this collection. |

---

### `Mesh2dElement2dEnumerator`
> This class represents an enumeration of Element2d objects corresponding to the Mesh2d object.

**Properties:**

| Property | Description |
|----------|-------------|
| `Current` | Accesses the current item in the enumeration. |

---

### `Mesh2dFilter`
> This .NET class wraps the AcBrMesh2dFilter ObjectARX class.The Mesh2dFilter class is the interface class for 2d mesh filters.

**Methods:**

| Method | Description |
|--------|-------------|
| `Insert(BrepEntity, Mesh2dControl)` | The Insert() function associates a specific 2d mesh control with a topology object, and adds it t... |

---

### `MeshControl`
> This .NET class wraps the AcBrMeshControl ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `AngleTolerance` | Accesses the maximum angle tolerance as a double. |
| `DistanceTolerance` | Accesses the maximum distance tolerance as a double. |
| `MaxNodeSpacing` | Accesses the maximum node spacing as a double. |
| `MaxSubdivisions` | Accesses the maximum number of subdivisions as an unsigned 32-bit integer. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if the two objects are equal. |
| `GetHashCode` | Returns the hash code for this object. |

---

### `MeshEntity`
> This .NET class wraps the AcBrMeshEntity ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `EntityAssociated` | Accesses the dimensionally lowest topology object associated with this mesh object. |
| `EntityAssociated` | Accesses the dimensionally lowest topology object associated with this mesh object. |
| `IsBrepChanged` | Assesses if the BREP value has changed. |
| `IsBrepChanged` | Assesses if the BREP value has changed. |
| `IsNull` | Assesses if this mesh object has been set to anything meaningful. |
| `IsNull` | Assesses if this mesh object has been set to anything meaningful. |
| `ValidationLevel` | Accesses the validation level to be used in all data queries that require access to the associate... |
| `ValidationLevel` | Accesses the validation level to be used in all data queries that require access to the associate... |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if the two objects are equal. |
| `Equals(Object)` | Returns true if the two objects are equal. |
| `GetHashCode` | Returns the hash code for this object. |
| `GetHashCode` | Returns the hash code for this object. |

---

### `Node`
> This .NET class wraps the AcBrNode ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Point` | Accesses this node's underlying point as a Point3d object, with the entire chain of transforms fr... |

---

### `PointContainment`
> Defines how the points are contained.

---

### `Shell`
> This .NET class wraps the AcBrShell ObjectARX class.

**Constructors:**

- `Shell(FullSubentityPath)` — Constructs a shell from the given path.

**Properties:**

| Property | Description |
|----------|-------------|
| `Complex` | Accesses the complex associated with this object. |
| `Faces` | Accesses all the faces associated with this object. |
| `ShellType` | Accesses the shell type associated with this object. |

---

### `ShellFaceCollection`
> This class represents a collection of faces corresponding to the shell.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetEnumerator` | Returns an enumeration of this collection. |

---

### `ShellFaceEnumerator`
> This class represents an enumeration of faces corresponding to the shell.

**Properties:**

| Property | Description |
|----------|-------------|
| `Current` | Accesses the current item in the enumeration. |

---

### `ShellType`
> The ShellType enum classifies a shell as interior, exterior, and so on.

---

### `ValidationLevel`
> The ValidationLevel enum sets the level of validation for a BREP object.

---

### `Vertex`
> This .NET class wraps the AcBrVertex ObjectARX class.

**Constructors:**

- `Vertex(FullSubentityPath)` — Constructs a vertex from the given path.

**Properties:**

| Property | Description |
|----------|-------------|
| `Edges` | Accesses all the edges associated with this object. |
| `Loops` | Accesses all the loops associated with this object. |
| `Point` | Accesses this vertex's underlying point as a Point3d object, with the entire chain of transforms ... |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetEdgesStartingFrom(Edge)` | Returns a collection of edges starting from a starting point. |
| `GetLoopsStartingFrom(BoundaryLoop)` | Returns a collection of loops starting from a starting point. |

---

### `VertexEdgeCollection`
> This class represents a collection of edges corresponding to the vertex.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetEnumerator` | Returns an enumeration of this collection. |

---

### `VertexEdgeEnumerator`
> This class represents an enumeration of edges corresponding to the vertex.

**Properties:**

| Property | Description |
|----------|-------------|
| `Current` | Accesses the current item in the enumeration. |

---

### `VertexLoopCollection`
> This class represents a collection of loops corresponding to the vertex.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetEnumerator` | Returns an enumeration of this collection. |

---

### `VertexLoopEnumerator`
> This class represents an enumeration of loops corresponding to the vertex.

**Properties:**

| Property | Description |
|----------|-------------|
| `Current` | Accesses the current item in the enumeration. |

---

