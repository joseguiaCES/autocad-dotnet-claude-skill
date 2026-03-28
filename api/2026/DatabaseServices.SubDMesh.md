# DatabaseServices.SubDMesh

> Namespace: `Autodesk.AutoCAD.DatabaseServices`  
> AutoCAD 2026 (net8.0)  
> 66 members

### `SubDMesh`
> This .NET class wraps the ObjectARX AcDbSubDMesh Class.

**Constructors:**

- `SubDMesh()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `EdgeArray` | This is EdgeArray, a member of class SubDMesh. |
| `FaceArray` | This .NET property wraps the ObjectARX method AcDbSubDMesh::getFaceArray. |
| `NormalArray` | This .NET property wraps the ObjectARX method AcDbSubDMesh::getNormalArray. |
| `NumberOfEdges` | This is NumberOfEdges, a member of class SubDMesh. |
| `NumberOfFaces` | This .NET property wraps the ObjectARX method AcDbSubDMesh::numOfFaces. |
| `NumberOfSubDividedFaces` | This .NET property wraps the ObjectARX method AcDbSubDMesh::numOfSubDividedFaces. |
| `NumberOfSubDividedVertices` | This .NET property wraps the ObjectARX method AcDbSubDMesh::numOfSubDividedVertices. |
| `NumberOfVertices` | This .NET property wraps the ObjectARX method AcDbSubDMesh::numOfVertices. |
| `SmoothLevel` | This .NET property wraps the ObjectARX method AcDbSubDMesh::subdLevel. |
| `SubDividedFaceArray` | This .NET property wraps the ObjectARX method AcDbSubDMesh::getSubDividedFaceArray. |
| `SubDividedNormalArray` | This .NET property wraps the ObjectARX method AcDbSubDMesh::getSubDividedNormalArray. |
| `SubDividedVertices` | This .NET property wraps the ObjectARX method AcDbSubDMesh::getSubDividedVertices. |
| `VertexColorArray` | This wraps the ObjectARX AcDbSubDMesh::getVertexColorArray() and AcDbSubDMesh::setVertexColorArra... |
| `VertexNormalArray` | This wraps the ObjectARX AcDbSubDMesh::getVertexNormalArray and AcDbSubDMesh::setVertexNormalArra... |
| `VertexTextureArray` | This wraps the ObjectARX AcDbSubDMesh::getVertexTextureArray() and AcDbSubDMesh::setVertexTexture... |
| `Vertices` | This .NET property wraps the ObjectARX method AcDbSubDMesh::getVertices. |
| `Watertight` | This .NET property wraps the ObjectARX method AcDbSubDMesh::isWatertight. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Cap(FullSubentityPath[])` | This wraps the ObjectARX AcDbSubDMesh::cap() method. |
| `Collapse(SubentityId)` | This wraps the ObjectARX AcDbSubDMesh::collapse() method. |
| `ComputeSurfaceArea` | This .NET method wraps the ObjectARX method AcDbSubDMesh::computeSurfaceArea. |
| `ComputeVolume` | This .NET method wraps the ObjectARX method AcDbSubDMesh::computeVolume. |
| `ConvertToSolid(Boolean, Boolean)` | This .NET method wraps the ObjectARX AcDbSubDMesh::convertToSolid. |
| `ConvertToSurface(Boolean, Boolean)` | This .NET method wraps the ObjectARX method AcDbSubDMesh::convertToSurface Method. |
| `ConvertToSurface(Boolean, SubentityId)` | This .NET method wraps the ObjectARX method AcDbSubDMesh::convertToSurface(bool bConvertAsSmooth,... |
| `ExtrudeConnectedFaces(FullSubentityPath[], Point3dCollection, Double)` | This wraps the ObjectARX AcDbSubDMesh::extrudeConnectedFaces() method. |
| `ExtrudeConnectedFaces(FullSubentityPath[], Double, Vector3d, Double)` | This wraps the ObjectARX AcDbSubDMesh::extrudeConnectedFaces(const AcDbFullSubentPathArray&amp; s... |
| `ExtrudeFaces(FullSubentityPath[], Point3dCollection, Double)` | This .NET method wraps the ObjectARX method AcDbSubDMesh::extrudeFaces(const AcDbFullSubentPathAr... |
| `ExtrudeFaces(FullSubentityPath[], Double, Vector3d, Double)` | This .NET method wraps the ObjectARX method AcDbSubDMesh::extrudeFaces(const AcDbFullSubentPathAr... |
| `GetAdjacentSubentPath(FullSubentityPath, SubentityType)` | This .NET method wraps the ObjectARX method AcDbSubDMesh::getAdjacentSubentPath. |
| `GetCrease(FullSubentityPath[])` | This .NET method wraps the ObjectARX method AcDbSubDMesh::getCrease. |
| `GetCrease(SubentityId)` | This .NET method wraps the ObjectARX method AcDbSubDMesh::getCrease. |
| `GetFacePlane(SubentityId)` | This .NET method wraps the ObjectARX method AcDbSubDMesh::getFacePlane. |
| `GetNumberOfSubDividedFacesAt(FullSubentityPath[])` | This .NET method wraps the ObjectARX method AcDbSubDMesh::numOfSubDividedFacesAt. |
| `GetObjectMesh(DBObject, MeshFaceterData)` | Tessellates existing solid or surface object to mesh data using the given faceter settings. |
| `GetSubDividedVertexAt(SubentityId)` | This .NET method wraps the ObjectARX method AcDbSubDMesh::getSubDividedVertexAt (AcDbSubentId&, A... |
| `GetSubDividedVertexAt(Int32)` | This .NET method wraps the ObjectARX method AcDbSubDMesh::getSubDividedVertexAt(Adesk::Int32, AcG... |
| `GetSubentColor(SubentityId)` | This .NET method wraps the ObjectARX method AcDbSubDMesh::getSubentColor. |
| `GetSubentMaterial(SubentityId)` | This .NET method wraps the ObjectARX method AcDbSubDMesh::getSubentMaterial. |
| `GetSubentMaterialMapper(SubentityId)` | This .NET method wraps the ObjectARX method AcDbSubDMesh::getSubentMaterialMapper. |
| `GetSubentPath(Int32, SubentityType)` | This .NET method wraps the ObjectARX method AcDbSubDMesh::getSubentPath. |
| `GetVertexAt(SubentityId)` | This .NET method wraps the ObjectARX method AcDbSubDMesh::getVertexAt. |
| `GetVertexAt(Int32)` | This .NET method wraps the ObjectARX method AcDbSubDMesh::getVertexAt. |
| `MergeFaces(FullSubentityPath[])` | This wraps the ObjectARX AcDbSubDMesh::mergeFaces() method. |
| `Setbox(Double, Double, Double, Int32, Int32, Int32, Int32)` | This .NET method wraps the ObjectARX method AcDbSubDMesh::setBox. |
| `SetCone(Double, Double, Double, Int32, Int32, Int32, Double, Int32)` | This .NET method wraps the ObjectARX method AcDbSubDMesh::setCone. |
| `SetCrease(FullSubentityPath[], Double)` | This .NET method wraps the ObjectARX method AcDbSubDMesh::setCrease(AcDbFullSubentPathArray&, dou... |
| `SetCrease(Double)` | This .NET method wraps the ObjectARX method AcDbSubDMesh::setCrease(double). |
| `SetCylinder(Double, Double, Double, Int32, Int32, Int32, Int32)` | This .NET method wraps the ObjectARX method AcDbSubDMesh::setCylinder. |
| `SetDragStatus(DragStatus)` | This function is called when a drag operation involving this entity is starting, ending, or abort... |
| `SetPyramid(Double, Double, Int32, Int32, Int32, Int32, Double, Int32)` | This .NET method wraps the ObjectARX method AcDbSubDMesh::setPyramid. |
| `SetSphere(Double, Int32, Int32, Int32)` | This .NET method wraps the ObjectARX method AcDbSubDMesh::setSphere. |
| `SetSubDMesh(Point3dCollection, Int32Collection, Int32)` | This .NET method wraps the ObjectARX method AcDbSubDMesh::setSubDMesh. |
| `SetSubentColor(SubentityId, Color)` | This .NET method wraps the ObjectARX method AcDbSubDMesh::setSubentColor. |
| `SetSubentMaterial(SubentityId, ObjectId)` | This .NET method wraps the ObjectARX method AcDbSubDMesh::setSubentMaterial. |
| `SetSubentMaterialMapper(SubentityId, Mapper)` | This .NET method wraps the ObjectARX method AcDbSubDMesh::setSubentMaterialMapper. |
| `SetTorus(Double, Int32, Int32, Double, Double, Int32)` | This .NET method wraps the ObjectARX method AcDbSubDMesh::setTorus. |
| `SetVertexAt(SubentityId, Point3d)` | This .NET method wraps the ObjectARX method AcDbSubDMesh::setVertexAt. |
| `SetVertexAt(Int32, Point3d)` | This .NET method wraps the ObjectARX method AcDbSubDMesh::setVertexAt. |
| `SetWedge(Double, Double, Double, Int32, Int32, Int32, Int32, Int32, Int32)` | This .NET method wraps the ObjectARX method AcDbSubDMesh::setWedge. |
| `Spin(SubentityId)` | This wraps the ObjectARX AcDbSubDMesh::spin() method. |
| `SplitFace(SubentityId, SubentityId, Point3d, SubentityId, Point3d)` | This .NET method wraps the ObjectARX method AcDbSubDMesh::splitFace. |
| `SubdDivideDown` | This .NET method wraps the ObjectARX method AcDbSubDMesh::subdDivideDown. |
| `SubdDivideUp` | This .NET method wraps the ObjectARX method AcDbSubDMesh::subdDivideUp. |
| `SubdRefine(FullSubentityPath[])` | This .NET method wraps the ObjectARX method AcDbSubDMesh::subdRefine. |
| `SubdRefine` | This .NET method wraps the ObjectARX method AcDbSubDMesh::subdRefine. |

---

