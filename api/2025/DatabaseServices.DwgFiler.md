# DatabaseServices.DwgFiler

> Namespace: `Autodesk.AutoCAD.DatabaseServices`  
> AutoCAD 2025 (net8.0)  
> 53 members

### `DwgFiler`
> This abstract class provides the interface for derived classes that are used for I/O operations that work with the DWG information format.

**Properties:**

| Property | Description |
|----------|-------------|
| `DwgVersion` | Accesses the drawing file version, such as Release 13 or Release 14. |
| `ExtendedMinorVersion` | This is ExtendedMinorVersion, a member of class DwgFiler. |
| `FilerStatus` | Accesses the current status of the filer. |
| `FilerType` | Accesses the actual type of the filer. |
| `Position` | This function is not implemented. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ReadAddress` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `ReadBinaryChunk` | A BChunk is stored as a length (a short) followed by its data. |
| `ReadBoolean` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `ReadByte` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `ReadBytes(Byte[])` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `ReadDouble` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `ReadHandle` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `ReadHardOwnershipId` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `ReadHardPointerId` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `ReadInt16` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `ReadInt32` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `ReadInt64` | This .NET method wraps the ObjectARX method AcDbDwgFiler::readInt64. |
| `ReadPoint2d` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `ReadPoint3d` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `ReadScale3d` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `ReadSoftOwnershipId` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `ReadSoftPointerId` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `ReadString` | This interface, when implemented, checks filer status. |
| `ReadUInt16` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `ReadUInt32` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `ReadUInt64` | This .Net method wraps the ObjectARX method AcDbDwgFiler::readUInt64. |
| `ReadVector2d` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `ReadVector3d` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `ResetFilerStatus` | This interface when implemented resets the filer status. |
| `Seek(Int64, Int32)` | This .Net method wraps the ObjectARX method AcDbDwgFiler::seek. |
| `WriteAddress(IntPtr)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteBinaryChunk(Byte[])` | A BChunk is stored as a length (a short) followed by a pointer to its data. |
| `WriteBoolean(Boolean)` | The implementation of this function should follow that of the ObjectARX internal filers. It shoul... |
| `WriteByte(Byte)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteBytes(Byte[])` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteDouble(Double)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteHandle(Handle)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteHardOwnershipId(ObjectId)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteHardPointerId(ObjectId)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteInt16(Int16)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteInt32(Int32)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteInt64(Int64)` | This .Net method wraps the ObjectARX method AcDbDwgFiler::writeInt64. |
| `WritePoint2d(Point2d)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WritePoint3d(Point3d)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteScale3d(Scale3d)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteSoftOwnershipId(ObjectId)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteSoftPointerId(ObjectId)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteString(String)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteUInt16(UInt16)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteUInt32(UInt32)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteUInt64(UInt64)` | This .Net method wraps the ObjectARX method AcDbDwgFiler::writeUInt64. |
| `WriteVector2d(Vector2d)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteVector3d(Vector3d)` | The implementation of this function should follow that of the ObjectARX internal filers. |

---

