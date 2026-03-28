# DatabaseServices.Solid3d

> Namespace: `Autodesk.AutoCAD.DatabaseServices`  
> AutoCAD 2026 (net8.0)  
> 60 members

### `Solid3d`
> This .Net class wraps the ObjectARX class AcDbSolid3d.

**Constructors:**

- `Solid3d()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Area` | Returns the area set to the surface area of the solid. |
| `GeometricExtents` | Accesses the corner points (in WCS coordinates) of a box (with edges parallel to the WCS X, Y, an... |
| `IsNull` | Returns true if the solid does not have a ShapeManager object within itself. |
| `MassProperties` | Returns the MassProperties property value. |
| `NumChanges` | Returns the number of changes that have occurred to this solid since it was first created. |
| `RecordHistory` | Returns whether the solid will record operations supported by solid history. |
| `ShowHistory` | Returns whether items in the history should be drawn when the system variable SHOWHIST is 1. |
| `UsesGraphicsCache` | This property is a wrapper for the AcDb3dSolid::usesGraphicsCache() method which is used by AutoC... |

**Methods:**

| Method | Description |
|--------|-------------|
| `BooleanOperation(BooleanOperationType, Solid3d)` | Performs Boolean operation between this solid and Solid. |
| `ChamferEdges(SubentityId[], SubentityId, Double, Double)` | Creates chamfers at the edges of a solid. |
| `CheckInterference(Solid3d)` | Checks whether this solid interferes with otherSolid. |
| `CleanBody` | Removes all edges and faces not necessary to support the topology of the solid. |
| `ConvertToBrepAtSubentPaths(FullSubentityPath[])` | Converts individual history items from a parameterized type such as a box to a simple boundary-re... |
| `CopyEdge(SubentityId)` | Copies the specified edge as an AutoCAD entity, which can be an Line, AcDbCircle, AcDbArc, Ellips... |
| `CopyFace(SubentityId)` | Copies the specified face as an AutoCAD entity, which can be an Region if the face is planar, or ... |
| `CreateBox(Double, Double, Double)` | Creates a box solid primitive with centroid at world origin. |
| `CreateExtrudedSolid(Entity, SubentityId, Double, SweepOptions)` | Creates an extruded solid by extruding an entity or face. |
| `CreateExtrudedSolid(Entity, SubentityId, Vector3d, SweepOptions)` | Creates an extruded solid by extruding an entity or face. |
| `CreateExtrudedSolid(Entity, Vector3d, SweepOptions)` | Creates an extruded solid by extruding an entity or face. |
| `CreateFrom(Entity)` | This is CreateFrom, a member of class Solid3d. |
| `CreateFrustum(Double, Double, Double, Double)` | Creates a cylinder or cone with the world origin being centered about its diameter and positioned... |
| `CreateLoftedSolid(LoftProfile[], LoftProfile[], LoftProfile, LoftOptions)` | This wraps the ObjectARX AcDb3dSolid::createLoftedSolid () method. |
| `CreateLoftedSolid(Entity[], Entity[], Entity, LoftOptions)` | This .NET method wraps the ObjectARX method AcDb3dSolid::createLoftedSolid. |
| `CreatePyramid(Double, Int32, Double, Double)` | Creates a pyramid with the world origin being centered about its base and positioned at half of t... |
| `CreateRevolvedSolid(Entity, SubentityId, Point3d, Vector3d, Double, Double, RevolveOptions)` | Creates revolved solid by revolving an entity or face. |
| `CreateRevolvedSolid(Entity, Point3d, Vector3d, Double, Double, RevolveOptions)` | Creates revolved solid by revolving an entity or face. |
| `CreateSculptedSolid(Entity[], IntegerCollection)` | This wraps the ObjectARX AcDb3dSolid::createSculptedSolid() method. |
| `CreateSphere(Double)` | Creates a sphere with centroid at world origin and radius radius. |
| `CreateSweptSolid(Entity, SubentityId, Entity, SweepOptions)` | Creates a swept solid by sweeping an entity or face along a path. |
| `CreateSweptSolid(Entity, Entity, SweepOptions)` | Creates a swept solid by sweeping an entity or face along a path. |
| `CreateTorus(Double, Double)` | Creates a torus with centroid at the WCS origin and using the WCS Z axis as the axis of rotationa... |
| `CreateWedge(Double, Double, Double)` | Creates a wedge solid with center at the WCS origin. |
| `Extrude(Region, Double, Double)` | Creates a solid by extruding region, a distance of height with a taper angle of taper. |
| `ExtrudeAlongPath(Region, Curve, Double)` | Creates a solid by extruding region along the path curve. |
| `ExtrudeFaces(SubentityId[], Double, Double)` | Extrudes faces of a solid by a distance of height with a taper angle of taper. |
| `ExtrudeFacesAlongPath(SubentityId[], Curve)` | Extrudes the given faces along the given path curve entity, which must be an Line, AcDbArc, Circl... |
| `FilletEdges(SubentityId[], DoubleCollection, DoubleCollection, DoubleCollection)` | Creates rounded fillets the edges of a solid. |
| `GetSection(Plane)` | Creates an Region entity that represents the intersection of plane with the solid, and returns th... |
| `GetSubentityColor(SubentityId)` | Retrieves the color of the specified subentity. |
| `GetSubentityMaterial(SubentityId)` | Returns the material of the specified subentity. |
| `GetSubentityMaterialMapper(SubentityId)` | Retrieves the material mapper for the specified subentity. |
| `ImprintEntity(Entity)` | Intersects the given entity with the solid and imprints their intersection graph onto the solid. |
| `OffsetBody(Double)` | Offsets all faces of the solid by the given distance. |
| `OffsetFaces(SubentityId[], Double)` | Offsets the given faces of the solid by the given distance. |
| `ProjectOnToSolid(Entity, Vector3d)` | This wraps the ObjectARX AcDb3dSolid::projectOnToSolid() method. |
| `RemoveFaces(SubentityId[])` | Removes the given faces, growing the adjacent faces to fill the gaps. |
| `Revolve(Region, Point3d, Vector3d, Double)` | Creates a solid by revolving region around the axis defined by the projection of the line from ax... |
| `SeparateBody` | Separates the solid into a list of solids representing the additional disjoint volumes. |
| `SetSubentityColor(SubentityId, Color)` | Sets the color of the face or edge subentity of the Solid3d to the specified AutoCAD color. |
| `SetSubentityMaterial(SubentityId, ObjectId)` | Sets a material on a specified subentity. |
| `SetSubentityMaterialMapper(SubentityId, Mapper)` | Sets an explicit material mapper on the specified subentity. |
| `ShellBody(SubentityId[], Double)` | Changes the solid into a thin-walled solid shell with the faces offset to the outside of the soli... |
| `Slice(Surface, Boolean)` | Slices the solid by a given surface. If the negativeHalfToo parameter is true, the negative side ... |
| `Slice(Surface)` | Slices the solid by a given surface. |
| `Slice(Plane, Boolean)` | Slices the solid with plane and sets the solid to be the portion on the positive normal side plane. |
| `Slice(Plane)` | Slices the solid with plane and sets the solid to be the portion on the positive normal side plane. |
| `StlOut(String, Boolean)` | Writes out a Stereo Lithography (STL) representation of this solid to a file with the name fileNa... |
| `TaperFaces(SubentityId[], Point3d, Vector3d, Double)` | Tapers the given faces of the solid about the given base point and supplied draft vector by a giv... |
| `TransformFaces(SubentityId[], Matrix3d)` | Transforms the given faces of the solid by applying the transformation matrix to rotate and or mo... |

---

