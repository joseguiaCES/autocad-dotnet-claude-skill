# DatabaseServices.MLeader

> Namespace: `Autodesk.AutoCAD.DatabaseServices`  
> AutoCAD 2026 (net8.0)  
> 84 members

### `MLeader`
> This .NET class wraps the AcDbMLeader ObjectARX class.

**Constructors:**

- `MLeader()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ArrowSize` | Accesses the arrow size. |
| `ArrowSymbolId` | Accesses the objectId of current arrow symbol. |
| `BlockColor` | Accesses the block color in block content. |
| `BlockConnectionType` | Accesses how the block is connected with leader lines. |
| `BlockContentId` | Accesses the id of referenced block. |
| `BlockPosition` | Accesses the position of MLeader block content. |
| `BlockRotation` | Accesses the rotation of referenced block. |
| `BlockScale` | Accesses the scale of referenced block. |
| `ContentType` | Accesses the content type of MLeader object. |
| `DoglegLength` | Accesses the length of dog-leg leader line. |
| `EnableAnnotationScale` | Assesses if annotation scale is enabled. |
| `EnableDogleg` | Assesses if dog-leg leader line is enabled. |
| `EnableFrameText` | Assesses if text frame of MText is visible. |
| `EnableLanding` | Assesses whether landing of leader line is enabled. |
| `ExtendLeaderToText` | Gets and Sets the value indicating whether horizontal leader lines are automatically extended to ... |
| `LandingGap` | Accesses the gap between leader tail and MText. |
| `LeaderCount` | Accesses the number of leaders. |
| `LeaderLineColor` | Accesses the color of leader lines. |
| `LeaderLineCount` | Accesses the number of leader lines. |
| `LeaderLineType` | Accesses the leader line type. |
| `LeaderLineTypeId` | Accesses the objectId of leader line type. |
| `LeaderLineWeight` | Accesses the line weight of leader lines. |
| `MLeaderStyle` | Accesses the object ID of current MLeader style. |
| `MText` | Accesses the cloned MText. |
| `Normal` | Accesses the unit normal vector (in WCS coordinates) of the plane that contains the leader. |
| `Scale` | Gets or sets the scale for the MLeader. |
| `TextAlignmentType` | Accesses the text alignment type of Mtext in MLeader content. |
| `TextAngleType` | Accesses the angle type of text with respect to the last leader line segment. |
| `TextAttachmentDirection` | Accesses the value of the text attachment Direction of MText content. |
| `TextAttachmentType` | Accesses the text attachment type of MText in MLeader content. |
| `TextColor` | Accesses the text color of Mtext in MLeader content. |
| `TextHeight` | Accesses the text height of MText in MLeader content. |
| `TextLocation` | Accesses the location of MLeader MText content. |
| `TextStyleId` | Accesses the objectId of current text style. |
| `ToleranceLocation` | Accesses the location of MLeader tolerance content. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddFirstVertex(Int32, Point3d)` | Inserts a vertex to the leader line with specified index as new leader head. |
| `AddLastVertex(Int32, Point3d)` | Appends a vertex to the specified leader line as the new leader tail. |
| `AddLeader` | Adds a new leader cluster to this MLeader object. |
| `AddLeaderLine(Point3d)` | Adds a new leader line to this MLeader object. |
| `AddLeaderLine(Int32)` | Adds a leaderline to the leader cluster with specified index. |
| `ConnectionPoint(Vector3d)` | Gets the leader connection point of the specific direction. |
| `GetArrowSize(Int32)` | This is GetArrowSize, a member of class MLeader. |
| `GetArrowSymbolId(Int32)` | Returns the object id of the arrow head symbol of the specific leaderline. |
| `GetBlockAttribute(ObjectId)` | Gets attribute in block content determined by attribute definition id. |
| `GetContentGeomExtents` | Gets the extents of content in this MLeader object. |
| `getContextDataManager` | Returns the context data manager in MLeader. |
| `GetDogleg(Int32)` | Gets the dog-leg in the leader cluster specified by leaderIndex. |
| `GetDoglegLength(Int32)` | Gets the length of doglegs in the leader cluster specified by leaderIndex. |
| `GetFirstVertex(Int32)` | Gets head point of specified leader line. |
| `GetLastVertex(Int32)` | Gets the tail vertex position of specified leader line. |
| `GetLeaderIndex(Int32)` | Gets the index of leader cluster which the specified leader line is in. |
| `GetLeaderIndexes` | Gets the indexes of leaders. |
| `GetLeaderLineColor(Int32)` | This is GetLeaderLineColor, a member of class MLeader. |
| `GetLeaderLineIndexes(Int32)` | Gets the indexes of leaderlines of the specific leader. |
| `GetLeaderLineType(Int32)` | This is GetLeaderLineType, a member of class MLeader. |
| `GetLeaderLineTypeId(Int32)` | This is GetLeaderLineTypeId, a member of class MLeader. |
| `GetLeaderLineWeight(Int32)` | This is GetLeaderLineWeight, a member of class MLeader. |
| `GetPlane` | Return the WCS plane which the MLeader resides on. |
| `GetTextAttachmentType(LeaderDirectionType)` | Returns text attachment type of MText in MLeader content. |
| `GetVertex(Int32, Int32)` | Gets position of the vertex with specified index in the leader line with a new position specified... |
| `HasContent` | Returns true if MLeader has content; otherwise, returns false. |
| `MoveMLeader(Vector3d, MoveType)` | Moves MLeader according to the vector. |
| `PostMLeaderToDb(Database)` | Adds current MLeader object to the modal space of input database. |
| `recomputeBreakPoints` | Recalculates the dim break point. |
| `RemoveFirstVertex(Int32)` | Removes the head of the leader line with specified index. |
| `RemoveLastVertex(Int32)` | Removes the leader tail of specified leader line. |
| `RemoveLeader(Int32)` | Removes the leader cluster with specified index. |
| `RemoveLeaderLine(Int32)` | Removes the leader line with specified index. |
| `SetArrowSize(Int32, Double)` | This is SetArrowSize, a member of class MLeader. |
| `SetArrowSymbolId(Int32, ObjectId)` | Sets the arrow head symbol id for the specific leaderline. |
| `SetBlockAttribute(ObjectId, AttributeReference)` | Set attribute in block content with attribute definition id. |
| `SetContextDataManager(IntPtr)` | Sets the context data manager to MLeader. |
| `SetDogleg(Int32, Vector3d)` | Sets the dog-leg in the leader cluster specified by leaderIndex with vector. |
| `SetDoglegLength(Int32, Double)` | Set the length of doglegs in the leader cluster specified by leaderIndex. |
| `SetFirstVertex(Int32, Point3d)` | Sets the leader head with specified point. |
| `SetLastVertex(Int32, Point3d)` | Sets leader tail with specified point. |
| `SetLeaderLineColor(Int32, Color)` | This is SetLeaderLineColor, a member of class MLeader. |
| `SetLeaderLineType(Int32, LeaderType)` | This is SetLeaderLineType, a member of class MLeader. |
| `SetLeaderLineTypeId(Int32, ObjectId)` | This is SetLeaderLineTypeId, a member of class MLeader. |
| `SetLeaderLineWeight(Int32, LineWeight)` | This is SetLeaderLineWeight, a member of class MLeader. |
| `SetPlane(Plane)` | Sets the plane that will contain the MLeader object. |
| `SetVertex(Int32, Int32, Point3d)` | Sets the vertex with specified index in the leader line with a new position specified by point. |
| `VerticesCount(Int32)` | Returns the number of vertices on a leader line. |

---

