# DatabaseServices.Entity

> Namespace: `Autodesk.AutoCAD.DatabaseServices`  
> AutoCAD 2026 (net8.0)  
> 80 members

### `Entity`
> This .NET class wraps the AcDbEntity ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `BlockId` | Accesses the ObjectId of the entity's owner, which must be a BlockTableRecord. |
| `BlockName` | Accesses the name of the owner block. |
| `CastShadows` | Accesses whether the entity can cast shadows. |
| `CloneMeForDragging` | Accesses whether a clone should be created for use in a dragging operation. |
| `CollisionType` | Accesses the collision detection treatment for this entity. |
| `Color` | Accesses the full true color information for the entity within an instance of Color. |
| `ColorIndex` | Accesses the AutoCAD color number of the entity. |
| `CompoundObjectTransform` | Accesses the transformation matrix used for nested objects. |
| `Ecs` | Accesses a transformation matrix that can be used to transform vectors or points from the object'... |
| `EdgeStyleId` | Get and set the edge-only visual style object ID. |
| `EntityColor` | Accesses the color settings of the entity in an EntityColor form. |
| `FaceStyleId` | Get and set the face-only visual style object ID. |
| `ForceAnnoAllVisible` | Accesses the current ANNOALLVISIBLE value for the database See the System Variables section of th... |
| `GeometricExtents` | Accesses the corner points (in WCS coordinates) of a box (with edges parallel to the WCS X, Y, an... |
| `Hyperlinks` | Accesses a collection of hyperlinks associated with the object. |
| `IsPlanar` | Assesses if a plane contains the entity. |
| `Layer` | Accesses the name string in the LayerTableRecord object referenced by the entity. |
| `LayerId` | Accesses the ObjectId of the LayerTableRecord referenced by the entity. |
| `Linetype` | Accesses the name string in the LinetypeTableRecord object referenced by the entity. |
| `LinetypeId` | Accesses the ObjectId of the LinetypeTableRecord referenced by the entity. |
| `LinetypeScale` | Accesses the linetype scale factor for the entity. |
| `LineWeight` | Accesses the LineWeight of the entity. |
| `Material` | Accesses the material name. |
| `MaterialId` | Accesses the ID of the associated Material object. |
| `MaterialMapper` | Accesses the Mapper that is use to map a material to the entity. |
| `PlotStyleName` | Accesses the plotstyle name string of the entity. |
| `PlotStyleNameId` | Accesses the object ID of the PlaceHolder object referenced by the entity. |
| `ReceiveShadows` | Accesses whether this entity can receive shadows. |
| `Transparency` | Accesses the transparency value for the entity. |
| `Visible` | Accesses the visibility of an entity. |
| `VisualStyleId` | Get and set the full visual style object ID. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddSubentityPaths(FullSubentityPath[])` | Adds one or more subentities to an entity. |
| `BoundingBoxIntersectWith(Entity, Intersect, Point3dCollection, IntPtr, IntPtr)` | This method first calculates the bounding box for this entity (in WCS coordinates). |
| `BoundingBoxIntersectWith(Entity, Intersect, Plane, Point3dCollection, IntPtr, IntPtr)` | Projects the bounding box edges of this entity and the entityPointer entity onto the projectionPl... |
| `BoundingBoxIntersectWith(Entity, Intersect, Point3dCollection, Int64, Int64)` | Obsolete - Use the BoundingBoxIntersectWith method that accepts IntPtr values instead. First calc... |
| `BoundingBoxIntersectWith(Entity, Intersect, Plane, Point3dCollection, Int64, Int64)` | Obsolete - Use the BoundingBoxIntersectWith method that accepts IntPtr values instead. Projects t... |
| `DeleteSubentityPaths(FullSubentityPath[])` | Deletes one or more subentities from an entity. |
| `Draw` | Queues up the entity's graphics and flushes the graphics queue, forcing the entity and anything e... |
| `Explode(DBObjectCollection)` | This function is primarily intended for AutoCAD to call as part of an explode operation that incl... |
| `GetGraphicsMarkersAtSubentityPathIntPtr(FullSubentityPath)` | Entities use various graphic primitives to draw themselves. |
| `GetGripPoints(GripDataCollection, Double, Int32, Vector3d, GetGripPointsFlags)` | This .NET method wraps the ObjectARX method AcDbEntity::getGripPoints. |
| `GetGripPoints(Point3dCollection, IntegerCollection, IntegerCollection)` | Function usage This function supports "old style" grips, in applications that existed before the ... |
| `GetGripPointsAtSubentityPath(FullSubentityPath, GripDataCollection, Double, Int32, Vector3d, GetGripPointsFlags)` | This .NET method wraps the ObjectARX method AcDbEntity::getGripPointsAtSubentPath. |
| `GetObjectSnapPoints(ObjectSnapModes, Int32, Point3d, Point3d, Matrix3d, Point3dCollection, IntegerCollection, Matrix3d)` | This function behaves exactly as its counterpart without the insertionMat parameter. |
| `GetObjectSnapPoints(ObjectSnapModes, Int32, Point3d, Point3d, Matrix3d, Point3dCollection, IntegerCollection)` | This function must use the material provided in snapMode, gsSelectionMark, pickPoint, lastPoint, ... |
| `GetPlane` | Returns the plane which contains the curve. |
| `GetStretchPoints(Point3dCollection)` | Function usage This function is not intended to be called by ObjectARX applications. |
| `GetSubentity(FullSubentityPath)` | Obtains the subentity. |
| `GetSubentityGeometricExtents(FullSubentityPath)` | Retrieves the geometric extents for a subentity. |
| `GetSubentityPathsAtGraphicsMarker(SubentityType, IntPtr, Point3d, Matrix3d, ObjectId[])` | This is GetSubentityPathsAtGraphicsMarker, a member of class Entity. |
| `GetSubentityPathsAtGraphicsMarker(SubentityType, Int64, Point3d, Matrix3d, Int32, ObjectId[])` | Obsolete - Use the GetSubentityPathsAtGraphicsMarker method that accepts an IntPtr value. |
| `GetTransformedCopy(Matrix3d)` | Function usage This function creates a clone of the entity, applies the transform transformation ... |
| `Highlight(FullSubentityPath, Boolean)` | Function usage This function uses the FullSubentityPath ID to determine which subentity in the en... |
| `Highlight` | Function usage This function highlights the entire entity on the screen. |
| `HighlightState(FullSubentityPath)` | This wraps the ObjectARX AcDbEntity::highlightState() method. |
| `IntersectWith(Entity, Intersect, Plane, Point3dCollection, IntPtr, IntPtr)` | Function usage This method finds the intersections of the entity pointed to by entityPointer and ... |
| `IntersectWith(Entity, Intersect, Point3dCollection, IntPtr, IntPtr)` | Function usage This method finds the intersections of the entity pointed to by entityPointer and ... |
| `IntersectWith(Entity, Intersect, Plane, Point3dCollection, Int64, Int64)` | Obsolete - Use the IntersectWith method that accepts IntPtr values. Function usage This method fi... |
| `IntersectWith(Entity, Intersect, Point3dCollection, Int64, Int64)` | Obsolete - Use the IntersectWith method that accepts IntPtr values. Function usage This method fi... |
| `JoinEntities(Entity[])` | This wraps AcDbJoinEntityPE::joinEntities(), which when implemented for an Entity can be used to ... |
| `JoinEntity(Entity)` | This wraps AcDbJoinEntityPE::joinEntity, which when implemented for an Entity, it can be used to ... |
| `List` | Function usage This function is intended to be called from AutoCAD whenever the entity is selecte... |
| `MoveGripPointsAt(GripDataCollection, Vector3d, MoveGripPointsFlags)` | This .NET method wraps the ObjectARX method AcDbEntity::moveGripPointsAtSubentPaths. |
| `MoveGripPointsAt(IntegerCollection, Vector3d)` | Function usage This function is intended to be called by AutoCAD during a grip edit of the entity. |
| `MoveStretchPointsAt(IntegerCollection, Vector3d)` | Function usage This function is intended to be called by AutoCAD during execution of a stretch co... |
| `PopHighlight(FullSubentityPath)` | This wraps the ObjectARX AcDbEntity::popHighlight() method. |
| `PushHighlight(FullSubentityPath, HighlightStyle)` | This wraps the ObjectARX AcDbEntity::pushHighlight() method. |
| `RecordGraphicsModified(Boolean)` | This method sets the entity's state to indicate whether or not the entity should be updated on sc... |
| `SaveAs(WorldDraw, SaveType)` | Function usage This function is used by AutoCAD to generate the graphic primitives whenever a DWG... |
| `SetDatabaseDefaults(Database)` | This function sets the entity's: ColorLayerLinetypeLinetype scaleVisibilityPlot style nameLine we... |
| `SetDatabaseDefaults` | This function sets the entity's ColorLayerLinetypeLinetype scaleVisibilityPlot style nameLine wei... |
| `SetDragStatus(DragStatus)` | This function is called when a drag operation involving this entity is starting, ending, or abort... |
| `SetGripStatus(GripStatus)` | This notification allows the entity to perform any required resource management tasks before the ... |
| `SetLayerId(ObjectId, Boolean)` | This method sets entity to reference the LayerTableRecord identified by the name specified in new... |
| `SetPropertiesFrom(Entity)` | This method copies the ColorLayerLinetypeLinetype scaleVisibility values from the entity pointed ... |
| `SetSubentityGripStatus(GripStatus, FullSubentityPath)` | This function is called with a status value of GripsToBeDeleted when the grips for the subentity ... |
| `TransformBy(Matrix3d)` | Function usage This function provides a means by which AutoCAD and ObjectARX applications can ask... |
| `TransformSubentityPathsBy(FullSubentityPath[], Matrix3d)` | Applies a geometric transformation to one or more subentities on an object. |
| `Unhighlight(FullSubentityPath, Boolean)` | Function usage This function uses the FullSubentityPath id to determine which subentity in the en... |
| `Unhighlight` | Function usage This unhighlights the entire entity on screen. |

---

