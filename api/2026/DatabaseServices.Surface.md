# DatabaseServices.Surface

> Namespace: `Autodesk.AutoCAD.DatabaseServices`  
> AutoCAD 2026 (net8.0)  
> 56 members

### `Surface`
> This .Net class wraps the ObjectARX class AcDbSurface.

**Constructors:**

- `Surface()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `CreationActionBodyId` | This wraps the ObjectARX AcDbSurface::creationActionBodyId() method. |
| `GeometricExtents` | Accesses the corner points (in WCS coordinates) of a box (with edges parallel to the WCS X, Y, an... |
| `ModificationActionBodyIds` | This wraps the ObjectARX AcDbSurface::modificationActionBodyIds() method. |
| `Perimeter` | This wraps the ObjectARX AcDbSurface::getPerimeter() method. |
| `UIsoLineDensity` | This wraps the ObjectARXAcDbSurface::setUIsolineDensity() and AcDbSurface::uIsolineDensity() meth... |
| `UsesGraphicsCache` | This property is a wrapper for the AcDbSurface::usesGraphicsCache() method which is used by AutoC... |
| `VIsoLineDensity` | This wraps the ObjectARX AcDbSurface::setVIsolineDensity() and AcDbSurface::vIsolineDensity() met... |
| `WireframeType` | This wraps the ObjectARX AcDbSurface::getWireframeType() and AcDbSurface::setWireframeType() meth... |

**Methods:**

| Method | Description |
|--------|-------------|
| `BooleanIntersect(Solid3d)` | This is BooleanIntersect, a member of class Surface. |
| `BooleanIntersect(Surface)` | This is BooleanIntersect, a member of class Surface. |
| `BooleanSubtract(Solid3d)` | This is BooleanSubtract, a member of class Surface. |
| `BooleanSubtract(Surface)` | This is BooleanSubtract, a member of class Surface. |
| `BooleanUnion(Surface)` | This is BooleanUnion, a member of class Surface. |
| `ChamferEdges(SubentityId[], SubentityId, Double, Double, Boolean)` | This wraps AcDbSurface::chamferEdges() method. |
| `ChamferEdges(SubentityId[], SubentityId, Double, Double)` | This .NET method wraps the ObjectARX method AcDbSurface::chamferEdges Method. |
| `ConvertToNurbSurface` | This wraps the ObjectARX AcDbSurface::convertToNurbSurface() method. |
| `ConvertToRegion` | This is ConvertToRegion, a member of class Surface. |
| `CreateBlendSurface(LoftProfile, LoftProfile, BlendOptions)` | This wraps the ObjectARX AcDbSurface::createBlendSurface () method. |
| `CreateBlendSurface(LoftProfile, LoftProfile, BlendOptions, Boolean)` | This wraps the ObjectARX AcDbSurface::createBlendSurface() method. |
| `CreateExtrudedSurface(Profile3d, Vector3d, SweepOptions)` | This wraps the ObjectARX AcDbSurface::createExtrudedSurface() method. |
| `CreateExtrudedSurface(Profile3d, Vector3d, SweepOptions, Boolean)` | This wraps the ObjectARX AcDbSurface::createExtrudedSurface() method. |
| `CreateFilletSurface(ObjectId, Point3d, ObjectId, Point3d, Double, FilletTrimMode, Vector3d)` | This wraps the ObjectARX AcDbSurface::createFilletSurface() method. |
| `CreateFilletSurface(ObjectId, Point3d, ObjectId, Point3d, Double, FilletTrimMode, Vector3d, Boolean)` | This wraps the ObjectARX AcDbSurface::createFilletSurface() method. |
| `CreateFrom(Entity)` | This is CreateFrom, a member of class Surface. |
| `CreateInterferenceObjects(Entity, Int32)` | This .NET method wraps the ObjectARX method AcDbSurface::createInterferenceObjects(). |
| `CreateLoftedSurface(LoftProfile[], LoftProfile[], LoftProfile, LoftOptions)` | This wraps the ObjectARX AcDbLoftedSurface::createLoftedSurface () method. |
| `CreateLoftedSurface(LoftProfile[], LoftProfile[], LoftProfile, LoftOptions, Boolean)` | This wraps the ObjectARX AcDbLoftedSurface::createLoftedSurface () method. |
| `CreateNetworkSurface(Profile3d[], Profile3d[])` | This wraps the ObjectARX AcDbSurface:: createNetworkSurface () method. |
| `CreateNetworkSurface(Profile3d[], Profile3d[], Boolean)` | This wraps the ObjectARX AcDbSurface::createNetworkSurface() method. |
| `CreateOffsetSurface(Entity, Double)` | This wraps the ObjectARX AcDbSurface::createOffsetSurface () method. |
| `CreateOffsetSurface(Entity, Double, Boolean)` | This wraps the ObjectARX AcDbSurface::createOffsetSurface () method. |
| `CreatePatchSurface(PathRef, ObjectIdCollection, Int32, Double)` | This wrap ObjectARX AcDbSurface::createPatchSurface () method. |
| `CreatePatchSurface(PathRef, ObjectIdCollection, Int32, Double, Boolean)` | This wraps the ObjectARX AcDbSurface::createPatchSurface () method. |
| `CreateRevolvedSurface(Profile3d, Profile3d, Boolean, Double, Double, RevolveOptions)` | This wraps the ObjectARX AcDbSurface::createRevolvedSurface() method. |
| `CreateRevolvedSurface(Profile3d, Profile3d, Boolean, Double, Double, RevolveOptions, Boolean)` | This wraps the ObjectARX AcDbSurface::createRevolvedSurface( ) method. |
| `CreateRevolvedSurface(Profile3d, Point3d, Vector3d, Double, Double, RevolveOptions)` | This wraps the ObjectARX AcDbSurface::createRevolvedSurface() method. |
| `CreateRevolvedSurface(Profile3d, Point3d, Vector3d, Double, Double, RevolveOptions, Boolean)` | This wraps the ObjectARX AcDbSurface::createRevolvedSurface() method. |
| `CreateSectionObjects(Plane)` | This .NET method wraps the ObjectARX method AcDbSurface::createSectionObjects Method. |
| `CreateSweptSurface(Profile3d, Profile3d, SweepOptions)` | This wraps the ObjectARX AcDbSurface:: createSweptSurface() method. |
| `CreateSweptSurface(Profile3d, Profile3d, SweepOptions, Boolean)` | This wraps the ObjectARX AcDbSurface::createSweptSurface() method. |
| `FilletEdges(SubentityId[], Double, Boolean)` | This wraps the ObjectARX AcDbSurface::filletEdges() method. |
| `FilletEdges(SubentityId[], DoubleCollection, DoubleCollection, DoubleCollection)` | This .NET method wraps the ObjectARX method AcDbSurface::filletEdges. |
| `GetArea` | This is GetArea, a member of class Surface. |
| `GetSubentityColor(SubentityId)` | This .NET method wraps the ObjectARX method AcDbSurface::getSubentColor Method. |
| `GetSubentityMaterial(SubentityId)` | This .NET method wraps the ObjectARX method AcDbSurface::getSubentMaterial Method. |
| `GetSubentityMaterialMapper(SubentityId)` | This .NET method wraps the ObjectARX method AcDbSurface::getSubentMaterialMapper. |
| `ImprintEntity(Entity)` | Overloads for the Surface.ImprintEntity method. |
| `ProjectOnToSurface(Entity, Vector3d)` | This wraps the ObjectARX AcDbSurface::projectOnToSurface() method. |
| `RayTest(Point3d, Vector3d, Double, SubentityId[], DoubleCollection)` | This wraps the ObjectARX AcDbSurface::rayTest() method. |
| `SetSubentityColor(SubentityId, Color)` | This .NET method wraps the ObjectARX method AcDbSurface::setSubentColor Method. |
| `SetSubentityMaterial(SubentityId, ObjectId)` | This .NET method wraps the ObjectARX method AcDbSurface::setSubentMaterial Method. |
| `SetSubentityMaterialMapper(SubentityId, Mapper)` | This .NET method wraps the ObjectARX method AcDbSurface::setSubentMaterialMapper Method. |
| `SliceByPlane(Plane)` | This .NET method wraps the ObjectARX method AcDbSurface::sliceByPlane Method. |
| `SliceBySurface(Surface)` | This .NET method wraps the ObjectARX method AcDbSurface::sliceBySurface Method. |
| `Thicken(Double, Boolean)` | This is Thicken, a member of class Surface. |

---

