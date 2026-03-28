# DatabaseServices.Filters

> Namespace: `Autodesk.AutoCAD.DatabaseServices.Filters`  
> AutoCAD 2025 (net8.0)

---

### `Filter`
> This .NET class wraps the AcDbFilter ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `IndexClass` | Accesses the class descriptor for the Index for this filter. |

---

### `FilteredBlockIterator`
> This .NET class wraps the AcDbFilteredBlockIterator ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `BuffersForComposition` | During use by CompositeFilteredBlockIterator, the way multiple index/filter pairs are handled is ... |
| `EstimatedHitFraction` | Used to prioritize the order in which FilteredBlockIterator objects will be used during a block t... |
| `Id` | Accesses the ObjectId at the current iterator position. |
| `Next` | Accesses the cursor and returns the next ObjectId. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Accepts(ObjectId)` | Returns true if the id is accepted (that is, if it can be output). |
| `AddToBuffer(ObjectId)` | This method adds the Id to an internal buffer maintained by an index iterator. |
| `Seek(ObjectId)` | The Seek() method is only provided to implement legacy behavior. |
| `Start` | Initiates iteration. |

---

### `Index`
> This .NET class wraps the AcDbIndex ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsUptoDate` | Accesses information in addition to TDUPDATE to verify the up-to-date status. |
| `LastUpdatedAt` | Accesses the TDUPDATE value of the Database when the index was last updated. |
| `LastUpdatedAtU` | Accesses the Universal time that the index was last updated. |
| `ObjectBeingIndexedId` | Accesses Index objects are associated with Block Table Records, and indirectly owned by them. |

**Methods:**

| Method | Description |
|--------|-------------|
| `RebuildFull(IndexUpdateData)` | This function completely rebuilds the index from the entities in the associated block table record. |

---

### `IndexUpdateData`
> This .NET class wraps the AcDbIndexUpdateData ObjectARX class.

**Methods:**

| Method | Description |
|--------|-------------|
| `AddId(ObjectId)` | This method does not check to see if the ObjectId corresponds to the same database as the one who... |
| `GetIdData(ObjectId)` | Obsolete - Use the GetIdDataPtr property instead. Returns the 32-bit data associated with id.. |
| `GetIdDataPtr(ObjectId)` | Returns the 32-bit data value associated with id. |
| `GetIdFlags(ObjectId)` | Returns the 8-bit flag value associated with id. |
| `SetIdData(ObjectId, IntPtr)` | Sets the ID data. |
| `SetIdData(ObjectId, Int32)` | Sets the ID data. |
| `SetIdFlags(ObjectId, Byte)` | Sets the ID flags. |

---

### `LayerFilter`
> This .NET class wraps the AcDbLayerFilter ObjectARX class.

**Constructors:**

- `LayerFilter()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsValid` | Assesses whether all the layers exist in the layer table of the database the object is associated... |
| `LayerCount` | Assesses the number of layers in the filter. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(String)` | This function will add the input layer to the set of layers within the filter object that define ... |
| `GetAt(Int32, String)` | This function finds the layer whose index is index and sets name to point to that layer's name. |
| `Remove(String)` | This function will remove the input layer from the filter. |

---

### `LayerIndex`
> This .NET class wraps the AcDbLayerIndex ObjectARX class.

**Constructors:**

- `LayerIndex()` — Default constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `Compute(LayerTable, BlockTableRecord)` | This function uses the layer table pointed to by pLT and the block table record pointed to by pBT... |

---

### `SpatialFilter`
> This .NET class wraps the AcDbSpatialFilter ObjectARX class.

**Constructors:**

- `SpatialFilter()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ClipSpaceToWorldCoordinateSystemTransform` | Transforms the clip boundary points from their coordinate system (whatever it may be) to WCS. |
| `Definition` | Accesses the definition of the SpatialFilter object. |
| `HasPerspectiveCamera` | Assesses if a perspective camera is currently defined for this SpatialFilter object. |
| `Inverted` | This property controls whether or not the SpatialFilter filters out the contents outside of the c... |
| `OriginalInverseBlockTransform` | Accesses the inverse of the block transform for the associated BlockReference when the Filter was... |

**Methods:**

| Method | Description |
|--------|-------------|
| `ClipVolumeIntersectsExtents(Extents3d)` | This function is used to determine whether an object with extents ext intersects this SpatialFilt... |
| `GetQueryBounds` | This function is used to get the boundary area of this SpatialFilter object. |
| `GetQueryBounds(BlockReference)` | This function has been deprecated and will be removed in a future release. |
| `GetVolume` | Transforms the SpatialFilter object's clip boundary definition into the coordinate space of the a... |
| `SetPerspectiveCamera(Point3d)` | Sets the perspective camera position to the location specified by fromPoint. |

---

### `SpatialFilterDefinition`
> This class encapsulates the data required to define a spatial filter.

**Constructors:**

- `SpatialFilterDefinition(Point2dCollection, Vector3d, Double, Double, Double, Boolean)` — This is the constructor for the SpatialFilterDefinition object.

**Properties:**

| Property | Description |
|----------|-------------|
| `BackClip` | Accesses the back clip distance in the negative extrusion direction. |
| `Elevation` | Accesses the elevation; along with the normal, this will define an ECS in which the polygon point... |
| `Enabled` | Assesses if to make the clip volume effective, or alternatively, be all of 3D space. |
| `FrontClip` | Accesses the front clip distance in the positive extrusion direction. |
| `Normal` | Accesses the positive extrusion direction vector. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetPoints` | Returns the points that define the boundary. |

---

### `SpatialFilterVolume`
> This class encapsulates the data required to describe a spatial filter's volume.

**Constructors:**

- `SpatialFilterVolume(Point3d, Point3d, Vector3d, Vector2d)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `FromPoint` | Accesses the transformed clip boundary "from" point. |
| `ToPoint` | Accesses the transformed clip boundary "to" point. |
| `UpDirection` | Accesses the transformed clip boundary normal vector. |
| `ViewField` | Accesses the transformed clip boundary's view field vector. |

---

### `SpatialIndex`
> This .NET class wraps the AcDbSpatialIndex ObjectARX class.

**Constructors:**

- `SpatialIndex()` — Default constructor.

---

