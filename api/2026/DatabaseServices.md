# DatabaseServices

> Namespace: `Autodesk.AutoCAD.DatabaseServices`  
> AutoCAD 2026 (net8.0)

## Large Classes (separate files)

- **[`AssocActionBody`](DatabaseServices.AssocActionBody.md)** (58 members) — Abstract base class for deriving custom action body class...
- **[`AssocDimDependencyBodyBase`](DatabaseServices.AssocDimDependencyBodyBase.md)** (67 members) — AssocDimDependencyBodyBase ties together the following ob...
- **[`Database`](DatabaseServices.Database.md)** (449 members) — This .NET class wraps the AcDbDatabase ObjectARX class.
- **[`DBObject`](DatabaseServices.DBObject.md)** (77 members) — This .NET class wraps the AcDbObject ObjectARX class.
- **[`Dimension`](DatabaseServices.Dimension.md)** (128 members) — This .NET class wraps the AcDbDimension ObjectARX class.
- **[`DimStyleTableRecord`](DatabaseServices.DimStyleTableRecord.md)** (76 members) — This .NET class wraps the AcDbDimStyleTableRecord ObjectA...
- **[`DwgFiler`](DatabaseServices.DwgFiler.md)** (53 members) — This abstract class provides the interface for derived cl...
- **[`Entity`](DatabaseServices.Entity.md)** (80 members) — This .NET class wraps the AcDbEntity ObjectARX class.
- **[`MLeader`](DatabaseServices.MLeader.md)** (84 members) — This .NET class wraps the AcDbMLeader ObjectARX class.
- **[`MText`](DatabaseServices.MText.md)** (66 members) — This .NET class wraps the AcDbMText ObjectARX class.
- **[`SectionViewStyle`](DatabaseServices.SectionViewStyle.md)** (52 members) — The style object for a section view.
- **[`Solid3d`](DatabaseServices.Solid3d.md)** (60 members) — This .Net class wraps the ObjectARX class AcDbSolid3d.
- **[`SubDMesh`](DatabaseServices.SubDMesh.md)** (66 members) — This .NET class wraps the ObjectARX AcDbSubDMesh Class.
- **[`Surface`](DatabaseServices.Surface.md)** (56 members) — This .Net class wraps the ObjectARX class AcDbSurface.
- **[`Table`](DatabaseServices.Table.md)** (224 members) — This .NET class wraps the AcDbTable ObjectARX class.
- **[`Viewport`](DatabaseServices.Viewport.md)** (80 members) — This .NET class wraps the AcDbViewport ObjectARX class.

---

### `AbstractViewTable`
> This .NET class wraps the AcDbAbstractViewTable ObjectARX class.

---

### `AbstractViewTableRecord`
> This .NET class wraps the AcDbAbstractViewTableRecord ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `AmbientLightColor` | Accesses the ambient light color for the viewport. |
| `BackClipDistance` | Accesses the distance (along the camera-target line) from the target to the back clipping plane. |
| `BackClipEnabled` | If set to true, the back clipping is On for TableRecord. |
| `Background` | Accesses the background associated with this view. |
| `Brightness` | Accesses the brightness factor for this viewport. |
| `CenterPoint` | Accesses the center point of the view in DCS coordinates. |
| `Contrast` | Accesses the contrast factor for the viewport. |
| `DefaultLightingOn` | Accesses the state of default lighting for the viewport. |
| `DefaultLightingType` | Accesses the type of default lighting being used in the viewport. |
| `Elevation` | Accesses the elevation of the UCS plane for the view or viewport table record. |
| `FrontClipAtEye` | Accesses the front clipping plane for perspective views. |
| `FrontClipDistance` | Accesses the value of the distance (along the camera-target line) from the target to the front cl... |
| `FrontClipEnabled` | If set to true, the front clipping is On in the TableRecord. |
| `Height` | Accesses the TableRecord height (in DCS coordinates) as the height of the view. |
| `LensLength` | Accesses the lens length when perspective mode is on in the TableRecord. |
| `PerspectiveEnabled` | If true, this function sets perspective mode to On in the TableRecord. |
| `SunId` | Accesses the object id associated as a sun object with this viewport. |
| `Target` | Accesses the location of the view's target, in WCS coordinates. |
| `ToneOperatorParameters` | Accesses the tone operator parameters for this view. |
| `Ucs` | Accesses the UCS for the view or viewport table record. |
| `UcsName` | Accesses the name of the UCS. |
| `UcsOrthographic` | Accesses the orthographic view associated with the UCS. |
| `ViewDirection` | Accesses the vector (in WCS coordinates) from the view's target to the view's camera. |
| `ViewOrthographic` | Accesses the orthographic view from the view's target to the view's camera. |
| `ViewTwist` | Accesses the twist angle (in radians) of the view in the viewport. |
| `VisualStyleId` | Accesses the object ID of the visual style in effect for this viewport. |
| `Width` | Accesses the width of the view in DCS coordinates. |

**Methods:**

| Method | Description |
|--------|-------------|
| `SetUcs(ObjectId)` | Sets the UCS for the view or viewport table record. |
| `SetUcs(OrthographicView)` | This function sets the UCS for the view or viewport table record. |
| `SetUcs(Point3d, Vector3d, Vector3d)` | Sets the UCS for the view or viewport table record. |
| `SetUcsToWorld` | Sets the UCS for the view or viewport table record to the world UCS. |
| `SetViewDirection(OrthographicView)` | Sets the view direction of the view or view table record to the specified orthographic view (rela... |

---

### `ActionsToEvaluateCallback`
> AcDbActionsToEvaluateCallback Wrapper This callback is used by AssocAction::getDependentActionsToEvaluate() method to inform about other actions, dependencies or arbitrary objects that should also be evaluated because they depend on the given action that is to be evaluated.

**Constructors:**

- `ActionsToEvaluateCallback()` — Default constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `NeedsToEvaluate(ObjectId, AssocStatus, Boolean)` | This callback method is called by AssocAction::getDependentActionsToEvaluate(). It is a mechanism... |

---

### `AlignedDimension`
> This .NET class wraps the AcDbAlignedDimension ObjectARX class.

**Constructors:**

- `AlignedDimension()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `DimLinePoint` | Accesses the definition point (in WCS coordinates) that specifies where the dimension line will be. |
| `Oblique` | Accesses the extension line obliquing angle (in radians) for the dimension. |
| `XLine1Point` | Accesses the definition point (in WCS coordinates) that is used as the start point for the first ... |
| `XLine2Point` | Accesses the definition point (in WCS coordinates) that is used as the start point for the second... |

---

### `AngleConstraint`
> This .NET enum wraps the AcDbMLeaderStyle::SegmentAngleType ObjectARX enum.

---

### `AngularConstraint`
> This class represents an angle constraint node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `AngularConstraint()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `SectorType` | Gets the angle sector type of this angle constraint. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AngleMultiplier` | Returns the current angle multipiler. |
| `SetAngleMultiplier(Double)` | Sets a multiplier that is used to multiply angles obtained from AssocValueDependencies that depen... |

---

### `AnnotationScale`
> This .NET class wraps the AcDbAnnotationScale ObjectARX class.

**Constructors:**

- `AnnotationScale()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `CollectionName` | Accesses the name of the annotation scale collection. |
| `DrawingUnits` | Accesses the drawing units portion of the annotation scale. |
| `IsTemporaryScale` | Assesses whether the scale is temporarily stored in the drawing. |
| `Name` | Accesses the name of the annotation scale. |
| `PaperUnits` | The paper units must be positive and non-zero. |
| `Scale` | Accesses the annotation scale factor. |
| `UniqueIdentifier` | Accesses the unique annotation scale identifier. |

---

### `AnnotationType`
> This .NET class wraps the AcDbLeader::AnnoType ObjectARX enum.

---

### `AnnotativeStates`
> This class determines the state of the annotation (whether it exists or not).

---

### `ApplicationLoadReasons`
> This .NET class wraps the AcadApp::LoadReasons ObjectARX enum.

---

### `Arc`
> This .NET class wraps the AcDbArc ObjectARX class.

**Constructors:**

- `Arc(Point3d, Vector3d, Double, Double, Double)` — This constructor creates an arc using the values passed in.
- `Arc(Point3d, Double, Double, Double)` — This constructor creates an arc using the values passed in.
- `Arc()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Center` | Accesses the center to be the center point for the arc; it must be in WCS coordinates. |
| `EndAngle` | Accesses the end angle of the arc, which must be in radians. |
| `Length` | Accesses the length of the arc. |
| `Normal` | Accesses the normal vector of the plane containing the arc. |
| `Radius` | Accesses the radius of the arc. |
| `StartAngle` | Accesses the the start angle of the arc, which must be in radians. |
| `Thickness` | Accesses the arc’s thickness. |
| `TotalAngle` | Accesses the angle sweep of the arc segment. |

---

### `ArcDimension`
> This .NET class wraps the AcDbArcDimension ObjectARX class.

**Constructors:**

- `ArcDimension(Point3d, Point3d, Point3d, Point3d, String, ObjectId)` — The primary constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ArcEndParam` | Accesses the parameter of the arc being dimensioned corresponding to the arc length dimension's s... |
| `ArcPoint` | Accesses the point through which the arc length dimension's dimension arc passes. |
| `ArcStartParam` | Accesses the point through which the arc length dimension's dimension arc passes. |
| `ArcSymbolType` | Accesses the type of symbol to use in the arc length dimension's text string. |
| `CenterPoint` | Accesses the center point of the arc dimensioned by the arc length dimension. |
| `HasLeader` | Determines whether the arc length dimension has an extra leader drawn to resolve ambiguity. |
| `IsPartial` | Reserved for future use. |
| `Leader1Point` | Accesses the start point for the arc length dimension's extra leader, if drawn. |
| `Leader2Point` | Accesses the end point for the arc length dimension's extra leader, if drawn. |
| `XLine1Point` | Accesses the start point for the arc length dimension's first extension line. |
| `XLine2Point` | Accesses the start point for the arc length dimension's second extension line. |

---

### `Assoc2dConstraintCallback`
> Client code can register callbacks derived from Assoc2dConstraintCallback that are then called when some events happen with Assoc2dConstraintGroup.

**Constructors:**

- `Assoc2dConstraintCallback()` — Default constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `CanBeRelaxed(ExplicitConstraint)` | Allows client code to veto erasing a dimension constraint when a dimension constraint is not sati... |
| `ConstraintDeactivated(ExplicitConstraint, Boolean)` | This function will be called when a constraint is deactivated or reactivated. This notification t... |

---

### `Assoc2dConstraintGroup`
> The Assoc2dConstraintGroup class represents a set of geometric constraint relations between subentities of geometric entities.

**Constructors:**

- `Assoc2dConstraintGroup(Plane)` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ConstrainedGeometries` | Gets all ConstrainedGeometry objects in this constraint group, including ConstraintImplicitPoint ... |
| `Constraints` | Gets all GeometricalConstraint objects in this constraint group, including topological and dimens... |
| `GetDOF` | Gets the remaining DOF (Degree of Freedom) of this constraint group. |
| `WorkPlane` | This is WorkPlane, a member of class Assoc2dConstraintGroup. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add3PointAngularConstraint(ConstrainedPoint, ConstrainedPoint, ConstrainedPoint, AngularSectorType, ObjectId, ObjectId)` | Creates and adds a 3point angle constraint into this constraint group. |
| `AddAngularConstraint(ConstrainedLine, ConstrainedLine, AngularSectorType, ObjectId, ObjectId)` | Creates and adds an angle constraint into this constraint group. |
| `AddConstrainedGeometry(FullSubentityPath)` | Creates and adds a new ConstrainedGeometry object into this constraint group. |
| `AddGeometricalConstraint(ConstraintType, ConstrainedGeometry[])` | Creates and adds a geometrical constraint into this constraint group. |
| `AddGeometricalConstraint(ConstraintType, FullSubentityPath[])` | Creates and adds a geometrical constraint into this constraint group. |
| `AddGlobalCallback(Assoc2dConstraintCallback)` | See the explanation of Assoc2dConstraintCallback. |
| `AddRadiusDiameterConstraint(ConstrainedGeometry, RadDiaConstrType, ObjectId, ObjectId)` | Creates and adds a radius or diameter constraint into this constraint group. |
| `AutoConstrain(FullSubentityPath[], Tolerance, AutoConstrainEvaluationCallback)` | Defines constraints that can be added to an under-constrained model. |
| `ConstraintStatus(GeometricalConstraint)` | Gets the evaluation status of the passed in constraint. |
| `DeleteConstrainedGeometry(ObjectId)` | Deletes an existing ConstrainedGeometry object which is internally held. |
| `DeleteConstraint(GeometricalConstraint)` | Deletes an existing GeometricalConstraint object which is internally held. |
| `GeometryMirrored(AssocGeomDependency)` | Called by the client code to inform the constraint group that the dependent entity for geomDepend... |
| `GeometryStatus(ConstrainedGeometry)` | Gets the evaluation status of the passed in constrained geometry. |
| `GetAllConnectedGeomDependencies(ObjectIdCollection)` | Gets all AssocGeomDependency objects which are connected by constraints. |
| `GetConstrainedGeometry(AssocGeomDependency, ImplicitPointType, Int32, Boolean)` | Gets the reference to the corresponding internally held ConstrainedGeometry. The reference return... |
| `GetConstrainedGeometry(AssocGeomDependency)` | Gets the reference to the corresponding internally held ConstrainedGeometry. |
| `GetConstrainedGeometry(FullSubentityPath, Boolean)` | Gets the reference to the corresponding internally held ConstrainedGeometry. The reference return... |
| `GetGroupNode(UInt32)` | Gets a reference to the ConstraintGroupNode object. |
| `GlobalCallback` | Returns a callback that is the collection of all callbacks registered by the client code. |
| `RegenDimensionSystem` | Regenerates the internal dimension system. |
| `RemoveGlobalCallback(Assoc2dConstraintCallback)` | See the explanation for Assoc2dConstraintCallback. |
| `SolutionStatus(Boolean)` | Gets the solution evaluation status of this constraint group. Normally this method should only be... |
| `TransformActionBy(Matrix3d)` | Transforms the work plane of the constraint group by the rigid motion component of the transforma... |

---

### `AssocAction`
> Any object that wants to exhibit associative behavior, i.e.

**Constructors:**

- `AssocAction()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ActionBody` | Gets and sets the ObjectId of an object of a class derived from AssocActionBody, or null if no ac... |
| `CurrentEvaluationCallback` | Gets the current AssocEvaluationCallback set by the AssocAction.evaluate() call, or NULL if no ac... |
| `IsActionBodyAProxy` | This wraps the AcDbAssocAction::isActionBodyAProxy() method. |
| `IsActionEvaluationInProgress` | Indicates whether the system is currently evaluating an action or a network of actions. |
| `OwningNetwork` | Gets the logically owning AssocNetwork or ObjectId.Null if it is the topmost AssocNetwork. |
| `Status` | Gets and sets the current AssocStatus of this action. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddDependency(ObjectId, Boolean)` | Adds the given AssocDependency to this action. The dependency may either become owned by this act... |
| `AddMoreObjectsToDeepClone(IdMapping, ObjectIdCollection)` | Called just before the end of the main deep-cloning loop (before AcRxEventReactor::beginDeepClone... |
| `AreDependenciesEqual(AssocDependency, AssocDependency)` | Delegated from he owned dependency's AssocDependency.isEqualTo() predicate. |
| `AreDependenciesOnTheSameThing(AssocDependency, AssocDependency)` | Delegated from the owned dependency's AssocDependency.IsDependentOnTheSameThingAs() predicate. |
| `DependentObjectCloned(AssocDependency, DBObject, DBObject)` | Called from the owned dependency's AssocDependency.copied() persistent reactor callback. |
| `Evaluate(AssocEvaluationCallback)` | This method is called by the client code to evaluate an action or an associative network. |
| `EvaluateDependencies` | This method needs to be called from the client code evaluateOverride() method, usually after the ... |
| `EvaluateDependency(AssocDependency)` | Delegated from the owned dependency's AssocDependency.evaluateOverride() method. |
| `EvaluationPriority` | This method provides default implementation suitable for most circumstances, but actions may over... |
| `GetActionBody(ObjectId)` | This wraps the AcDbAssocAction::actionBody() method. |
| `GetActionsDependentOnObject(DBObject, Boolean, Boolean, ObjectIdCollection)` | This wraps the AcDbAssocAction::getActionsDependentOnObject() method. |
| `GetActionsDependentOnObject(DBObject, Boolean, Boolean)` | A static method to get all actions depending on the given DBObject (these actions have AssocDepen... |
| `GetDependencies(Boolean, Boolean)` | Gets AssocDependencies of this action. The default implementation obtains all dependencies owned ... |
| `GetDependentActionsToEvaluate(ActionsToEvaluateCallback)` | Lets the action report all other actions that need to be evaluated because this action is evaluated. |
| `GetDependentObjects(Boolean, Boolean)` | Gets objects that this action depends on or modifies. The default implementation collects all obj... |
| `HasDependencyCachedValue(AssocDependency)` | Delegated from the owned dependency's AssocDependency.HasCachedValue() predicate. |
| `IsEqualTo(AssocAction)` | Compares this action with the given action and returns true if and only if they are equal (whatev... |
| `IsExternalDependency(AssocDependency)` | Checks whether the given AssocDependency, owned by this action, is external to this action, i.e.,... |
| `IsOwnedDependency(AssocDependency)` | Checks whether the given AssocDependency is owned by this action, either directly, or if this act... |
| `IsRelevantDependencyChange(AssocDependency)` | Delegated from the owned dependency's AssocDependency.IsRelevantChange() predicate. |
| `ObjectThatOwnsNetworkInstance` | Starting from this AssocAction, checks this AssocAction and its owners (in "physical" AutoCAD dat... |
| `OwnedDependencyStatusChanged(AssocDependency, AssocStatus)` | This callback is called from AssocDependency.SetStatus(..., true) and notifies the action owning ... |
| `PostProcessAfterDeepClone(IdMapping)` | Called from a reactor notification method (ids of the clones have already been translated) to inf... |
| `PostProcessAfterDeepCloneCancel(IdMapping)` | Called from a reactor notification method. |
| `RemoveActionsControllingObject(ObjectId, Int32, ObjectId)` | This wraps the AcDbAssocAction::removeActionsControllingObject() method. |
| `RemoveActionsControllingObject(ObjectId, Int32)` | This wraps the AcDbAssocAction::removeActionsControllingObject() method. |
| `RemoveActionsControllingObject(ObjectId)` | This wraps the AcDbAssocAction::removeActionsControllingObject() method. |
| `RemoveAllDependencies(Boolean)` | Removes all AssocDependencies kept in the vector of dependencies of this action and optionally al... |
| `RemoveDependency(ObjectId, Boolean)` | Removes the given AssocDependency from this action. |
| `SetOwningNetwork(ObjectId, Boolean)` | Every action except for the topmost AssocNetwork is logically owned by a single AssocNetwork. Thi... |
| `SetStatus(AssocStatus, Boolean, Boolean)` | Sets the AssocStatus of the action. If the status is one of the codes that indicate that the acti... |
| `TransformActionBy(Matrix3d)` | Notifes the action that the owner of the action was transformed, such as that all entities in the... |

---

### `AssocActionParam`
> Abstract base class for all derived AcDbAssocXxxActionParam classes.

**Constructors:**

- `AssocActionParam()` — This wraps the ObjectARX AcDbAssocActionParam::AcDbAssocActionParam() method.

**Properties:**

| Property | Description |
|----------|-------------|
| `Name` | This wraps the ObjectARX AcDbAssocActionParam::name() and AcDbAssocActionParam::setName() methods. |
| `ParentAction` | This wraps the ObjectARX AcDbAssocActionParam::parentAction() method. |

**Methods:**

| Method | Description |
|--------|-------------|
| `DetachDependencies` | This wraps the ObjectARX AcDbAssocActionParam::detachDependencies() method. |
| `GetDependencies(Boolean, Boolean)` | This wraps the ObjectARX AcDbAssocActionParam::getDependencies() method. |
| `MakeParamConstant` | This wraps the ObjectARX AcDbAssocActionParam::makeParamConstant() method. |
| `MakeParamEmpty(Boolean)` | This wraps the ObjectARX AcDbAssocActionParam::makeParamEmpty(bool alsoEraseOwnedObjects) method. |
| `TransformConstantGeometry(Matrix3d)` | This wraps the ObjectARX AcDbAssocActionParam::transformConstantGeometry(const AcGeMatrix3d&amp;)... |

---

### `AssocArray`
> AssocArray wraps the ObjectARX class AcDbAssocArrayActionBody.

**Properties:**

| Property | Description |
|----------|-------------|
| `EntityId` | Gets the associative array ID. |
| `SourceEntities` | Gets the array of IDs of the source entities that form an item in the associative array. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddSourceEntity(ObjectId, Point3d)` | This method wraps the ObjectARX AcDbAssocArrayActionBody::addSourceEntity() method. |
| `CreateArray(ObjectIdCollection, VertexRef, AssocArrayParameters)` | This method wraps AcDbAssocArrayActionBody::createInstance() method. |
| `DeleteItem(ItemLocator, Boolean)` | This method wraps the ObjectARX AcDbAssocArrayActionBody::deleteItem() method. |
| `Explode(ObjectId)` | This method wraps the AcDbAssocArrayActionBody::explode() method. |
| `GetAssociativeArray(ObjectId)` | This method returns the AssocArray object with the given entity. |
| `getItemLocators(FullSubentityPath[])` | Obtains a list of ItemLocator for given list of subents of an associative array. |
| `GetItemTransform(ItemLocator)` | This method wraps the ObjectARX AcDbAssocArrayActionBody::getTransform() method. |
| `GetParameters` | Returns the parameter object owned by this AssocArray object. |
| `IsAssociativeArray(ObjectId)` | This method wraps the ObjectARX AcDbAssocArrayActionBody::isAssociativeArray() method. |
| `RemoveSourceEntity(ObjectId)` | This method wraps the ObjectARX AcDbAssocArrayActionBody::removeSourceEntity() method. |
| `ReplaceItems(ItemLocator[], ObjectIdCollection, VertexRef)` | Replaces items, identified by their indices in the form of ItemLocator, with given substEntities ... |
| `ResetItems` | Removes the item override, such as position, orientation or object replacement, from all items of... |
| `TransformItemBy(ItemLocator, Matrix3d)` | This method wraps the ObjectARX AcDbAssocArrayActionBody::transformItemBy() method. |

---

### `AssocArrayCommonParameters`
> AssocArrayCommonParameters wraps the ObjectARX AcDbAssocArrayCommonParameters class.

**Properties:**

| Property | Description |
|----------|-------------|
| `BaseNormal` | Wraps the ObjectARX AcDbAssocArrayCommonParameters::getBasePlane() and AcDbAssocArrayCommonParame... |
| `BasePlane` | Wraps the ObjectARX AcDbAssocArrayCommonParameters::getBasePlane() and AcDbAssocArrayCommonParame... |
| `BasePoint` | Wraps the ObjectARX AcDbAssocArrayCommonParameters::getBasePlane() and AcDbAssocArrayCommonParame... |
| `LevelCount` | Wraps the ObjectARX AcDbAssocArrayCommonParameters::levelCount() and AcDbAssocArrayCommonParamete... |
| `LevelSpacing` | Wraps the ObjectARX AcDbAssocArrayCommonParameters::levelSpacing() and AcDbAssocArrayCommonParame... |
| `RowCount` | Wraps the ObjectARX the ObjectARX AcDbAssocArrayCommonParameters::rowCount() and AcDbAssocArrayCo... |
| `RowElevation` | Wraps the ObjectARX AcDbAssocArrayCommonParameters::rowElevation() and AcDbAssocArrayCommonParame... |
| `RowSpacing` | Wraps the ObjectARX AcDbAssocArrayCommonParameters::rowSpacing() and AcDbAssocArrayCommonParamete... |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetLevelCount(String, String)` | This wraps the ObjectARX ObjectARX AcDbAssocArrayCommonParameters::levelCount() method. |
| `GetLevelSpacing(String, String)` | This wraps the ObjectARX AcDbAssocArrayCommonParameters::levelSpacing() method. |
| `GetRowCount(String, String)` | This wraps the ObjectARX AcDbAssocArrayCommonParameters::rowCount() method. |
| `GetRowElevation(String, String)` | This wraps the ObjectARX AcDbAssocArrayCommonParameters::rowElevation() method. |
| `GetRowSpacing(String, String)` | This wraps the ObjectARX AcDbAssocArrayCommonParameters::rowSpacing() method. |
| `SetLevelCount(Int32, String, String)` | This wraps the ObjectARX AcDbAssocArrayCommonParameters::setLevelCount() method. |
| `SetLevelSpacing(Double, String, String)` | This wraps the ObjectARX AcDbAssocArrayCommonParameters::setLevelSpacing() method. |
| `SetRowCount(Int32, String, String)` | This wraps the ObjectARX AcDbAssocArrayCommonParameters::setRowCount() method. |
| `SetRowElevation(Double, String, String)` | This wraps the ObjectARX AcDbAssocArrayCommonParameters::setRowElevation() method. |
| `SetRowSpacing(Double, String, String)` | This wraps the ObjectARX AcDbAssocArrayCommonParameters::setRowSpacing() method. |

---

### `AssocArrayParameters`
> AssocArrayParameters wraps the ObjectARX AcDbAssocArrayParameters class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Owner` | Gets the owner (AssocArray object) of this AssocArrayParameters object. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Commit` | This method commits the changes contained in the AssocArrayParameters object and syncs the change... |

---

### `AssocArrayPathParameters`
> AssocArrayPathParameters wraps the ObjectARX AcDbAssocArrayPathParameters class.

**Constructors:**

- `AssocArrayPathParameters(Double, Double, Double, Int32, Int32, Int32, Double)` — Parameterized constructor.
- `AssocArrayPathParameters()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AlignItems` | Wraps the ObjectARX AcDbAssocArrayPathParameters::alignItems() and AcDbAssocArrayPathParameters::... |
| `EndOffset` | Wraps the ObjectARX AcDbAssocArrayPathParameters::endOffset() and AcDbAssocArrayPathParameters::s... |
| `ItemCount` | Wraps the ObjectARX AcDbAssocArrayPathParameters::itemCount() and AcDbAssocArrayPathParameters::s... |
| `ItemSpacing` | Wraps the ObjectARX AcDbAssocArrayPathParameters::itemSpacing() and AcDbAssocArrayPathParameters:... |
| `Method` | Wraps the ObjectARX AcDbAssocArrayPathParameters::method() and AcDbAssocArrayPathParameters::setM... |
| `Path` | Wraps the ObjectARX AcDbAssocArrayPathParameters::path() and AcDbAssocArrayPathParameters::setPat... |
| `PathDirection` | Wraps the ObjectARX AcDbAssocArrayPathParameters::setPathDirection() method. |
| `StartOffset` | Wraps the ObjectARX AcDbAssocArrayPathParameters::startOffset() and AcDbAssocArrayPathParameters:... |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetEndOffset(String, String)` | Wraps the ObjectARX the ObjectARX AcDbAssocArrayPathParameters::endOffset() method. |
| `GetItemCount(String, String)` | Wraps the ObjectARX AcDbAssocArrayPathParameters::itemCount() method. |
| `GetItemSpacing(String, String)` | Wraps the ObjectARX AcDbAssocArrayPathParameters::itemSpacing() method. |
| `GetStartOffset(String, String)` | Wraps the ObjectARX AcDbAssocArrayPathParameters::startOffset() method. |
| `SetEndOffset(Double, String, String)` | Wraps the ObjectARX AcDbAssocArrayPathParameters::setEndOffset() method. |
| `SetItemCount(Int32, String, String)` | Wraps the ObjectARX AcDbAssocArrayPathParameters::setItemCount() method. |
| `SetItemSpacing(Double, String, String)` | Wraps the ObjectARX AcDbAssocArrayPathParameters::setItemSpacing() method. |
| `SetStartOffset(Double, String, String)` | Wraps the ObjectARX AcDbAssocArrayPathParameters::setStartOffset() method. |

---

### `AssocArrayPolarParameters`
> AssocArrayPolarParameters wraps the ObjectARX AcDbAssocArrayPolarParameters class.

**Constructors:**

- `AssocArrayPolarParameters(Double, Double, Double, Int32, Int32, Int32, Double)` — Parameterized constructor.
- `AssocArrayPolarParameters()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AngleBetweenItems` | Wraps the ObjectARX AcDbAssocArrayPolarParameters::angleBetweenItems() and AcDbAssocArrayPolarPar... |
| `Direction` | Wraps the ObjectARX AcDbAssocArrayPolarParameters::direction() and AcDbAssocArrayPolarParameters:... |
| `FillAngle` | Wraps the ObjectARX AcDbAssocArrayPolarParameters::fillAngle() and AcDbAssocArrayPolarParameters:... |
| `ItemCount` | Wraps the ObjectARX AcDbAssocArrayPolarParameters::itemCount() and AcDbAssocArrayPolarParameters:... |
| `Radius` | Wraps the ObjectARX AcDbAssocArrayPolarParameters::radius() and AcDbAssocArrayPolarParameters::se... |
| `RotateItems` | Wraps the ObjectARX AcDbAssocArrayPolarParameters::rotateItems() and AcDbAssocArrayPolarParameter... |
| `StartAngle` | Wraps the ObjectARX AcDbAssocArrayPolarParameters::startAngle() and AcDbAssocArrayPolarParameters... |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetAngleBetweenItems(String, String)` | Wraps the ObjectARX AcDbAssocArrayPolarParameters::angleBetweenItems() method. |
| `GetFillAngle(String, String)` | Wraps the ObjectARX AcDbAssocArrayPolarParameters::fillAngle() method. |
| `GetItemCount(String, String)` | Wraps the ObjectARX AcDbAssocArrayPolarParameters::itemCount() method. |
| `GetRadius(String, String)` | Wraps the ObjectARX AcDbAssocArrayPolarParameters::radius() method. |
| `GetStartAngle(String, String)` | Wraps the ObjectARX AcDbAssocArrayPolarParameters::startAngle() method. |
| `SetAngleBetweenItems(Double, String, String)` | Wraps the ObjectARX AcDbAssocArrayPolarParameters::setAngleBetweenItems() method. |
| `SetFillAngle(Double, String, String)` | Wraps the ObjectARX AcDbAssocArrayPolarParameters::setFillAngle() method. |
| `SetItemCount(Int32, String, String)` | Wraps the ObjectARX AcDbAssocArrayPolarParameters::setItemCount() method. |
| `SetRadius(Double, String, String)` | Wraps the ObjectARX AcDbAssocArrayPolarParameters::setRadius() method. |
| `SetStartAngle(Double, String, String)` | Wraps the ObjectARX AcDbAssocArrayPolarParameters::setStartAngle() method. |

---

### `AssocArrayRectangularParameters`
> AssocArrayRectangularParameters wraps the ObjectARX AcDbAssocArrayRectangularParameters class.

**Constructors:**

- `AssocArrayRectangularParameters(Double, Double, Double, Int32, Int32, Int32, Double, Double)` — Parameterized constructor.
- `AssocArrayRectangularParameters()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AxesAngle` | Wraps the ObjectARX AcDbAssocArrayRectangularParameters::axesAngle() and AcDbAssocArrayRectangula... |
| `ColumnCount` | Wraps the ObjectARX AcDbAssocArrayRectangularParameters::columnCount() and AcDbAssocArrayRectangu... |
| `ColumnSpacing` | Wraps the ObjectARX AcDbAssocArrayRectangularParameters::columnSpacing() and AcDbAssocArrayRectan... |
| `XAxisDirection` | Wraps the ObjectARX AcDbAssocArrayRectangularParameters::axisDirection() and AcDbAssocArrayRectan... |
| `YAxisDirection` | Wraps the ObjectARX AcDbAssocArrayRectangularParameters::axisDirection() and AcDbAssocArrayRectan... |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetAxesAngle(String, String)` | Wraps the ObjectARX AcDbAssocArrayRectangularParameters::axesAngle() method. |
| `GetColumnCount(String, String)` | Wraps the ObjectARX AcDbAssocArrayRectangularParameters::columnCount() method. |
| `GetColumnSpacing(String, String)` | Wraps the ObjectARX AcDbAssocArrayRectangularParameters::columnSpacing() method. |
| `SetAxesAngle(Double, String, String)` | Wraps the ObjectARX AcDbAssocArrayRectangularParameters::setAxesAngle() method. |
| `SetColumnCount(Int32, String, String)` | Wraps the ObjectARX AcDbAssocArrayRectangularParameters::setColumnCount() method. |
| `SetColumnSpacing(Double, String, String)` | Wraps the ObjectARX AcDbAssocArrayRectangularParameters::setColumnSpacing() method. |

---

### `AssocAsmBodyActionParam`
> This is class Autodesk.AutoCAD.DatabaseServices.AssocAsmBodyActionParam.

**Constructors:**

- `AssocAsmBodyActionParam()` — This wraps the ObjectARX AcDbAssocAsmBodyActionParam::AcDbAssocAsmBodyActionParam() method.

**Properties:**

| Property | Description |
|----------|-------------|
| `DependentOnCompoundObject` | This wraps the ObjectARX AcDbAssocAsmBodyActionParam::getDependentOnCompoundObject() method. |

**Methods:**

| Method | Description |
|--------|-------------|
| `SetBody(ObjectId, Boolean, Boolean)` | This wraps the ObjectARX AcDbAssocAsmBodyActionParam::setBody() method. |
| `SetBody(Entity, Boolean, Boolean)` | This wraps the ObjectARX AcDbAssocAsmBodyActionParam::setBody() method. |

---

### `AssocBlendSurfaceActionBody`
> This is class Autodesk.AutoCAD.DatabaseServices.AssocBlendSurfaceActionBody.

**Constructors:**

- `AssocBlendSurfaceActionBody()` — This wraps the ObjectARXAcDbAssocBlendSurfaceActionBody::AcDbAssocBlendSurfaceActionBody() method.

**Properties:**

| Property | Description |
|----------|-------------|
| `BlendOption` | This wraps the ObjectARX AcDbAssocBlendSurfaceActionBody::getBlendOptions() and AcDbAssocBlendSur... |
| `EndEdgeBulge` | This wraps the ObjectARX AcDbAssocBlendSurfaceActionBody::endEdgeBulge() and AcDbAssocBlendSurfac... |
| `EndEdgeContinuity` | This wraps the ObjectARX AcDbAssocBlendSurfaceActionBody::endEdgeContinuity() and AcDbAssocBlendS... |
| `StartEdgeBulge` | This wraps the ObjectARX AcDbAssocBlendSurfaceActionBody::startEdgeBulge() and AcDbAssocBlendSurf... |
| `StartEdgeContinuity` | This wraps the ObjectARX AcDbAssocBlendSurfaceActionBody::startEdgeContinuity() and AcDbAssocBlen... |

**Methods:**

| Method | Description |
|--------|-------------|
| `CreateInstance(ObjectId, LoftProfile, LoftProfile, BlendOptions, Boolean)` | This wraps the ObjectARX AcDbAssocBlendSurfaceActionBody::createInstance() method. |
| `GetContinuityGripPoints(Point3d, Point3d)` | This wraps the ObjectARX AcDbAssocBlendSurfaceActionBody::getContinuityGripPoints() method. |
| `GetEndEdgeBulge(String, String)` | This wraps the ObjectARX AcDbAssocBlendSurfaceActionBody::endEdgeBulge() method. |
| `GetEndEdgeContinuity(String, String)` | This wraps the ObjectARX AcDbAssocBlendSurfaceActionBody::endEdgeContinuity() method. |
| `GetProfiles(LoftProfile, LoftProfile)` | This wraps the ObjectARX AcDbAssocBlendSurfaceActionBody::getProfiles() method. |
| `GetStartEdgeBulge(String, String)` | This wraps the ObjectARX AcDbAssocBlendSurfaceActionBody::startEdgeBulge() method. |
| `GetStartEdgeContinuity(String, String)` | This wraps the ObjectARX AcDbAssocBlendSurfaceActionBody::startEdgeContinuity() method. |
| `SetEndEdgeBulge(Double, String, String)` | This wraps the ObjectARX AcDbAssocBlendSurfaceActionBody::setEndEdgeBulge () method. |
| `SetEndEdgeContinuity(Int16, String, String)` | This wraps the ObjectARX AcDbAssocBlendSurfaceActionBody::setEndEdgeContinuity () method. |
| `SetStartEdgeBulge(Double, String, String)` | This wraps the ObjectARX AcDbAssocBlendSurfaceActionBody::setStartEdgeBulge () method. |
| `SetStartEdgeContinuity(Int16, String, String)` | This wraps the ObjectARX AcDbAssocBlendSurfaceActionBody::setStartEdgeContinuity () method. |

---

### `AssocCompoundActionParam`
> This is class Autodesk.AutoCAD.DatabaseServices.AssocCompoundActionParam.

**Constructors:**

- `AssocCompoundActionParam()` — This wraps the ObjectARX AssocCompoundActionParam::AcDbAssocCompoundActionParam() method.

**Properties:**

| Property | Description |
|----------|-------------|
| `OwnedParams` | This wraps the ObjectARX AssocCompoundActionParam::ownedParams () method. |
| `ParamCount` | This wraps the ObjectARX AssocCompoundActionParam::paramCount() method. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddParam(ObjectId)` | This wraps the ObjectARX AssocCompoundActionParam::addParam () method. |
| `ParamAtIndex(Int32)` | This wraps the ObjectARX AssocCompoundActionParam::paramAtIndex() method. |
| `ParamAtName(String, Int32)` | This wraps the ObjectARX AssocCompoundActionParam::paramAtName() method. |
| `ParamAtName(String)` | This wraps the ObjectARX AssocCompoundActionParam::paramAtName() method. |
| `ParamsAtName(String)` | This wraps the ObjectARX AssocCompoundActionParam::paramsAtName () method. |
| `RemoveAllParams(Boolean)` | This wraps the ObjectARX AssocCompoundActionParam::removeAllParams() method. |
| `RemoveParam(ObjectId, Boolean)` | This wraps the ObjectARX AssocCompoundActionParam::removeParam () method. |

---

### `AssocConstraintType`
> This enum describes dimensional constraint type.

---

### `AssocDependency`
> AssocDependencies represent information about which AssocActions depend on or modify which DBObjects.

**Constructors:**

- `AssocDependency()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `CurrentEvaluationCallback` | Gets the current AssocEvaluationCallback set by the AssocAction.Evaluate() call, or NULL if no ac... |
| `DependencyBody` | Gets and sets the ObjectId of an object of a class derived from AssocDependencyBody, or a null id... |
| `DependentOnCompoundObject` | A dependency is attached as a persistent reactors to all objects of the CompoundObjectId. |
| `DependentOnObject` | Gets the DBObject this dependency is attached to, or ObjectId::Null if the dependency is not atta... |
| `DependentOnObjectStatus` | Gets the current status of the DependentOnObject, can be OK, NotInitializedYet or InvalidObjectId. |
| `HasCachedValue` | Indicates whether the dependency currently holds the cached value of the "thing" it depends on. |
| `IsActionEvaluationInProgress` | Indicates whether the system is currently evaluating an action or a network of actions. |
| `IsAttachedToObject` | Indicates whether the dependency it attached to an object. |
| `IsDelegatingToOwningAction` | Gets and sets whether some dependency methods delegate to the action that owns the dependency if ... |
| `IsDependentOnCompoundObject` | Indicates whether the dependency is using CompoundObjectId to depend on the dependent-on-object. |
| `IsDependentOnObjectReadOnly` | Indicates whether the dependent on object is read-only, i.e., the object is not allowed to be cha... |
| `IsObjectStateDependent` | Sets and gets whether the AssocAction owning the dependency requires the dependent-on DBObject to... |
| `IsReadDependency` | Sets and gets the IsReadDependency property. |
| `IsRelevantChange` | This property indicates whether the dependent-on "thing" really changed in such a way that the ch... |
| `IsWriteDependency` | Sets and gets the IsWriteDependency property. |
| `NextDependencyOnObject` | Gets the next dependency in the list of dependencies of an DBObject or ObjectId::Null if it is th... |
| `Order` | Gets and sets the order of the dependency, i.e., the order where it should be positioned in the l... |
| `OwningAction` | Gets and sets the owning AssocAction. |
| `PrevDependencyOnObject` | Gets the previous dependency in the list of dependencies of an DBObject or ObjectId::Null if it i... |
| `Status` | Gets and sets the current AssocStatus of this dependency. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AttachToObject(CompoundObjectId)` | Attaches this dependency to a given CompoundObjectId as a persistent reactor and also orders it t... |
| `DetachFromObject` | Detaches this dependency from the DBObject it is currently attached to. |
| `Evaluate` | Called by the AssocAction.EvaluateDependencies() to update the "dirty" dependencies of the action. |
| `GetDependenciesOnObject(DBObject, Boolean, Boolean)` | Gets all dependencies on the given DBObject. Dependencies are attached to DBObjects in the form o... |
| `GetFirstDependencyOnObject(DBObject)` | Gets the first dependency on the given DBObject. |
| `IsDependentOnTheSameThingAs(AssocDependency)` | This method returns true if this dependency depends on exactly the same "thing" (such as on the s... |
| `IsEqualTo(AssocDependency)` | Compares this dependency with the given dependency and returns true if and only if they are equal... |
| `NotifyDependenciesOnObject(DBObject, AssocStatus)` | Gets all dependencies on the given DBObject and notifies them about a change by setting their sta... |
| `SetDependentOnObject(CompoundObjectId)` | Sets the dependent-on object of this dependency to be the given CompoundObjectId. |
| `SetStatus(AssocStatus, Boolean)` | Sets the AssocStatus of the dependency. If the status is one of the codes that indicate that the ... |
| `UpdateDependentOnObject` | Updates the object the dependency depends on, based on the information the dependency obtains fro... |

---

### `AssocDependencyBody`
> Abstract base class for deriving custom dependency body classes that implement functionality of custom dependencies.

**Properties:**

| Property | Description |
|----------|-------------|
| `DependentOnObject` | Just a shortcut, calls the method on the parent AssocDependency that owns this dependency body ob... |
| `HasCachedValueOverride` | Called from the corresponding method of the parent AssocDependency class that owns this dependenc... |
| `IsActionEvaluationInProgress` | Just a shortcut, calls the method on the parent AssocDependency that owns this dependency body ob... |
| `IsAttachedToObject` | Just a shortcut, calls the method on the parent AssocDependency that owns this dependency body ob... |
| `IsRelevantChangeOverride` | Called from the corresponding method of the parent AssocDependency class that owns this dependenc... |
| `OwningAction` | Just a shortcut, calls the method on the parent AssocDependency that owns this dependency body ob... |
| `ParentDependency` | Returns ObjectId of the parent AssocDependency that owns this dependency body object. |
| `Status` | Just a shortcut, calls the method on the parent AssocDependency that owns this dependency body ob... |

**Methods:**

| Method | Description |
|--------|-------------|
| `ClonedOverride(DBObject, DBObject)` | Called from the copied() persistent reactor callback method of the parent AssocDependency class t... |
| `currentEvaluationCallback` | Just a shortcut, calls the method on the parent AcDbAssocDependency that owns this dependency bod... |
| `DwgInFields(DwgFiler)` | The standard filing protocol. |
| `DwgOutFields(DwgFiler)` | The standard filing protocol. |
| `DxfInFields(DxfFiler)` | The standard filing protocol. |
| `DxfOutFields(DxfFiler)` | The standard filing protocol. |
| `ErasedOverride(DBObject, Boolean)` | Called from the corresponding persistent reactor callback method of the parent AssocDependency cl... |
| `EvaluateOverride` | Called from the corresponding method of the parent AssocDependency class that owns this dependenc... |
| `IsDependentOnTheSameThingAsOverride(AssocDependency)` | Called from the corresponding method of the parent AssocDependency class that owns this dependenc... |
| `IsEqualToOverride(AssocDependency)` | Called from the corresponding method of the parent AssocDependency class that owns this dependenc... |
| `ModifiedOverride(DBObject)` | Called from the modified() persistent reactor callback method of the parent AssocDependency class... |
| `SetStatus(AssocStatus, Boolean)` | Just a shortcut, calls the method on the parent AssocDependency that owns this dependency body ob... |
| `UpdateDependentOnObjectOverride` | Called from the corresponding method of the parent AssocDependency class that owns this dependenc... |

---

### `AssocDependencyPE`
> Wrapper AcRx protocol extension base class that allows objects and entities to control whether they allow AssocDependencies to be attached to them.

**Constructors:**

- `AssocDependencyPE()` — Default constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `AllowsDependencies(DBObject, Boolean)` | This predicate allows objects and entities to control whether they allow AssocDependencies to be ... |

---

### `AssocDimDependencyBody`
> Wrapper AssocDimDependencyBody manages a Dimension entity that serves as the graphical representation of a dimensional constraint.

**Constructors:**

- `AssocDimDependencyBody()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `EntityMeasurementOverride` | Gets the measurement from the controlled Dimension. |
| `EntityTextOverride` | Gets and sets the text of the controlled Dimension. |
| `IsEntityAttachmentChangedOverride` | Indicates whether the attachment of the controlled Dimension changed, such as the Dimension has b... |

**Methods:**

| Method | Description |
|--------|-------------|
| `CreateAndPostToDatabase(ObjectId, ObjectId, ObjectId)` | "Pseudo constructor". |
| `UpdateDependentOnObjectOverride` | Updates position, size and orientation of the controlled Dimension. |

---

### `AssocDraggingState`
> While in the middle of evaluation, the action may inquire the client code whether the evaluation is happening from inside of the dragging loop and at which stage the dragging is.

---

### `AssocEdgeActionParam`
> This wraps the ObjectARX AcDbAssocEdgeActionParam class.

**Constructors:**

- `AssocEdgeActionParam()` — This wraps the ObjectARX AcDbAssocEdgeActionParam::AcDbAssocEdgeActionParam() method.

**Properties:**

| Property | Description |
|----------|-------------|
| `DependentOnCompoundObject` | This wraps the ObjectARXAcDbAssocEdgeActionParam::getDependentOnCompoundObject() method. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetEdgeRef` | This wraps the ObjectARX AcDbAssocEdgeActionParam::getEdgeRef() method. |
| `SetEdgeRef(EdgeRef, Boolean, Boolean)` | This wraps the ObjectARX AcDbAssocEdgeActionParam::setEdgeRef() method. |
| `SetEdgeRef(EdgeRef)` | This wraps the ObjectARX AcDbAssocEdgeActionParam::setEdgeRef() method. |

---

### `AssocEdgeChamferActionBody`
> This wraps the ObjectARX AcDbAssocEdgeChamferActionBody class.

**Constructors:**

- `AssocEdgeChamferActionBody()` — This wraps the ObjectARX AcDbAssocEdgeChamferActionBody::AcDbAssocEdgeChamferActionBody() method.

**Properties:**

| Property | Description |
|----------|-------------|
| `BaseDistance` | This wraps the ObjectARX AcDbAssocEdgeChamferActionBody::baseDistance() and AcDbAssocEdgeChamferA... |
| `OtherDistance` | This wraps the ObjectARX AcDbAssocEdgeChamferActionBody::otherDistance and AcDbAssocEdgeChamferAc... |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetBaseDistance(String, String)` | This wraps the ObjectARX AcDbAssocEdgeChamferActionBody::baseDistance() method. |
| `GetOtherDistance(String, String)` | This wraps the ObjectARX AcDbAssocEdgeChamferActionBody::otherDistance() method. |
| `SetBaseDistance(Double, String, String)` | This wraps the ObjectARX AcDbAssocEdgeChamferActionBody::setBaseDistance() method. |
| `SetOtherDistance(Double, String, String)` | This wraps the ObjectARX AcDbAssocEdgeChamferActionBody::setOtherDistance() method. |

---

### `AssocEdgeFilletActionBody`
> This wraps the ObjectARX AcDbAssocEdgeFilletActionBody class.

**Constructors:**

- `AssocEdgeFilletActionBody()` — This wraps the ObjectARX AcDbAssocEdgeFilletActionBody::AcDbAssocEdgeFilletActionBody() method.

**Properties:**

| Property | Description |
|----------|-------------|
| `Radius` | This wraps the ObjectARX AcDbAssocEdgeFilletActionBody::radius() and AcDbAssocEdgeFilletActionBod... |

**Methods:**

| Method | Description |
|--------|-------------|
| `CreateInstance(FullSubentityPath[], Double, Boolean)` | This wraps the ObjectARX AcDbAssocEdgeFilletActionBody::createInstance() method. |
| `GetRadius(String, String)` | This wraps the ObjectARX AcDbAssocEdgeFilletActionBody::radius() method. |
| `SetRadius(Double, String, String)` | This wraps the ObjectARX AcDbAssocEdgeFilletActionBody::setRadius() method. |

---

### `AssocEvaluationCallback`
> This wraps the ObjectARX AcDbAssocEvaluationCallback class.

**Constructors:**

- `AssocEvaluationCallback()` — Default constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `BeginActionEvaluation(AssocAction)` | The action informs that it is starting its evaluation. |
| `BeginActionEvaluationUsingObject(AssocAction, ObjectId, Boolean, Boolean, DBObject)` | The action informs that it is going to use or modify an DBObject. The action issues this callback... |
| `CancelActionEvaluation` | The custom evaluation callback code can request that the action evaluation should be cancelled by... |
| `DraggingState` | The action may inquire of the client code whether the evaluation is happening from inside of the ... |
| `EndActionEvaluation(AssocAction)` | The action informs that it has finished its evaluation. |
| `EndActionEvaluationUsingObject(AssocAction, ObjectId, DBObject)` | The action informs that it is done with using or modifying a DBObject. |
| `EvaluationMode` | The action needs to call this method at the beginning of the Evaluate() code to obtain the mode i... |
| `GetTransformationType` | Allows the custom evaluation callback code to pass information about what type of transformation ... |
| `SetActionEvaluationErrorStatus(AssocAction, ErrorStatus, ObjectId, DBObject, IntPtr)` | The action informs that an error happened during its evaluation. |
| `SetActionEvaluationErrorStatus(AssocAction, ErrorStatus)` | The action informs that an error happened during its evaluation. |

---

### `AssocEvaluationMode`
> At the beginning of AssocActionBody.EvaluateOverride() implementation, the custom code needs to query the mode in which it should evaluate itself.

---

### `AssocEvaluationPriority`
> Negative numbers mean that an AssocAction cannot be evaluated at this time, positive numbers mean that the action can now be evaluated.

---

### `AssocExtendSurfaceActionBody`
> This wraps the ObjectARX AcDbAssocExtendSurfaceActionBody class.

**Constructors:**

- `AssocExtendSurfaceActionBody()` — This wraps the ObjectARX AcDbAssocExtendSurfaceActionBody::AcDbAssocExtendSurfaceActionBody() method.

**Properties:**

| Property | Description |
|----------|-------------|
| `Distance` | This wraps the ObjectARX AcDbAssocExtendSurfaceActionBody::distance() and AcDbAssocExtendSurfaceA... |

**Methods:**

| Method | Description |
|--------|-------------|
| `CreateInstance(ObjectId, EdgeRef[], Double, EdgeExtensionType, Boolean)` | This wraps the ObjectARX AcDbAssocExtendSurfaceActionBody::createInstance() method. |
| `GetDistance(String, String)` | This wraps the ObjectARX AcDbAssocExtendSurfaceActionBody::distance() method. |
| `SetDistance(Double, String, String)` | This wraps the ObjectARX AcDbAssocExtendSurfaceActionBody::setDistance() method. |

---

### `AssocExtrudedSurfaceActionBody`
> This wraps the ObjectARX AcDbAssocExtrudedSurfaceActionBody class.

**Constructors:**

- `AssocExtrudedSurfaceActionBody()` — This wraps the ObjectARX AcDbAssocExtrudedSurfaceActionBody::AcDbAssocExtrudedSurfaceActionBody() method.

**Properties:**

| Property | Description |
|----------|-------------|
| `Height` | This wraps the ObjectARX AcDbAssocExtrudedSurfaceActionBody::height() and AcDbAssocExtrudedSurfac... |
| `TaperAngle` | This wraps the ObjectARX AcDbAssocExtrudedSurfaceActionBody::taperAngle() and AcDbAssocExtrudedSu... |

**Methods:**

| Method | Description |
|--------|-------------|
| `CreateInstance(ObjectId, PathRef, Vector3d, SweepOptions, Boolean)` | This wraps the ObjectARXAcDbAssocExtrudedSurfaceActionBody::createInstance() method. |
| `GetHeight(String, String)` | This wraps the ObjectARX AcDbAssocExtrudedSurfaceActionBody::height() method. |
| `GetTaperAngle(String, String)` | This wraps the ObjectARX AcDbAssocExtrudedSurfaceActionBody::taperAngle() method. |
| `SetHeight(Double, String, String)` | This wraps the ObjectARX AcDbAssocExtrudedSurfaceActionBody::setHeight() method. |
| `SetTaperAngle(Double, String, String)` | This wraps the ObjectARX AcDbAssocExtrudedSurfaceActionBody::setTaperAngle() method. |

---

### `AssocFaceActionParam`
> This wraps the ObjectARX AcDbAssocFaceActionParam class.

**Constructors:**

- `AssocFaceActionParam()` — This wraps the ObjectARX AcDbAssocFaceActionParam::AcDbAssocFaceActionParam() method.

**Properties:**

| Property | Description |
|----------|-------------|
| `DependentOnCompoundObject` | This wraps the ObjectARX AcDbAssocFaceActionParam::getDependentOnCompoundObject() method. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetFaceRef` | This wraps the ObjectARX AcDbAssocFaceActionParam::getFaceRef() method. |
| `SetFaceRef(FaceRef, Boolean, Boolean)` | This wraps the ObjectARX AcDbAssocFaceActionParam::setFaceRef() method. |
| `SetFaceRef(FaceRef)` | This wraps the ObjectARX AcDbAssocFaceActionParam::setFaceRef() method. |

---

### `AssocFilletSurfaceActionBody`
> This wraps the ObjectARX AcDbAssocFilletSurfaceActionBody class.

**Constructors:**

- `AssocFilletSurfaceActionBody()` — This wraps the ObjectARX AcDbAssocFilletSurfaceActionBody::AcDbAssocFilletSurfaceActionBody() method.

**Properties:**

| Property | Description |
|----------|-------------|
| `Radius` | This wraps the ObjectARX AcDbAssocFilletSurfaceActionBody::radius() and AcDbAssocFilletSurfaceAct... |
| `TrimMode` | This wraps the ObjectARX AcDbAssocFilletSurfaceActionBody::setTrimMode() and AcDbAssocFilletSurfa... |

**Methods:**

| Method | Description |
|--------|-------------|
| `CreateInstance(ObjectId, ObjectId, Point3d, ObjectId, Point3d, Double, FilletTrimMode, Vector3d, Boolean)` | This wraps the ObjectARX AcDbAssocFilletSurfaceActionBody::createInstance( ) method. |
| `GetFilletHandleData(Point3d, Vector3d, Point3d, Vector3d)` | This wraps the ObjectARX AcDbAssocFilletSurfaceActionBody::getFilletHandleData() method. |
| `GetHintPoints` | This wraps the ObjectARX AcDbAssocFilletSurfaceActionBody::getHintPoints() method. |
| `GetRadius(String, String)` | This wraps the ObjectARX AcDbAssocFilletSurfaceActionBody::radius() method. |
| `SetHintPoints(Point3d[], Vector3d)` | This wraps the ObjectARX AcDbAssocFilletSurfaceActionBody::setHintPoints() method. |
| `SetRadius(Double, String, String)` | This wraps the ObjectARX AcDbAssocFilletSurfaceActionBody::setRadius() method. |

---

### `AssocGeomDependency`
> This class represents a dependency on a subentity (face/edge/vertex) of a geometric entity.

**Constructors:**

- `AssocGeomDependency()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `EdgeSubentityGeometry` | Gets and sets curves of edge subentities corresponding to the internally held AssocPersSubentityI... |
| `FaceSubentityGeometry` | Gets and sets surfaces of face subentities corresponding to the internally held AssocPersSubentit... |
| `IsCachingSubentityGeometry` | Indicates whether the dependency keeps a cache of the referenced subentity geometry (even if the ... |
| `PersistentSubentId` | Gets the reference to the internally held AssocPersSubentityId that identifies a subentity of the... |
| `Subentity` | Sets the internally held AssocPersSubentityId to persistently identify the given subentity. |
| `SubentityType` | This is SubentityType, a member of class AssocGeomDependency. |
| `TransientSubentCount` | Gets the number of transient SubentityIds corresponding to the internally held AssocPersSubentityId. |
| `TransientSubentIds` | Gets the transient SubentityIds of the dependent-on entity corresponding to the internally held A... |
| `VertexSubentityGeometry` | Gets and sets coordinates of vertex subentities corresponding to the internally held AssocPersSub... |

**Methods:**

| Method | Description |
|--------|-------------|
| `DependentOnObjectMirrored` | Called by the client code to inform the AssocGeomDependency that the object, whose subentity it d... |
| `RedirectToAnotherSubentity(ObjectId, SubentityId, ObjectId, SubentityId)` | Gets all AssocGeomDependencies on the old object that reference the given oldSubentId of that obj... |

---

### `AssocGlobalUtility`
> A Utility class to wrap all global utility methods.

**Methods:**

| Method | Description |
|--------|-------------|
| `EvaluationRequestSeverityLevel(AssocStatus)` | Returns the severity level (positive integer) of those status values that indicate a request for ... |
| `IsDraggingProvidingSubstituteObjects(AssocEvaluationCallback)` | Returns true if in the middle of dragging and the AssocDraggingState indicates that the dragger i... |
| `IsEvaluationRequest(AssocStatus)` | Returns true for the AssocStatus values that are a request for an AssocAction or AssocDependency ... |
| `IsToBeSkipped(AssocStatus)` | Returns true if the AssocStatus indicates that the action or dependency should be skipped and tre... |

---

### `AssocLoftedSurfaceActionBody`
> This wraps the ObjectARX AcDbAssocLoftedSurfaceActionBody class.

**Constructors:**

- `AssocLoftedSurfaceActionBody()` — This wraps the ObjectARX AcDbAssocLoftedSurfaceActionBody::AcDbAssocLoftedSurfaceActionBody() method.

**Methods:**

| Method | Description |
|--------|-------------|
| `CreateInstance(ObjectId, SubentRef[], PathRef[], PathRef, LoftOptions, Int32[], Double[], Boolean)` | This wraps the ObjectARX AcDbAssocLoftedSurfaceActionBody::createInstance() method. |

---

### `AssocManager`
> This wraps the ObjectARX AcDbAssocManager class.

**Constructors:**

- `AssocManager()` — Default constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `AddGlobalEvaluationCallback(AssocEvaluationCallback, Int32)` | Adds the given user-provided AssocEvaluationCallback to the global AssocEvaluationMultiCallback. |
| `AuditAssociativeData(Database, Boolean)` | Audits the associative data in the database and tries to fix the errors that might have happened ... |
| `EvaluateTopLevelNetwork(Database, AssocEvaluationCallback, Int32)` | Evaluates the top-level AssocNetwork of the given database, using the global evaluation callback. |
| `GlobalEvaluationMultiCallback` | Returns the global AssocEvaluationCallback that is used while dragging, when evaluating the top-l... |
| `HasAssocNetwork(Database)` | Returns true if the given database has some associative data; in particular, if there is a global... |
| `Initialize` | This is an internal method that initializes the Associative Framework subsystem. |
| `RemoveGlobalEvaluationCallback(AssocEvaluationCallback)` | Removes the given user-provided evaluation callback from the global AssocEvaluationMultiCallback. |

---

### `AssocNetwork`
> The AssocNetwork class keeps a network of AssocActions.

**Constructors:**

- `AssocNetwork()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `GetActions` | Gets the reference to the *internal* array of ObjectIds of all owned AssocActions. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddAction(ObjectId, Boolean)` | Adds an AssocAction to be owned by this network. The action being added must not be owned by any ... |
| `AddActions(ObjectIdCollection, Boolean)` | Adds the given AssocActions to be owned by this network. The actions being added must not be owne... |
| `GetInstanceFromDatabase(Database, Boolean, String)` | Returns ObjectId of the AssocNetwork owned by the given database, optionally creating a new one i... |
| `GetInstanceFromObject(ObjectId, Boolean, Boolean, String)` | Returns ObjectId of the AssocNetwork owned by the extension dictionary of the given DBObject, opt... |
| `OwnedActionStatusChanged(AssocAction, AssocStatus)` | This callback is called from AssocAction.SetStatus(..., true) and notifies the network owing the ... |
| `RemoveAction(ObjectId, Boolean)` | Removes an AssocAction from the network and optionally erases it. The action being removed must b... |
| `RemoveAllActions(Boolean)` | Removes all AssocActions from the network and optionally erases them. The network will become empty. |
| `RemoveInstanceFromDatabase(Database, Boolean, String)` | Removes the network and the sub-dictionary that owns it from the named object dictionary of the d... |
| `RemoveInstanceFromObject(ObjectId, Boolean, String)` | Removes the network and the sub-dictionary that owns it from the extension dictionary of the object. |

---

### `AssocNetworkSurfaceActionBody`
> This wraps the ObjectARX AcDbAssocNetworkSurfaceActionBody class.

**Constructors:**

- `AssocNetworkSurfaceActionBody()` — This wraps the ObjectARX AcDbAssocNetworkSurfaceActionBody::AcDbAssocNetworkSurfaceActionBody() method.

**Methods:**

| Method | Description |
|--------|-------------|
| `CreateInstance(ObjectId, PathRef[], PathRef[], Int32[], Double[], Boolean)` | This wraps the ObjectARX AcDbAssocNetworkSurfaceActionBody::createInstance() method. |
| `GetBulge(ProfileType, String, String)` | This wraps the ObjectARX AcDbAssocNetworkSurfaceActionBody::getBulge() method. |
| `GetBulge(ProfileType)` | This wraps the ObjectARX AcDbAssocNetworkSurfaceActionBody::getBulge() method. |
| `GetContinuity(ProfileType, String, String)` | This wraps the ObjectARXAcDbAssocNetworkSurfaceActionBody::getContinuity() method. |
| `GetContinuity(ProfileType)` | This wraps the ObjectARXAcDbAssocNetworkSurfaceActionBody::getContinuity() method. |
| `SetBulge(ProfileType, Double, String, String)` | This wraps the ObjectARX AcDbAssocNetworkSurfaceActionBody::setBulge() method. |
| `SetBulge(ProfileType, Double)` | This wraps the ObjectARX AcDbAssocNetworkSurfaceActionBody::setBulge() method. |
| `SetContinuity(ProfileType, Int32, String, String)` | This wraps the ObjectARX AcDbAssocNetworkSurfaceActionBody::setContinuity() method. |
| `SetContinuity(ProfileType, Int32)` | This wraps the ObjectARX AcDbAssocNetworkSurfaceActionBody::setContinuity() method. |

---

### `AssocObjectTransaction`
> This wraps the ObjectARX AcDbAssocObjectPointer template.

**Constructors:**

- `AssocObjectTransaction(AssocDependencyBody)` — Constructor.
- `AssocObjectTransaction(AssocDependency)` — Constructor.
- `AssocObjectTransaction(AssocActionBody)` — Constructor.
- `AssocObjectTransaction(AssocAction)` — Constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetDBObject(ObjectId, OpenMode, Boolean, Boolean)` | GetDBObject. |
| `IsSubstituteObject(DBObject)` | Indicates whether there is a substitute object. |

---

### `AssocOffsetSurfaceActionBody`
> This wraps the ObjectARX AcDbAssocOffsetSurfaceActionBody class.

**Constructors:**

- `AssocOffsetSurfaceActionBody()` — This wraps the ObjectARX AcDbAssocOffsetSurfaceActionBody::AcDbAssocOffsetSurfaceActionBody() method.

**Properties:**

| Property | Description |
|----------|-------------|
| `Distance` | This wraps the ObjectARX AcDbAssocOffsetSurfaceActionBody::distance() and AcDbAssocOffsetSurfaceA... |

**Methods:**

| Method | Description |
|--------|-------------|
| `CreateInstance(ObjectId, ObjectId, Double, Boolean)` | This wraps the ObjectARX AcDbAssocOffsetSurfaceActionBody::createInstance() method. |
| `GetDistance(String, String)` | This wraps the ObjectARX AcDbAssocOffsetSurfaceActionBody::distance() method. |
| `SetDistance(Double, String, String)` | This wraps the ObjectARX AcDbAssocOffsetSurfaceActionBody::setDistance() method. |

---

### `AssocParamBasedActionBody`
> This wraps the ObjectARX AcDbAssocParamBasedActionBody class.

---

### `AssocPatchSurfaceActionBody`
> This wraps AcDbAssocPatchSurfaceActionBody class.

**Constructors:**

- `AssocPatchSurfaceActionBody()` — This wraps the ObjectARX AcDbAssocPatchSurfaceActionBody::AcDbAssocPatchSurfaceActionBody() method.

**Properties:**

| Property | Description |
|----------|-------------|
| `Bulge` | This wraps the ObjectARX AcDbAssocPatchSurfaceActionBody::bulge() and AcDbAssocPatchSurfaceAction... |
| `Continuity` | This wraps the ObjectARX AcDbAssocPatchSurfaceActionBody::continuity() and AcDbAssocPatchSurfaceA... |
| `ContinuityGripPoint` | This wraps the ObjectARX AcDbAssocPatchSurfaceActionBody::getContinuityGripPoint() method. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CreateInstance(ObjectId, EdgeRef[], EdgeRef[], VertexRef[], Boolean)` | This wraps the ObjectARX AcDbAssocPatchSurfaceActionBody::createInstance() method. |
| `CreateInstance(ObjectId, EdgeRef[], EdgeRef[], VertexRef[], Int32, Double, Boolean)` | This wraps the ObjectARX AcDbAssocPatchSurfaceActionBody::createInstance() method. |
| `GetBulge(String, String)` | This wraps the ObjectARX AcDbAssocPatchSurfaceActionBody::bulge() method. |
| `GetContinuity(String, String)` | This wraps the ObjectARX AcDbAssocPatchSurfaceActionBody::continuity() method. |
| `SetBulge(Double, String, String)` | This wraps the ObjectARX AcDbAssocPatchSurfaceActionBody::setBulge() method. |
| `SetConstraintCurves(EdgeRef[])` | This wraps the ObjectARX AcDbAssocPatchSurfaceActionBody::setConstraintCurves() method. |
| `SetConstraintPoints(VertexRef[])` | This wraps the ObjectARX AcDbAssocPatchSurfaceActionBody::setConstraintPoints() method. |
| `SetContinuity(Int32, String, String)` | This wraps the ObjectARX AcDbAssocPatchSurfaceActionBody::setContinuity() method. |

---

### `AssocPathActionParam`
> This wraps the ObjectARX AcDbAssocPathActionParam class.

**Constructors:**

- `AssocPathActionParam()` — This wraps the ObjectARX AssocPathActionParam::AcDbAssocPathActionParam() method.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetEdgeRefArray` | This wraps the ObjectARX AssocPathActionParam::getEdgeRefArray() method. |
| `SetEdgeRefArray(EdgeRef[])` | This wraps the ObjectARX AssocPathActionParam::setEdgeRefArray() method. |
| `UpdateEdgeRef(Int32, EdgeRef)` | This wraps the ObjectARX AssocPathActionParam::updateEdgeRef() method. |

---

### `AssocPathBasedSurfaceActionBody`
> This wraps AcDbAssocPathBasedSurfaceActionBody class.

**Constructors:**

- `AssocPathBasedSurfaceActionBody()` — This wraps the ObjectARX AcDbAssocPathBasedSurfaceActionBody::AcDbAssocPathBasedSurfaceActionBody() method.

**Properties:**

| Property | Description |
|----------|-------------|
| `InputPathParams` | This wraps the ObjectARX AcDbAssocPathBasedSurfaceActionBody::getInputPathParams() method. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetInputPoints` | This wraps the ObjectARX AcDbAssocPathBasedSurfaceActionBody::getInputPoints() method. |
| `MakeInputPathsDrawOnTopOfResultingSurface` | This wraps the ObjectARX AcDbAssocPathBasedSurfaceActionBody::makeInputPathsDrawOnTopOfResultingS... |
| `RemoveAllPathParams` | This wraps the ObjectARX AcDbAssocPathBasedSurfaceActionBody::removeAllPathParams() method. |
| `SetInputPaths(PathRef[])` | This wraps the ObjectARX AcDbAssocPathBasedSurfaceActionBody::setInputPaths() method. |
| `SetInputPoints(VertexRef[])` | This wraps the ObjectARX AcDbAssocPathBasedSurfaceActionBody::setInputPoints() method. |
| `UpdateInputPath(Int32, PathRef)` | This wraps the ObjectARX AcDbAssocPathBasedSurfaceActionBody::updateInputPath() method. |

---

### `AssocPersSubentityId`
> Abstract base class used to persistently identify an SubentityId of an Entity.

**Constructors:**

- `AssocPersSubentityId()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsNull` | Indicates whether this AssocPersSubentityId is null, i.e., not referencing any subentity of any e... |

**Methods:**

| Method | Description |
|--------|-------------|
| `Audit(AuditInfo)` | The standard protocol. |
| `CreateObjectAndDwgInFields(Database, DwgFiler, AssocPersSubentityId)` | A static method that reads the class identification of the actual AssocPersSubentityId-derived cl... |
| `CreateObjectAndDxfInFields(DxfFiler, AssocPersSubentityId)` | A static method that reads the class identification of the actual AssocPersSubentityId-derived cl... |
| `DwgInFields(DwgFiler)` | The standard filing protocol. |
| `DwgOutFields(DwgFiler)` | The standard filing protocol. |
| `DxfInFields(DxfFiler)` | The standard filing protocol. |
| `DxfOutFields(DxfFiler)` | The standard filing protocol. |
| `GetTransientSubentIds(Entity)` | Mapping: AssocPersSubentityId --> SubentityId(s) Obtains all SubentityIds corresponding to this A... |
| `IsEqualTo(Entity, AssocPersSubentityId)` | Returns true if this and the other AssocPersSubentityId reference are exactly the same subentity ... |
| `Mirror(Entity)` | Notifies this AssocPersSubentityId that the entity has been mirrored and that the AssocPersSubent... |
| `SubentType(Entity)` | Returns the type of the subentity. |
| `TransientSubentCount(Entity)` | Returns the number of transient SubentityIds corresponding to this AssocPersSubentityId. |

---

### `AssocPersSubentityIdPE`
> This wraps the ObjectARX AcDbAssocPersSubentIdPE class.

**Constructors:**

- `AssocPersSubentityIdPE()` — Default Constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `CreateNewPersSubent(Entity, CompoundObjectId, SubentityId)` | Mapping: SubentityId --> AssocPersSubentityId Creates a new AssocPersSubentityId object from a gi... |
| `GetAllSubentities(Entity, SubentityType)` | Gets all subentities of the given type. |
| `GetEdgeSubentityGeometry(Entity, SubentityId)` | Gets the curve of an edge subentity. |
| `GetEdgeVertexSubentities(Entity, SubentityId, SubentityId, SubentityId, SubentityId[])` | Gets the vertex SubentityIds corresponding to the given edge SubentityId. |
| `GetFaceSubentityGeometry(Entity, SubentityId)` | Gets the surface of a face subentity. |
| `GetRigidSetState(Entity)` | Returns ScalableRigidSet or NonScalableRigidSet if the entity is a rigid set, i.e. |
| `GetRigidSetTransform(Entity)` | Get the transformation of the rigid set entity. |
| `GetSplineEdgeVertexSubentities(Entity, SubentityId, SubentityId, SubentityId, SubentityId[], SubentityId[])` | Gets the vertex SubentityIds corresponding to the given edge SubentityId whose geometry is define... |
| `GetSubentGeometryXform(Entity, ObjectId[])` | Call this method to obtain block transformation matrix for a given sub-entity within the block re... |
| `GetTransientSubentityIds(Entity, AssocPersSubentityId)` | Mapping: AssocPersSubentityId --> SubentityId(s) Obtains all SubentityIds of the provided Entity ... |
| `GetVertexSubentityGeometry(Entity, SubentityId)` | Gets the coordinates of a vertex subentity. |
| `MirrorPersSubent(Entity, AssocPersSubentityId)` | Mirrors the given AssocPersSubentityId, i.e., it changes it so that it identifies the same subent... |
| `SetEdgeSubentityGeometry(Entity, SubentityId, Curve3d)` | Change the curve of an edge subentity. |
| `SetFaceSubentityGeometry(Entity, SubentityId, Surface)` | Change the surface of a face subentity. |
| `SetRigidSetTransform(Entity, Matrix3d)` | Set the transformation of the rigid set entity. |
| `SetVertexSubentityGeometry(Entity, SubentityId, Point3d)` | Change the geometry of a vertex subentity. |

---

### `AssocPlaneSurfaceActionBody`
> This wraps the ObjectARX AcDbAssocPlaneSurfaceActionBody class.

**Constructors:**

- `AssocPlaneSurfaceActionBody()` — This wraps the ObjectARX AcDbAssocPlaneSurfaceActionBody::AcDbAssocPlaneSurfaceActionBody() method.

**Methods:**

| Method | Description |
|--------|-------------|
| `CreateInstance(ObjectId, PathRef, Boolean)` | This wraps the ObjectARX AcDbAssocPlaneSurfaceActionBody::createInstance() method. |

---

### `AssocRevolvedSurfaceActionBody`
> This wraps the ObjectARX AcDbAssocRevolvedSurfaceActionBody class.

**Constructors:**

- `AssocRevolvedSurfaceActionBody()` — This wraps the ObjectARX AcDbAssocRevolvedSurfaceActionBody::AcDbAssocRevolvedSurfaceActionBody() method.

**Properties:**

| Property | Description |
|----------|-------------|
| `RevolveAngle` | This wraps the ObjectARX AcDbAssocRevolvedSurfaceActionBody::revolveAngle() and AcDbAssocRevolved... |

**Methods:**

| Method | Description |
|--------|-------------|
| `CreateInstance(ObjectId, PathRef, PathRef, Double, Double, RevolveOptions, Boolean, Boolean)` | This wraps the ObjectARX AcDbAssocRevolvedSurfaceActionBody::createInstance() method. |
| `GetRevolveAngle(String, String)` | This wraps the ObjectARX AcDbAssocRevolvedSurfaceActionBody::revolveAngle() method. |
| `SetRevolveAngle(Double, String, String)` | This wraps the ObjectARX AcDbAssocRevolvedSurfaceActionBody::setRevolveAngle() method. |

---

### `AssocSimplePersSubentId`
> The concrete derived AssocPersSubentityId class that simply keeps the SubentityId when it is persistent and does not change.

**Constructors:**

- `AssocSimplePersSubentId(SubentityId)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsNull` | Indicates whether the SubentityId stored in this AssocSimplePersSubentityId is null. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Audit(AuditInfo)` | The standard protocol. |
| `DwgInFields(DwgFiler)` | The standard filing protocol. |
| `DwgOutFields(DwgFiler)` | The standard filing protocol. |
| `DxfInFields(DxfFiler)` | The standard filing protocol. |
| `DxfOutFields(DxfFiler)` | The standard filing protocol. |
| `IsEqualTo(Entity, AssocPersSubentityId)` | Returns true if this and the other AssocSimplePersSubentityId reference exactly the same subentit... |
| `SubentId(Entity)` | Returns the stored SubentityId. |
| `SubentType(Entity)` | Returns the type of the stored SubentityId. |
| `TransientSubentCount(Entity)` | Returns number 1 if not null or 0 if null. |

---

### `AssocSingleEdgePersSubentId`
> The concrete derived AssocPersSubentId class that identifies an edge subentity if the entity has only a single edge subentity (such as in the case of curve entities).

**Constructors:**

- `AssocSingleEdgePersSubentId()` — Default Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsNull` | Is always false because AssocSingleEdgePersSubentId always identities the single edge of an entity. |

**Methods:**

| Method | Description |
|--------|-------------|
| `IsEqualTo(Entity, AssocPersSubentityId)` | Returns true if this and the other AssocSingleEdgePersSubentId reference exactly the same subenti... |
| `SubentType(Entity)` | Always returns SubentityType.Edge. |
| `TransientSubentCount(Entity)` | Always returns number 1. |

---

### `AssocStatus`
> The status of AssocActions and AssocDependencies.

---

### `AssocSurfaceActionBody`
> This wraps the ObjectARX AcDbAssocSurfaceActionBody class.

**Constructors:**

- `AssocSurfaceActionBody()` — This wraps the ObjectARX AcDbAssocSurfaceActionBody::AcDbAssocSurfaceActionBody() method.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsSemiAssociative` | This wraps the ObjectARXAcDbAssocSurfaceActionBody::isSemiAssociative( ) method. |
| `ResultingSurface` | This wraps the ObjectARX AcDbAssocSurfaceActionBody::resultingSurface() andAcDbAssocSurfaceAction... |

**Methods:**

| Method | Description |
|--------|-------------|
| `EvaluateOverride` | This wraps the ObjectARX AcDbAssocSurfaceActionBody::evaluateOverride() method. |
| `FindActionsThatAffectedTopologicalSubentity(Entity, SubentityId)` | This wraps the ObjectARX AcDbAssocSurfaceActionBody::findActionsThatAffectedTopologicalSubentity(... |
| `ResultingSurfaceDep(Boolean, Boolean)` | This wraps the ObjectARX AcDbAssocSurfaceActionBody::resultingSurfaceDep() method. |
| `ResultingSurfaceDep(Boolean)` | This wraps the ObjectARX AcDbAssocSurfaceActionBody::resultingSurfaceDep() method. |
| `SetResultingSurface(ObjectId, Boolean)` | This wraps the ObjectARX AcDbAssocSurfaceActionBody::setResultingSurface() method. |

---

### `AssocSweptSurfaceActionBody`
> This wraps the ObjectARX AcDbAssocSweptSurfaceActionBody class.

**Constructors:**

- `AssocSweptSurfaceActionBody()` — This wraps the ObjectARXAcDbAssocSweptSurfaceActionBody::AcDbAssocSweptSurfaceActionBody() method.

**Properties:**

| Property | Description |
|----------|-------------|
| `AlignAngle` | This wraps the ObjectARX AcDbAssocSweptSurfaceActionBody::alignAngle() and AcDbAssocSweptSurfaceA... |
| `ScaleFactor` | This wraps the ObjectARX AcDbAssocSweptSurfaceActionBody::scaleFactor() and AcDbAssocSweptSurface... |
| `TwistAngle` | This wraps the ObjectARX AcDbAssocSweptSurfaceActionBody::twistAngle() and AcDbAssocSweptSurfaceA... |

**Methods:**

| Method | Description |
|--------|-------------|
| `CreateInstance(ObjectId, PathRef, PathRef, SweepOptions, Boolean)` | This wraps the ObjectARX AcDbAssocSweptSurfaceActionBody::createInstance() method. |
| `GetAlignAngle(String, String)` | This wraps the ObjectARX AcDbAssocSweptSurfaceActionBody::alignAngle() method. |
| `GetScaleFactor(String, String)` | This wraps the ObjectARX AcDbAssocSweptSurfaceActionBody::scaleFactor() method. |
| `GetTwistAngle(String, String)` | This wraps the ObjectARX AcDbAssocSweptSurfaceActionBody::twistAngle() method. |
| `SetAlignAngle(Double, String, String)` | This wraps the ObjectARX AcDbAssocSweptSurfaceActionBody::setAlignAngle() method. |
| `SetScaleFactor(Double, String, String)` | This wraps the ObjectARX AcDbAssocSweptSurfaceActionBody::setScaleFactor() method. |
| `SetTwistAngle(Double, String, String)` | This wraps the ObjectARXAcDbAssocSweptSurfaceActionBody::setTwistAngle() method. |

---

### `AssocTransformationType`
> Information about what type of transformation (which AutoCAD command) has been performed with the entities before the actions that have dependencies on these entities are evaluated.

---

### `AssocTrimSurfaceActionBody`
> This wraps the ObjectARX AcDbAssocTrimSurfaceActionBody class.

**Constructors:**

- `AssocTrimSurfaceActionBody()` — This wraps the ObjectARX AcDbAssocTrimSurfaceActionBody::AcDbAssocTrimSurfaceActionBody() method.

**Properties:**

| Property | Description |
|----------|-------------|
| `TrimmedArea` | This wraps the ObjectARX AcDbAssocTrimSurfaceActionBody::getTrimmedArea() method. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CreateInstance(ObjectId, SurfaceTrimInfo[], Boolean, Boolean)` | This wraps the ObjectARX AcDbAssocTrimSurfaceActionBody::createInstance() method. |
| `MakeTrimPermanent` | This wraps the ObjectARX AcDbAssocTrimSurfaceActionBody::makeTrimPermanent() method. |
| `SetTrimInfo(SurfaceTrimInfo[], Boolean)` | This wraps the ObjectARX AcDbAssocTrimSurfaceActionBody::setTrimInfo() method. |
| `Untrim` | This wraps the ObjectARX AcDbAssocTrimSurfaceActionBody::untrim() method. |

---

### `AssocValueDependency`
> A concrete dependency class that represents a dependency on a scalar value, such as on a numerical variable.

**Constructors:**

- `AssocValueDependency()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `DependentOnObjectValue` | Gets and sets the value in the dependent-on object and updates the cached value; queries the depe... |
| `ValueName` | Gets and sets the name of the referenced value or an empty string if the value name is not needed... |

---

### `AssocValueProviderPE`
> AcRx protocol extension pure virtual base class that defines protocol to get and set arbitrary simple scalar values of DBObjects.

**Constructors:**

- `AssocValueProviderPE()` — Default Constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `CanGetValue(DBObject, String)` | Checks whether it is possible to get the value identified by valueName. |
| `CanSetValue(DBObject, String)` | Checks whether it is possible to set the value identified by valueName. |
| `GetValue(DBObject, String)` | Gets the value identified by valueName. |
| `SetValue(DBObject, String, ResultBuffer)` | Sets the value identified by valueName. |

---

### `AssocVariable`
> AssocVariable keeps a name, value and expression.

**Constructors:**

- `AssocVariable()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Description` | Gets and sets the description of the variable which is an arbitrary string. |
| `EvaluatorId` | Gets and sets the id of the expression evaluator that is used to parse the expression. |
| `Expression` | Gets the expression or an empty string if the variable is a constant. |
| `Name` | Gets the variable name which is an arbitrary string. |
| `Value` | Gets and sets the evaluated and cached value of the variable. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddGlobalCallback(AssocVariableCallback)` | See the explanation of AssocVariableCallback. |
| `EvaluateExpression(ObjectIdCollection, ResultBuffer[], ResultBuffer)` | A helper method allowing to evaluate the expression at any time without modifying the variable an... |
| `EvaluateExpression(ResultBuffer)` | A helper method allowing the expression to evaluated at any time without modifying the variable. |
| `FindObjectByName(String, RXClass)` | Using this AssocVariable as the starting context, searches for an object with the given name. |
| `globalCallback` | Returns a callback that is the collection of all callbacks registered by client code. |
| `RemoveGlobalCallback(AssocVariableCallback)` | See the explanation of AssocVariableCallback. |
| `SetName(String, Boolean)` | Sets the name of the variable. It does not verify the name. Names should be validated using the A... |
| `ValidateNameAndExpression(String, String, String)` | Validates the given nameToValidate, expressionToValidate or both, to see whether they can be used... |

---

### `AssocVariableCallback`
> This wraps the ObjectARX AcDbAssocVariableCallback class.

**Constructors:**

- `AssocVariableCallback()` — Default constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `CanBeErased(AssocVariable)` | Allows client code to veto erasing a variable when the variable would be erased because the dimen... |
| `ValidateNameAndExpression(AssocVariable, String, String)` | Called from AssocVariable.ValidateNameAndExpression(). |

---

### `AssocVertexActionParam`
> This wraps the ObjectARX AcDbAssocVertexActionParam class.

**Constructors:**

- `AssocVertexActionParam()` — This wraps the ObjectARX AssocVertexActionParam::AcDbAssocVertexActionParam() method.

**Properties:**

| Property | Description |
|----------|-------------|
| `DependentOnCompoundObject` | This wraps the ObjectARX AcDbAssocVertexActionParam::getDependentOnCompoundObject() method. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetVertexRef` | This wraps the ObjectARX AssocVertexActionParam::getVertexRef() method. |
| `SetVertexRef(VertexRef, Boolean, Boolean)` | This wraps the ObjectARX AssocVertexActionParam::setVertexRef() method. |

---

### `AttachmentPoint`
> This .NET class wraps the AttachmentPoint ObjectARX enum.

---

### `AttributeCollection`
> This collection class provides a container for block reference attributes.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | Accesses the number of items in the collection. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyTo(ObjectId[], Int32)` | Copies the objects in the element to the array. |
| `GetEnumerator` | Returns an enumerator object for this collection. |

---

### `AttributeDefinition`
> This .NET class wraps the AcDbAttributeDefinition ObjectARX class.

**Constructors:**

- `AttributeDefinition()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Constant` | Accesses the constant flag of the AttributeDefinition. |
| `FieldLength` | Accesses the attribute’s field length value. |
| `Invisible` | Accesses the visibility flag of the AttributeDefinition. |
| `IsMTextAttributeDefinition` | Tells whether the attribute definition is a multi-line attribute definition. |
| `LockPositionInBlock` | Accesses the lock position property of the AttributeDefinition. |
| `MTextAttributeDefinition` | Accesses the internal MText entity, to replace or modify it. |
| `Preset` | Accesses the preset flag of the AttributeDefinition. |
| `Prompt` | Accesses the prompt string for the AttributeDefinition. |
| `Tag` | Accesses the tag string, which is the identifier you see on screen to represent the AttributeDefi... |
| `Verifiable` | Accesses the verifiable flag of the AttributeDefinition. |

**Methods:**

| Method | Description |
|--------|-------------|
| `UpdateMTextAttributeDefinition` | Updates the internal MText entity from the basic AttributeDefinition properties. |

---

### `AttributeReference`
> This .NET class wraps the AcDbAttribute ObjectARX class.

**Constructors:**

- `AttributeReference()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `FieldLength` | Accesses the attribute’s field length value. |
| `Invisible` | Accesses the visibility flag of the AttributeReference. |
| `IsConstant` | Returns true if the AttributeReference object is set to be constant. |
| `IsMTextAttribute` | Returns true if the attribute is a multi-line attribute. |
| `IsPreset` | Returns true if the attribute object has a preset value and will not prompt for user input. |
| `IsVerifiable` | Returns true if the attribute object is set to verify user input. |
| `LockPositionInBlock` | Returns true if the AttributeReference object is set to be immovable relative to the geometry in ... |
| `MTextAttribute` | Accesses the internal MText entity, to replace or modify it. |
| `Tag` | Accesses the tag string, which is the identifier you see if you explode the BlockReference that o... |

**Methods:**

| Method | Description |
|--------|-------------|
| `SetAttributeFromBlock(AttributeDefinition, Matrix3d)` | Uses definition as a template for the attributes textual, entity, and starting geometric properti... |
| `SetAttributeFromBlock(Matrix3d)` | Applies blockTransform to the attribute's geometric data to transform the position, sizing, and o... |
| `UpdateMTextAttribute` | Updates the internal MText entity from the basic AttributeReference properties. |

---

### `AuditInfo`
> This .NET class wraps the AcDbAuditInfo ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `AuditPass` | Two passes through each object's data are made during the AUDIT command. |
| `FixErrors` | Returns true if errors are to be fixed by the entity that is being implemented. |
| `NumEntities` | Returns the count maintained in the instance of AuditInfo of the number of entities that were pro... |
| `NumErrors` | Accesses the count maintained in the instance of AuditInfo of the number of errors. |
| `NumFixes` | Returns the count maintained in the instance of AuditInfo of the number of errors fixed. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ErrorsFixed(Int32)` | Increments the count of errors fixed that is maintained in the instance of AuditInfo by NumFixes. |
| `ErrorsFound(Int32)` | Increments the count of errors found that is maintained in the instance of AuditInfo. |
| `IncNumEntities` | Increments the count of entities being maintained in the instance of AuditInfo by 1. |
| `PrintError(DBObject, String, String, String)` | Prints out log information about the errors detected or fixed using the object pointed to by valu... |
| `PrintError(String, String, String, String)` | Prints out log information about the errors detected or fixed. |
| `PrintNumEntities(String)` | If the current count of entities being maintained in the instance of AuditInfo is a multiple of 1... |
| `RequestRegen` | This method allows objects which are fixing themselves to tell audit that the windows need to be ... |
| `ResetNumEntities` | Resets the count of entities being maintained in the instance of AuditInfo to zero. |

---

### `AuditPass`
> This .NET class wraps the AcDbAuditInfo::AuditPass ObjectARX enumeration, which keeps track of which pass the command is on.

---

### `AutoConstrainEvaluationCallback`
> Client needs to implement this callback to provide constraint priorities and priority override for autconstraint evaluation.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsEvaluationCancelled` | Indicates whether the evaluation was canceled by the caller. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetAutoConstrainPriority` | Defines the order in which constraint types can be used for autoConstrain. |
| `GetConstraintPriorityOverride(ConstraintType, ConstrainedGeometry[])` | This function will be called when the system finds a possible constraint between a given set of c... |
| `GetTotalConstraints(GeometricalConstraint[])` | Returns a list of constraints found by autoconstraint evaluation. |

---

### `Background`
> This .NET class wraps the AcDbBackground ObjectARX class.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetBackgroundDictionaryId(Database, Boolean)` | Given the database, this function opens the background dictionary. If the dictionary does not exi... |

---

### `BeginInsertEventArgs`
> This class provides data for the BeginInsert event of the database.

**Properties:**

| Property | Description |
|----------|-------------|
| `From` | Gets the database being inserted. |

---

### `BeginWblockBlockEventArgs`
> This class provides data for the BeginWblockBlock event of the database.

**Properties:**

| Property | Description |
|----------|-------------|
| `BlockId` | Gets the object ID of the block being wblock'ed. |
| `From` | Gets the database being wblock'ed. |

---

### `BeginWblockEntireDatabaseEventArgs`
> This class provides data for the BeginWblockEntireDatabase event of the database.

**Properties:**

| Property | Description |
|----------|-------------|
| `From` | Gets the database being wblock'ed. |

---

### `BeginWblockObjectsEventArgs`
> This class provides data for the BeginWblockObjects event of the database.

**Properties:**

| Property | Description |
|----------|-------------|
| `From` | Gets the database being wblock'ed. |
| `IdMapping` | Get the IdMapping that maps the source objects to the destination objects. |

---

### `BeginWblockSelectedObjectsEventArgs`
> This class provides data for the BeginWblockSelectedObjects event of the database.

**Properties:**

| Property | Description |
|----------|-------------|
| `From` | Gets the database being wblock'ed. |
| `InsertionPoint` | Gets the insertion point chosen by the user at the beginning of the wblock operation. |

---

### `BlendOptions`
> The wraps the ObjectARX AcDbBlendOptions class.

**Constructors:**

- `BlendOptions()` — This wraps the ObjectARX AcDbBlendOptions::AcDbBlendOptions() method.

**Properties:**

| Property | Description |
|----------|-------------|
| `CoplanarDirection` | This wraps the ObjectARX AcDbBlendOptions::coplanarDirection () method. |
| `CoplanarPoint` | This wraps the ObjectARX AcDbBlendOptions::coplanarPoint() method. |
| `DriveMode` | This wraps the ObjectARX AcDbBlendOptions::driveMode () method. |
| `Quality` | This wraps the ObjectARX AcDbBlendOptions::quality() method. |
| `Simplify` | This wraps the ObjectARX AcDbBlendOptions::simplify() method. |
| `Solid` | This wraps the ObjectARX AcDbBlendOptions::solid() method. |

---

### `BlendOptionsBuilder`
> Used to build the BlendOptions.

**Properties:**

| Property | Description |
|----------|-------------|
| `CoplanarDirection` | Gets and sets the coplanar direction option. |
| `CoplanarPoint` | Gets and sets the coplanar point option. |
| `DriveMode` | Gets and sets the driveMode option. |
| `Quality` | Gets and sets the quality option. |
| `Simplify` | Gets and sets the simplify option. |
| `Solid` | Gets and sets the solid option. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ToBlendOptions` | Returns the generated BlendOptions. |

---

### `BlockBegin`
> This .NET class wraps the AcDbBlockBegin ObjectARX class.

**Constructors:**

- `BlockBegin()` — Default constructor.

---

### `BlockConnectionType`
> This .NET class wraps the AcDbMLeaderStyle::BlockConnectionType ObjectARX enumeration.

---

### `BlockEnd`
> This .NET class wraps the AcDbBlockEnd ObjectARX class.

**Constructors:**

- `BlockEnd()` — Default constructor.

---

### `BlockInsertionPointsEventArgs`
> This class provides data for the BlockInsertionPoints event of the database.

**Properties:**

| Property | Description |
|----------|-------------|
| `AlignmentVectors` | Accesses the AlignmentVectors property value. |
| `BlockTableRecord` | Accesses the BlockTableRecord property value. |
| `InsertionPoints` | Accesses the InsertionPoints property value. |

---

### `BlockReference`
> This .NET class wraps the AcDbBlockReference ObjectARX class.

**Constructors:**

- `BlockReference(Point3d, ObjectId)` — This constructor initializes the block reference to use position (in WCS) as the position point; blockTableRecord as the object ID of the block table record to reference; the X, Y, and Z scale factors to 1.0; the rotation to 0.0; and the normal vector to (0,0,1).

**Properties:**

| Property | Description |
|----------|-------------|
| `AnonymousBlockTableRecord` | Returns the anonymous block definition used to draw the dynamic block. |
| `AttributeCollection` | Returns the AttributeCollection property value. |
| `BlockTableRecord` | Accesses the object ID of the BlockTableRecord referenced by the block reference. |
| `BlockTransform` | Accesses the block reference’s position (insertion point), normal vector, scale factors, and rota... |
| `BlockUnit` | Accesses the units associated with block. |
| `DynamicBlockReferencePropertyCollection` | Returns the collection the dynamic block (a BlockTableRecord) is a part of, if the block referenc... |
| `DynamicBlockTableRecord` | Returns the object ID of the dynamic block definition (a BlockTableRecord) if the block reference... |
| `IsDynamicBlock` | Determines whether the BlockReference passed to the class constructor contains dynamic block info... |
| `Name` | Returns the name of the associated BlockTableRecord. |
| `Normal` | Accesses the normal vector (in WCS coordinates) of the plane containing the block reference. |
| `Position` | Accesses the position value (often referred to as the insertion point), in WCS coordinates. |
| `Rotation` | Accesses the rotation value (in radians) of the block reference. |
| `ScaleFactors` | Accesses the block reference to use the X, Y, and Z scale factors contained in scale. |
| `TreatAsBlockRefForExplode` | Called by the AutoCAD EXPLODE command to determine how the entity should be exploded. |
| `UnitFactor` | Returns the unit factor. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ConvertToStaticBlock(String)` | Converts the dynamic block instance to a legacy (non-dynamic) block. |
| `ConvertToStaticBlock` | Converts the dynamic block instance to a legacy (non-dynamic) anonymous block. |
| `ExplodeToOwnerSpace` | Explodes the block reference into individual components. |
| `GeometryExtentsBestFit` | Retrieves copies of all the entities in the referenced block table record. |
| `GeometryExtentsBestFit(Matrix3d)` | Retrieves copies of all the entities in the referenced block table record, applying parentTransfo... |
| `ResetBlock` | Resets the BlockReference to the default state of the dynamic block. |

---

### `BlockScaling`
> This .NET class wraps the AcDbBlockTableRecord::BlockScaling ObjectARX enumeration.

---

### `BlockTable`
> This .NET class wraps the AcDbBlockTable ObjectARX class, which is the symbol table for BlockTableRecords, which represent block definitions within a drawing database.

---

### `BlockTableRecord`
> This .NET class wraps the AcDbBlockTableRecord ObjectARX class.

**Constructors:**

- `BlockTableRecord()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `BlockBeginId` | Returns the the block begin opened openMode. |
| `BlockEndId` | Returns the the block end opened openMode. |
| `BlockScaling` | Specifies whether block references associated with this block table record can be uniformly or no... |
| `Comments` | Accesses the description text associated with the BlockTableRecord. |
| `DrawOrderTableId` | Returns the DrawOrderTable object ID. |
| `Explodable` | Specifies whether block references associated with this block table record can be exploded. |
| `HasAttributeDefinitions` | Returns true if the block table record contains attribute definitions. |
| `HasPreviewIcon` | Returns true if the block table record has a preview icon. |
| `Hyperlinks` | Accesses a collection of hyperlinks associated with the BlockTableRecord. |
| `IncludingErased` | Returns the IncludingErased property value. |
| `IsAnonymous` | Returns true if the block table record is anonymous. |
| `IsDynamicBlock` | Returns true if the block table record is a dynamic block. |
| `IsFromExternalReference` | Returns true if the block table record is describing an xref drawing. |
| `IsFromOverlayReference` | Gets and sets the BlockTableRecord's overlay flag. |
| `IsLayout` | Returns true if this block table record represents a layout. |
| `IsUnloaded` | Returns true if this block table record is an xref that is currently unloaded. |
| `LayoutId` | Accesses the layout ID. |
| `Origin` | Accesses the insertion point of the block table record in WCS coordinates. |
| `PathName` | Accesses the path and name of the xref drawing. |
| `PreviewIcon` | Accesses the preview icon. |
| `Units` | Accesses the units value. |
| `XrefStatus` | Retrieves the xref status of the block table record on which this method is called. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AssumeOwnershipOf(ObjectIdCollection)` | Causes the invoked block table record to assume the ownership of all the entities listed in the i... |
| `GetAnonymousBlockIds` | Retrieves a collection populated with the ObjectIds of the anonymous blocks created from the dyna... |
| `GetBlockReferenceIds(Boolean, Boolean)` | Returns a list of BlockReferences that either directly or indirectly, through block nesting, refe... |
| `GetEnumerator` | Returns an enumerator that iterates through the collection. |
| `GetErasedBlockReferenceIds` | Returns a list of BlockReferences that directly reference this block. |
| `GetXrefDatabase(Boolean)` | Returns the database that defines this block table record’s contents. If incrementUnresolved is t... |
| `UpdateAnonymousBlocks` | Updates the anonymous blocks created from this dynamic block definition to reflect any changes ma... |

**Events:**

| Event | Description |
|-------|-------------|
| `BlockInsertionPoints` | This event occurs during the insertion of a block for which an application has defined custom ins... |

---

### `BlockTableRecordEnumerator`
> This .NET class wraps the AcDbBlockTableRecordIterator ObjectARX class.

**Methods:**

| Method | Description |
|--------|-------------|
| `MoveNext` | This function returns true if the enumerator has been positioned past either end of the block. |

---

### `Body`
> This .NET class wraps the AcDbBody ObjectARX class.

**Constructors:**

- `Body()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsNull` | Returns true if this Body has no ShapeManager object within it. |
| `NumChanges` | Returns the number of changes that have occurred to this Body since it was first created. |
| `UsesGraphicsCache` | This property is a wrapper for the AcDbBody::usesGraphicsCache() method which is used by AutoCAD ... |

**Methods:**

| Method | Description |
|--------|-------------|
| `AcisIn(String)` | This method reads in all the ACIS entities from the fileName ASCII ACIS SAT file. |
| `AcisOut(String, DBObjectCollection)` | This method writes out all the entities in to the fileName file. |

---

### `BooleanOperationType`
> This .NET class wraps the AcDb::BoolOperType ObjectARX enum.

---

### `BulgeVertex`
> This class contains a bulge value and the 2D coordinates of the associated vertex.

**Constructors:**

- `BulgeVertex(Point2d, Double)` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Bulge` | Accesses the bulge property value. |
| `Vertex` | Accesses the vertex property value. |

---

### `BulgeVertexCollection`
> This collection provides a container for Autodesk.AutoCAD.DatabaseServices.BulgeVertex objects.

**Constructors:**

- `BulgeVertexCollection()` — Default constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(BulgeVertex)` | Adds the object represented by value to this collection. |
| `Contains(BulgeVertex)` | Returns a value indicating whether the collection contains an object that matches value. |
| `CopyTo(BulgeVertex[], Int32)` | Copies objects in array to this collection. |
| `IndexOf(BulgeVertex)` | Returns the index of the collection item that possesses value. |
| `Insert(Int32, BulgeVertex)` | Inserts value at position index in the collection. |
| `Remove(BulgeVertex)` | Removes the object represented by value from this collection. |

---

### `CallerMustCloseAttribute`
> This is class Autodesk.AutoCAD.DatabaseServices.CallerMustCloseAttribute.

---

### `Cell`
> This class represents table cells.

**Properties:**

| Property | Description |
|----------|-------------|
| `Column` | Returns the number of columns. |
| `Row` | Returns the number of rows. |

---

### `CellAlignment`
> This .NET class wraps the CellAlignment ObjectARX enum.

---

### `CellBorder`
> This is class Autodesk.AutoCAD.DatabaseServices.CellBorder.

**Properties:**

| Property | Description |
|----------|-------------|
| `Color` | This is Color, a member of class CellBorder. |
| `DoubleLineSpacing` | This is DoubleLineSpacing, a member of class CellBorder. |
| `IsVisible` | This is IsVisible, a member of class CellBorder. |
| `LineStyle` | This is LineStyle, a member of class CellBorder. |
| `Linetype` | This is Linetype, a member of class CellBorder. |
| `LineWeight` | This is LineWeight, a member of class CellBorder. |
| `Margin` | This is Margin, a member of class CellBorder. |
| `Overrides` | This is Overrides, a member of class CellBorder. |

---

### `CellClass`
> This .NET class wraps the CellClass ObjectARX enum.

---

### `CellContentLayout`
> This .NET class wraps the CellContentLayout ObjectARX enum.

---

### `CellContentTypes`
> This .NET class wraps the CellContentType ObjectARX enum.

---

### `CellEdgeMasks`
> This .NET class wraps the CellEdgeMasks ObjectARX enum.

---

### `CellMargins`
> This .NET class wraps the CellMargins ObjectARX enum.

---

### `CellOption`
> This .NET class wraps the CellOption ObjectARX enum.

---

### `CellProperties`
> This .NET class wraps the CellProperty ObjectARX enum.

---

### `CellRange`
> This class represents ranges of table cells.

**Properties:**

| Property | Description |
|----------|-------------|
| `BottomRight` | Returns the Cell from the bottom row. |
| `BottomRight` | Returns the Cell from the bottom row. |
| `BottomRow` | Returns the index of the bottom row. |
| `BottomRow` | Returns the index of the bottom row. |
| `LeftColumn` | Returns the index of the left column. |
| `LeftColumn` | Returns the index of the left column. |
| `RightColumn` | Returns the index of the right column. |
| `RightColumn` | Returns the index of the right column. |
| `TopLeft` | Returns the Cell in the top left. |
| `TopLeft` | Returns the Cell in the top left. |
| `TopRow` | Returns the index of the top row. |
| `TopRow` | Returns the index of the top row. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if the two CellRange objects match. |
| `Equals(Object)` | Returns true if the two CellRange objects match. |
| `GetHashCode` | Returns a hash code for the specific cell. |
| `GetHashCode` | Returns a hash code for the specific cell. |
| `op_Equality(CellRange, CellRange)` | Returns true if the values within the two cells (each row and column) is equal. |
| `op_Inequality(CellRange, CellRange)` | Returns true if the two cells do not match. |

---

### `CellStates`
> This .NET class wraps the CellState ObjectARX enum.

---

### `CellType`
> This .NET class wraps the AcDbDataCell::CellType ObjectARX enum.

---

### `CenterPointConstraint`
> This class represents a Concentric constraint node in the owning Assoc2dConstraintGroup.

---

### `Circle`
> This .NET class wraps the AcDbCircle ObjectARX class.

**Constructors:**

- `Circle(Point3d, Vector3d, Double)` — Constructs a specific circle.
- `Circle()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Center` | Accesses the center point. |
| `Circumference` | Accesses the circumference of the circle. |
| `Diameter` | Accesses the diameter of the circle. |
| `Normal` | Accesses a vector which is at a normal to the center. |
| `Radius` | Accesses the radius of the circle. |
| `Thickness` | Accesses the thickness of the circumference. |

---

### `ClipBoundaryType`
> This .NET class wraps the AcDbRasterImage::ClipBoundaryType ObjectARX ebum.

---

### `ColinearConstraint`
> This class represents a Colinear (coincident) constraint node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `ColinearConstraint()` — Default constructor.

---

### `CollisionType`
> This .NET class wraps the AcDbEntity::collisionType ObjectARX enum.

---

### `ColumnType`
> This .NET enum wraps the AcDbMText::ColumnType ObjectARX enum.

---

### `CompositeConstraint`
> This class represents a composite constraint node in the owning Assoc2dConstraintGroup.

**Properties:**

| Property | Description |
|----------|-------------|
| `OwnedConstraints` | Gets the array of references to GeometricalConstraint objects which are owned by this composite c... |

---

### `CompoundObjectId`
> Class used to identify an Object in an Database when the object is references via a path of BlockReferences, and possibly by some other ways in the future.

**Constructors:**

- `CompoundObjectId(ObjectId, ObjectIdCollection, Database)` — Creates CompoundObjectId from an ordinary ObjectId and a path of BlockReferences.
- `CompoundObjectId(CompoundObjectId)` — Copy constructor.
- `CompoundObjectId(ObjectId, Database)` — Creates CompoundObjectId from an ordinary ObjectId.
- `CompoundObjectId(ObjectId)` — Creates CompoundObjectId from an ordinary ObjectId.
- `CompoundObjectId()` — The default constructor creates an empty CompoundObjectId.

**Properties:**

| Property | Description |
|----------|-------------|
| `FullPath` | Gets the full path, i.e., the given path of BlockReference ids appended with the leaf ObjectId. |
| `IsEmpty` | Indicates whether the CompoundObjectId contains no data. |
| `IsExternal` | Returns true iff the CompoundObjectId is from an external drawing. |
| `IsSimpleObjectId` | Indicates whether there is no path, only the leaf id (which may be null). |
| `LeafId` | Gets the leaf-node ObjectId that resides in the BlockTableRecord that the last BlockReference in ... |
| `Path` | Gets the BlockReference path. |
| `Status` | Gets the status type. |
| `TopId` | Gets the first ObjectId (of an BlockReference) in the path, or the leaf-node ObjectId, if there i... |
| `Transform` | Gets the compound transform from the leaf object to the world, concatenating all the BlockReferen... |

**Methods:**

| Method | Description |
|--------|-------------|
| `DwgInFields(DwgFiler, Int32)` | The standard filing protocol. |
| `DwgOutFields(DwgFiler, Database)` | The standard filing protocol. |
| `DxfInFields(DxfFiler, Database, Int32)` | The standard filing protocol. |
| `DxfOutFields(DxfFiler, Database)` | The standard filing protocol. |
| `IsValid(Int32)` | Returns true if the CompoundObjectId is valid. |
| `NullId` | Returns an empty CompoundObjectId. |
| `Remap(IdMapping)` | Remaps all the ObjectIds in this CompoundObjectId by the given IdMapping. |
| `Set(ObjectId, ObjectIdCollection, Database)` | Sets this CompoundObjectId from an ordinary ObjectId and a path of BlockReferences. |
| `Set(CompoundObjectId, Database)` | Sets this CompoundObjectId from another CompoundObjectId. |
| `Set(ObjectId, Database)` | Sets this CompoundObjectId from an ordinary ObjectId. |
| `SetEmpty` | Sets the CompoundObjectId to be empty, containing no data. |
| `SetFullPath(ObjectIdCollection, Database)` | Sets this AcDbCompoundObjectId from the path that contains the path of AcDbBlockReferences apppen... |

---

### `ConcentricConstraint`
> This class represents a Concentric constraint node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `ConcentricConstraint()` — Default constructor.

---

### `Constrained2PointsConstructionLine`
> This class represents a constrained unbounded construction line node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `Constrained2PointsConstructionLine(Point3d, Point3d)` — Constructor.
- `Constrained2PointsConstructionLine()` — Default constructor.

---

### `ConstrainedArc`
> This class represents a constrained arc node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `ConstrainedArc(ObjectId)` — Constructor.
- `ConstrainedArc()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `EndPoint` | Gets the end point of the constrained arc, relative to the work plane of the owning Assoc2dConstr... |
| `MidPoint` | Gets the mid point of the constrained arc, relative to the work plane of the owning Assoc2dConstr... |
| `StartPoint` | Gets the start point of the constrained arc, relative to the work plane of the owning Assoc2dCons... |

---

### `ConstrainedBoundedEllipse`
> This class represents a constrained ellipse arc node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `ConstrainedBoundedEllipse(ObjectId)` — Constructor.
- `ConstrainedBoundedEllipse()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `EndPoint` | Gets the end point of the constrained bounded ellipse, relative to the work plane of the owning A... |
| `StartPoint` | Gets the start point of the constrained bounded ellipse, relative to the work plane of the owning... |

---

### `ConstrainedBoundedLine`
> This class represents a constrained bounded line node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `ConstrainedBoundedLine(ObjectId, Boolean)` — Constructor.
- `ConstrainedBoundedLine()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `EndPoint` | Gets the end point of the bounded line, relative to the work plane of the owning Assoc2dConstrain... |
| `IsRay` | Indicates whether this bounded line is a ray - a partially bounded line. |
| `MidPoint` | Gets the mid point of the bounded line, relative to the work plane of the owning Assoc2dConstrain... |
| `StartPoint` | Gets the start point of the bounded line, relative to the work plane of the owning Assoc2dConstra... |

---

### `ConstrainedCircle`
> This class represents a constrained circle node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `ConstrainedCircle(ObjectId)` — Constructor.
- `ConstrainedCircle()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `CenterPoint` | Gets the center point of the constrained circle, relative to the work plane of the owning Assoc2d... |
| `Radius` | Gets the radius of the constrained circle. |

---

### `ConstrainedConstructionLine`
> This class represents a constrained unbounded construction line node in the owning Assoc2dConstraintGroup.

---

### `ConstrainedCurve`
> This class represents a constrained curve node in the owning Assoc2dConstraintGroup.

**Properties:**

| Property | Description |
|----------|-------------|
| `ConstrainedImplicitPoints` | Gets the array of references to ConstrainedImplicitPoint objects which belong to this constrained... |
| `IsBounded` | Indicates whether this constrained curve is bounded. |

---

### `ConstrainedDatumLine`
> This class represents a constrained datum unbounded line node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `ConstrainedDatumLine(Point3d, Vector3d)` — Constructor.
- `ConstrainedDatumLine()` — Default constructor.

---

### `ConstrainedEllipse`
> This class represents a constrained ellipse node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `ConstrainedEllipse(ObjectId)` — Constructor.
- `ConstrainedEllipse()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `CenterPoint` | Gets the center point of the constrained ellipse, relative to the work plane of the owning Assoc2... |
| `Direction` | Gets the direction unit vector of the major axis of the constrained ellipse, relative to the work... |
| `MajorRadius` | Gets the major radius of the constrained ellipse. |
| `MinorRadius` | Gets the minor radius of the constrained ellipse. |

---

### `ConstrainedGeometry`
> This class represents a constrained geometry node in the owning Assoc2dConstraintGroup.

**Properties:**

| Property | Description |
|----------|-------------|
| `ConnectedConstraints` | Gets the the array of references to GeometricalConstraint objects which reference this constraine... |
| `ConnectedGeometries` | Gets the array of references to ConstrainedGeometry objects to which this constrained geometry is... |
| `FullSubentityPaths` | Gets the array of FullSubentPaths of the subentities of the AutoCAD Entities that correspond to t... |
| `GeomDependencyId` | Gets the ObjectId of the AssocGeomDependency object referenced by this constrained geometry. |
| `IsReadOnly` | Indicates whether this constrained geometry is read-only -- cannot be modified or transformed, in... |
| `OwningRigidSet` | Gets the reference to the owning ConstrainedRigidSet object which this constrained geometry belon... |

**Methods:**

| Method | Description |
|--------|-------------|
| `CommonConstraints(ConstrainedGeometry)` | Returns the array of references to GeometricalConstraint objects between this constrained geometr... |

---

### `ConstrainedImplicitPoint`
> This class represents a constrained implicit point node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `ConstrainedImplicitPoint(UInt32, ImplicitPointType, Int32)` — Constructor.
- `ConstrainedImplicitPoint()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ConstrainedCurveId` | Gets the ConstraintGroupNodeId of the constrained curve to which this implicit point belongs. |
| `Point` | Gets the point position, relative to the work plane of the owning Assoc2dConstraintGroup object. |
| `PointIndex` | Gets the defined point index of this implicit point If the point type is not DefineImplicit, it i... |
| `PointType` | Gets the type of this implicit point. |

---

### `ConstrainedLine`
> This class represents a constrained unbounded line node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `ConstrainedLine(ObjectId)` — Constructor.
- `ConstrainedLine()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Direction` | Gets the direction unit vector of the unbounded line, relative to the work plane of the owning As... |
| `PointOnLine` | Gets some arbitrary point on the unbounded line, relative to the work plane of the owning Assoc2d... |

---

### `ConstrainedPoint`
> This class represents a constrained point node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `ConstrainedPoint(ObjectId)` — Constructor.
- `ConstrainedPoint()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Point` | Gets the point position, relative to the work plane of the owning Assoc2dConstraintGroup object. |

---

### `ConstrainedRigidSet`
> This class represents a constrained rigid set node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `ConstrainedRigidSet(Boolean, Matrix3d)` — Constructor.
- `ConstrainedRigidSet()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `NumOfConstrainedGeoms` | Gets the number of contained constrained geometries. |
| `Transform` | Gets the transform of this rigid set, relative to the work plane of the owning Assoc2dConstraintG... |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetConstrainedGeomAt(Int32)` | Returns the reference to the constrained geometry. |

---

### `ConstrainedSpline`
> This class represents a constrained NURBS spline node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `ConstrainedSpline(ObjectId, NurbCurve3d)` — Constructor.
- `ConstrainedSpline()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `NumOfDefinePoints` | Gets the number of define points of the constrained spline. |
| `NurbSpline` | Gets the NurbCurve3d representation of the constrained spline, relative to the work plane of the ... |

**Methods:**

| Method | Description |
|--------|-------------|
| `DefinePointAt(Int32)` | Returns the define point of the constrained spline. |

---

### `ConstraintGroupNode`
> This class represents a node owned by Assoc2dConstraintGroup.

**Properties:**

| Property | Description |
|----------|-------------|
| `NodeId` | Gets the node id of the ConstraintGroupNode. |
| `OwningConstraintGroupId` | Gets the ObjectId of its owning Assoc2dConstraintGroup. |

---

### `ConstrainType`
> This .NET class wraps the AcDbHelix::ConstrainType ObjectARX enum.

---

### `ContentType`
> This .NET class wraps the AcDbMLeaderStyle::ContentType ObjectARX enum.

---

### `Curve`
> This .NET class wraps the AcDbCurve ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Area` | Accesses the area of the curve. |
| `Closed` | Returns true if the curve is closed. |
| `EndParam` | Accesses the parameter of the endpoint of the curve. |
| `EndPoint` | Accesses the end point (in WCS coordinates) of the curve. |
| `IsPeriodic` | Returns true if the curve is periodic. |
| `Spline` | Returns pointing to a spline approximation of the curve. |
| `StartParam` | Returns the parameter of the start of the curve. |
| `StartPoint` | Returns the starting point of the curve. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CreateFromGeCurve(Curve3d)` | This is CreateFromGeCurve, a member of class Curve. |
| `CreateFromGeCurve(Curve3d, Tolerance)` | This is CreateFromGeCurve, a member of class Curve. |
| `CreateFromGeCurve(Curve3d, Vector3d)` | This is CreateFromGeCurve, a member of class Curve. |
| `CreateFromGeCurve(Curve3d, Vector3d, Tolerance)` | This is CreateFromGeCurve, a member of class Curve. |
| `Extend(Boolean, Point3d)` | This function extends the curve to the point specified. |
| `Extend(Double)` | This function extends the beginning or end of the curve to the new point determined by the newPar... |
| `GetClosestPointTo(Point3d, Vector3d, Boolean)` | This function finds the point on the curve that is nearest to givenPoint and returns the result. |
| `GetClosestPointTo(Point3d, Boolean)` | This function projects the curve onto the plane defined by givenPoint. Returns the point (in WCS ... |
| `GetDistanceAtParameter(Double)` | Returns the distance. |
| `GetDistAtPoint(Point3d)` | Returns the distance to the point. |
| `GetFirstDerivative(Point3d)` | Returns the first derivative. |
| `GetFirstDerivative(Double)` | Returns the first derivative of the vector. |
| `GetGeCurve` | This is GetGeCurve, a member of class Curve. |
| `GetGeCurve(Tolerance)` | This is GetGeCurve, a member of class Curve. |
| `GetOffsetCurves(Double)` | Returns the a collection of the offset curves. |
| `GetOffsetCurvesGivenPlaneNormal(Vector3d, Double)` | Returns a collection of the offset curves. |
| `GetOrthoProjectedCurve(Plane)` | This function creates a new curve entity that is the result of projecting the curve along the giv... |
| `GetParameterAtDistance(Double)` | This function determines the parameter of the curve at the location that is a distance of dist al... |
| `GetParameterAtPoint(Point3d)` | This function determines the parameter of the curve at point and returns the parameter. |
| `GetPointAtDist(Double)` | This function determines the point on the curve that is a distance of value along the curve from ... |
| `GetPointAtParameter(Double)` | This function determines the point on the curve that corresponds to value, and returns the point. |
| `GetProjectedCurve(Plane, Vector3d)` | This function creates a new curve entity that is the result of projecting the curve parallel to p... |
| `GetSecondDerivative(Point3d)` | Returns the second derivative. |
| `GetSecondDerivative(Double)` | Returns the second derivative. |
| `GetSplitCurves(Point3dCollection)` | This function creates one or more entities that are all subcurves of the original. |
| `GetSplitCurves(DoubleCollection)` | This function creates one or more entities that are all subcurves of the original. |
| `ReverseCurve` | This function reverses the parameterization of the curve: The start becomes the end and visa versa. |
| `SetFromGeCurve(Curve3d)` | This is SetFromGeCurve, a member of class Curve. |
| `SetFromGeCurve(Curve3d, Tolerance)` | This is SetFromGeCurve, a member of class Curve. |
| `SetFromGeCurve(Curve3d, Vector3d)` | This is SetFromGeCurve, a member of class Curve. |
| `SetFromGeCurve(Curve3d, Vector3d, Tolerance)` | This is SetFromGeCurve, a member of class Curve. |

---

### `CustomObjectSnapMode`
> This .NET class wraps the AcDbCustomOsnapMode and AcDbCustomOsnapManager ObjectARX classes.

**Constructors:**

- `CustomObjectSnapMode(String, String, String, Glyph)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Bitmap` | Gets the bitmap used as osnap menu item icon. |
| `DisplayString` | Gets the display string. |
| `GlobalModeString` | Returns the global custom OSNAP keyword string that user must type in which is the actual text st... |
| `Glyph` | Returns the custom glyph. |
| `GlyphSize` | Returns the size of the glyph. |
| `LocalModeString` | Returns the local custom OSNAP keyword string the user must type; this is the actual text string ... |
| `ToolTipText` | This method returns the OSNAP mode glyph and default tooltip string. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Activate(String)` | This function is used to activate an OSNAP mode. |
| `ApplyToEntityType(RXClass, AddObjectSnapInfo)` | Applies a new callback to the given entity. |
| `Deactivate(String)` | Used to deactivate an OSNAP mode. |
| `IsActive(String)` | Returns true if the mode is registered and active; otherwise, returns false. |
| `RemoveFromEntityType(RXClass)` | Removes an entity type. |

---

### `CustomScale`
> This class encapsulates the numerator and denominator values that define a custom print scale.

**Constructors:**

- `CustomScale(Double, Double)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Denominator` | Returns the Denominator property value. |
| `Numerator` | Returns the Numerator property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `IsEqualTo(CustomScale)` | This method calls the IsEqualTo(CustomScale a, Tolerance tolerance) overload, with tolerance set ... |
| `IsEqualTo(CustomScale, Tolerance)` | This method compares this CustomScale object to a. |
| `op_Equality(CustomScale, CustomScale)` | Returns true if a equals b. |
| `op_Inequality(CustomScale, CustomScale)` | Returns true if a does not equal b. |
| `ToString` | Returns an equivalent string representation of this object. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |

---

### `DataAdapterProvider`
> This .NET class wraps the AcDbDataAdapterProvider ObjectARX class.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetDataAdapter(String)` | Returns the data adapter based on its ID. |

---

### `DatabaseIOEventArgs`
> This class provides data for the DwgFileOpened, BeginSave and SaveComplete events of the database.

**Properties:**

| Property | Description |
|----------|-------------|
| `FileName` | Accesses the name of the drawing file being operated on. |

---

### `DatabaseSummaryInfo`
> This .NET class wraps the AcDbDatabaseSummaryInfo ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Author` | Accesses the author property value. |
| `Comments` | Accesses the comments property value. |
| `CustomProperties` | Accesses the custom properties property value. |
| `HyperlinkBase` | Accesses the hyperlink base property value. |
| `Keywords` | Accesses the keywords property value. |
| `LastSavedBy` | Accesses the last saved by property value. |
| `RevisionNumber` | Accesses the revision number. |
| `Subject` | Accesses the subject value. |
| `Title` | Accesses the title. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `op_Equality(DatabaseSummaryInfo, DatabaseSummaryInfo)` | Compares the two operands and returns true if they are equivalent. |
| `op_Inequality(DatabaseSummaryInfo, DatabaseSummaryInfo)` | Compares the two operands and returns true if they are not equivalent. |
| `ToString` | Returns an equivalent string representation of this object. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |

---

### `DatabaseSummaryInfoBuilder`
> This class is required to build instances of Autodesk.AutoCAD.DatabaseServices.DatabaseSummaryInfo, which is an immutable value type.

**Constructors:**

- `DatabaseSummaryInfoBuilder(DatabaseSummaryInfo)` — Copy constructor.
- `DatabaseSummaryInfoBuilder()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Author` | Accesses the author property value. |
| `Comments` | Accesses the comments property value. |
| `CustomProperties` | Accesses the custom properties property value. |
| `CustomPropertyTable` | Accesses the custom properties table collection. |
| `HyperlinkBase` | Accesses the hyperlink base property value. |
| `Keywords` | Accesses the keywords property value. |
| `LastSavedBy` | Accesses the last saved by property value. |
| `RevisionNumber` | Accesses the revision number. |
| `Subject` | Accesses the subject value. |
| `Title` | Accesses the title. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ToDatabaseSummaryInfo` | This method returns a DatabaseSummaryInfo object that contains the values specified in this object. |

---

### `DataCell`
> This .NET class wraps the AcDbDataCell ObjectARX class.

**Constructors:**

- `DataCell()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `CellType` | Accesses the type associated with this cell. |
| `Value` | Accesses the value of this cell. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Init` | This function re-initializes the cell by clearing its value. |
| `SetBool(Boolean)` | Sets a boolean value for this cell. |
| `SetDouble(Double)` | Sets a double value for this cell. |
| `SetHardOwnershipId(ObjectId)` | Sets the hard ownership id for this cell. |
| `SetHardPointerId(ObjectId)` | Sets the hard pointer ID for this cell. |
| `SetInteger(Int32)` | Sets an integer value for this cell. |
| `SetObjectId(ObjectId)` | Sets an object ID value for this cell. |
| `SetPoint(Point3d)` | Sets a 3D point ID value for this cell. |
| `SetSoftOwnershipId(ObjectId)` | Sets a soft ownership ID value for this cell. |
| `SetSoftPointerId(ObjectId)` | Sets a soft pointer ID value for this cell. |
| `SetString(String)` | Sets a string value for this cell. |
| `SetVector(Vector3d)` | Sets a 3D vector value for this cell. |

---

### `DataCellCollection`
> This .NET class is a wrapper for the typedef AcArray ObjectARX class.

**Constructors:**

- `DataCellCollection()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | Accesses the number of objects in this collection. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(DataCell)` | Adds the object represented by value to this collection. |
| `Clear` | Clears the collection of its contents. |
| `Contains(DataCell)` | Returns a value indicating whether the collection contains an object that matches value. |
| `CopyTo(DataCell[], Int32)` | Copies objects in array to this collection, starting from index. |
| `GetEnumerator` | Returns an enumerator object for this collection. |
| `IndexOf(DataCell)` | Returns the 0-based index of the collection item that matches value. |
| `Insert(Int32, DataCell)` | Inserts value at position index in the collection. |
| `Remove(DataCell)` | Removes the object represented by value from this collection. |
| `RemoveAt(Int32)` | Removes the object whose index in the collection is index. |

---

### `DataColumn`
> This .NET class wraps the AcDbDataColumn ObjectARX class.

**Constructors:**

- `DataColumn(CellType, String)` — Constructor.
- `DataColumn(DataColumn)` — Sets the column to a standard format.
- `DataColumn()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ColumnName` | Accesses the name of the column. |
| `ColumnType` | Accesses the type of the column. |
| `GrowLength` | Accesses the grow length of the column. |
| `NumCells` | Accesses the number of cells. |
| `PhysicalLength` | Accesses the physical length of the column. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AppendCell(DataCell)` | This function appends the specified cell to the end of the column. |
| `Assign(DataColumn)` | Assigns a new column to this object. |
| `GetCellAt(Int32)` | This function retrieves the cell at the position in this column specified by index. |
| `GetIndexAtCell(DataCell)` | This function searches the column for the first cell with a value that matches cell. |
| `InsertCellAt(Int32, DataCell)` | This function inserts the cell into the column at the specified index. |
| `RemoveCellAt(Int32)` | This function removes the cell at the specified index. |
| `SetCellAt(Int32, DataCell)` | This function sets the cell at the specified index. |

---

### `DataLink`
> This .NET class wraps the AcDbDataLink ObjectARX class.

**Constructors:**

- `DataLink()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ConnectionString` | Accesses the connection string which describes the data source. |
| `DataAdapterId` | Accesses the data adapter ID. |
| `DataLinkOption` | Accesses the data link option. |
| `Description` | Accesses the data link description. |
| `IsValid` | Accesses if the data link is valid and can be used to update data. |
| `Name` | Accesses the name of the data link. |
| `ToolTip` | Accesses the data link tool tip string. |
| `UpdateOption` | Accesses the update option. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetSourceFiles(DataLinkGetSourceContext)` | Returns the external source files on which the data link is dependent. |
| `GetTargets` | Returns the IDs of the entities which use this data link. |
| `RepathSourceFiles(String, PathOption)` | Repaths the path references to the external source files. |

---

### `DataLinkGetSourceContext`
> Describes where the data link source is contexted.

---

### `DataLinkManager`
> This .NET class wraps the AcDbDataLinkManager ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `DataLinkCount` | Returns the number of data links. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddDataLink(DataLink)` | Adds the specified data link object to the manager. |
| `GetDataLink` | Returns a collection of data links. |
| `GetDataLink(String)` | Returns the object ID for the selected data link. |
| `RemoveDataLink(ObjectId)` | Removes the specified data link from the manager. |
| `RemoveDataLink(String)` | Removes the specified data link from the manager. |
| `Update(UpdateDirection, UpdateOption)` | Updates the data for all the data links. |
| `Update(ObjectIdCollection, UpdateDirection, UpdateOption)` | Updates the data for the specified data links. |

---

### `DataLinkOption`
> This .NET class wraps the DataLinkOption ObjectARX class.

---

### `DataTable`
> This .NET class wraps the AcDbDataTable ObjectARX class.

**Constructors:**

- `DataTable()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `NumColsGrowSize` | Accesses the grow size for the number of physical columns of a table. |
| `NumColsPhysicalSize` | Accesses the number of columns allocated for the table. |
| `NumColumns` | Accesses the number of columns in the table. |
| `NumRows` | Accesses the number of rows in the table. |
| `NumRowsGrowSize` | Accesses the grow size for the number of physical rows of a table. |
| `NumRowsPhysicalSize` | Accesses the number of rows allocated for the physical size of the table. |
| `TableName` | Accesses the table name. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AppendColumn(CellType, String)` | Creates a new column and adds it as the last column of the table. |
| `AppendRow(DataCellCollection, Boolean)` | Appends a row to the end of the table. Set the validate parameter to true if the type of each cel... |
| `Assign(DataTable)` | Assigns a new table to this object. |
| `GetCellAt(Int32, Int32)` | Gets the cell at the specified row and column indexes. |
| `GetColumnAt(Int32)` | Gets the column at the specified column index. |
| `GetColumnIndexAtName(String)` | Gets the index of the column with the specified column name. |
| `GetColumnNameAt(Int32)` | Gets the name of the column at the specified column index. |
| `GetColumnTypeAt(Int32)` | Gets the type of the column at the specified column index. |
| `GetRowAt(Int32)` | Gets the row of data at the specified row index. |
| `InsertColumnAt(Int32, CellType, String)` | Creates a new column and inserts it into the table at the specified column index. |
| `InsertRowAt(Int32, DataCellCollection, Boolean)` | Inserts a row of data into the table immediately before the row at the specified index. |
| `RemoveColumnAt(Int32)` | Removes the specified column from the table. |
| `RemoveRowAt(Int32)` | Removes the specified row from the table. |
| `SetCellAt(Int32, Int32, DataCell)` | Replaces the cell in the table at the specified row and column with the specified cell. |
| `SetRowAt(Int32, DataCellCollection, Boolean)` | Replaces the row at the specified index . Set the validate parameter to true if the type of each ... |

---

### `DataType`
> This .NET class wraps the DataType ObjectARX class.

---

### `DBDictionary`
> This .NET class wraps the AcDbDictionary ObjectARX class.

**Constructors:**

- `DBDictionary()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | Accesses the number of items in the dictionary. |
| `IncludingErased` | Accesses the including erased property value. |
| `MergeStyle` | Accesses the merge style property value. |
| `TreatElementsAsHard` | Accesses whether elements are treated hard or not. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Contains(ObjectId)` | Returns true if the object specified is in the dictionary. |
| `Contains(String)` | Returns true if the object specified is in the dictionary. |
| `CopyTo(DBDictionaryEntry[], Int32)` | Copies objects in array to this object, starting from index. |
| `GetAt(String)` | This function searches the dictionary for an entry with key entryName and, if found, returns its ... |
| `GetEnumerator` | This function returns a new enumerator. |
| `NameAt(ObjectId)` | This function searches the dictionary for an entry with object ID objId and returns the search ke... |
| `Remove(ObjectId)` | This function removes an entry specified by its object ID in objId from the dictionary. |
| `Remove(String)` | This function removes and entry specified by its 'key' from the dictionary. |
| `SetName(String, String)` | This function renames the entry specified by oldName to the new name specified by newName. |

---

### `DBDictionaryEntry`
> This lightweight class represents an entry in a DatabaseServices.DBDictionary object.

**Constructors:**

- `DBDictionaryEntry(String, ObjectId)` — This constructor creates a new object with the provided key and value.

**Properties:**

| Property | Description |
|----------|-------------|
| `Key` | Accesses the Key property value. |
| `Value` | Accesses the Value property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ToString` | Returns an equivalent string representation of this object. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |

---

### `DbDictionaryEnumerator`
> This .NET class wraps the AcDbDictionaryIterator ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Current` | Accesses the current iterated position. |
| `Entry` | Accesses the Entry property value. |
| `Key` | Accesses the Key value for the iterated entry. |
| `Value` | Accesses the value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `MoveNext` | This function attempts to advance the iterator one entry in the dictionary. |
| `Reset` | Resets the iterating position. |

---

### `DbHomeView`
> This .NET class wraps the AcDbHomeView ObjectARX class.

**Constructors:**

- `DbHomeView()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Center` | Accesses the center point of the view. |
| `Eye` | Accesses the eye point of the view. |
| `Height` | Accesses the orthogonal height of the view. |
| `Perspective` | Assesses if the view is perspective. |
| `Up` | Accesses the up direction of the view. |
| `Width` | Accesses the orthogonal width of the view. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if the two objects are equal. |
| `op_Equality(DbHomeView, DbHomeView)` | Returns true if lhvm equals rhvm. |
| `op_Inequality(DbHomeView, DbHomeView)` | Returns true if lhvm does not equal rhvm. |
| `ToggleDefaultSettings` | Fills the members of this class with default settings. |

---

### `DBObjectCollection`
> An interface to a collection of DBObjects.

**Constructors:**

- `DBObjectCollection()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | Returns the number of objects in this collection. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(DBObject)` | Adds the object represented by value to this collection. |
| `Clear` | Removes all objects from the collection. |
| `Contains(DBObject)` | Returns a Boolean indicating whether the collection contains an object that matches value. |
| `CopyTo(DBObject[], Int32)` | Copies objects in array to this collection. |
| `GetEnumerator` | Returns an enumerator object for this collection. |
| `IndexOf(DBObject)` | Returns the zero-based index of the collection item that matches value. |
| `Insert(Int32, DBObject)` | Inserts value at position index in the collection. |
| `Remove(DBObject)` | Removes the object represented by value from this collection. |
| `RemoveAt(Int32)` | Removes the object at index from this collection. |

---

### `DBObjectReference`
> This class contains an object's ID and the DXF group code that represents the object's type.

**Constructors:**

- `DBObjectReference(ObjectId, Int32)` — This constructor sets the ID and kind of object reference.

**Properties:**

| Property | Description |
|----------|-------------|
| `Kind` | Returns the Kind property value. |
| `ObjectId` | Accesses the object ID. |

---

### `DBObjectReferenceCollection`
> This class provides a container for Autodesk.AutoCAD.DatabaseServices.DBObjectReference objects.

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(DBObjectReference)` | Adds the object represented by value to this collection. |
| `Contains(DBObjectReference)` | Returns a Boolean indicating whether the collection contains an object that matches value. |
| `CopyTo(DBObjectReference[], Int32)` | Copies objects in array to this collection. |
| `IndexOf(DBObjectReference)` | Returns the zero-based index of the collection item that matches value. |
| `Insert(Int32, DBObjectReference)` | Inserts value at position index in the collection. |
| `Remove(DBObjectReference)` | Removes the object represented by value from this collection. |

---

### `DBPoint`
> This .NET class wraps the AcDbPoint ObjectARX class.

**Constructors:**

- `DBPoint(Point3d)` — Constructs a point that uses position for its position value.
- `DBPoint()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `EcsRotation` | Accesses the angle (in radians) between the OCS (formerly ECS) X axis for the point (based on the... |
| `Normal` | Accesses unit normal vector for the point in WCS coordinates. |
| `Position` | Accesses the points position value in WCS coordinates. |
| `Thickness` | Accesses the point's thickness value. |

---

### `DBText`
> This .NET class wraps the AcDbText ObjectARX class.

**Constructors:**

- `DBText()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AlignmentPoint` | Accesses the alignment point of the text. |
| `Height` | Accesses the height of the text. |
| `HorizontalMode` | Accesses the horizontal mode of the text. |
| `IsDefaultAlignment` | Returns true if the text is in a default alignment. |
| `IsMirroredInX` | Accesses whether the text is mirrored in the X direction (that is, it appears backward in the hor... |
| `IsMirroredInY` | Accesses whether the text is mirrored in the Y direction (that is, it appears upside down). |
| `Justify` | Accesses the justification point(s) of the text. |
| `Normal` | Accesses the normal vector of the plane containing the text. |
| `Oblique` | Accesses the oblique angle (in radians) of the text. |
| `Position` | Accesses the insertion point of the text in WCS coordinates. |
| `Rotation` | Accesses the rotation angle of the text. |
| `TextString` | Accesses the null-terminated text string used by the Text object. |
| `TextStyleId` | Accesses the objectId of the textStyle currently referenced by the text object. |
| `TextStyleName` | Accesses the name of the text style used. |
| `Thickness` | Accesses the thickness of the text. |
| `VerticalMode` | Accesses the vertical mode of the text. |
| `WidthFactor` | Accesses the width factor (also referred to as the relative X-scale factor) for the text. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AdjustAlignment(Database)` | Normally when a text entity is closed, the text's position and alignment points are adjusted acco... |
| `ConvertFieldToText` | If the text contains fields, this function converts them to text and removes the fields. |
| `CorrectSpelling` | Runs the spell checker on the text to correct any spelling errors. |

---

### `DBVisualStyle`
> This is a .NET wrapper for the AcDbVisualStyle ObjectARX class.

**Constructors:**

- `DBVisualStyle()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Description` | Accesses the description of the visual style. |
| `InternalUseOnly` | Assesses if the visual style is for internal use. |
| `Name` | Accesses the name of the visual style. |
| `Type` | Assesses the visual style type. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(VisualStyle)` | Copies the settings from another object. |
| `CopyTo(VisualStyle)` | Copies the settings to another object. |
| `GetTrait(VisualStyleProperty)` | Gets a property of the visual style. |
| `SetTrait(VisualStyleProperty, Color, VisualStyleOperation)` | Sets a color property of the visual style. |
| `SetTrait(VisualStyleProperty, Double, Double, Double, VisualStyleOperation)` | Sets a color property of the visual style. |
| `SetTrait(VisualStyleProperty, Double, VisualStyleOperation)` | Sets a double property of the visual style. |
| `SetTrait(VisualStyleProperty, Boolean, VisualStyleOperation)` | Sets a boolean property of the visual style. |
| `SetTrait(VisualStyleProperty, Int32, VisualStyleOperation)` | Sets an integer property of the visual style. |
| `SetTrait(VisualStyleProperty, Object, VisualStyleOperation)` | Sets a property of the visual style. |

---

### `DecomposeForSaveReplacementRecord`
> This class encapsulates the three output parameters used by the Object.decomposeForSave() ObjectARX function.

**Constructors:**

- `DecomposeForSaveReplacementRecord(DBObject, Boolean)` — Constructor which sets the replacement as a DBObject, and whether Xdata should be exchanged.

**Properties:**

| Property | Description |
|----------|-------------|
| `ExchangeXData` | Accessesthe exchange xdata property value. |
| `ReplacementId` | Accesses the replacement id property value. |
| `ReplacementObject` | Accesses the replacement object property value. |

---

### `DeepCloneType`
> This .NET class wraps the AcDb::DeepCloneType ObjectARX enum.

---

### `DefaultLightingType`
> This .NET enum wraps the AcGiViewportTraits.DefaultLightingTypeObjectARX enum.

---

### `DetailSymbol`
> The DetailSymbol class represents the detail view symbol entity used by model documentation views in association with a Viewport entity.

**Constructors:**

- `DetailSymbol()` — This .NET method wraps the ObjectARX method.

**Properties:**

| Property | Description |
|----------|-------------|
| `BoundarySize` | Returns the detail symbol's boundary size vector. |
| `BoundaryType` | The type of the detail symbol boundary. |
| `DetailViewScale` | Returns the associated detail view's scale. |
| `Direction` | Returns the detail symbol's direction vector. |
| `DisplayIdentifier` | Returns flag indicating whether the detail symbol's identifier is to be displayed. |
| `Identifier` | The identifier of the detail symbol. |
| `IdentifierPosition` | Returns the detail symbol's identifier position. |
| `ModelEdgeDirection` | Returns the direction of the detail symbol's model edge (full boundary around detail view). |
| `ModelEdgeOrigin` | Returns the origin of the detail symbol's model edge (full boundary around detail view). |
| `ModelEdgeType` | The type of the detail symbol Model Edge. |
| `Origin` | Returns the detail symbol's origin. |
| `OwningViewScale` | Returns the parent view's scale. |
| `Scale` | The scale of the detail symbol entity. |
| `SymbolStyleId` | The object ID of the DetailViewStyle object associated with this entity. |

**Methods:**

| Method | Description |
|--------|-------------|
| `IsOverriddenProperty(DetailSymbolOverriddenProperty)` | Tests the given flag to see if the property is overridden. |

---

### `DetailSymbolBoundaryType`
> An enum defining the type of the detail symbol boundary.

---

### `DetailSymbolOverriddenProperty`
> An enum to indicate which property of the style is overridden.

---

### `DetailViewIdentifierPlacement`
> The type of detail view identifier placement.

---

### `DetailViewModelEdge`
> The type of the detail view model edge.

---

### `DetailViewStyle`
> The wrapper class for the AcDbDetailViewStyle class.

**Constructors:**

- `DetailViewStyle()` — This is DetailViewStyle, a member of class DetailViewStyle.

**Properties:**

| Property | Description |
|----------|-------------|
| `ArrowSymbolColor` | The color for the detail view symbol arrowhead. |
| `ArrowSymbolId` | The objectId of the block table record used to represent the detail view symbol arrowhead. |
| `ArrowSymbolSize` | The size for the detail view symbol arrowhead. |
| `BorderLineColor` | The color for the detail view border line. |
| `BorderLineTypeId` | The ObjectId of the linetype for the detail view border line. |
| `BorderLineWeight` | The line weight for the detail view border line. |
| `BoundaryLineColor` | The color for the detail view symbol boundary line. |
| `BoundaryLineTypeId` | The ObjectId of the linetype for the detail view symbol boundary line. |
| `BoundaryLineWeight` | The line weight for the detail view symbol boundary line. |
| `ConnectionLineColor` | The color for the detail view symbol connection line. |
| `ConnectionLineTypeId` | The ObjectId of the linetype for the detail view symbol connection line. |
| `ConnectionLineWeight` | The line weight for the detail view symbol connection line. |
| `Description` | The description of the detail view style. |
| `IdentifierColor` | The color to be used for the identifier detail view symbols. |
| `IdentifierHeight` | The text height to be used by the identifier of detail view symbols. |
| `IdentifierOffset` | The offset of the detail view symbol identifier from the extension line. |
| `IdentifierPlacement` | The identifier placement flags relating to the detail view symbol boundary. |
| `IdentifierStyleId` | The id of the text style table record to be associated to detail symbol identifier. |
| `IsModifiedForRecompute` | Indicates whether the detail view style has been modified and associated detail views and detail ... |
| `ModelEdge` | The type of model edge for the detail view. |
| `Name` | The name of the detail view style. |
| `ShowArrowheads` | Indicates whether the detail symbol should display the detail view symbol arrowhead. |
| `ShowViewLabel` | Indicates whether the section view should display the detail view label text. |
| `ViewLabelAlignment` | The type of alignment for the detail view label text. |
| `ViewLabelAttachment` | The type of attachment for the detail view label text. |
| `ViewLabelOffset` | The offset distance for the detail view label text. |
| `ViewLabelPattern` | The pattern for the detail view label text. |
| `ViewLabelTextColor` | The color for detail view label text. |
| `ViewLabelTextHeight` | The height for the detail view label text. |
| `ViewLabelTextStyleId` | The id of the text style table record to be associated to the detail view label text. |

**Methods:**

| Method | Description |
|--------|-------------|
| `DefaultViewName(Int32)` | Returns the default detail view name based on the given index. |
| `GetViewLabelPattern(Field)` | This method gets the pattern for view label. |
| `PostViewStyleToDb(Database, String)` | Add this view style object to the given database using the given name. |
| `SetDatabaseDefaults(Database)` | Sets this object's properties to the default values of given database. |
| `SetViewLabelPattern(String, Field)` | Sets the pattern for view label. |
| `ValidateViewName(String)` | Validates the given name as a detail view name. |

---

### `DgnDefinition`
> This .NET class wraps the AcDbDgnDefinition ObjectARX class.

**Constructors:**

- `DgnDefinition()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `SetShowRasterRef` | Sets a boolean indicating whether raster images should be displayed in referenced DGN files. |
| `ShowRasterRef` | Gets a boolean indicating whether raster images should be displayed in referenced (xref) DGN files. |
| `UseMasterUnits` | Assesses whether the underlay uses master units in the DGN file when the DGN file is being transl... |
| `XrefDepth` | Accesses the xref depth value (if any) that the underlay uses. |

---

### `DgnReference`
> This .NET class wraps the AcDbDgnReference ObjectARX class.

**Constructors:**

- `DgnReference()` — Default constructor.

---

### `DgnUnderlayItem`
> This .NET class wraps the AcDbDgnUnderlayItem ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `SetShowRasterRef` | Sets a boolean indicating whether raster images should be displayed in referenced DGN files. |
| `ShowRasterRef` | Gets a boolean indicating whether raster images should be displayed in referenced (xref) DGN files. |
| `UseMasterUnits` | Assesses whether the underlay uses master units in the DGN file when the DGN file is being transl... |

---

### `DiametricDimension`
> This .NET class wraps the AcDbDiametricDimension ObjectARX class.

**Constructors:**

- `DiametricDimension()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ChordPoint` | Accesses the point (in WCS coordinates) where the dimension line intersects the curve being dimen... |
| `FarChordPoint` | Accesses the far chord point (in WCS coordinates) of the curve being dimensioned. |
| `LeaderLength` | Accesses the leader length. |

---

### `DictionaryWithDefaultDictionary`
> This .NET class wraps the AcDbDictionaryWithDefault ObjectARX class.

**Constructors:**

- `DictionaryWithDefaultDictionary()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `DefaultId` | Accesses the object ID that is the default entry for the dictionary. |
| `ObjectBirthVersion` | Accesses the DwgVersion and MaintenanceReleaseVersion in effect when the DictionaryWithDefault ob... |

---

### `DimArrowFlag`
> This .NET class wraps the AcDb::DimArrowFlags ObjectARX enum.

---

### `DimensionCenterMarkType`
> Describes the type of dimension center mark.

---

### `DimensionStyleOverrule`
> This .NET class wraps ObjectARX class AcDbDimensionStyleOverrule.

**Methods:**

| Method | Description |
|--------|-------------|
| `DimensionStyle(Dimension)` | This .NET method wraps the ObjectARX AcDbDimensionStyleOverrule::dimensionStyle Method. |
| `GetDimstyleData(Dimension, DimStyleTableRecord)` | This .NET method wraps the ObjectARX AcDbDimensionStyleOverrule::getDimstyleData Method. |
| `SetCustomFilter` | Enables the use of the IsApplicable method in determining whether an overrule applies. |
| `SetDimensionStyle(Dimension, ObjectId)` | This .NET method wraps the ObjectARX AcDbDimensionStyleOverrule::setDimensionStyle Method. |
| `SetDimstyleData(Dimension, ObjectId)` | This .NET method wraps the ObjectARX method AcDbDimensionStyleOverrule::setDimstyleData Method. |
| `SetDimstyleData(Dimension, DimStyleTableRecord)` | This .NET method wraps the ObjectARX AcDbDimensionStyleOverrule::setDimstyleData Method. |
| `SetExtensionDictionaryEntryFilter(String)` | Enables the use of extension dictionary lookups to determine whether overrules apply. |
| `SetIdFilter(ObjectId[])` | Enables the use of id lookups to determine whether overrules apply. |
| `SetNoFilter` | Disables all of the filter methods (SetCustomFilter, SetExtensionDictionaryEntryFilter, SetIdFilt... |
| `SetXDataFilter(String)` | Enables the use of xdata in determining whether overrules apply. |

---

### `DimStyleTable`
> This .NET class wraps the AcDbDimStyleTable ObjectARX class.

---

### `DistanceConstraint`
> This class represents a distance constraint node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `DistanceConstraint(Vector3d)` — Constructor.
- `DistanceConstraint()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ConstrainedLineId` | Gets the constrained line id. |
| `Direction` | Gets the fixed direction of this distance constraint. |
| `DirectionType` | Gets the direction type of this distance constraint. |

---

### `DragStatus`
> This .NET class wraps the AcDb::DragStat ObjectARX enum.

---

### `DrawLeaderOrderType`
> This .NET class wraps the AcDbMLeaderStyle::DrawLeaderOrderType ObjectARX enum.

---

### `DrawMLeaderOrderType`
> This .NET class wraps the AcDbMLeaderStyle::DrawMLeaderOrderType ObjectARX class.

---

### `DrawOrderTable`
> This .NET class wraps the AcDbSortentsTable ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `BlockId` | Accesses the object ID for the associated block table record. |

**Methods:**

| Method | Description |
|--------|-------------|
| `FirstEntityIsDrawnBeforeSecond(ObjectId, ObjectId)` | Returns true if first is drawn before second. |
| `GetFullDrawOrder(Byte)` | SYstem Returns an collection of the entity object IDs of the block in the order in which they wou... |
| `GetRelativeDrawOrder(Byte)` | Rearranges the object IDs in the input array into their current relative draw order. |
| `GetSortHandle(ObjectId)` | Given an input object ID, this function returns the Handle that indicates the draw order. |
| `MoveAbove(ObjectIdCollection, ObjectId)` | Places all the entities specified in the input object ID array above the specified target entity. |
| `MoveBelow(ObjectIdCollection, ObjectId)` | Places all the entities specified in the input object ID array below the specified target entity. |
| `MoveToBottom(ObjectIdCollection)` | Places all the entities specified in the input object ID array at the beginning of the draw order. |
| `MoveToTop(ObjectIdCollection)` | Places all the entities specified in the input object ID array at the ending of the draw order. |
| `SetRelativeDrawOrder(ObjectIdCollection)` | Takes the object IDs in the input collection and moves them in their current associated draw orde... |
| `SwapOrder(ObjectId, ObjectId)` | Swaps the draw order positions of the entities. |

---

### `DuplicateRecordCloning`
> This .NET class wraps the DuplicateRecordCloning ObjectARX enum.

---

### `DwfDefinition`
> This .NET class wraps the AcDbDwfDefinition ObjectARX class.

**Constructors:**

- `DwfDefinition()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `isDWFx` | Assesses if this is a DWFx file. |

---

### `DwfReference`
> This .NET class wraps the AcDbDwfReference ObjectARX class.

**Constructors:**

- `DwfReference()` — Default constructor.

---

### `DwgVersion`
> This .NET class wraps the AcDb::AcDbDwgVersion ObjectARX enum.

---

### `DxfCode`
> This .NET class wraps the AcDb::DxfCode ObjectARX enum.

---

### `DxfFiler`
> This .NET class wraps the AcDbDxfFiler ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `AtEmbeddedObjectStart` | True if the filer is currently pointing to an item with a DxfCode.EmbeddedObjectStart. |
| `AtEndOfFile` | True if the filer is either at a subclass data marker in the object (that is, next item to read h... |
| `AtEndOfObject` | True if the end of the object has been reached. |
| `AtExtendedData` | True if the filer is currently pointing to an item with an DxfCode.XDataStart or .RegAppName. |
| `Database` | Accesses the working database being read or written by this filer. |
| `DwgVersion` | Accesses the drawing file version, such as Release 13 or Release 14. |
| `Elevation` | Accesses the elevation of the object. |
| `ErrorMessage` | Accesses the error string message the filer is currently set to display if an error occurs. |
| `ExtendedMinorVersion` | This is ExtendedMinorVersion, a member of class DxfFiler. |
| `FilerType` | Accesses what the filer is, or should be, used for. |
| `IncludesDefaultValues` | Assesses if the filer is being used for a purpose where default values (that is, color BYLAYER, n... |
| `IsModifyingExistingObject` | Assesses if the DxfFiler is being used for an entmod operation. |
| `Precision` | Accesses the precision. |
| `Thickness` | Accesses the thickness. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AtSubclassData(String)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `FilerStatus` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `HaltAtClassBoundaries(Boolean)` | The implementation of this function should follow that of the ObjectARX internal filers. If value... |
| `PushBackItem` | The implementation of this function should follow that of the ObjectARX internal filers: Resets t... |
| `ReadResultBuffer` | This method is the only actual "read" input function provided to read data. |
| `ResetFilerStatus` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `RewindFiler` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteBool(DxfCode, Boolean)` | The implementation of this function should follow that of the ObjectARX internal filers. It shoul... |
| `WriteBoolean(DxfCode, Boolean)` | The implementation of this function should follow that of the ObjectARX internal filers. It shoul... |
| `WriteByte(DxfCode, Byte)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteBytes(DxfCode, Byte[])` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteDouble(DxfCode, Double, Int32)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteEmbeddedObjectStart` | The implementation of this function should follow the implementation used by ObjectARX internal f... |
| `WriteHandle(DxfCode, Handle)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteInt16(DxfCode, Int16)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteInt32(DxfCode, Int32)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteInt64(DxfCode, Int64)` | This .Net method wraps the ObjectARX method AcDbDxfFiler::writeInt64. |
| `WriteObjectId(DxfCode, ObjectId)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WritePoint2d(DxfCode, Point2d, Int32)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WritePoint3d(DxfCode, Point3d, Int32)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteResultBuffer(ResultBuffer)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteScale3d(DxfCode, Scale3d, Int32)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteString(DxfCode, String)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteUInt16(DxfCode, UInt16)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteUInt32(DxfCode, UInt32)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteUInt64(DxfCode, UInt64)` | This .NET method wraps ObjectARX method AcDbDxfFiler::writeUInt64. |
| `WriteVector2d(DxfCode, Vector2d, Int32)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteVector3d(DxfCode, Vector3d, Int32)` | The implementation of this function should follow that of the ObjectARX internal filers. |
| `WriteXDataStart` | If the filer is filing to AutoLISP or ADSRX, then this function writes out the DxfCode.XDataStart... |

---

### `DynamicBlockReferenceProperty`
> This .NET class wraps the AcDbDynBlockReferenceProperty ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `BlockId` | Accesses the ObjectId of the dynamic block reference containing the property represented by the D... |
| `Description` | Accesses the property description. |
| `PropertyName` | Accesses the name of the property. |
| `PropertyTypeCode` | Accesses the property type. |
| `ReadOnly` | Assesses whether the property is read only. |
| `Show` | Accesses. |
| `UnitsType` | Accesses the format type of the property. |
| `Value` | Accesses the current value of the property on the block. |
| `VisibleInCurrentVisibilityState` | Indicates whether the property is visible in the current visibility state. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetAllowedValues` | Returns the allowed values for the property. |

---

### `DynamicBlockReferencePropertyCollection`
> This class provides a container for Autodesk.AutoCAD.DatabaseServices.DynamicBlockReferenceProperty objects.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | Accesses the number of objects in this collection. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyTo(DynamicBlockReferenceProperty[], Int32)` | Copies objects in array to this collection, starting from index. |
| `GetEnumerator` | Returns an enumerator object for this collection. |

---

### `DynamicBlockReferencePropertyCollectionEnumerator`
> This class enumerates the properties in a DynamicBlockReferencePropertyCollection.

**Properties:**

| Property | Description |
|----------|-------------|
| `Current` | Accesses the current item. |

**Methods:**

| Method | Description |
|--------|-------------|
| `MoveNext` | This method moves the current pointer to the next item, or to the end marker if the current item ... |
| `Reset` | This method resets the current pointer to the first item in the collection. |

---

### `DynamicBlockReferencePropertyUnitsType`
> This .NET class wraps the AcDbDynBlockReferenceProperty::UnitsType ObjectARX enum.

---

### `DynamicDimensionChangedEventArgs`
> This class provides data for the OnDimensionValueChanged function of the Jig class.

**Constructors:**

- `DynamicDimensionChangedEventArgs(Int32, Double)` — This constructor sets the index and value for the new object.

**Properties:**

| Property | Description |
|----------|-------------|
| `Index` | Accesses the index value. |
| `Value` | Accesses the value of the dimension. |

---

### `DynamicDimensionData`
> This .NET class wraps the AcDbDimData ObjectARX class.

**Constructors:**

- `DynamicDimensionData()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ApplicationData` | Accesses application-specific data associated with the object. |
| `Dimension` | Accesses the dynamic dimension object. |
| `Editable` | Assesses if the object is editable. |
| `Focal` | Accesses the current focus dynamic dimension; it returns false if this object is not the current ... |
| `HideIfValueIsZero` | Returns true if the object is always invisible when its value is zero. |
| `Visible` | Returns true if the object is invisible; it returns false it is visible. |

---

### `DynamicDimensionDataCollection`
> This class represents a collection of DynamicDimenionData objects.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | Accesses the number of elements in the count. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(DynamicDimensionData)` | Adds a new DynamicDimensionData object to the collection. |
| `Clear` | Clears the collection. |
| `CopyTo(DynamicDimensionData[], Int32)` | Copies the element in array starting from index into the collection. |
| `GetEnumerator` | Returns an enumerator object for this collection. |
| `RemoveAt(Int32)` | Removes the item at position i from the collection. |

---

### `EdgeRef`
> This wraps the ObjectARX AcDbEdgeRef class.

**Constructors:**

- `EdgeRef(Curve3d)` — This wraps the ObjectARXAcDbEdgeRef::AcDbEdgeRef() method.
- `EdgeRef(Entity)` — This wraps the ObjectARX AcDbEdgeRef::AcDbEdgeRef() method.
- `EdgeRef(FullSubentityPath)` — This wraps the ObjectARX AcDbEdgeRef::AcDbEdgeRef() method.
- `EdgeRef(CompoundObjectId, SubentityId, SubentityId, Curve3d)` — This wraps the ObjectARX AcDbEdgeRef::AcDbEdgeRef() method.
- `EdgeRef(CompoundObjectId, SubentityId, SubentityId)` — This wraps the ObjectARX AcDbEdgeRef::AcDbEdgeRef() method.
- `EdgeRef(CompoundObjectId, SubentityId)` — This wraps the ObjectARX AcDbEdgeRef::AcDbEdgeRef() method.
- `EdgeRef(CompoundObjectId)` — This wraps the ObjectARX AcDbEdgeRef::AcDbEdgeRef() method.
- `EdgeRef()` — This wraps the ObjectARX AcDbEdgeRef::AcDbEdgeRef method.

**Properties:**

| Property | Description |
|----------|-------------|
| `Curve` | This wraps the ObjectARX AcDbEdgeRef::curve() method. |
| `FaceSubentity` | This wraps the ObjectARX AcDbEdgeRef::faceSubentId() and AcDbEdgeRef::setFaceSubentity() methods. |

---

### `Ellipse`
> This .NET class wraps the AcDbEllipse ObjectARX class.

**Constructors:**

- `Ellipse(Point3d, Vector3d, Vector3d, Double, Double, Double)` — Constructor used to create an Ellipse using the values passed in.
- `Ellipse()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Center` | Accesses the center point of the ellipse. |
| `EndAngle` | Accesses the end angle of the ellipse. |
| `EndParam` | Accesses the end parameter of the ellipse. |
| `IsNull` | Assesses if this Ellipse has no gelib object within itself. |
| `MajorAxis` | Accesses the major axis of the ellipse. |
| `MajorRadius` | Returns the major radius of the ellipse. |
| `MinorAxis` | Accesses the major radius of the ellipse. |
| `MinorRadius` | Returns the minor radius of the ellipse. |
| `Normal` | Accesses the vector normal to this ellipse. |
| `RadiusRatio` | Accesses the ratio of the major to minor radius for the ellipse. |
| `StartAngle` | Accesses the first period equivalent of the start angle (in radians) of the ellipse. |
| `StartParam` | Accesses the new start parameter. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetAngleAtParameter(Double)` | Returns the first period equivalent of the angle at the value location on the ellipse. |
| `GetParameterAtAngle(Double)` | Returns the first period parameter value at angle (in radians). |
| `Set(Point3d, Vector3d, Vector3d, Double, Double, Double)` | This function sets the properties of the ellipse to the values specified in the arguments. |

---

### `EndCap`
> This .NET class wraps the AcDb::EndCaps ObjectARX enum.

---

### `EntityAlignmentEventArgs`
> This class provides data for the EntityAlignment event.

**Properties:**

| Property | Description |
|----------|-------------|
| `ClosestPoint` | Accesses the ClosestPoint property value. |
| `Direction` | Accesses the Direction property value. |
| `Entity` | Accesses the Entity property value. |
| `Normal` | Accesses the Normal property value. |
| `PickPoint` | Accesses the PickPoint property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetPickedEntities` | This method returns an array containing the full subentity paths of the picked entities. |

---

### `EqualCurvatureConstraint`
> This class represents a EqualCurvature constraint node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `EqualCurvatureConstraint()` — Default constructor.

---

### `EqualDistanceConstraint`
> This class represents a EqualDistance constraint node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `EqualDistanceConstraint()` — Default constructor.

---

### `EqualHelpParameterConstraint`
> This class represents a EqualHelpParameter constraint node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `EqualHelpParameterConstraint()` — Default constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetEqualHelpParameters(HelpParameter, HelpParameter)` | Returns pointers to the two HelpParameter objects which this constraint is connected to. |

---

### `EqualLengthConstraint`
> This class represents a EqualLength constraint node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `EqualLengthConstraint()` — Default constructor.

---

### `EqualRadiusConstraint`
> This class represents a EqualRadius constraint node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `EqualRadiusConstraint()` — Default constructor.

---

### `ExplicitConstraint`
> This class represents a dimensional constraint node in the owning Assoc2dConstraintGroup.

**Properties:**

| Property | Description |
|----------|-------------|
| `DimDependencyId` | Gets and sets the ObjectId of the dimension dependency object referenced by this dimensional cons... |
| `MeasuredValue` | Gets the value of the dimensional constraint measured from the distances/angles/radii of the cons... |
| `ValueDependencyId` | Gets the ObjectId of the AssocValueDependency object referenced by this dimensional constraint. |

---

### `Extents2d`
> This class encapsulates values of simple 2D extents used in layouts and plot settings.

**Constructors:**

- `Extents2d(Point2d, Point2d)` — This constructor creates a new 2D Extents using Point 2D values.
- `Extents2d(Double, Double, Double, Double)` — This constructor creates a new 2D Extents using Double values.

**Properties:**

| Property | Description |
|----------|-------------|
| `MaxPoint` | Accesses the maximum point. |
| `MinPoint` | Accesses the minimum point. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `IsEqualTo(Extents2d)` | This method compares this Extents2d object to a by calling the IsEqualTol(Extents2d a, Tolerance ... |
| `IsEqualTo(Extents2d, Tolerance)` | This method compares this Extents2d object with a by testing the equivalency of their definition ... |
| `op_Equality(Extents2d, Extents2d)` | Returns true if a is equivalent to b. |
| `op_Inequality(Extents2d, Extents2d)` | Returns true if a is not equivalent to b. |
| `ToString(String, IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |

---

### `Extents3d`
> This .NET class wraps the AcDbExtents ObjectARX class.

**Constructors:**

- `Extents3d(Point3d, Point3d)` — This constructor creates a new 3D Extents using Point 3D values.
- `Extents3d()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `MaxPoint` | Accesses the maximum point. |
| `MinPoint` | Accesses the miniimum point. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddBlockExtents(BlockTableRecord)` | Compute the minimum box that encloses all of the entities in the block pointed to by pointerToBlo... |
| `AddExtents(Extents3d)` | Expand the box defined by this object to also enclose the box defined by source. |
| `AddPoint(Point3d)` | Expand this box to also enclose the point pt. |
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `ExpandBy(Vector3d)` | Expand this box by the amount in the vector. |
| `GetHashCode` | Returns the hash code for this object. |
| `IsEqualTo(Extents3d)` | This method returns a value indicating whether the minimum and maximum points of a are equivalent... |
| `IsEqualTo(Extents3d, Tolerance)` | This method returns a value indicating whether the minimum and maximum points of a are equivalent... |
| `op_Equality(Extents3d, Extents3d)` | Returns true if a is equivalent to b. |
| `op_Inequality(Extents3d, Extents3d)` | Returns true if a is not equivalent to b. |
| `Set(Point3d, Point3d)` | Set MinPoint to min and MaxPoint to max if each of the X, Y, and Z values of min are less than or... |
| `ToString(String, IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |
| `TransformBy(Matrix3d)` | Transform the eight corners of the current box by this matrix and compute the box that encloses t... |

---

### `ExtrudedSurface`
> This class represents an extruded surface entity.

**Constructors:**

- `ExtrudedSurface()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Height` | Accesses the extrusion height. |
| `SweepEntity` | Accesses the sweep entity used to create the extruded surface. |
| `SweepOptions` | Accesses the options used to create this extruded surface. |
| `SweepProfile` | This wraps the ObjectARX AcDbExtrudedSurface::sweepProfile() method. |
| `SweepVec` | Accesses the sweep vector. |
| `TaperAngle` | Accesses the angle of taper in radians. |

---

### `Face`
> This .NET class wraps the AcDbFace ObjectARX class.

**Constructors:**

- `Face(Point3d, Point3d, Point3d, Boolean, Boolean, Boolean, Boolean)` — This constructor initializes the Face to use the points pointer1 through pointer3 as the four corner points of the face with pointer2 being used for both the third and fourth corner points.
- `Face()` — Default constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetVertexAt(Int16)` | This function uses the value argument to return the WCS value of the vertex. |
| `IsEdgeVisibleAt(Int16)` | Returns true if the edge of the vertex specified is visible. |
| `MakeEdgeInvisibleAt(Int16)` | This function sets the edge that starts at the vertex specified by vertexIndex to be invisible. |
| `MakeEdgeVisibleAt(Int16)` | This function sets the edge that starts at the vertex specified by vertexIndex to be visible. |
| `SetVertexAt(Int16, Point3d)` | This function sets the vertex specified by vertexIndex to use the position value vertexPosition, ... |

---

### `FaceRecord`
> This .NET class wraps the AcDbFaceRecord ObjectARX class.

**Constructors:**

- `FaceRecord(Int16, Int16, Int16, Int16)` — This constructor initializes the FaceRecord to use the mesh vertices specified by the indices vertex0 through vertex3 as the four corner points of the face.
- `FaceRecord()` — Default constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetVertexAt(Int16)` | This function returns the index number PolyFaceMesh vertex used as the faceIndex corner of the face. |
| `IsEdgeVisibleAt(Int16)` | This function uses the visible argument to return the visibility value for the edge that starts w... |
| `MakeEdgeInvisibleAt(Int16)` | This function sets the edge that starts at the corner specified by faceIndex to be invisible. |
| `MakeEdgeVisibleAt(Int16)` | This function sets the edge that starts at the corner specified by faceIndex to be visible. |
| `SetVertexAt(Int16, Int16)` | This function sets the FaceRecord so that the PolyFaceMesh vertex list index number vertexIndex i... |

---

### `FaceRef`
> This wraps the ObjectARX AcDbFaceRef class.

**Constructors:**

- `FaceRef(CompoundObjectId, SubentityId)` — This wraps the ObjectARXAcDbFaceRef::AcDbFaceRef(const AcDbCompoundObjectId&amp;, const AcDbSubentId&amp;, const AcGeCurve3d*) method.
- `FaceRef(CompoundObjectId)` — This wraps the ObjectARXAcDbFaceRef::AcDbFaceRef(const AcDbCompoundObjectId&amp;, const AcDbSubentId&amp;, const AcGeCurve3d*) method.
- `FaceRef()` — This wraps the ObjectARX AcDbFaceRef::AcDbFaceRef() method.

---

### `FeatureControlFrame`
> This .NET class wraps the AcDbFcf ObjectARX class.

**Constructors:**

- `FeatureControlFrame(String, Point3d, Vector3d, Vector3d)` — Constructor which sets values for various properties.
- `FeatureControlFrame()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Dimclrd` | Accesses the current DIMCLRD value for the feature control frame. |
| `Dimclrt` | Accesses the current DIMCLRT value for the feature control frame. |
| `DimensionStyle` | Accesses the objectId of the object's DimensionStyle. |
| `DimensionStyleName` | Accesses the associated dimension style name. |
| `Dimgap` | Accesses the current DIMGAP value for the feature control frame. |
| `Dimscale` | Accesses the current DIMSCALE value for the feature control frame. |
| `Dimtxsty` | Accesses the objectId of the textStyle specified by the current DIMTXSTY value of the feature con... |
| `Dimtxt` | Accesses the current DIMTXT value for the feature control frame. |
| `Direction` | Accesses the X-direction vector (in WCS) for the object. |
| `Location` | Accesses the insertion point (in WCS) of the Fcf object. |
| `Normal` | Accesses the unit normal vector (in WCS) of the plane containing the Fcf object. |
| `Text` | Accesses the text to be the text string used by the Fcf. |
| `TextStyleId` | Accesses the text style ID. |
| `TextStyleName` | Accesses the text style name. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetBoundingPoints` | Returns all the consecutive distinct corner points of the Fcf object. |
| `GetBoundingPolyline` | Returns a Point3dCollection as follows: ptArray[0] == top left corner of Fcf ptArray[1] == top ri... |
| `GetDimstyleData` | Copies and returns the DimStyle information from the DimensionStyleTableRecord referenced by this... |
| `SetDimstyleData(DimStyleTableRecord)` | Sets a new dimension variable as determined by style. |
| `SetOrientation(Vector3d, Vector3d)` | Sets norm to be the Fcf plane normal and dir to be the X-direction for the Fcf. |

---

### `Field`
> This .NET class wraps the AcDbField ObjectARX class.

**Constructors:**

- `Field(String, Boolean)` — Constructor that sets the field code.
- `Field(String)` — Constructor that sets the field code.
- `Field()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `DataType` | Accesses the data type of the field evaluation result. |
| `EvaluationOption` | Accesses the evaluation option explicitly set in the field. |
| `EvaluationStatus` | Accesses the evaluation status set by the evaluator. |
| `EvaluatorId` | Accesses the ID of the evaluator used by the field for evaluation. |
| `FilingOption` | Accesses the filing option set in the field. |
| `Format` | Accesses the output format set in the field. |
| `HyperLink` | Accesses the hyperlink associated with the field. |
| `IsTextField` | Assesses true if this field is a text field, which is text with embedded fields. |
| `State` | Accesses the field state, which can be one or more of the FieldState values. |
| `Value` | Accesses the field evaluation result in its original data type. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ConvertToTextField` | Converts the field to a text field. |
| `Evaluate` | This method evaluates the field. |
| `Evaluate(Int32, Database)` | This method evaluates the field. |
| `FindField(String, Int32, Int32, Int32)` | This function can be used to extract the embedded fields in text. |
| `GetChildren` | Gets the child field. |
| `GetChildrenIds` | This .NET method wraps the ObjectARX method. |
| `GetData(String)` | Gets data from the field object using a key. |
| `GetFieldCode(FieldCodeFlags)` | This function can be used to get a field code in various forms. |
| `GetFieldCode` | This function can be used to get a field code in various forms. |
| `GetFieldCodeWithChildren(FieldCodeFlags)` | This function can be used to get a field code in various forms. |
| `GetFieldCodeWithChildren` | This function can be used to get a field code in various forms. |
| `GetStringValue` | Returns the string. |
| `SetData(String, Object, Boolean)` | Sets data in the field object using a key. The data will be copied and stored in the field object... |
| `SetData(String, Object)` | Sets data in the field object using a key. |
| `SetFieldCode(String)` | Sets the field code. |
| `SetFieldCodeWithChildren(FieldCodeFlags, FieldCodeWithChildren)` | Sets the field code. |
| `SetFieldCodeWithChildren(FieldCodeWithChildren)` | Sets the field code. |

---

### `FieldCodeFlags`
> This .NET class wraps the AcDbField::FieldCodeFlag ObjectARX enum.

---

### `FieldCodeWithChildren`
> This class contains a field code plus its embedded or nested (child) fields.

**Properties:**

| Property | Description |
|----------|-------------|
| `Children` | Accesses the Children property value. |
| `FieldCode` | Accesses the FieldCode property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(Int32, Field)` | Adds the new child field field to the array of children at index i. |
| `Dispose` | This is Dispose, a member of class FieldCodeWithChildren. |

---

### `FieldEvaluationContext`
> This .NET enum wraps the AcDbField::EvalContext ObjectARX enum.

---

### `FieldEvaluationOptions`
> This .NET enum wraps the AcDbField::EvalOption ObjectARX enum.

---

### `FieldEvaluationResult`
> This is class Autodesk.AutoCAD.DatabaseServices.FieldEvaluationResult.

**Properties:**

| Property | Description |
|----------|-------------|
| `Evaluated` | This is Evaluated, a member of class FieldEvaluationResult. |
| `Found` | This is Found, a member of class FieldEvaluationResult. |

---

### `FieldEvaluationStatus`
> This .NET enum wraps the AcDbField::EvalStatus ObjectARX enum.

---

### `FieldEvaluationStatusResult`
> This class is used to return the codes that describe the results of a field evaluation.

**Constructors:**

- `FieldEvaluationStatusResult(FieldEvaluationStatus, Int32, String)` — For internal use only.

**Properties:**

| Property | Description |
|----------|-------------|
| `ErrorCode` | Accesses the ErrorCode property value. |
| `ErrorMessage` | Accesses the ErrorMessage property value. |
| `Status` | Accesses the Status property value. |

---

### `FieldFilingOptions`
> This .NET enum wraps the AcDbField::FilingOption ObjectARX enum.

---

### `FieldState`
> This .NET enum wraps the AcDbField::State ObjectARX enum.

---

### `FileOpenMode`
> This .NET enum wraps the AcDbDatabase::OpenMode ObjectARX enum.

---

### `FilerType`
> This .NET class wraps the FilerType ObjectARX enum.

---

### `FilletTrimMode`
> This wraps the ObjectARX AcDb::FilletTrimMode enum.

---

### `FindFileHint`
> This .NET class wraps the AcDbHostApplicationServices::FindFileHint ObjectARX enum.

---

### `FitData`
> This class encapsulates the data returned by the Spline.getFitData() ObjectARX function.

**Properties:**

| Property | Description |
|----------|-------------|
| `Degree` | Accesses the degree of spline. |
| `EndTangent` | Accesses the end tangent of spline. |
| `FitTolerance` | Accesses the fit tolerance of spline. |
| `StartTangent` | Accesses the start tangent of spline. |
| `TangentsExist` | Assesses whether or not specific tangents exist at the endpoints. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetFitPoints` | Returns the fit points of the spline, in WCS coordinates. |
| `GetHashCode` | Returns the hash code for this object. |
| `IsEqualTo(FitData)` | Compares this object to other and returns true if they are equal. |
| `IsEqualTo(FitData, Tolerance)` | This method tests other against this object for equivalency within the tolerance range specified ... |
| `op_Equality(FitData, FitData)` | Returns true if a is equal to b. |
| `op_Inequality(FitData, FitData)` | Returns true if a is not equal to b. |

---

### `FixedConstraint`
> This class represents a Fixed constraint node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `FixedConstraint()` — Default constructor.

---

### `FlowDirection`
> This .NET class wraps the AcDbMText::FlowDirection ObjectARX class.

---

### `Font`
> This structure represent the font information needed in the text editor.

**Constructors:**

- `Font(String, Boolean)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsTrueType` | Indicates whether the font is true type. |
| `Name` | Gets the name of the font. |

---

### `FormattedTableData`
> This .NET class wraps the AcDbFormattedTableData ObjectARX class.

**Constructors:**

- `FormattedTableData()` — Default constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetAlignment(Int32, Int32)` | Returns the alignment of the first content in radians. |
| `GetBackgroundColor(Int32, Int32)` | Returns the background color of cell, row, or column. |
| `GetContentColor(Int32, Int32)` | Returns the color of the first content in radians. |
| `GetGridColor(Int32, Int32, GridLineType)` | Returns the grid color of cell, row, or column. |
| `GetGridLinetype(Int32, Int32, GridLineType)` | Returns the grid line type of cell, row, or column. |
| `GetGridLineWeight(Int32, Int32, GridLineType)` | Returns the grid line weight of cell, row, or column. |
| `GetGridVisibility(Int32, Int32, GridLineType)` | Returns the grid visibility of cell, row, or column. |
| `GetMargin(Int32, Int32, CellMargins)` | Returns the margin of cell, row, or column. |
| `GetMergeRange(Int32, Int32)` | Returns merge range. |
| `GetOverride(Int32, Int32, GridLineType)` | Returns the override in specified grid line type in cell, row, or column. |
| `GetOverride(Int32, Int32, Int32)` | Returns the override of cell, row, column, or content. |
| `GetRotation(Int32, Int32)` | Returns the rotation angle of the first content in radians. |
| `GetScale(Int32, Int32)` | Returns the scale of the first content in radians. |
| `GetTextHeight(Int32, Int32)` | Returns the text height of the first content in radians. |
| `GetTextStyle(Int32, Int32)` | Returns the text style of the first content in radians. |
| `IsFormatEditable(Int32, Int32)` | This function checks the cell state to determine if a cell format can be modified. |
| `IsMerged(Int32, Int32)` | Returns true if the specified cell is part of a merge range; false if not. |
| `Merge(CellRange)` | Merges the cells in the range. |
| `RemoveAllOverrides(Int32, Int32)` | Removes all the overrides in cell, row, or column. |
| `SetAlignment(Int32, Int32, CellAlignment)` | Sets the alignment of the first content. |
| `SetBackgroundColor(Int32, Int32, Color)` | Sets the background color of cell, row, or column. |
| `SetContentColor(Int32, Int32, Color)` | Sets the color of the first content. |
| `SetGridColor(Int32, Int32, GridLineType, Color)` | Sets the grid color of cell, row, or column. |
| `SetGridLinetype(Int32, Int32, GridLineType, ObjectId)` | Sets the grid line type of cell, row, or column. |
| `SetGridLineWeight(Int32, Int32, GridLineType, LineWeight)` | Sets the grid line weight of cell, row, or column. |
| `SetGridVisibility(Int32, Int32, GridLineType, Visibility)` | Sets the grid visibility of cell, row, or column. |
| `SetMargin(Int32, Int32, CellMargins, Double)` | Sets the margin of cell, row, or column. |
| `SetOverride(Int32, Int32, GridLineType, GridProperties)` | Sets the override in specified grid line type in cell, row, or column. |
| `SetOverride(Int32, Int32, Int32, CellProperties)` | Sets the override in cell, row, column, or content. |
| `SetRotation(Int32, Int32, Double)` | Sets the rotation angle of the first content. |
| `SetScale(Int32, Int32, Double)` | Sets the scale of the first content. |
| `SetTextHeight(Int32, Int32, Double)` | Sets the text height of the first content. |
| `SetTextStyle(Int32, Int32, ObjectId)` | Sets the text style of the first content. |
| `Unmerge(CellRange)` | Unmerges the cells in the range. |

---

### `FrameSetting`
> This .NET class wraps the AcDbRasterVariables::FrameSettings ObjectARX class.

---

### `FullDwgVersion`
> This class encapsulates major and minor DWG versions.

**Constructors:**

- `FullDwgVersion(DwgVersion, MaintenanceReleaseVersion)` — Constructs an object with the given version settings.

**Properties:**

| Property | Description |
|----------|-------------|
| `MajorVersion` | Accesses the major version number. |
| `MinorVersion` | Accesses the minor version number. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `op_Equality(FullDwgVersion, FullDwgVersion)` | Returns true if ver1 is equal to ver2. |
| `op_Inequality(FullDwgVersion, FullDwgVersion)` | Returns true if ver1 is not equal to ver2. |
| `ToString` | Returns an equivalent string representation of this object. |

---

### `FullSubentityPath`
> This .NET class wraps the AcDbFullSubentPath ObjectARX class.

**Constructors:**

- `FullSubentityPath(ObjectId[], SubentityId)` — Initializes the embedded ObjectIdCollection withids and the embedded SubentityId with index.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsNull` | Compares if the object is a null subentity or not. |
| `Null` | Accesses the Null property value. |
| `SubentId` | Accesses the const copy of the embedded SubentityId. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `GetObjectIds` | Returns an array of object IDs for all objects in this subentity path. |
| `op_Equality(FullSubentityPath, FullSubentityPath)` | Returns true if a does not equal b. |
| `op_Inequality(FullSubentityPath, FullSubentityPath)` | Returns true if a does not equal b. |

---

### `G2SmoothConstraint`
> This class represents a G2Smooth composite constraint node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `G2SmoothConstraint()` — Default constructor.

---

### `GeoCoordinateCategory`
> This is class Autodesk.AutoCAD.DatabaseServices.GeoCoordinateCategory.

**Properties:**

| Property | Description |
|----------|-------------|
| `ID` | This is ID, a member of class GeoCoordinateCategory. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CreateAll` | This is CreateAll, a member of class GeoCoordinateCategory. |
| `GetCoordinateAt(Int32)` | This is GetCoordinateAt, a member of class GeoCoordinateCategory. |
| `NumOfCoordinate` | This is NumOfCoordinate, a member of class GeoCoordinateCategory. |

---

### `GeoCoordinateSystem`
> The GeoCoordinate class represents a coordinate reference system (CRS) definition.

**Properties:**

| Property | Description |
|----------|-------------|
| `CartesianExtents` | Gets the Cartesian extent of this CRS's. |
| `Datum` | Gets the datum, if any, referenced by this this CRS. |
| `Description` | Gets the projection method of this CRS. |
| `Ellipsoid` | Gets the related ellipsoid. |
| `EPSGcode` | Get this CRS's EPSG code. |
| `GeodeticExtents` | Get the geodetic extent of this CRS's, the range of longitude and latitude. |
| `GeoUnit` | Gets a factor, that the length units of this CRS instance must be multiplied with to calculate th... |
| `ID` | Get this CRS's identifier string, which is also being referred to as a (coordinate system) code. |
| `Offset` | Gets the projection method parameter offset easting of this CRS. |
| `ProjectionCode` | Gets the unit of the coordinate system axis of this CRS. |
| `Type` | Get this definition's description, if there's any. |
| `Unit` | Gets the unit of the coordinate system axis of this CRS. |
| `UnitScale` | Gets a factor, that the length units of this CRS instance must be multiplied with to calculate th... |
| `WktRepresentation` | This is WktRepresentation, a member of class GeoCoordinateSystem. |
| `XmlRepresentation` | This is XmlRepresentation, a member of class GeoCoordinateSystem. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Create(String)` | Instantiates a new GeoCoordinateSystem object from the current virtual catalog. |
| `CreateAll(GeoCoordinateCategory)` | This is CreateAll, a member of class GeoCoordinateSystem. |
| `CreateAll` | This is CreateAll, a member of class GeoCoordinateSystem. |
| `GetProjectionParamList(Boolean)` | This is GetProjectionParamList, a member of class GeoCoordinateSystem. |

---

### `GeoCoordinateTransformer`
> This is class Autodesk.AutoCAD.DatabaseServices.GeoCoordinateTransformer.

**Properties:**

| Property | Description |
|----------|-------------|
| `SourceCSid` | This is SourceCSid, a member of class GeoCoordinateTransformer. |
| `TargetCSid` | This is TargetCSid, a member of class GeoCoordinateTransformer. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Create(String, String)` | This is Create, a member of class GeoCoordinateTransformer. |
| `TransformPoint(String, String, Point3d)` | This is TransformPoint, a member of class GeoCoordinateTransformer. |
| `TransformPoint(Point3d)` | This is TransformPoint, a member of class GeoCoordinateTransformer. |
| `TransformPoints(String, String, Point3dCollection)` | This is TransformPoints, a member of class GeoCoordinateTransformer. |
| `TransformPoints(Point3dCollection)` | This is TransformPoints, a member of class GeoCoordinateTransformer. |

---

### `GeoCSProjectionCode`
> This is record Autodesk.AutoCAD.DatabaseServices.GeoCSProjectionCode.

---

### `GeoCSType`
> This is record Autodesk.AutoCAD.DatabaseServices.GeoCSType.

---

### `GeoCSUnit`
> This is record Autodesk.AutoCAD.DatabaseServices.GeoCSUnit.

---

### `GeoLocationData`
> This .NET class wraps the AcDbGeoData ObjectARX class.

**Constructors:**

- `GeoLocationData()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `BlockTableRecordId` | Accesses the object Id of model space block table record object. |
| `CoordinateProjectionRadius` | Accesses the coordinate projection radius. |
| `CoordinateSystem` | This is CoordinateSystem, a member of class GeoLocationData. |
| `DesignPoint` | This is DesignPoint, a member of class GeoLocationData. |
| `DoSeaLevelCorrection` | Assesses if sea level correction is enabled. |
| `GeoRSSTag` | Accesses the the geoRSS tag string. |
| `HorizontalUnits` | This is HorizontalUnits, a member of class GeoLocationData. |
| `HorizontalUnitsScale` | This is HorizontalUnitsScale, a member of class GeoLocationData. |
| `NorthDirection` | Accesses the north direction angle in DWG world coordinate system. |
| `NorthDirectionVector` | Accesses the north direction vector. |
| `NumMeshPoints` | Accesses the total number of mesh points. |
| `ReferencePoint` | This is ReferencePoint, a member of class GeoLocationData. |
| `ScaleEstimationMethod` | Accesses the scale estimation method. |
| `ScaleFactor` | Accesses the scale factor. |
| `SeaLevelElevation` | Accesses the sea level elevation. |
| `TypeOfCoordinates` | This is TypeOfCoordinates, a member of class GeoLocationData. |
| `UpDirection` | Accesses the up direction in DWG world coordinate system. |
| `VerticalUnits` | This is VerticalUnits, a member of class GeoLocationData. |
| `VerticalUnitsScale` | This is VerticalUnitsScale, a member of class GeoLocationData. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddMeshPointMap(Int32, Point2d, Point2d)` | This function adds a source point and destination point pair at the specified index. |
| `EraseFromDb` | This function erase this object from the database. |
| `GetMeshPointMap(Int32)` | This function gets the source point and destination point pair at the specified index as a MeshPo... |
| `GetMeshPointMaps` | This function gets a GeoMesh source points collection and a destination points collection as a Me... |
| `PostToDb` | This function posts this object to the extension dictionary of the dimension or MLeader object. |
| `ResetMeshPointMaps` | This function resets the GeoMesh to NULL. |
| `SetMeshPointMaps(Point2dCollection, Point2dCollection)` | This function sets the source points collection and destination points collection for a GeoMesh. |
| `TransformFromLonLatAlt(Point3d)` | This is TransformFromLonLatAlt, a member of class GeoLocationData. |
| `TransformToLonLatAlt(Double, Double, Double)` | This function transforms the dwg point provided into a geo space point. |
| `TransformToLonLatAlt(Point3d)` | This function transforms the dwg point provided into a geo space point. |
| `UpdateTransformationMatrix` | This function updates the transformation matrix. |

---

### `GeomapImage`
> The GeomapImage class represents an embedded raster image which is captured from a portion of LiveMap.

**Constructors:**

- `GeomapImage()` — This is GeomapImage, a member of class GeomapImage.

**Properties:**

| Property | Description |
|----------|-------------|
| `BottomLeftPoint` | The original point in the bottom left corner of the image frame. |
| `Brightness` | The brightness of the map image. |
| `Contrast` | The brightness of the map image. |
| `Fade` | The brightness of the map image. |
| `Height` | Height of the Geomap Image frame. |
| `ImageBottomLeftPoint` | The original point in the bottom left corner of the embeded image. |
| `ImageHeight` | Height of the Geomap embeded image. |
| `ImageWidth` | Width of the Geomap embeded image. |
| `IsOutOfDate` | A flag to indicate whether the image is up to date. |
| `LOD` | Map Level Of Details (Zoom level) at the point of captured. |
| `MapType` | The map type of the map image as an enumerated value. |
| `Resolution` | The resolution of the image as an enumerated value that apply on top of LOD. |
| `Width` | Width of the Geomap Image. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetImageVertices` | This is GetImageVertices, a member of class GeomapImage. |
| `GetVertices` | Gets the 4 corner points of the embeded image. |
| `ImageSize` | The size of the embeded image in pixel. |
| `UpdateMapImage(Boolean)` | Update the embeded image by re-capturing the live map. |

---

### `GeometricalConstraint`
> This class represents a constraint node in the owning Assoc2dConstraintGroup.

**Properties:**

| Property | Description |
|----------|-------------|
| `ConnectedGeometries` | Gets the array of references to ConstrainedGeometry objects which this constraint is connected to. |
| `ConnectedHelpParameters` | Gets the array of references to HelpParameter objects which this constraint is connected to. |
| `IsActive` | Indicates whether the GeometricalConstraint is in DCM dimension system. |
| `IsEnabled` | Indicates whether the constraint is enabled. |
| `IsImplied` | Indicates whether the GeometricalConstraint is implied. |
| `IsInternal` | Indicates whether the constraint is implied or is part of a composite constraint. |
| `OwningCompositeConstraint` | Gets the reference to the owning CompositeConstraint object if this constraint is owned by a comp... |

**Methods:**

| Method | Description |
|--------|-------------|
| `Deactivate` | Leaves the GeometricalConstraint node in the Assoc2dConstraintGroup but removes it from the DCM d... |
| `GetConnectedHelpParameterFor(ConstrainedGeometry)` | Returns reference to HelpParameter which this constraint and the specified constrained geometry b... |
| `Reactivate` | Takes an inactive GeometricalConstraint and adds it to the DCM dimension system. |

---

### `GeometryOverrule`
> This .NET class wraps the ObjectARX class AcDbGeometryOverrule.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetGeomExtents(Entity)` | This .NET method wraps the ObjectARX method AcDbGeometryOverrule::getGeomExtents(). |
| `IntersectWith(Entity, Entity, Intersect, Plane, Point3dCollection, IntPtr, IntPtr)` | This .NET method wraps the ObjectARX method: AcDbGeometryOverrule::intersectWith (AcDbEntity*, Ac... |
| `IntersectWith(Entity, Entity, Intersect, Point3dCollection, IntPtr, IntPtr)` | This .NET method wraps the ObjectARX method: AcDbGeometryOverrule::intersectWith (AcDbEntity*, Ac... |
| `SetCustomFilter` | Enables the use of the IsApplicable method in determining whether an overrule applies. |
| `SetExtensionDictionaryEntryFilter(String)` | Enables the use of an extension dictionary lookup to determine whether overrules apply. |
| `SetIdFilter(ObjectId[])` | Enables the use of id lookups to determine whether overrules apply. |
| `SetNoFilter` | Disables all of the filter methods (SetCustomFilter, SetExtensionDictionaryEntryFilter, SetIdFilt... |
| `SetXDataFilter(String)` | Enables the use of xdata in determining whether overrules apply. |

---

### `GeomRef`
> This wraps the ObjectARX AcDbGeomRef class.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsEmpty` | This wraps the ObjectARX AcDbGeomRef::isEmpty() method. |
| `IsValid` | This wraps the ObjectARX AcDbGeomRef::isValid() method. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Reset` | This wraps the ObjectARX AcDbGeomRef::reset() method. |

---

### `GeoPositionMarker`
> The GeoPositionMarker class represents a Geographical location aware marker object with label.

**Constructors:**

- `GeoPositionMarker(Point3d, Double, Double)` — This is GeoPositionMarker, a member of class GeoPositionMarker.
- `GeoPositionMarker()` — This is GeoPositionMarker, a member of class GeoPositionMarker.

**Properties:**

| Property | Description |
|----------|-------------|
| `EnableFrameText` | Label text frame enabling. |
| `GeoPosition` | The Geographical location of the position marker. |
| `LandingGap` | landing gap of the position marker. |
| `MText` | The position marker MText label. |
| `MTextVisible` | The visibility of the MText label. |
| `Normal` | This is Normal, a member of class GeoPositionMarker. |
| `Notes` | Notes of the position marker. |
| `Position` | The Insertion point of the position marker. |
| `Radius` | Radius of the position marker. |
| `Text` | The position marker text label. |
| `TextAlignmentType` | label text alignment type. |
| `TextStyle` | This is TextStyle, a member of class GeoPositionMarker. |

---

### `GradientBackground`
> This .NET class wraps the AcDbGradientBackground ObjectARX class.

**Constructors:**

- `GradientBackground()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ColorBottom` | Accesses the current color value of the bottom portion of the background. |
| `ColorMiddle` | Accesses the current color value of the middle portion of the background. |
| `ColorTop` | Accesses the current color value of the top portion of the background. |
| `Height` | Accesses the height value representing a percentage of the second color in a three-color gradient. |
| `Horizon` | Accesses the horizon value indicating the percentage of unrotated height. |
| `Rotation` | Accesses the angle at which you can rotate a gradient background. |

---

### `GradientColor`
> This class is a container for the gradient colors used by the Hatch object.

**Constructors:**

- `GradientColor(Color, Single)` — Constructor.

---

### `GradientPatternType`
> This .NET class wraps the AcDbHatch::GradientPatternType ObjectARX enum.

---

### `Graph`
> This .NET class wraps the AcDbGraph ObjectARX class.

**Constructors:**

- `Graph(GraphNode)` — The first node in the graph is considered the root node.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsEmpty` | Assesses if the graph is empty. |
| `NumNodes` | Accesses the number of nodes in the graph. |
| `RootNode` | Accesses the root, or first, node in the graph. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddEdge(GraphNode, GraphNode)` | Adds an edge between two nodes to the graph. |
| `AddNode(GraphNode)` | Adds a new node to the graph. |
| `BreakCycleEdge(GraphNode, GraphNode)` | This method is used to break a cycle at a particular point. |
| `ClearAll(Byte)` | Used to clear the flag bit(s) in all the nodes in the graph. |
| `DelNode(GraphNode)` | Completely removes a node from the graph. |
| `FindCycles(GraphNode)` | Sets up the internal cycle graph in order to find and label all nodes which cause circular refere... |
| `GetOutgoing` | Takes the nodes and returns all of the outgoing nested nodes as a collection. |
| `Node(Int32)` | Returns the node at the index. |
| `Reset` | Deletes all of the nodes and cycle nodes, and resets the graph to being empty. |
| `SetNodeGrowthRate(Int32)` | This method sets the number of nodes that are allocated to the graph at a time. |

---

### `GraphicsMetafileType`
> This .NET class wraps the AcDbProxyEntity::GraphicsMetafileType ObjectARX enum.

---

### `GraphNode`
> This .NET class wraps the AcDbGraphNode ObjectARX class.

**Constructors:**

- `GraphNode()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Data` | Accesses the data associated with this node. |
| `IsCycleNode` | Assesses if this node is part of a cyclical reference. |
| `NextCycleNode` | Accesses the next outgoing cyclical reference. |
| `NumCycleIn` | Accesses the number of incoming cyclical references. |
| `NumCycleOut` | Accesses the number of outgoing cyclical references. |
| `NumIn` | Accesses the number of incoming references to this node. |
| `NumOut` | Accesses the number of outgoing references from this node. |
| `Owner` | Accesses the Graph to which this node is attached. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddRefTo(GraphNode)` | Creates a reference from this node to an outgoing node. |
| `Clear(Byte)` | Clears the flag bit(s) passed in. |
| `CycleIn(Int32)` | When FindCycles() is called, it creates an internal duplicate set of references used to detect an... |
| `CycleOut(Int32)` | When FindCycles() is called, it creates an internal duplicate set of references used to detect an... |
| `DisconnectAll` | Removes all of the references between this node and any In() or Out() nodes, or CycleIn() and Cyc... |
| `In(Int32)` | Returns the incoming reference at int. |
| `IsMarkedAs(Int32)` | Returns true if the flag bit(s) passed in match set flag bit(s) in this node. |
| `MarkAs(Byte)` | Sets the flag bit(s) passed in. |
| `MarkTree(Byte, GraphNodeCollection)` | Marks this node and all nested out() nodes with the flags value supplied. |
| `Out(Int32)` | Returns the outgoing reference. |
| `RemoveRefTo(GraphNode)` | This is the opposite of AddRefTo(). |
| `SetEdgeGrowthRate(Int32, Int32)` | This method sets the number of outgoing and incoming edges that are allocated at a time on a grap... |

---

### `GraphNodeCollection`
> This class contains a collection of graph nodes.

**Constructors:**

- `GraphNodeCollection()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | Accesses the number of items in the collection. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(GraphNode)` | Adds an item to the collection. |
| `Clear` | Removes all objects from the collection. |
| `Contains(GraphNode)` | Returns a value indicating whether the collection contains an object that matches value. |
| `CopyTo(GraphNode[], Int32)` | Copies objects in array to this collection, starting from index. |
| `GetEnumerator` | Returns an enumerator object for this collection. |
| `IndexOf(GraphNode)` | Returns the zero-based index of the collection item that matches value. |
| `Insert(Int32, GraphNode)` | Inserts value at position index in the collection. |
| `Remove(GraphNode)` | Removes the object represented by value from this collection. |
| `RemoveAt(Int32)` | Removes the object whose index in the collection is index. |

---

### `GridLineStyle`
> This .NET class wraps the AcDb::GridLineStyle ObjectARX enum.

---

### `GridLineType`
> This .NET class wraps the AcDb::GridLineType ObjectARX enum.

---

### `GridProperties`
> This .NET class wraps the AcDb::GridProperty ObjectARX enum.

---

### `GridPropertyParameter`
> This .NET class wraps the AcGridProp ObjectARX struct, which stores grid line properties..

---

### `GripData`
> This .NET class wraps the ObjectARX class GripData class.

**Properties:**

| Property | Description |
|----------|-------------|
| `AlternateBasePoint` | This is AlternateBasePoint, a member of class GripData. |
| `DrawAtDragImageGripPoint` | This is DrawAtDragImageGripPoint, a member of class GripData. |
| `ForcedPickOn` | This is ForcedPickOn, a member of class GripData. |
| `GizmosEnabled` | This is GizmosEnabled, a member of class GripData. |
| `GripPoint` | This is GripPoint, a member of class GripData. |
| `HotGripInvokesRightClick` | This is HotGripInvokesRightClick, a member of class GripData. |
| `IsPerViewport` | This is IsPerViewport, a member of class GripData. |
| `ModeKeywordsDisabled` | This is ModeKeywordsDisabled, a member of class GripData. |
| `RubberBandLineDisabled` | This is RubberBandLineDisabled, a member of class GripData. |
| `SkipWhenShared` | This is SkipWhenShared, a member of class GripData. |
| `TriggerGrip` | This is TriggerGrip, a member of class GripData. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetHotGripDimensionData(ObjectId, Double)` | This is GetHotGripDimensionData, a member of class GripData. |
| `GetHoverDimensionData(ObjectId, Double)` | This is GetHoverDimensionData, a member of class GripData. |
| `GetTooltip` | This .NET method wraps the ObjectARX method. |
| `OnRightClick(GripDataCollection, ObjectIdCollection)` | This is OnRightClick, a member of class GripData. |

---

### `GripDataCollection`
> This is class Autodesk.AutoCAD.DatabaseServices.GripDataCollection.

**Constructors:**

- `GripDataCollection()` — This is GripDataCollection, a member of class GripDataCollection.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | This is Count, a member of class GripDataCollection. |
| `IsReadOnly` | This is IsReadOnly, a member of class GripDataCollection. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(GripData)` | This is Add, a member of class GripDataCollection. |
| `Clear` | This is Clear, a member of class GripDataCollection. |
| `Contains(GripData)` | This is Contains, a member of class GripDataCollection. |
| `CopyTo(GripData[], Int32)` | This is CopyTo, a member of class GripDataCollection. |
| `GetEnumerator` | This is GetEnumerator, a member of class GripDataCollection. |
| `Remove(GripData)` | This is Remove, a member of class GripDataCollection. |

---

### `GripMode`
> The type that contains all information to present a single mode.

**Constructors:**

- `GripMode()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Action` | Gets and sets the action type of this mode uses. |
| `CLIDisplayString` | Gets and sets the display string of this mode in various UI elements (including the hover menu an... |
| `CLIKeywordList` | Gets and sets the command line keyword list associated to CLIPromptString. |
| `CLIPromptString` | Gets and sets the command line prompt string when this mode is switched as current. |
| `CommandString` | Gets and sets the command used for this mode if the action type is kCommand. |
| `Cursor` | Gets and sets the type of cursor this mode uses. |
| `DisplayString` | Gets and sets the command line version of the display string for this mode. |
| `ModeId` | Gets and sets the unique identifier among the collection of modes this PE implements. |
| `ToolTip` | Gets and sets the string tool tip of this mode. |

---

### `GripModeCollection`
> The collection that wraps AcArray of AcDbMultiModesGripPE::GripMode.

**Constructors:**

- `GripModeCollection()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | Gets the item count in the collection. |
| `IsReadOnly` | Indicates whether the collection is read-only. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(GripMode)` | Appends a GripMode object to the collection. |
| `Clear` | Empties the collection. |
| `Contains(GripMode)` | Indicates whether a GripMode object is in the collection. |
| `CopyTo(GripMode[], Int32)` | This is CopyTo, a member of class GripModeCollection. |
| `GetEnumerator` | Gets the internal IEnumerator object to enumerate the collection. |
| `Remove(GripMode)` | Removes a GripMode object from the collection. |

---

### `GripOverrule`
> This .NET class wraps the ObjectARX class AcDbGripOverrule.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetGripPoints(Entity, GripDataCollection, Double, Int32, Vector3d, GetGripPointsFlags)` | This .NET method wraps the ObjectARX method: AcDbGripOverrule::getGripPoints (AcDbEntity*, AcDbGr... |
| `GetGripPoints(Entity, Point3dCollection, IntegerCollection, IntegerCollection)` | This .NET method wraps the ObjectARX method: AcDbGripOverrule::getGripPoints (AcDbEntity*, AcGePo... |
| `GetStretchPoints(Entity, Point3dCollection)` | This .NET method wraps the ObjectARX method AcDbGripOverrule::getStretchPoints(). |
| `MoveGripPointsAt(Entity, GripDataCollection, Vector3d, MoveGripPointsFlags)` | This .NET method wraps the ObjectARX method: AcDbGripOverrule::moveGripPointsAt (AcDbEntity*, AcD... |
| `MoveGripPointsAt(Entity, IntegerCollection, Vector3d)` | This .NET method wraps the ObjectARX method: AcDbGripOverrule::moveGripPointsAt (AcDbEntity*, AcD... |
| `MoveStretchPointsAt(Entity, IntegerCollection, Vector3d)` | This .NET method wraps the ObjectARX method AcDbGripOverrule::moveStretchPointsAt(). |
| `OnGripStatusChanged(Entity, GripStatus)` | This .NET method wraps the ObjectARX method AcDbGripOverrule::gripStatus(). |
| `SetCustomFilter` | Enables the use of the IsApplicable method in determining whether an overrule applies. |
| `SetExtensionDictionaryEntryFilter(String)` | Enables the use of extension dictionary lookups to determine whether overrules apply. |
| `SetIdFilter(ObjectId[])` | Enables the use of id lookups to determine whether overrules apply. |
| `SetNoFilter` | Disables all of the filter methods (SetCustomFilter, SetExtensionDictionaryEntryFilter, SetIdFilt... |
| `SetXDataFilter(String)` | Enables the use of xdata in determining whether overrules apply. |

---

### `GripStatus`
> This .NET class wraps the AcDb::GripStat ObjectARX enum.

---

### `GroundPlaneBackground`
> This .NET class wraps the AcDbGroundPlaneBackground ObjectARX class.

**Constructors:**

- `GroundPlaneBackground()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ColorGroundPlaneFar` | Accesses the far ground plane color. |
| `ColorGroundPlaneNear` | Accesses the near ground plane color. |
| `ColorSkyHorizon` | Returns the color of the sky at the horizon. |
| `ColorSkyZenith` | Accesses the color at the sky zenith. |
| `ColorUndergroundAzimuth` | Accesses the underground azimuth color. |
| `ColorUndergroundHorizon` | Accesses the underground horizon color. |

---

### `Group`
> This .NET class wraps the AcDbGroup ObjectARX class.

**Constructors:**

- `Group(String, Boolean)` — Initializes the group object to use a copy of the description string as the description.
- `Group()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Description` | Accesses the group description string. |
| `IsAnonymous` | Assesses true if the group is an anonymous group. |
| `IsNotAccessible` | Assesses true if the group is marked as inaccessible. |
| `Name` | Accesses the name string for the group. |
| `NumEntities` | Accesses the number of entities in the group. |
| `Selectable` | Assesses true if the entire group is selected and manipulated as one unit. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Append(ObjectIdCollection)` | Appends the objects whose objectIds are in the ids collection to the group. |
| `Append(ObjectId)` | Appends the object identified by id to the group. |
| `Clear` | Resets or clears the contents of a group. |
| `GetAllEntityIds` | Returns an array with the objectIds of the entities in the group. |
| `GetIndex(ObjectId)` | Returns the index of the object identified by id. |
| `Has(Entity)` | Returns true if entity is present in the group or false if entity is not part of the group. |
| `InsertAt(Int32, ObjectIdCollection)` | Inserts the objects whose objectIds are in the ids collection into the group just after the entry... |
| `InsertAt(Int32, ObjectId)` | Inserts the object specified by id into the group just after the entry at the index. |
| `Prepend(ObjectIdCollection)` | Prepends the objects whose objectIds are in the ids collection to the group. |
| `Prepend(ObjectId)` | Prepends the object identified by id to the group. |
| `Remove(ObjectIdCollection)` | Removes from the group, all objects whose object IDs are in the ids collection. |
| `Remove(ObjectId)` | Removes from the group, the object whose object ID is id. |
| `RemoveAt(Int32, ObjectIdCollection)` | Removes, from the group, the objects whose object IDs are in the ids collection. |
| `RemoveAt(Int32)` | Removes from the group, the object at the index index. |
| `Replace(ObjectId, ObjectId)` | Replaces the oldId entity with the newId entity in the group. |
| `Reverse` | Reverses the indices of all the objects in the group. |
| `SetAnonymous` | Sets the group to be anonymous. |
| `SetColor(Color)` | All the entities in the group will be set to the color specified by color. |
| `SetColorIndex(Int32)` | All the entities in the group will be set to the color specified by color. |
| `SetHighlight(Boolean)` | If newVal == true, then all entities in the group will be highlighted. If newVal == false, then a... |
| `SetLayer(ObjectId)` | Sets all entities in the group to use the LayerTableRecord with objectId value. |
| `SetLayer(String)` | Sets the LayerTableRecord with name value to be the layer for all entities in the group. |
| `SetLinetype(ObjectId)` | Sets the LinetypeTableRecord with objectId value to be the line type for all entities in the group. |
| `SetLinetype(String)` | Sets the LinetypeTableRecord with name value to be the line type for all entities in the group. |
| `SetLinetypeScale(Double)` | Sets the line type scale to value for all entities in the group. |
| `SetVisibility(Boolean)` | Sets the visibility to value for all entities in the group. |
| `Transfer(Int32, Int32, Int32)` | Starting with the item at index fromIndex and going upwards in index values, this function transf... |

---

### `GsMarkType`
> This .NET class wraps the AcDbMLeader::gsMarkType ObjectARX enum.

---

### `Handle`
> This .NET class wraps the AcDbHandle ObjectARX class.

**Constructors:**

- `Handle(Int64)` — Constructs a handle using the input the 64 bit handle value.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsOne` | Assesses true if the handle value in this object is 1. |
| `Value` | Accesses the value of the handle. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `op_Equality(Handle, Handle)` | Returns true if a is equal to b. |
| `op_Inequality(Handle, Handle)` | Returns true if a is not equal to b. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |

---

### `Hatch`
> This .NET class wraps the Hatch ObjectARX class.

**Constructors:**

- `Hatch()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Area` | Accesses the area of the hatch entity. |
| `Associative` | Accesses true or false depending on whether this hatch entity is associative with its source boun... |
| `BackgroundColor` | Gets and sets the background color information for the hatch entity within an instance of Color. |
| `Elevation` | Accesses the elevation for the hatch entity. |
| `GradientAngle` | Accesses the angle, in radians, at which the current gradient definition is applied. |
| `GradientName` | Accesses the name of the current gradient. |
| `GradientOneColorMode` | Assesses whether the gradient hatch is transitioning from a start to a stop color (two-color) or ... |
| `GradientShift` | Accesses the current interpolation value between the gradient definition's default and shifted va... |
| `GradientType` | Accesses an enumerator specifying the type of the gradient pattern. |
| `HatchObjectType` | Accesses the current state of the gradient object. |
| `HatchStyle` | Accesses the hatch style of the hatch entity. |
| `IsGradient` | Assesses if the Hatch object is a gradient. |
| `IsHatch` | Assesses if the Hatch object is a hatched pattern as opposed to a solid or gradient fill pattern. |
| `IsSolidFill` | Assesses if the hatch object is configured for solid fill. |
| `Normal` | Accesses the normal vector of the hatch entity. |
| `NumberOfHatchLines` | Accesses the total number of hatch lines contained in the hatch entity. |
| `NumberOfLoops` | Accesses the total number of boundary loops contained in the hatch entity. |
| `NumberOfPatternDefinitions` | Accesses the total number of pattern definition lines contained in the pattern of the hatch entity. |
| `Origin` | Accesses the origin point for the hatch pattern of this hatch entity. |
| `PatternAngle` | Accesses the pattern angle (in radians) of the hatch entity. |
| `PatternDouble` | Accesses the value of double pattern flag for the hatch entity. |
| `PatternName` | Accesses the pattern name of the hatch entity. |
| `PatternScale` | Accesses the pattern scale of the hatch entity. |
| `PatternSpace` | Accesses the pattern space of the hatch entity. |
| `PatternType` | Accesses an enumerated pattern type of either UserDefined, PreDefined, or CustomDefined for the h... |
| `ShadeTintValue` | Accesses the one-color tint shade (luminance) value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AppendLoop(HatchLoopTypes, Point2dCollection, DoubleCollection)` | It is a wrapper for method AcDbHatch::appendLoop(Adesk::Int32, AcGePoint2dArray&amp;, AcGeDoubleA... |
| `AppendLoop(HatchLoopTypes, Curve2dCollection, IntegerCollection)` | It is a wrapper for method AcDbHatch::appendLoop(Adesk::Int32, AcGeVoidPointerArray&amp;, AcGeInt... |
| `AppendLoop(HatchLoopTypes, ObjectIdCollection)` | Appends a new boundary loop (path or polyline) to the hatch entity. |
| `AppendLoop(HatchLoop)` | Appends a new boundary loop (polyline) to the hatch entity. |
| `EvaluateGradientColorAt(Single)` | Provides a way to evaluate the interpolated color that the current gradient definition and colors... |
| `EvaluateHatch(Boolean)` | Evaluates the hatch lines or solid fill for the hatch entity using the specified hatch pattern. F... |
| `GetAssociatedObjectIds` | Gets all the object IDs of the source boundary geometries associative to the hatch entity. |
| `GetAssociatedObjectIdsAt(Int32)` | Gets the object IDs of the source boundary geometries associative to the selected loop. |
| `GetGradientColors` | Returns the colors and interpolation values describing how the gradient fill definition will be a... |
| `GetHatchLineDataAt(Int32)` | Gets the hatch line data from the hatch entity. |
| `GetHatchLinesData` | Gets the hatch line data from the hatch entity. |
| `GetLoopAt(Int32)` | Gets the loop definition data (polyline) of a selected hatch boundary loop from the hatch entity. |
| `GetPatternDefinitionAt(Int32)` | Gets the pattern definition line data from the hatch entity at the selected pattern line. |
| `InsertLoopAt(Int32, HatchLoopTypes, ObjectIdCollection)` | Inserts a new boundary loop (path or polyline) to the hatch entity. |
| `InsertLoopAt(Int32, HatchLoop)` | Inserts a new boundary loop (path or polyline) to the hatch entity. |
| `LoopTypeAt(Int32)` | Returns the loop type of a selected hatch boundary loop from the hatch entity. |
| `RemoveAssociatedObjectIds` | Removes all the object IDs of the source boundary geometries associative to the hatch entity. |
| `RemoveLoopAt(Int32)` | Removes a loop and its data from the hatch entity. |
| `SetGradient(GradientPatternType, String)` | Provides the mechanism for specifying the shape definition of the gradient fill. |
| `SetGradientColors(GradientColor[])` | Provides the mechanism for defining the colors to be applied to the gradient definition. |
| `SetHatchPattern(HatchPatternType, String)` | Sets both pattern type and pattern name for hatch entity. |

---

### `HatchEdgeType`
> This .NET class wraps the AcDbHatch::HatchEdgeType ObjectARX enum.

---

### `HatchLoop`
> This class encapsulates data for defining a hatch boundary loop.

**Constructors:**

- `HatchLoop(HatchLoopTypes)` — Constructs a new HatchLoop object with a boundary loop (polyline) appended to the hatch entity.

**Properties:**

| Property | Description |
|----------|-------------|
| `Curves` | Accesses the curves in the hatch loop. |
| `IsPolyline` | Assesses true if the hatch loop is a polyline. |
| `LoopType` | Accesses the type of loop. |
| `Polyline` | Accesses the polylines in the hatch loop. |

---

### `HatchLoopTypes`
> This .NET class wraps the AcDbHatch::HatchLoopType ObjectARX enum.

---

### `HatchObjectType`
> This .NET class wraps the AcDbHatch::HatchObjectType ObjectARX enum.

---

### `HatchPatternType`
> This .NET class wraps the AcDbHatch::HatchPatternType ObjectARX class.

---

### `HatchStyle`
> This .NET class wraps the AcDbHatch::HatchStyle ObjectARX enum.

---

### `Helix`
> This .NET class wraps the AcDbHelix ObjectARX class.

**Constructors:**

- `Helix()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AxisVector` | Accesses the vector for the axis of the helix. |
| `BaseRadius` | Accesses the base radius of the helix. |
| `Constrain` | Accesses the constrain property of the helix. |
| `Height` | Accesses the height of the helix. |
| `StartPoint` | Accesses the start point of the helix. |
| `TopRadius` | Accesses the top radius of the helix. |
| `TotalLength` | Accesses the total length of the helix. |
| `TurnHeight` | Accesses the turn height (distance between turns). |
| `Turns` | Accesses the number of turns (revolutions). |
| `TurnSlope` | Accesses the turn slope angle of the helix. |
| `Twist` | Accesses the twist of the helix. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CreateHelix` | Creates the helix geometry based on the values set in prior function calls. |
| `GetAxisPoint` | Returns the start point of the axis for the helix. |
| `SetAxisPoint(Point3d, Boolean)` | Sets the start point of the axis for the helix. |

---

### `HelpParameter`
> This class represents a help parameter node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `HelpParameter()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ConnectedConstraint` | Gets the reference to the GeometricalConstraint which this help parameter is connected to. |
| `ConnectedEqualparamConstraints` | Gets the array of references to EqualHelpParameterConstraint objects which this constraint is con... |
| `ConnectedGeometry` | Gets the reference to the ConstrainedGeometry which this help parameter is connected to. |
| `Value` | Gets the value of this help parameter; the value is always larger than or equal to 0.0. |

---

### `HighlightOverrule`
> This .NET class wraps the ObjectARX class AcDbHighlightOverrule.

**Methods:**

| Method | Description |
|--------|-------------|
| `Highlight(Entity, FullSubentityPath, Boolean)` | This .NET method wraps the ObjectARX method AcDbHighlightOverrule::highlight(). |
| `SetCustomFilter` | Enables the use of the IsApplicable method in determining whether an overrule applies. |
| `SetExtensionDictionaryEntryFilter(String)` | Enables the use of extension dictionary lookups to determine whether overrules apply. |
| `SetIdFilter(ObjectId[])` | Enables the use of id lookups to determine whether overrules apply. |
| `SetNoFilter` | Disables all of the filter methods (SetCustomFilter, SetExtensionDictionaryEntryFilter, SetIdFilt... |
| `SetXDataFilter(String)` | Enables the use of xdata in determining whether overrules apply. |
| `Unhighlight(Entity, FullSubentityPath, Boolean)` | This .NET method wraps the ObjectARX method AcDbHighlightOverrule::unhighlight(). |

---

### `HighlightStateOverrule`
> This wraps the ObjectARX AcDbHighlightStateOverrule class.

**Methods:**

| Method | Description |
|--------|-------------|
| `HighlightState(Entity, FullSubentityPath)` | this wraps the ObjectARX AcDbHighlightStateOverrule::highlightState() method. |
| `PopHighlight(Entity, FullSubentityPath)` | This wraps the ObjectARX AcDbHighlightStateOverrule::popHighlight( AcDbEntity* pSubject, const Ac... |
| `PushHighlight(Entity, FullSubentityPath, HighlightStyle)` | This wraps the ObjectARX AcDbHighlightStateOverrule::pushHighlight() method. |

---

### `HorizontalConstraint`
> This class represents a Horizontal constraint node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `HorizontalConstraint()` — Default constructor.

---

### `HostApplicationServices`
> This .NET class wraps the AcDbHostApplicationServices ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `AllUsersRootFolder` | Returns the full path to the AutoCAD all users folder where the files shared by all users were in... |
| `AlternateFontName` | Accesses the name of the 'alternate' font, that is, the default font to use in the event that any... |
| `ColorBookLocation` | This is ColorBookLocation, a member of class HostApplicationServices. |
| `CompanyName` | Accesses the "About" information for the company. |
| `Current` | Accesses the current HostApplicationServices object being used. |
| `FontMapFileName` | Accesses the name of the fontmap file. |
| `LocalRootFolder` | Accesses the local directory. |
| `MachineRegistryProductRootKey` | Use this function to obtain registry root for storing/retrieving product specific data. |
| `ModelerFlavor` | Accesses the level of geometric modeler support available from the RealDWG host application. |
| `Product` | Accesses the "About" information for the product. |
| `Program` | Accesses the "About" information for the program. |
| `releaseMarketVersion` | This value is primarily used in User Interface. |
| `RoamableRootFolder` | Accesses the local roamable files directory. |
| `UserRegistryProductRootKey` | Use this function to obtain registry root for storing/retrieving product specific user data. |
| `WorkingDatabase` | Accesses the primary database open in whichever document (window) has focus. |

**Methods:**

| Method | Description |
|--------|-------------|
| `FatalError(String)` | The database calls FatalError() when it encounters a fatal error. |
| `FindFile(String, Database, FindFileHint)` | This method is called by the database code when it is trying to locate a file. |
| `GetEnvironmentVariable(String)` | This is GetEnvironmentVariable, a member of class HostApplicationServices. |
| `GetPassword(String, PasswordOptions)` | This function is called internally by host applications such as AutoCAD and other ObjectARX appli... |
| `GetRemoteFile(Uri, Boolean)` | Returns the resource (file) identified by the URL url. The Boolean argument ignoreCache determine... |
| `GetUrl(String)` | Inverse of the isURL method. |
| `IsUrl(String)` | Determines whether the string filePath refers to a valid URL; returns true if it is and false oth... |
| `LoadApplication(String, ApplicationLoadReasons, Boolean, Boolean)` | The default implementation of this method simply calls DynamicLinker.LoadApp(). The arguments are... |
| `NotifyCorruptDrawingFoundOnOpen(ObjectId, ErrorStatus)` | This method is called when an attempt is made to read in a corrupt drawing. |
| `PutRemoteFile(Uri, String)` | Uploads a local resource (file) identified by the pathname localFile to the remote location speci... |
| `UserBreak` | The UserBreak() method is called by the database code to see if the user has entered a CTRL+C break. |

---

### `HyperLink`
> This .NET class wraps the AcDbHyperlink ObjectARX class.

**Constructors:**

- `HyperLink()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Description` | Accesses the hyperlink description (or friendly name). |
| `DisplayString` | Accesses the hyperlink display string. |
| `IsOutermostContainer` | Accesses the hyperlink is associated with the outermost container, and false otherwise. |
| `Name` | Accesses the hyperlink name. |
| `NestedLevel` | Accesses the nesting level of the associated entity. |
| `SubLocation` | Accesses the hyperlink sublocation. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |

---

### `HyperLinkCollection`
> This .NET class wraps the AcDbHyperlinkCollection ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | Accesses the number of objects in the array. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(HyperLink)` | Add an item to the collection. |
| `Clear` | Removes all objects from the collection. |
| `Contains(HyperLink)` | Returns a value indicating whether the collection contains an object that matches value. |
| `CopyTo(HyperLink[], Int32)` | Copies the entire collection to another zero-based array. |
| `GetEnumerator` | Returns an enumerator object for this collection. |
| `IndexOf(HyperLink)` | Returns the 0-based index of the collection item that matches value. |
| `Insert(Int32, HyperLink)` | Inserts value at position index in the collection. |
| `Remove(HyperLink)` | Removes the object represented by value from this collection. |
| `RemoveAt(Int32)` | Removes the object whose index in the collection is index. |

---

### `IBLBackground`
> Image based lighting background.

**Constructors:**

- `IBLBackground()` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `DisplayImage` | Gets whether to display the IBL image as the background. |
| `Enable` | Sets whether IBL is currently active. |
| `IBLImageName` | Gets the image used for IBL. |
| `Rotation` | Gets the rotation value for the IBL image. |
| `SecondaryBackground` | Gets the background to display when DisplayImage is set to false. |

---

### `IdMapping`
> IdMapping is used by the deep clone operation to map ObjectIds between original objects and their clones (using IdPairs).

**Constructors:**

- `IdMapping()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `DeepCloneContext` | Accesses the context of the deepclone operation the IdMapping object is involved in. |
| `DestinationDatabase` | Accesses the database that is the destination for the deep clone operation for which the IdMappin... |
| `DuplicateRecordCloning` | Accesses the value for duplicate record cloning, which determines what happens if symbols or dict... |
| `OriginalDatabase` | Accesses the source database for the deep clone operation. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(IdPair)` | Adds pairToAdd to the IdMapping object's map. |
| `Change(IdPair)` | Searches the IDMapping object's map for the key contained in pairToChange and, if found, replaces... |
| `Contains(ObjectId)` | Searches the IdMapping object's ID map for an IdPair that has a key that matches the key passed. |
| `Delete(ObjectId)` | Searches the IdMapping ID map for an entry that has a key matching key. |
| `GetEnumerator` | Returns an enumerator object for this collection. |
| `Lookup(ObjectId)` | Searches the IdMapping object's ID map for an IdPair that has a key that matches the key passed. |

---

### `IdMappingEventArgs`
> This class provides data for the various events of the database.

**Properties:**

| Property | Description |
|----------|-------------|
| `IdMapping` | Accesses the IdMapping that is associated with this event. |

---

### `IdPair`
> This .NET class wraps the AcDbIdPair ObjectARX class.

**Constructors:**

- `IdPair(ObjectId, ObjectId, Boolean, Boolean, Boolean)` — This constructor allows the creation of an IdPair object with all internal data specified in the arguments passed in.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsCloned` | Assesses if the key object has been cloned. |
| `IsOwnerTranslated` | Assesses if the owner has been translated. |
| `IsPrimary` | Assesses if the key object is part of the primary set of objects being cloned, or if it was "deep... |
| `Key` | Accesses the key (which is the objectId of the original object). |
| `Value` | Accesses the value (which is the objectId of the cloned object). |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `op_Equality(IdPair, IdPair)` | Returns true if a equals b. |
| `op_Inequality(IdPair, IdPair)` | Returns true if a does not equal b. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |

---

### `Image`
> This .NET class wraps the AcDbImage ObjectARX class.

---

### `ImageBackground`
> This .NET class wraps the AcDbImageBackground ObjectARX class.

**Constructors:**

- `ImageBackground()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `FitToScreen` | Accesses the value indicating if image background needs to be fit to the screen or not. |
| `ImageFileName` | Accesses the image file name associated with this background. |
| `MaintainAspectRatio` | Accesses the value indicating the use of aspect ratio of the image file. |
| `Offset` | Accesses the image offset. |
| `Scale` | Accesses the scale values. |
| `UseTiling` | Accesses the image tiling property. |

---

### `ImageDisplayOptions`
> This .NET class wraps the AcDbRasterImage::ImageDisplayOpt ObjectARX enum.

---

### `ImageQuality`
> This .NET class wraps the AcDbRasterVariables::ImageQuality ObjectARX enum.

---

### `ImplicitPointType`
> The type of a constrained implicit point.

---

### `IndexCreation`
> This .NET enum wraps the AcDb::IndexCreation ObjectARX enumeration.

---

### `InterferenceProtocolExtension`
> This .NET class wraps the AcDbInterferencePE ObjectARX class.

**Methods:**

| Method | Description |
|--------|-------------|
| `CreateInterferenceObjects(Entity, Entity, Int32)` | The implementer is expected to create new Entity instance(s), based on interference between the t... |

---

### `Intersect`
> This .NET class wraps the AcDb::Intersect ObjectARX class.

---

### `ItemLocator`
> ItemLocator wraps the ObjectARX class AcDbItemLocator.

**Constructors:**

- `ItemLocator(Int32, Int32, Int32)` — Parameterized constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ItemIndex` | Item position relative to the first item. |
| `LevelIndex` | Item position relative to the first level. |
| `RowIndex` | Item position relative to the first row. |

---

### `ITextEditorSelectable`
> This wraps the ObjectARX ITextEditorSelectable interface.

---

### `JoinStyle`
> This .NET class wraps the AcDb::JoinStyle ObjectARX class.

---

### `LampColorPreset`
> This .NET class wraps the AcDbLight::LampColorPreset ObjectARX enum.

---

### `LampColorType`
> This .NET class wraps the AcDbLight::LampColorType ObjectARX class.

---

### `LayerEvaluation`
> This .NET enum wraps the ObjectARX AcDb::LayerEvaluation enumeration.

---

### `LayerStateManager`
> This .NET class wraps the AcDbLayerStateManager ObjectARX class.

**Constructors:**

- `LayerStateManager(Database)` — Database to be used by the new layer state manager object.

**Properties:**

| Property | Description |
|----------|-------------|
| `LastRestoredLayerState` | Accesses the last layer state which was restored. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CompareLayerStateToDb(String, ObjectId)` | Compares the layer values saved in a layer state to the current layer values in the drawing. |
| `DeleteLayerState(String)` | Deletes the specified layer state. |
| `ExportLayerState(String, String)` | ExportLayerState() reads the passed-in layer state name and exports the corresponding layer state... |
| `GetLayerStateDescription(String)` | Retrieves the description set by SetLayerStateDescription(). |
| `GetLayerStateLayers(String, Boolean)` | Gets an array of the names of all the layers that are saved in a layer state. If bInvert is true,... |
| `GetLayerStateMask(String)` | Gets the mask for the named layer state. |
| `GetLayerStateNames(Boolean, Boolean)` | Gets an array of the names of all the layer states. |
| `HasLayerState(String)` | Checks if the layer state name is present and returns true if so, and false otherwise. |
| `ImportLayerState(String)` | ImportLayerState() reads the passed-in filename (saved by a previous export) and extracts layer s... |
| `ImportLayerStateFromDb(String, Database)` | Imports the layer state name passed in name from the open drawing file pointer passed in database. |
| `LayerStateHasViewportData(String)` | Returns a Boolean indicating whether the given layer state has viewport data associated with it. |
| `LayerStatesDictionaryId(Boolean)` | Returns ObjectId of the layer states extension dictionary (within the layer table extension dicti... |
| `RenameLayerState(String, String)` | Renames the layer state name to be newName. |
| `RestoreLayerState(String, ObjectId, Int32, LayerStateMasks)` | Restores the layer state name and the VPLAYER settings for the viewport specified. |
| `SaveLayerState(String, LayerStateMasks, ObjectId)` | Saves the current state of the layer table to the layer state specified by name. |
| `SetLayerStateDescription(String, String)` | Sets an arbitrary description string on the layer state. |
| `SetLayerStateMask(String, LayerStateMasks)` | Updates the mask used when restoring a layer state. |

**Events:**

| Event | Description |
|-------|-------------|
| `AbortLayerStateDelete` | Event if the layer state delete process is aborted. |
| `AbortLayerStateRename` | Event if the layer state rename process is aborted. |
| `AbortLayerStateRestore` | Event if the layer state restore process is aborted. |
| `LayerStateCompareFailed` | Event if the layer state compare failed. |
| `LayerStateCreated` | Event if the layer state is created. |
| `LayerStateDeleted` | Event if the layer state is deleted. |
| `LayerStateRenamed` | Event if the layer state is renamed. |
| `LayerStateRestored` | Event if the layer state is restored. |
| `LayerStateToBeDeleted` | Event if the layer state is about to be deleted. |
| `LayerStateToBeRenamed` | Event if the layer state is about to be renamed. |
| `LayerStateToBeRestored` | Event if the layer state is about to be restored. |

---

### `LayerStateMasks`
> This .NET class wraps the AcDbLayerStateManager::LayerStateMask ObjectARX class.

---

### `LayerTable`
> This .NET class wraps the AcDbLayerTable ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `HasUnreconciledLayers` | Assesses if the table has unreconciled layers. |
| `IncludingHidden` | Accesses the hidden layers. |
| `SkippingReconciled` | Accesses the skipped reconciled layers. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GenerateUsageData` | Generates usage data for each LayerTableRecord in this layer table. |
| `GetEnumerator` | Returns an enumerator for this collection. |
| `GetUnreconciledLayers` | Retrieves the unreconciled layer. |

---

### `LayerTableRecord`
> This .NET class wraps the AcDbLayerTableRecord ObjectARX class.

**Constructors:**

- `LayerTableRecord()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Color` | Accesses the color value of the layer. |
| `Description` | Accesses the user-defined descriptive text for the layer. |
| `EntityColor` | Accesses the color settings of the layer. |
| `HasOverrides` | Assesses if this layer has any property overrides associated with any viewport in the drawing. |
| `IsFrozen` | Assesses if the layer is frozen. |
| `IsHidden` | Assesses if the layer is frozen. |
| `IsLocked` | Assesses if the layer is frozen. |
| `IsOff` | Assesses if the layer is off. |
| `IsPlottable` | Assesses if the layer is plottable. |
| `IsReconciled` | Assesses if the layer is reconciled. |
| `IsUsed` | Assesses if the layer is used. |
| `LinetypeObjectId` | Accesses the ObjectId referenced by the LinetypeTableRecord. |
| `LineWeight` | Accesses the LineWeight of the layer table record. |
| `MaterialId` | Accesses the id of the associated Material. |
| `PlotStyleName` | Accesses the PlotStyleName of the layer table record. |
| `PlotStyleNameId` | Accesses the objectId of the entry in the PlotStyleName dictionary for the PlotStyleName of the l... |
| `Transparency` | Accesses the transparency value of the layer. |
| `ViewportVisibilityDefault` | Assesses if the layer is frozen by default in new viewports. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetViewportOverrides(ObjectId)` | Retrieves all of the table record's overrides. |
| `HasViewportOverrides(ObjectId)` | Returns true if this layer has one or more property overrides that are associated with the viewpo... |
| `RemoveAllOverrides` | Removes all overrides associated with this layer, for all viewports. |

---

### `LayerViewportProperties`
> Defines further properties of the layer viewports in LayerTableRecord.

**Properties:**

| Property | Description |
|----------|-------------|
| `Color` | Accesses the color of this layer. |
| `IsColorOverridden` | Assesses whether or not the color is overridden for the associated layer and viewport. |
| `IsLinetypeOverridden` | Accesses whether or not the linetype is overridden for the associated layer and viewport. |
| `IsLineWeightOverridden` | Accesses whether or not the line weight is overridden for the associated layer and viewport. |
| `IsPlotStyleOverridden` | Accesses whether or not the plot style is overridden for the associated layer and viewport. |
| `IsTransparencyOverridden` | Indicates whether the transparency is overridden for the associated layer and viewport. |
| `LinetypeObjectId` | Accesses the linetype object id of this layer, in this viewport. |
| `LineWeight` | Accesses the line weight of this layer, in this viewport. |
| `PlotStyleName` | Accesses the plot style name. |
| `PlotStyleNameId` | Accesses the plot style name ID. |
| `Transparency` | Gets and sets the transparency or this layer, in this viewport. |

**Methods:**

| Method | Description |
|--------|-------------|
| `RemoveOverrides` | Removes all overrides associated with this layer and this viewport. |

---

### `Layout`
> This .NET class wraps the AcDbLayout ObjectARX class.

**Constructors:**

- `Layout()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AnnoAllVisible` | Accesses current ANNOALLVISIBLE value for the database See the System Variables section of the Au... |
| `BlockTableRecordId` | Accesses the Layout's associated BlockTableRecord. |
| `Extents` | Accesses the current extents setting of the layout. |
| `LayoutName` | Accesses the user-friendly layout name that is displayed in the tab control. |
| `Limits` | Accesses the current limits set in the layout. |
| `TabOrder` | Accesses the tab order field, which controls the order in which the layouts are displayed in the ... |
| `TabSelected` | Accesses the layout tab is included in the selection set for operations that affect multiple tabs. |
| `Thumbnail` | Accesses the thumbnail argument to point to a newly-allocated buffer that contains this layout's ... |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddToLayoutDictionary(Database, ObjectId)` | This method adds the layout to the specified database's layout dictionary, and specifies the bloc... |
| `GetViewports` | This function returns a collection of ObjectIds of all the Viewports that exist in the Layout's p... |
| `Initialize` | This method will do the behind the scenes work to establish a Paper Space viewport for the layout. |

---

### `LayoutCopiedEventArgs`
> This class provides data for LayoutCopied event of the LayoutManager class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Id` | Accesses the object ID of the layout that is copied. |
| `Name` | Accesses the name of the layout that is copied. |
| `NewId` | Accesses the object ID of the new layout. |
| `NewName` | Accesses the name of the new layout. |

---

### `LayoutEventArgs`
> This class provides data for various events of the LayoutManager class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Id` | Accesses the object ID of the layout that is changing. |
| `Name` | Accesses the name of the layout that is changing. |

---

### `LayoutManager`
> This .NET class wraps the AcDbLayoutManager ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Current` | Accesses the current layout manager. |
| `CurrentLayout` | Accesses the current layout. |
| `LayoutCount` | Accesses the current number of layouts. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CloneLayout(String, String, Int32)` | This function clones the given Layout object and sets the cloned layout to the given layout name ... |
| `CopyLayout(String, String)` | This function makes a copy of an existing Layout object with the given copyName and creates a new... |
| `CreateLayout(String)` | This function creates a new Layout object given a unique layout name. |
| `DeleteLayout(String)` | This function removes the Layout object associated with the given layout name from the current da... |
| `GetLayoutId(String)` | This function returns the Layout object associated with the given input name. |
| `GetNonRectangularViewportIdFromClipId(ObjectId)` | This function returns the ObjectId for the non rectangular viewport ID associated with the given ... |
| `LayoutExists(String)` | This function returns true if the layout named name is found in the database. |
| `RenameLayout(String, String)` | This function renames a Layout object by the given oldName to the new name given by newName. |
| `SetCurrentLayoutId(ObjectId)` | Accesses the current layout. |

**Events:**

| Event | Description |
|-------|-------------|
| `AbortLayoutCopied` | This event is fired when the layout copy is aborted. |
| `AbortLayoutRemoved` | This event is fired when the layout remove is aborted. |
| `AbortLayoutRename` | This event is fired when the layout rename is aborted. |
| `LayoutCopied` | This event is fired when the layout copy ends. |
| `LayoutCreated` | This event is fired when the layout creation ends. |
| `LayoutRemoved` | This event is fired when the layout removal ends. |
| `LayoutRenamed` | This event is fired when the layout rename ends. |
| `LayoutsRefresh` | This is LayoutsRefresh, a member of class LayoutManager. |
| `LayoutsReordered` | This event is fired when the layouts are reordered. |
| `LayoutSwitched` | This event is fired when the layout is switched. |
| `LayoutToBeCopied` | This event is fired when the layout is about to be copied. |
| `LayoutToBeRemoved` | This event is fired when the layout is about to be removed. |
| `LayoutToBeRenamed` | This event is fired when the layout is about to be renamed. |
| `PlotStyleTableChanged` | This event is fired when the plot style table is changed. |

---

### `LayoutRenamedEventArgs`
> This class provides data for LayoutRenamed event of the LayoutManager class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Id` | Accesses the object ID of the layout that is changing. |
| `Name` | Accesses the name of the layout that is changing. |
| `NewName` | Accesses the new name of the layout. |

---

### `Leader`
> This .NET class wraps the AcDbLeader ObjectARX class.

**Constructors:**

- `Leader()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AnnoHeight` | Accesses the annotation height. |
| `Annotation` | Accesses the leader's annotation ID. |
| `AnnotationOffset` | . |
| `AnnoType` | Accesses the leader's annotation type. |
| `AnnoWidth` | Accesses the annotation width. |
| `Dimasz` | Accesses the current DIMASZ value for the leader. |
| `Dimclrd` | Accesses the current DIMCLRD value for the leader. |
| `DimensionStyle` | Accesses the objectId of the DimensionStyle object referenced by the leader. |
| `DimensionStyleName` | Accesses the associated dimension style name. |
| `Dimgap` | Accesses the current DIMGAP value for the leader. |
| `Dimldrblk` | Accesses the object ID of the block reference that is the current DIMLDRBLK value for the leader. |
| `Dimlwd` | Accesses the current DIMLWD value for the leader. |
| `Dimsah` | Accesses the current DIMSAH value for the leader. |
| `Dimscale` | Accesses the current DIMSCALE value for the leader. |
| `Dimtad` | Accesses the current DIMTAD value for the leader. |
| `Dimtxt` | Accesses the current DIMTXT value for the leader. |
| `FirstVertex` | Accesses the leader's start point in WCS coordinates. |
| `HasArrowHead` | Assesses if arrowhead is currently enabled for this leader. |
| `HasHookLine` | Assesses if this leader has a hookline. |
| `IsSplined` | Assesses if this leader is spline-fit. |
| `LastVertex` | Accesses the leader's last vertex in WCS coordinates. |
| `Normal` | Accesses the unit normal that contains the leader. |
| `NumVertices` | Accesses the number of vertices in the leader. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AppendVertex(Point3d)` | Appends vertex to the end of the vertex list for this leader. |
| `EvaluateLeader` | Evaluate the relation of the leader to its associated annotation, and update the leader geometry ... |
| `GetDimstyleData` | Returns the DimStyle information from the DimStyleTableRecord referenced by this object into the ... |
| `RemoveLastVertex` | Removes the last vertex (the vertex at the annotation end) from the vertex list. Note This functi... |
| `SetDimstyleData(DimStyleTableRecord)` | Sets the leader to use the DimensionStyle (and dim overrides associated with it) specified by style. |
| `SetPlane(Plane)` | Sets the plane that will contain the leader object. |
| `SetVertexAt(Int32, Point3d)` | Resets the vertex at index to the point point projected (along the plane normal) onto the plane c... |
| `VertexAt(Int32)` | Returns the Point3d that is the vertex at the location index (0 based) in this leader's vertex ar... |

---

### `LeaderDirectionType`
> This .NET class wraps the AcDbMLeaderStyle::LeaderDirectionType ObjectARX enum.

---

### `LeaderType`
> This .NET class wraps the AcDbMLeaderStyle::LeaderType ObjectARX enum.

---

### `Light`
> This .NET class wraps the AcDbLight ObjectARX class.

**Constructors:**

- `Light()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Attenuation` | Accesses the light attenuation type, use limits, start limits, and end limits. |
| `AttenuationType` | Accesses the type of attenuation, or decay, for this light. |
| `Direction` | Accesses the direction (vector) that the rays of a distant light travel. |
| `EndLimitOffset` | Accesses the end limit parameter of light attenuation. |
| `FalloffAngle` | Accesses the falloff angle of this spot light. |
| `HasTarget` | Assesses if the light display has a target grip. |
| `HotspotAngle` | Accesses the hotspot angle of this spot light. |
| `IlluminanceDistance` | Accesses the illuminance distance of the light. |
| `Intensity` | Accesses the light intensity. |
| `IsOn` | Accesses the Light on/off state. |
| `IsPlottable` | Accesses the plottable state of the light. |
| `LampColorPreset` | Accesses the preset lamp color of the light. |
| `LampColorRGB` | Accesses the RGB value for the light's lamp color. |
| `LampColorTemp` | Accesses the Kelvin color temperature of the light. |
| `LampColorType` | Accesses the lamp color type of the light. |
| `LightColor` | Accesses the emitted color of the light. |
| `LightType` | Accesses the type of the light object. |
| `MapSize` | Accesses the shadow map size. |
| `Name` | Accesses the name of the light object. |
| `PhysicalIntensity` | Accesses the physical intensity of the light. |
| `PhysicalIntensityMethod` | Accesses the physical intensity method of the light. |
| `Position` | Accesses the position of the light source, in the coordinate space of the current context. |
| `Shadow` | Accesses the shadow parameters: shadow type, mapsize, softness, on/off, area-sampled shadow param... |
| `ShadowType` | Accesses the shadow type currently in effect. |
| `Softness` | Accesses the softness shadow parameter. |
| `StartLimitOffset` | Accesses the start limit shadow parameter. |
| `TargetLocation` | Accesses the position of the light target location, in the coordinate space of the current context. |
| `UseLimits` | Controls the use of StartLimitOffset and EndLimitOffset properties. |
| `WebFile` | Accesses the path to the file containing the light's goniometric data (e.g. |
| `WebRotation` | Accesses the rotation offset used to orient the goniometric data relative to the light orientation. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ResultingColor` | Gets the final color of the light. |
| `SetHotspotAndFalloff(Double, Double)` | Sets the hotspot and falloff angles. |

---

### `LightingUnits`
> This .NET enum wraps the ObjectARX AcDb.LightingUnits enum.

---

### `Line`
> This .NET class wraps the AcDbLine ObjectARX class.

**Constructors:**

- `Line(Point3d, Point3d)` — This constructor initializes the line object to use pointer1 as the start point, and pointer2 as the endpoint.
- `Line()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Angle` | Accesses the angle of the line expressed in radians relative to the world coordinate system. |
| `Delta` | Accesses the vector formed by start and end points of the line. |
| `EndPoint` | Accesses the line's endpoint in WCS coordinates. |
| `Length` | Accesses the length of the line. |
| `Normal` | Accesses the line's unit normal vector in WCS coordinates. |
| `StartPoint` | Accesses the line's start point in WCS coordinates. |
| `Thickness` | Accesses the line's thickness value. |

---

### `LineAngularDimension2`
> This .NET class wraps the AcDb2LineAngularDimension ObjectARX class.

**Constructors:**

- `LineAngularDimension2()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ArcPoint` | Accesses the dimension definition point (in WCS coordinates) that is used to determine the locati... |
| `XLine1End` | Accesses the dimension definition point (in WCS coordinates) that is used for the end point of th... |
| `XLine1Start` | Accesses the dimension definition point (in WCS coordinates) that is used for the start point of ... |
| `XLine2End` | Accesses the dimension definition point (in WCS coordinates) that is used for the end point of th... |
| `XLine2Start` | Accesses the dimension definition point (in WCS coordinates) that is used for the start point of ... |

---

### `LineSpacingStyle`
> This .NET class wraps the AcDb::LineSpacingStyle ObjectARX enum.

---

### `LinetypeTable`
> This .NET class wraps the AcDbLinetypeTable ObjectARX class.

---

### `LinetypeTableRecord`
> This .NET class wraps the AcDbLinetypeTableRecord ObjectARX class.

**Constructors:**

- `LinetypeTableRecord()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AsciiDescription` | This function is obsolete and will be eliminated in a future release of ObjectARX. |
| `Comments` | Accesses the string used by the LinetypeTableRecord to describe the linetype in the same simple A... |
| `IsScaledToFit` | Accesses the alignment type for the LinetypeTableRecord. |
| `NumDashes` | Accesses the number of dashes in the LinetypeTableRecord. |
| `PatternLength` | Accesses the length (in AutoCAD drawing units--the pattern will appear this length when the linet... |

**Methods:**

| Method | Description |
|--------|-------------|
| `DashLengthAt(Int32)` | This function returns the length (in AutoCAD drawing units--the dash will appear this length when... |
| `SetDashLengthAt(Int32, Double)` | This function sets value to be the length (in AutoCAD drawing units--the dash will appear this le... |
| `SetShapeIsUcsOrientedAt(Int32, Boolean)` | This function sets the UcsOriented bit (bit 1) for the shape (or text string) at position index i... |
| `SetShapeIsUprightAt(Int32, Boolean)` | Sets the UprightAt bit for the shape (or text string) at position index in the LinetypeTableRecor... |
| `SetShapeNumberAt(Int32, Int32)` | This function sets the index'th dash to embed the shape identified by shapeNumber (the shape's sh... |
| `SetShapeOffsetAt(Int32, Vector2d)` | This function sets the LinetypeTableRecord to use the X and Y coordinates of offset as the X and ... |
| `SetShapeRotationAt(Int32, Double)` | This function sets the rotation angle (in radians) of the shape (or text string) at position inde... |
| `SetShapeScaleAt(Int32, Double)` | This function sets the LinetypeTableRecord to use scale as the scale of the shape at position index. |
| `SetShapeStyleAt(Int32, ObjectId)` | This function sets the LinetypeTableRecord to use value as the ObjectId of the TextStyleTableReco... |
| `SetTextAt(Int32, String)` | This function sets the LinetypeTableRecord to use a copy of the string pointed to by text as the ... |
| `ShapeIsUcsOrientedAt(Int32)` | This function returns true if the shape (or text string) at position index in the LinetypeTableRe... |
| `ShapeIsUprightAt(Int32)` | Gets the value of the UprightAt bit for the shape (or text string) set at position index in the L... |
| `ShapeNumberAt(Int32)` | This function returns the shape number of the shape at position index in the LinetypeTableRecord. |
| `ShapeOffsetAt(Int32)` | This function returns an Vector2d object whose X and Y coordinates represent the X and Y offsets ... |
| `ShapeRotationAt(Int32)` | This function returns of the rotation angle (in radians) of the shape (or text string) at positio... |
| `ShapeScaleAt(Int32)` | This functions return the scale factor of the shape (or text string) at position index in the Lin... |
| `ShapeStyleAt(Int32)` | This function returns the ObjectId of the TextStyleTableRecord of the shape (or textStyle if it's... |
| `TextAt(Int32)` | This function returns with text pointing to the text string at position index in the LinetypeTabl... |

---

### `LineWeight`
> This .NET class wraps the AcDb::LineWeight ObjectARX enumerated type.

---

### `LineWeightConverter`
> This class is used to convert lineweights.

**Methods:**

| Method | Description |
|--------|-------------|
| `CanConvertFrom(ITypeDescriptorContext, Type)` | Returns true if sourceType can be converted to this type. |
| `ConvertFrom(ITypeDescriptorContext, CultureInfo, Object)` | Returns the converted object. |
| `ConvertTo(ITypeDescriptorContext, CultureInfo, Object, Type)` | This method is used to convert a string to a LineWeight value. |

---

### `LinkedData`
> This .NET class wraps the AcDbLinkedData ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsEmpty` | Assesses whether the object has data or not. |
| `Name` | Accesses the name of the data. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Clear` | Deletes the data. |

---

### `LinkedTableData`
> This .NET class wraps the AcDbLinkedTableData ObjectARX class.

**Constructors:**

- `LinkedTableData()` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `NumberOfColumns` | Accesses the number of columns. |
| `NumberOfRows` | Accesses the number of rows. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AppendColumn(Int32)` | Appends one or more columns. |
| `AppendRow(Int32)` | Appends one or more rows. |
| `DataType(Int32, Int32)` | Gets the data type of the first content. |
| `DeleteColumn(Int32, Int32)` | Deletes one or more columns. |
| `DeleteContent(Int32, Int32)` | Deletes all the contents in a cell. |
| `DeleteRow(Int32, Int32)` | Deletes one or more rows. |
| `GetBlockAttributeValue(Int32, Int32, ObjectId)` | Gets the block attribute value if the first content is a block with attributes. |
| `GetBlockTableRecordId(Int32, Int32)` | Returns the id of the block table record if the first content is a block; returns null id if the ... |
| `GetCellState(Int32, Int32)` | Gets the cell state of the first content. |
| `GetColumnName(Int32)` | This function gets the name of the column at the specified column index. |
| `GetContentTypes(Int32, Int32)` | Gets the content type of the first content. |
| `GetCustomData(Int32, Int32, String)` | Gets the custom data value set in cell, row, or column as key-value pairs. |
| `GetDataFormat(Int32, Int32)` | Gets the data format at the specified content index. |
| `GetDataLink(CellRange)` | Gets the datalinks set in the specified range. |
| `GetDataLink` | Returns a collection of all the data links. |
| `GetDataLink(Int32, Int32)` | Gets the id of the data link if the specified cell is linked to a data source using a data link. |
| `GetEnumerator(TableEnumeratorOption)` | Returns an enumerator iterator. |
| `GetEnumerator` | Returns an enumerator object for this collection. |
| `GetFieldId(Int32, Int32)` | Returns the id of the field if the first content is a field; returns null id if there is no field. |
| `GetToolTip(Int32, Int32)` | Gets the tooltip string for cell, row, or column. |
| `GetValue(Int32, Int32, Int32, FormatOption)` | Gets the value of the content at the specified content index. |
| `GetValue(Int32, Int32)` | Gets the value of the first content. |
| `InsertColumn(Int32, Int32)` | Inserts one or more columns at the specified index. |
| `InsertRow(Int32, Int32)` | Inserts one or more rows at the specified index. |
| `IsContentEditable(Int32, Int32)` | Checks if the content of the specified cell can be modified. |
| `IsLinked(Int32, Int32)` | Checks if a cell is linked to a data source. |
| `SetBlockAttributeValue(Int32, Int32, ObjectId, String)` | Sets the block attribute value if the first content is a block with attributes. |
| `SetBlockTableRecordId(Int32, Int32, ObjectId)` | Sets the id of the block table record as the content at the specified content index. |
| `SetCellState(Int32, Int32, CellStates)` | Sets the cell state. |
| `SetColumnName(Int32, String)` | Gets the columns name. |
| `SetCustomData(Int32, Int32, String, Object)` | Sets the custom data value set in cell, row, or column as key-value pairs. |
| `SetDataFormat(Int32, Int32, String)` | Sets the data format of the first content. |
| `SetDataLink(CellRange, ObjectId, Boolean)` | Sets the specified data link in a cell range. The current contents of the cells in the specified ... |
| `SetDataLink(Int32, Int32, ObjectId, Boolean)` | Sets the specified data link in a cell. If the specified cell is top-left cell of an existing lin... |
| `SetFieldId(Int32, Int32, ObjectId)` | Sets the id of the field as the first content. |
| `SetSize(Int32, Int32)` | Resizes the table. |
| `SetToolTip(Int32, Int32, String)` | Sets the tooltip string for cell, row, or column. |
| `SetValue(Int32, Int32, Int32, Object, ParseOption)` | Sets the value of the content at the specified content index Only the following values of ParseOp... |
| `SetValue(Int32, Int32, Object)` | Sets the value of the first content. |
| `UnitType(Int32, Int32)` | Gets the unit type of the first content. |
| `UpdateDataLink(UpdateDirection, UpdateOption)` | Updates all the data links in the table. |
| `UpdateDataLink(Int32, Int32, UpdateDirection, UpdateOption)` | Updates the data link at the specified cell. |

---

### `LoftedSurface`
> This .NET class wraps the AcDbLoftedSurface ObjectARX class.

**Constructors:**

- `LoftedSurface()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Closed` | Indicates whether the lofted surface is closed. |
| `CrossSectionProfiles` | Gets the list of cross section profiles that were used to create the surface. |
| `CrossSections` | Accesses the number of cross sections. |
| `EndCrossSectionContinuity` | Gets and set the continuity at the last cross section. |
| `EndCrossSectionMagnitude` | Gets and sets the magnitude of the surface takeoff vector at the last cross section, magnitude of... |
| `EndGuideCurveContinuity` | Gets the continuity at the last guide. |
| `EndGuideCurveMagnitude` | Gets and sets the magnitude of the surface takeoff vector at the last guide, magnitude of the sur... |
| `GuideCurves` | Accesses the Autodesk.AutoCAD.DatabaseServices.Entity[] guide curves. |
| `GuideProfiles` | Gets the list of guide profiles that were used to create the surface. |
| `LoftOptions` | Gets the loft options used to create this surface. |
| `NumberOfCrossSections` | Gets the number of cross sections for the surface. |
| `NumberOfGuideCurves` | Gets the number of guides for the surface. |
| `PathEntity` | Gets the path curve of the surface, or null if no path profile was used to create the surface. |
| `PathProfile` | Gets the path profile that was used to create the surface, or null if no path was used. |
| `StartCrossSectionContinuity` | Gets the continuity at the first cross section. |
| `StartCrossSectionMagnitude` | Gets the magnitude of the surface takeoff vector at the first cross section, magnitude of the sur... |
| `StartGuideCurveContinuity` | Gets the continuity at the first guide. |
| `StartGuideCurveMagnitude` | Gets the magnitude of the surface takeoff vector at the first guide, magnitude of the surface tak... |
| `SurfaceType` | Gets the type of lofted surface: ordinary loft, blend, or network. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetCrossSectionProfile(Int32)` | Returns the cross section profile at zero-based index. |
| `GetGuideProfile(Int32)` | Returns the guide profile at zero-based index. |

---

### `LoftOptions`
> This .NET class wraps the AcDbLoftOptions ObjectARX class.

**Constructors:**

- `LoftOptions(LoftOptions)` — Copy constructor.
- `LoftOptions()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AlignDirection` | Accesses the value of the AlignDirection option. |
| `ArcLengthParam` | Accesses the arc length parametrization. |
| `Closed` | Accesses the value of the closed option. |
| `DraftEnd` | Accesses the end draft angle in radians. |
| `DraftEndMag` | Accesses the end draft magnitude. |
| `DraftStart` | Accesses the start draft angle in radians. |
| `DraftStartMag` | Accesses the start draft magnitude. |
| `NormalOption` | Accesses the plane normal option. |
| `NoTwist` | Accesses the value of the noTwist option. |
| `Ruled` | Accesses the value of the ruled option. |
| `Simplify` | Accesses the value of the simplify option. |
| `VirtualGuide` | Accesses the state of the virtual guide option. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CheckCrossSectionCurves(Entity[], Boolean)` | Checks whether cross section curves are valid for the lofting operation. This function is called ... |
| `CheckGuideCurves(Entity[], Boolean)` | Checks whether guide curves are valid for lofting operation. This function is called by CreateLof... |
| `CheckLoftCurves(Entity[], Entity[], Entity, Boolean)` | Checks whether cross section curves and guide/path curves are valid for the lofting operation. Th... |
| `CheckPathCurve(Entity, Boolean)` | Checks for valid combinations of options. |
| `Clone` | Returns a copy of this object. |

---

### `LoftOptionsBuilder`
> This is a helper class that is used to populate a DatabaseServices.LoftOptions object from the loft options sysvars.

**Constructors:**

- `LoftOptionsBuilder(LoftOptions)` — This constructor creates an object from an existing LoftOptions object.
- `LoftOptionsBuilder()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AlignDirection` | Accesses the value of the AlignDirection option. |
| `ArcLengthParam` | Accesses the arc length parametrization. |
| `Closed` | Accesses the value of the closed option. |
| `DraftEnd` | Accesses the end draft angle in radians. |
| `DraftEndMag` | Accesses the end draft magnitude. |
| `DraftStart` | Accesses the start draft angle in radians. |
| `DraftStartMag` | Accesses the start draft magnitude. |
| `NormalOption` | Accesses the plane normal option. |
| `NoTwist` | Accesses the value of the noTwist option. |
| `Ruled` | Accesses the value of the ruled option. |
| `Simplify` | Accesses the value of the simplify option. |
| `VirtualGuide` | Accesses the state of the virtual guide option. |

**Methods:**

| Method | Description |
|--------|-------------|
| `SetOptionsFromSysvars` | Set loft options from the current values of system variables. |
| `ToLoftOptions` | Returns a DatabaseServices.LoftOptions object. |

---

### `LoftOptionsCheckCurvesOut`
> This class is a container for the Boolean values output by the LoftOptions.checkLoftCurves() ObjectARX function.

**Constructors:**

- `LoftOptionsCheckCurvesOut()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AllClosed` | Indicates whether all of the cross-section curves are closed. |
| `AllOpen` | Indicates whether all of the cross-section curves are open. |
| `AllPlanar` | Indicates whether all of the cross-section curves are planar. |

---

### `LoftOptionsNormalOption`
> This .NET class wraps the AcDbLoftOptions::NormalOption ObjectARX enum.

---

### `LoftProfile`
> This wraps the ObjectARX AcDbLoftProfile class.

**Constructors:**

- `LoftProfile(LoftProfile)` — This wraps the ObjectARX AcDbLoftProfile::AcDbLoftProfile () method.
- `LoftProfile(Point3d)` — This wraps the ObjectARXAcDbLoftProfile::AcDbLoftProfile () method.
- `LoftProfile(Entity)` — This wraps the ObjectARX AcDbLoftProfile::AcDbLoftProfile () method.
- `LoftProfile(PathRef)` — This wraps the ObjectARX AcDbLoftProfile::AcDbLoftProfile ( const AcDbPathRef&amp; pathRef) method.
- `LoftProfile()` — This wraps the ObjectARX AcDbLoftProfile::AcDbLoftProfile () method.

**Properties:**

| Property | Description |
|----------|-------------|
| `Continuity` | This wraps the ObjectARX AcDbLoftProfile::continuity() and AcDbLoftProfile::setContinuity() methods. |
| `Magnitude` | This wraps the ObjectARX AcDbLoftProfile::magnitude() and AcDbLoftProfile::setMagnitude() methods. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(Profile3d)` | This wraps the ObjectARX AcDbLoftProfile::operator = () method. |
| `CopyFrom(LoftProfile)` | This wraps the ObjectARX AcDbLoftProfile::operator = () method. |

---

### `LongTransaction`
> This wraps the ObjectARX AcDbLongTransaction class.

**Constructors:**

- `LongTransaction(IntPtr, Boolean)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ActiveIdMap` | This wraps the ObjectARX AcDbLongTransaction::activeIdMap() method. |
| `DestinationBlock` | This wraps the ObjectARX AcDbLongTransaction::destinationBlock() method. |
| `DisallowDrawOrder` | This wraps the ObjectARX AcDbLongTransaction::disallowDrawOrder() method. |
| `LongTransactionName` | This wraps the ObjectARX AcDbLongTransaction::getLongTransactionName() method. |
| `OriginBlock` | This wraps the ObjectARX AcDbLongTransaction::originBlock() method. |
| `Type` | This wraps the ObjectARX AcDbLongTransaction::type() method. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddToWorkSet(ObjectId)` | This wraps the ObjectARX AcDbLongTransaction::addToWorkSet() method. |
| `OriginObject(ObjectId)` | This wraps the ObjectARX AcDbLongTransaction::originObject() method. |
| `RegenWorkSetWithDrawOrder` | This wraps the ObjectARX AcDbLongTransaction::regenWorkSetWithDrawOrder() method. |
| `RemoveFromWorkSet(ObjectId)` | This wraps the ObjectARX AcDbLongTransaction::removeFromWorkSet() method. |
| `SyncWorkSet` | This wraps the ObjectARX AcDbLongTransaction::syncWorkSet() method. |
| `WorkSetHas(ObjectId, Boolean)` | This wraps the ObjectARX AcDbLongTransaction::workSetHas() method. |

---

### `LongTransactionType`
> This wraps the ObjectARX AcDb::LongTransactionType class.

---

### `MaintenanceReleaseVersion`
> This .NET class wraps the AcDb::MaintenanceReleaseVersion ObjectARX enumerated type.

---

### `MatchProperties`
> This .NET class wraps the AcDbMatchProperties ObjectARX class.

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyProperties(Entity, Entity, Int32)` | This method is expected to copy any appropriate properties from sourceEntity to targetEntity. |

---

### `Material`
> This .NET class wraps the AcDbMaterial ObjectARX class.

**Constructors:**

- `Material()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Ambient` | Accesses the ambient component of the material. |
| `Anonymous` | Accesses an indication that the material is "anonymous" in that it is intended for programmatic u... |
| `Bump` | Accesses the bump component of the material. |
| `ChannelFlags` | Accesses the channel flags for this material. |
| `ColorBleedScale` | Accesses the color bleed scale value for the material. |
| `Description` | Accesses the material description string. |
| `Diffuse` | Accesses the diffuse component of the material. |
| `FinalGather` | Accesses the final gathering mode. |
| `GlobalIllumination` | Accesses the illumination mode. |
| `IlluminationModel` | Accesses the illumination model set on this material. |
| `IndirectBumpScale` | Accesses the indirect bump scale value for the material. |
| `Luminance` | Accesses the luminance value of the material. |
| `LuminanceMode` | Accesses the luminance mode of the material. |
| `Mode` | Accesses the mode of this material. |
| `Name` | Accesses the material name string. |
| `NormalMap` | Accesses the material map for the normal map channel of the material, the method used to compute ... |
| `Opacity` | Accesses the opacity component of the material. |
| `ReflectanceScale` | Accesses the reflectance scale value for the material. |
| `Reflection` | Accesses the reflection component of the material. |
| `Reflectivity` | Accesses the reflectivity of the material. |
| `Refraction` | Accesses the refraction component of the material. |
| `SelfIllumination` | Accesses the self-illumination property of the material. |
| `Specular` | Accesses the specular component of the material. |
| `Translucence` | Accesses the translucence value of the material. |
| `TransmittanceScale` | Accesses the transmittance scale. |
| `TwoSided` | Assesses if the material is two-sided. |

---

### `MeasurementValue`
> This .NET class wraps the AcDb::MeasurementValue ObjectARX class.

---

### `MergeCellStyleOption`
> This .NET class wraps the MergeCellStyleOption ObjectARX enum.

---

### `MeshDataCollection`
> MeshDataCollection is the output of the SubDMesh.GetObjectMesh() method.

**Constructors:**

- `MeshDataCollection(Point3dCollection, Int32Collection, EntityColorCollection, ObjectIdCollection)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ColorArray` | Accesses the colorArray value. |
| `FaceArray` | Accesses the faceArray value. |
| `MaterialIdArray` | Accesses the materialIdArray value. |
| `VertexArray` | Accesses the vertexArray value. |

---

### `MeshFaceterData`
> Faceter settings to be used with the SubDMesh.GetObjectMesh Method.

**Constructors:**

- `MeshFaceterData(Double, Double, Double, Double, UInt16, UInt16, UInt16, Int16)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `FaceterDevNormal` | Accesses the faceter devNormal setting. |
| `FaceterDevSurface` | Accesses the devSurface setting. |
| `FaceterGridRatio` | Accesses the value for the maximum aspect ratio for the (quads in the) grid. |
| `FaceterMaxEdgeLength` | Accesses the value for the maximum number of grid lines that may be used. |
| `FaceterMaxGrid` | Accesses the value for the maximum number of grid lines that may be used. |
| `FaceterMeshType` | Accesses the value for the faceter mesh type: 0: for new quad type, 1: for hybrid type(triangle &... |
| `FaceterMinUGrid` | Accesses the value for the minimum number of U parameter grid lines. |
| `FaceterMinVGrid` | Accesses the value for the minimum number of V parameter grid lines. |

---

### `MeshPointMaps`
> This class acts as a wrapper for a GeoMesh.

**Constructors:**

- `MeshPointMaps(Point2dCollection, Point2dCollection)` — Constructor sets the default values.

**Properties:**

| Property | Description |
|----------|-------------|
| `DestPonints` | Accesses the destination points collection. |
| `SourcePonints` | Accesses the source points collection. |

---

### `MidPointConstraint`
> This class represents a MidPoint constraint node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `MidPointConstraint()` — Default constructor.

---

### `MInsertBlock`
> This .NET class wraps the AcDbMInsertBlock ObjectARX class.

**Constructors:**

- `MInsertBlock()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Columns` | Accesses the number of columns of the BlockTableRecord image that will be displayed by the MInser... |
| `ColumnSpacing` | Accesses the spacing between the columns of the BlockTableRecord image that will be displayed by ... |
| `Rows` | Accesses the number of rows of the BlockTableRecord image that will be displayed by the MInsertBl... |
| `RowSpacing` | Accesses the spacing between the rows of the BlockTableRecord image that will be displayed by the... |

---

### `MLeaderStyle`
> This .NET class wraps the AcDbMLeaderStyle ObjectARX class.

**Constructors:**

- `MLeaderStyle(MLeaderStyle)` — Copy constructor.
- `MLeaderStyle()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ArrowSize` | Accesses the arrow size. |
| `ArrowSymbolId` | Accesses the objectId of the arrow symbol. |
| `BlockColor` | Accesses the block color in block content. |
| `BlockConnectionType` | Accesses the block connection type. |
| `BlockId` | Accesses the Id of the block table record referenced by MLeader. |
| `BlockRotation` | Accesses the rotation of the block referenced by MLeader. |
| `BlockScale` | Accesses the scale of the block referenced by MLeader. |
| `BreakSize` | Accesses the size of the gap used for breaking leader lines. |
| `ContentType` | Accesses the content type. |
| `DefaultMText` | Accesses the default MText. |
| `DoglegLength` | Accesses the length of dog-leg leader line. |
| `DrawLeaderOrderType` | Accesses the type of leader drawing order. |
| `DrawMLeaderOrderType` | Accesses the type of MLeader drawing order. |
| `EnableBlockRotation` | Assesses if the blockRotation value is enabled. |
| `EnableBlockScale` | Assesses if the blockScale value is enabled. |
| `EnableDogleg` | Assesses if dog-leg leader lines are enabled. |
| `EnableFrameText` | Accesses whether or not the text frame is displayed around the MText. |
| `EnableLanding` | Accesses whether landing of leader line is enabled. |
| `ExtendLeaderToText` | Gets and sets the value indicating whether horizontal leader lines are automatically extended to ... |
| `FirstSegmentAngleConstraint` | Accesses the angle constraint of the first segment of leader lines. |
| `LandingGap` | Accesses the gap between MText and the tail of leader lines. |
| `LeaderLineColor` | Accesses the color of leader lines. |
| `LeaderLineType` | Accesses the type of leader lines. |
| `LeaderLineTypeId` | Accesses the line type of leader lines. |
| `LeaderLineWeight` | Accesses the line weight of leader lines. |
| `MaxLeaderSegmentsPoints` | Accesses the max number of leader segment points. |
| `Name` | Accesses the name of the MLeader style. |
| `Scale` | Accesses the scale of MLeader created by this style. |
| `SecondSegmentAngleConstraint` | Accesses the angle constraint of the second segment of leader lines. |
| `TextAlignAlwaysLeft` | Assesses true if the text is set to always align left. |
| `TextAlignmentType` | Accesses the text alignment type. |
| `TextAngleType` | Accesses the angle type of text with respect to the last leader line segment. |
| `TextAttachmentDirection` | Accesses the value of the text attachment Direction of MText content. |
| `TextAttachmentType` | Accesses the value of the text attachment Type of MText content. |
| `TextColor` | Accesses the text color of MText. |
| `TextHeight` | Accesses the text height of MText. |
| `TextStyleId` | Accesses the objectId of text style. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetTextAttachmentType(LeaderDirectionType)` | Returns text attachment type of MText in MLeader content. |
| `OverwritePropChanged` | bool overwritePropChanged () const;. |
| `PostMLeaderStyleToDb(Database, String)` | ObjectId styleId postMLeaderStyleToDb (AcDbDatabase* pDb, const ACHAR* styleName);. |

---

### `Mline`
> This .NET class wraps the Mline ObjectARX class.

**Constructors:**

- `Mline()` — Default constructor does no explicit initialization of data members at all for the new Mline object.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsClosed` | Assesses if the MLine is closed. |
| `Justification` | Accesses the justification for the MLine object. |
| `Normal` | Accesses the unit normal vector the MLine object. |
| `NumberOfVertices` | Accesses the number of vertices in the MLine object. |
| `Scale` | Accesses the current scale value in use by the MLine object. |
| `Style` | Accesses the objectId of the MlineStyle currently used by the MLine object. |
| `SupressEndCaps` | Assesses if endcaps are currently suppressed for the MLine object. |
| `SupressStartCaps` | Assesses if startcaps are currently suppressed for the MLine object. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AppendSegment(Point3d)` | Projects newVertex along the MLine object's normal vector onto the plane defined by the normal ve... |
| `Element(Point3d)` | Attempts to find which element of the MLine object contains the point pt. |
| `GetClosestPointTo(Point3d, Vector3d, Boolean, Boolean)` | In this function, givenPoint is projected along the normal vector onto the plane containing the M... |
| `GetClosestPointTo(Point3d, Boolean, Boolean)` | Finds the point on the MLine object that is closest to givenPoint and returns it. If extend == tr... |
| `MoveVertexAt(Int32, Point3d)` | Changes vertex in index position in the MLine object's vertex array (0 based) to use a value dete... |
| `RemoveLastSegment(Point3d)` | Removes the last vertex in the MLine object's vertex array. |
| `VertexAt(Int32)` | Input index (0 based) of desired vertex. |

---

### `MlineJustification`
> This .NET class wraps the Mline::Justification ObjectARX enum.

---

### `MlineStyle`
> This .NET class wraps the AcDbMlineStyle ObjectARX class.

**Constructors:**

- `MlineStyle()` — No initialization done in this constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Description` | Accesses the description string for the MlineStyle object. |
| `Elements` | Accesses the elements in use. |
| `EndAngle` | Accesses the angle (in radians) to which the end of mlines using this MlineStyle will be "cut." T... |
| `EndInnerArcs` | Accesses if the MlineStyle is set to show inner arcs at the mline ends. |
| `EndRoundCap` | Accesses if the MlineStyle is set to use round endcaps. |
| `EndSquareCap` | Accesses if the MlineStyle is set to use square endcaps. |
| `FillColor` | Accesses a Color object representing the fill color for the MlineStyle. |
| `Filled` | Accesses if the MlineStyle has fill set to "on" (that is, mlines referencing the MlineStyle will ... |
| `Name` | Accesses the name string in the MlineStyle. |
| `ShowMiters` | Accesses if the MlineStyle is set to show miterlines in the mline joints. |
| `StartAngle` | Accesses the angle (in radians) to which the start of Mlines using this MlineStyle will be "cut."... |
| `StartInnerArcs` | Accesses if the MlineStyle is set to show inner arcs at the mline starts. |
| `StartRoundCap` | Accesses if the MlineStyle is set to use round startcaps. |
| `StartSquareCap` | Accesses if the MlineStyle is set to use square startcaps. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Reset` | Resets the MlineStyle information. |
| `Set(MlineStyle, Boolean)` | Copies the information from source into the MlineStyle. If checkIfReferenced is true and the mlin... |

---

### `MlineStyleElement`
> This class encapsulates the color, offset, and linetype ID values that define an element in the ACAD_MLINESTYLE dictionary.

**Properties:**

| Property | Description |
|----------|-------------|
| `Color` | Accesses the color property. |
| `LinetypeId` | Accesses the line type ID. |
| `Offset` | Accesses the offset value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ToString` | Returns an equivalent string representation of this object. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |

---

### `MlineStyleElementCollection`
> This collection class provides a container for MlineStyleElement objects.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | Accesses the number of elements in the collection. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(MlineStyleElement, Boolean)` | Adds a new element to the collection. If checkIfReferenced is true and the mline style object is ... |
| `CopyTo(MlineStyleElement[], Int32)` | Copies objects in array starting from index to this collection. |
| `GetEnumerator` | Returns an enumerator object for this collection. |
| `RemoveAt(Int32)` | Removes an object from the collection at the specified index. |

---

### `MlineStyleElementCollectionEnumerator`
> This class enumerates the contents of MlineStyleElementCollection objects.

**Constructors:**

- `MlineStyleElementCollectionEnumerator(MlineStyleElementCollection)` — Constructs a new enumeration based on an existing collection.

**Properties:**

| Property | Description |
|----------|-------------|
| `Current` | Accesses the current enumeration. |

**Methods:**

| Method | Description |
|--------|-------------|
| `MoveNext` | This method moves the collection pointer to the next object, or to the end of the collection if i... |
| `Reset` | This method moves the collection pointer to the beginning of the collection. |

---

### `ModelDocViewLabelAlignmentType`
> The type of alignment for the section view label text.

---

### `ModelDocViewLabelAttachmentPoint`
> The type of attachment for the model documentation view label text.

---

### `ModelerFlavor`
> This .NET class wraps the AcDbHostApplicationServices::ModelerFlavor ObjectARX enum.

---

### `MoveType`
> This .NET class wraps the AcDbMLeader::MoveType ObjectARX enum.

---

### `MTextFragment`
> This .NET class wraps the AcDbMTextFragment ObjectARX struct.

**Properties:**

| Property | Description |
|----------|-------------|
| `BigFont` | Accesses the bigfont text. |
| `Bold` | Assesses if text is TrueType and bold. |
| `CapsHeight` | Accesses the text height. |
| `Color` | Accesses the text color. |
| `Direction` | Accesses the text flow direction vector. |
| `Extents` | Accesses the text extents. |
| `Italic` | Assesses if the text is TrueType and italic. |
| `Location` | Accesses the text insertion point. |
| `Normal` | Accesses the normal vector. |
| `ObliqueAngle` | Accesses the text oblique angle. |
| `Overlined` | Assesses if overlining is on. |
| `ShxFont` | Accesses the SHX font. |
| `StackBottom` | Assesses if the text is bottom part of stacked text. |
| `StackTop` | Accesses if the text is top part of stacked text. |
| `Strikethrough` | Assesses if strike through is on. |
| `Text` | Accesses the text string. |
| `TrackingFactor` | Accesses the text tracking factor. |
| `TrueTypeFont` | Accesses the TrueType font. |
| `Underlined` | Assesses if underlined is on. |
| `WidthFactor` | Accesses the text width factor. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetOverLinePoints` | Returns an array of two points that define the overline for this object, if any is defined. |
| `GetStrikethroughPoints` | Returns an array of two points that define the strike through for this object, if any is defined. |
| `GetUnderLinePoints` | Returns an array of two points that define the underline for this object, if any is defined. |

---

### `MTextFragmentCallbackStatus`
> This enumeration is used to return the result of an MTextFragmentCallback callback function.

---

### `MultiModesGripPE`
> When implemented and registered as a protocol extension to an Autodesk.AutoCAD.DatabaseServices.Entity-derived class, this protocol extension interface specifies the communication with the grip editing complex for information on what alternatives can be provided to stretching grip points.

**Constructors:**

- `MultiModesGripPE()` — Default constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `CurrentMode(Entity, GripData)` | Gets the current mode. |
| `CurrentModeId(Entity, GripData)` | Gets the current mode identifier. |
| `GetGripModes(Entity, GripData, GripModeCollection, UInt32)` | Queries an object, on a given grip point, for the available modes it provides. |
| `GetGripType(Entity, GripData)` | Gets the grip type of a given grip. |
| `Reset(Entity)` | Resets the current mode to default (up to each concrete class to establish what the default is). |
| `SetCurrentMode(Entity, GripData, UInt32)` | Sets the current mode. |

---

### `NewLayerNotification`
> This .NET enum wraps the AcDb::NewLayerNotification ObjectARX enumeration.

---

### `NormalConstraint`
> This class represents a Normal constraint node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `NormalConstraint()` — Default constructor.

---

### `Notifier`
> This is class Autodesk.AutoCAD.DatabaseServices.Notifier.

**Methods:**

| Method | Description |
|--------|-------------|
| `OnPropertyChanged(String)` | This is OnPropertyChanged, a member of class Notifier. |

---

### `NurbsData`
> Replaces any existing spline data with the data passed in via NurbsData parameters.

**Properties:**

| Property | Description |
|----------|-------------|
| `Closed` | Assesses if the spline is closed. |
| `ControlPointTolerance` | Accesses the control points (in WCS coordinates) of the spline. |
| `Degree` | Accesses the degree of spline. |
| `KnotTolerance` | Accesses the knot value tolerance of spline. |
| `Periodic` | Assesses if the spline is periodic. |
| `Rational` | Assesses if the spline is rational. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetControlPoints` | Returns a collection of the Spline object's control points. |
| `GetHashCode` | Returns the hash code for this object. |
| `GetKnots` | Returns a collection of the Spline object's knot values. |
| `GetWeights` | Returns a collection of the Spline object's control point weights. |
| `IsEqualTo(NurbsData)` | Compares this object to other and returns true if they are equal. |
| `IsEqualTo(NurbsData, Tolerance)` | This method tests other against this object for equivalency within the tolerance range specified ... |
| `op_Equality(NurbsData, NurbsData)` | Returns true if a equals b. |
| `op_Inequality(NurbsData, NurbsData)` | Returns true if a does not equal b. |

---

### `NurbSurface`
> This wraps the ObjectARX AcDbNurbSurface class.

**Constructors:**

- `NurbSurface(Int32, Int32, Boolean, Int32, Int32, Point3dCollection, DoubleCollection, KnotCollection, KnotCollection)` — This wraps the ObjectARX AcDbNurbSurface::AcDbNurbSurface() method.
- `NurbSurface()` — This wraps the ObjectARX AcDbNurbSurface::AcDbNurbSurface() method.

**Properties:**

| Property | Description |
|----------|-------------|
| `ControlPoints` | This wraps the ObjectARX AcDbNurbSurface::getControlPoints() method. |
| `DegreeInU` | This wraps the ObjectARX AcDbNurbSurface::getDegreeInU() method. |
| `DegreeInV` | This wraps the ObjectARX AcDbNurbSurface::getDegreeInV() method. |
| `IsClosedInU` | This wraps AcDbNurbSurface::isClosedInU() method. |
| `IsClosedInV` | This wraps the ObjectARX AcDbNurbSurface::isClosedInV() method. |
| `IsPeriodicInU` | This wraps the ObjectARX AcDbNurbSurface::isPeriodicInU() method. |
| `IsPeriodicInV` | This wraps the ObjectARXAcDbNurbSurface::isPeriodicInV() method. |
| `IsRational` | This wraps the ObjectARX AcDbNurbSurface::isRational() method. |
| `NumberOfControlPointsInU` | This wraps the ObjectARX AcDbNurbSurface::getNumberOfControlPointsInU() method. |
| `NumberOfControlPointsInV` | This wraps the ObjectARX AcDbNurbSurface::getNumberOfControlPointsInV() method. |
| `NumberOfKnotsInU` | This wraps the ObjectARX AcDbNurbSurface::getNumberOfKnotsInU() method. |
| `NumberOfKnotsInV` | This wraps the ObjectARX AcDbNurbSurface::getNumberOfKnotsInV() method. |
| `NumberOfSpansInU` | This wraps the ObjectARX AcDbNurbSurface::getNormal() method. |
| `NumberOfSpansInV` | This wraps the ObjectARX AcDbNurbSurface::getIsolineAtU() method. |
| `PeriodInU` | This wraps the ObjectARX AcDbNurbSurface::getPeriodInU() method. |
| `PeriodInV` | This wraps the ObjectARX AcDbNurbSurface::getPeriodInV() method. |
| `UKnots` | This wraps the ObjectARX AcDbNurbSurface::getUKnots() method. |
| `VKnots` | This wraps the ObjectARX AcDbNurbSurface::getVKnots() method. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Evaluate(Double, Double, Int32, Point3d, Vector3dCollection)` | This wraps the ObjectARX evaluate(double u, double v, int derivDegree, AcGePoint3d&amp; point, Ac... |
| `Evaluate(Double, Double, Point3d, Vector3d, Vector3d, Vector3d, Vector3d, Vector3d)` | This wraps the ObjectARX evaluate(double u, double v, AcGePoint3d&amp; pos, AcGeVector3d&amp; uDe... |
| `Evaluate(Double, Double, Point3d, Vector3d, Vector3d)` | This wraps the ObjectARX evaluate(double u, double v, AcGePoint3d&amp; pos, AcGeVector3d&amp; uDe... |
| `Evaluate(Double, Double)` | This wraps the ObjectARX evaluate(double u, double v, AcGePoint3d&amp; pos) method. |
| `GetControlPointAt(Int32, Int32)` | This wraps the ObjectARX AcDbNurbSurface::getControlPointAt() method. |
| `GetIsolineAtU(Double)` | This wraps the ObjectARX AcDbNurbSurface::getIsolineAtU() method. |
| `GetIsolineAtV(Double)` | This wraps the ObjectARX AcDbNurbSurface::getIsolineAtV() method. |
| `GetNormal(Double, Double)` | This wraps the ObjectARX AcDbNurbSurface::getNormal() method. |
| `GetParameterOfPoint(Point3d, Double, Double)` | This wraps the ObjectARX AcDbNurbSurface::getParameterOfPoint() method. |
| `GetWeight(Int32, Int32)` | This wraps the ObjectARX AcDbNurbSurface::getWeight() method. |
| `InsertControlPointsAtU(Double, Point3dCollection, DoubleCollection)` | This wraps the ObjectARX AcDbNurbSurface::InsertControlPointsAtU() method. |
| `InsertControlPointsAtV(Double, Point3dCollection, DoubleCollection)` | This wraps the ObjectARX AcDbNurbSurface::InsertControlPointsAtV() method. |
| `InsertKnotAtU(Double)` | This wraps the ObjectARX AcDbNurbSurface::InsertKnotAtU() method. |
| `InsertKnotAtV(Double)` | This wraps the ObjectARX AcDbNurbSurface::InsertKnotAtV() method. |
| `IsPlanar(Point3d, Vector3d)` | This wraps the ObjectARX AcDbNurbSurface::isPlanar() method. |
| `IsPointOnSurface(Point3d)` | This wraps the ObjectARX AcDbNurbSurface::isPointOnSurface() method. |
| `ModifyPosition(Double, Double, Point3d)` | This wraps the ObjectARX AcDbNurbSurface::modifyPositionAndTangent() method. |
| `ModifyPositionAndTangent(Double, Double, Point3d, Vector3d, Vector3d)` | This wraps the ObjectARX AcDbNurbSurface::modifyPositionAndTangent() method. |
| `Rebuild(Int32, Int32, Int32, Int32, Boolean)` | This wraps the ObjectARX AcDbNurbSurface::rebuild() method. |
| `Rebuild(Int32, Int32, Int32, Int32)` | This wraps the ObjectARX AcDbNurbSurface::rebuild() method. |
| `RemoveControlPointsAtU(Int32)` | This wraps the ObjectARX AcDbNurbSurface::RemoveControlPointsAtU() method. |
| `RemoveControlPointsAtV(Int32)` | This wraps the ObjectARXAcDbNurbSurface::RemoveControlPointsAtV() method. |
| `Set(Int32, Int32, Boolean, Int32, Int32, Point3dCollection, DoubleCollection, KnotCollection, KnotCollection)` | This wraps the ObjectARX AcDbNurbSurface::set () method. |
| `SetControlPointAt(Int32, Int32, Point3d)` | This wraps the ObjectARX AcDbNurbSurface::setControlPointAt() method. |
| `SetControlPoints(Int32, Int32, Point3dCollection)` | This wraps the ObjectARX AcDbNurbSurface::setControlPoints() method. |
| `SetWeight(Int32, Int32, Double)` | This wraps the ObjectARX AcDbNurbSurface::setWeight() method. |

---

### `ObjectClosedEventArgs`
> This is class Autodesk.AutoCAD.DatabaseServices.ObjectClosedEventArgs.

**Properties:**

| Property | Description |
|----------|-------------|
| `Id` | This is Id, a member of class ObjectClosedEventArgs. |

---

### `ObjectClosedEventHandler`
> This is type Autodesk.AutoCAD.DatabaseServices.ObjectClosedEventHandler.

---

### `ObjectContext`
> This .NET class wraps the AcDbObjectContext ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `CollectionName` | Accesses the name of the containing collection. |
| `Name` | Accesses the name of the object context. |
| `UniqueIdentifier` | Accesses the unique context identifier The unique identifier should be invariant for the lifetime... |

---

### `ObjectContextCollection`
> This .NET class wraps the AcDbObjectContextCollection ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `CurrentContext` | Accesses the current context for the collection. |
| `Name` | Accesses the name of the context collection. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddContext(ObjectContext)` | Adds a copy of a context to the collection. |
| `GetContext(String)` | Gets a copy of a context with the specified name. |
| `GetEnumerator` | Returns an enumerator object for this collection. |
| `HasContext(String)` | Determines whether a context with the specified name exists in the collection. |
| `RemoveContext(String)` | Removes a context from the collection. |

---

### `ObjectContextCollectionEnumerator`
> This .NET class wraps the AcDbObjectContextCollectionIterator ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Current` | Accesses the current object the iterator is pointing to. |

**Methods:**

| Method | Description |
|--------|-------------|
| `MoveNext` | Positions the iterator to the next context in the collection. |
| `Reset` | Positions the iterator to the beginning of the collection. |

---

### `ObjectContextManager`
> This .NET class wraps the AcDbObjectContextManager ObjectARX class.

**Constructors:**

- `ObjectContextManager()` — Default constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetContextCollection(String)` | Returns the collection registered if one exists with the specified name. |
| `RegisterContextCollection(String, ObjectContextCollection)` | Registers a context collection with the context manager. |
| `UnregisterContextCollection(String)` | Unregisters a context collection with the context manager. |

---

### `ObjectErasedEventArgs`
> This class provides data for the ObjectErased event of the Database class.

**Properties:**

| Property | Description |
|----------|-------------|
| `DBObject` | Accesses the object that is changed. |
| `Erased` | Accesses a value indicating whether the object was erased or unerased. |

---

### `ObjectErasedEventHandler`
> This is type Autodesk.AutoCAD.DatabaseServices.ObjectErasedEventHandler.

---

### `ObjectEventArgs`
> This class provides data for various object-related events of the database.

**Properties:**

| Property | Description |
|----------|-------------|
| `DBObject` | Accesses the object that is changed. |

---

### `ObjectEventHandler`
> This is type Autodesk.AutoCAD.DatabaseServices.ObjectEventHandler.

---

### `ObjectId`
> This .NET struct wraps the AcDbObjectId ObjectARX class.

**Constructors:**

- `ObjectId(IntPtr)` — Constructs an object ID based on an old integer pointer.

**Properties:**

| Property | Description |
|----------|-------------|
| `Database` | Accesses the database in which the object ID is resident. |
| `Handle` | Accesses the handle of the object associated with the object ID. |
| `IsEffectivelyErased` | Assesses true if the object associated with this object ID is erased or if any of the owners in t... |
| `IsErased` | Assesses if the object associated with this object ID is erased. |
| `IsNull` | Assesses if the object ID has a null value. |
| `IsResident` | Assesses if the object associated with this objectId is resident in memory. |
| `IsValid` | Assesses if the object ID is associated with a database that is currently in memory. |
| `IsWellBehaved` | Checks, in a safe way (using an exception handler), whether this AcDbObjectId is "well behaved". |
| `NonForwardedHandle` | If this object ID is in an xref database and the object associated with this object ID has been r... |
| `Null` | Accesses a null object ID. |
| `ObjectClass` | Accesses the RXClass of the object that is associated with the object id, thus guaranteeing that ... |
| `OldId` | Obsolete - Use the OldIdPtr property instead Accesses the objectId value as a long, which is the ... |
| `OldIdPtr` | Accesses the objectId value as a long, which is the old format (an is an array of two longs, the ... |
| `OriginalDatabase` | If this object ID is in an xref database and the object associated with this object ID has been r... |

**Methods:**

| Method | Description |
|--------|-------------|
| `Compare(ObjectId)` | Compares this object to value1 and returns true if they are equal. |
| `ConvertToRedirectedId` | This function will take the object ID for this object if it has been redirected from another data... |
| `Equals(Object)` | Returns true if this object is equal to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `GetObject(OpenMode, Boolean, Boolean)` | Returns the object associated with this ID. |
| `GetObject(OpenMode, Boolean)` | Returns the object associated with this ID. |
| `GetObject(OpenMode)` | Returns the object associated with this ID. |
| `op_Equality(ObjectId, ObjectId)` | Returns true if a equals b. |
| `op_Inequality(ObjectId, ObjectId)` | Returns true if a does not equal b. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |

---

### `ObjectIdCollection`
> This class contains a collection of Object IDs.

**Constructors:**

- `ObjectIdCollection()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | Accesses the total number of objects in the collection. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(ObjectId)` | Adds the object represented by value to this collection. |
| `Clear` | Erases the entire collection. |
| `Contains(ObjectId)` | Returns true if value exists within the collection. |
| `CopyTo(ObjectId[], Int32)` | Copies objects in array to this collection, starting from index. |
| `GetEnumerator` | Returns an enumerator object for this collection. |
| `IndexOf(ObjectId)` | Returns the zero-based index of the collection item that matches value. |
| `Insert(Int32, ObjectId)` | Inserts value at position index in the collection. |
| `Remove(ObjectId)` | Removes the object represented by value from this collection. |
| `RemoveAt(Int32)` | Removes the object whose index in the collection is index. |

---

### `ObjectIdGraph`
> This .NET class wraps the AcDbObjectIdGraph ObjectARX class.

**Constructors:**

- `ObjectIdGraph()` — Constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `AddNode(ObjectIdGraphNode)` | This function will add the ObjectIdGraphNode nodeToAdd to the graph. |
| `DelNode(ObjectIdGraphNode)` | Removes the ObjectIdGraphNode nodeToDelete from the graph, and the AcDbObjectIdGraph wrapped by t... |
| `FindNode(ObjectId)` | Finds the ObjectIdGraphNode that contains the ObjectId id and returns that ObjectIdGraphNode or n... |
| `IdNode(Int32)` | Returns the ObjectIdGraphNode at index in the ObjectIdGraph, or null if that index is not valid. |

---

### `ObjectIdGraphNode`
> Wraps the ObjectARX AcDbObjectIdGraphNode class.

**Constructors:**

- `ObjectIdGraphNode(ObjectId)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Id` | Gets the ObjectId contained by this ObjectIdGraphNode. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Create(IntPtr, Boolean)` | This static method creates and returns a new ObjectIdGraphNode. |

---

### `ObjectOverrule`
> This .NET class wraps the ObjectARX class AcDbObjectOverrule.

**Methods:**

| Method | Description |
|--------|-------------|
| `Cancel(DBObject)` | This .NET method wraps the ObjectARX method AcDbObjectOverrule::cancel(). |
| `Close(DBObject)` | This .NET method wraps the ObjectARX method AcDbObjectOverrule::close(). |
| `DeepClone(DBObject, DBObject, IdMapping, Boolean)` | This .NET method wraps the ObjectARX method AcDbObjectOverrule::deepClone(). |
| `Erase(DBObject, Boolean)` | This .NET method wraps the ObjectARX method AcDbObjectOverrule::erase(). |
| `Open(DBObject, OpenMode)` | This .NET method wraps the ObjectARX method AcDbObjectOverrule::open(). |
| `SetCustomFilter` | Enables the use of the IsApplicable method in determining whether an overrule applies. |
| `SetExtensionDictionaryEntryFilter(String)` | Enables the use of extension dictionary lookups to determine whether overrules apply. |
| `SetIdFilter(ObjectId[])` | Enables the use of id lookups to determine whether overrules apply. |
| `SetNoFilter` | Disables all of the filter methods (SetCustomFilter, SetExtensionDictionaryEntryFilter, SetIdFilt... |
| `SetXDataFilter(String)` | Enables the use of xdata in determining whether overrules apply. |
| `WblockClone(DBObject, RXObject, IdMapping, Boolean)` | This .NET method wraps the ObjectARX method AcDbObjectOverrule::wblockClone(). |

---

### `ObjectSnapContext`
> This class represents the input parameters of the CustomOsnapInfo.getOsnapInfo() ObjectARX function.

**Properties:**

| Property | Description |
|----------|-------------|
| `GraphicsSystemSelectionMark` | Accesses the graphic system marker of the subentity involved in the object snap operation. |
| `LastPoint` | Accesses the point (in WCS coordinates) selected just before PickPoint. |
| `PickedObject` | Accesses the entity involved in the object snap operation. |
| `PickPoint` | Accesses the point (in WCS coordinates) picked during the object snap operation. |
| `ViewTransform` | Accesses the transformation matrix to transform from WCS to DCS. |

---

### `ObjectSnapInfo`
> This class represents the output parameters of CustomOsnapInfo.getOsnapInfo() ObjectARX function.

**Properties:**

| Property | Description |
|----------|-------------|
| `SnapCurves` | Accesses the pre-existing collection to append osnap curves to (may already contain curves). |
| `SnapPoints` | Accesses the pre-existing snap points. |

---

### `ObjectSnapModes`
> This .NET class wraps the AcDb::OsnapMode ObjectARX enum.

---

### `ObjectTypeAttribute`
> This class reports the type of an object.

**Constructors:**

- `ObjectTypeAttribute(Type)` — Creates a new object based on an existing type.

**Properties:**

| Property | Description |
|----------|-------------|
| `ObjectType` | Accesses the object type. |

---

### `Ole2Frame`
> This .NET class wraps the AcDbOle2Frame ObjectARX class.

**Constructors:**

- `Ole2Frame()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AutoOutputQuality` | Accesses the whether the plot quality setting is Automatically Select in the Properties palette. |
| `IsLinked` | Assesses if the frame is linked. |
| `LinkName` | Accesses the name to which the object is linked. |
| `LinkPath` | Accesses the path and file name to which the object is linked. |
| `Location` | Accesses the WCS point that corresponds to the lower-left corner of the OLE display rectangle of ... |
| `LockAspect` | Accesses the lock aspect ratio property, which affects the behavior of the OLE object when its si... |
| `OleObject` | Accesses the MFC object currently used by the Ole2Frame object. |
| `OutputQuality` | Accesses the current output quality assigned to this Ole2Frame object. |
| `Position2d` | Accesses the coordinates of the four corners of OLE object in the GDI coordinates of the current ... |
| `Position3d` | Accesses the world coordinate system coordinates of the four corners of OLE object. |
| `Rotation` | Accesses the rotation value, which users may change to any angle using the Properties window or t... |
| `ScaleHeight` | Accesses the scale height, which represents the current object scale relative to the original sca... |
| `ScaleWidth` | Accesses the scale width, which represents the current object scale relative to the original scal... |
| `Type` | Accesses the OLE object's type. |
| `UserType` | Accesses the user type string (for example "Paintbrush Bitmap") of the MFC object used by this Ol... |
| `WcsHeight` | Accesses the actual height of the OLE object expressed in AutoCAD world coordinates. |
| `WcsWidth` | Accesses the actual width of the OLE object expressed in AutoCAD world coordinates. |

---

### `OpenCloseTransaction`
> This class may be used instead of the transaction class in certain scenarios.

**Properties:**

| Property | Description |
|----------|-------------|
| `TransactionManager` | Accesses the TransactionManager for the database. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Abort` | Cancels the changes made in all the DBObject opened during the OpenCloseTransaction. |
| `AddNewlyCreatedDBObject(DBObject, Boolean)` | obj must point to an object that is newly created (that is, it has never been closed) and is alre... |
| `Commit` | Commits the changes made in all the DBObjects opened during the OpenCloseTransaction, and then cl... |
| `GetObject(ObjectId, OpenMode, Boolean, Boolean)` | This function calls the Open() function of the top transaction passing on all the arguments it ha... |
| `GetObject(ObjectId, OpenMode, Boolean)` | This function calls the Open() function of the top transaction passing on all the arguments it ha... |
| `GetObject(ObjectId, OpenMode)` | This function calls the Open() function of the top transaction passing on all the arguments it ha... |

---

### `OpenMode`
> This .NET class wraps the AcDb::OpenMode ObjectARX enum.

---

### `OpenModeAttribute`
> Reports the open mode.

**Constructors:**

- `OpenModeAttribute(OpenMode)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `OpenMode` | Accesses the open mode. |

---

### `OrdinateDimension`
> This is class Autodesk.AutoCAD.DatabaseServices.OrdinateDimension.

**Constructors:**

- `OrdinateDimension(Boolean, Point3d, Point3d, String, ObjectId)` — This is OrdinateDimension, a member of class OrdinateDimension.
- `OrdinateDimension()` — This is OrdinateDimension, a member of class OrdinateDimension.

**Properties:**

| Property | Description |
|----------|-------------|
| `DefiningPoint` | This is DefiningPoint, a member of class OrdinateDimension. |
| `LeaderEndPoint` | This is LeaderEndPoint, a member of class OrdinateDimension. |
| `Origin` | This is Origin, a member of class OrdinateDimension. |
| `UsingXAxis` | This is UsingXAxis, a member of class OrdinateDimension. |
| `UsingYAxis` | This is UsingYAxis, a member of class OrdinateDimension. |

---

### `OrthographicView`
> This .NET class wraps the AcDb::OrthographicView ObjectARX enum.

---

### `OsnapOverrule`
> This .NET class wraps the ObjectARX class AcDbOsnapOverrule.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetObjectSnapPoints(Entity, ObjectSnapModes, IntPtr, Point3d, Point3d, Matrix3d, Point3dCollection, IntegerCollection, Matrix3d)` | This .NET method wraps the ObjectARX method: AcDbOsnapOverrule::getOsnapPoints (AcDbEntity*, AcDb... |
| `GetObjectSnapPoints(Entity, ObjectSnapModes, IntPtr, Point3d, Point3d, Matrix3d, Point3dCollection, IntegerCollection)` | This .NET method wraps the ObjectARX method: AcDbOsnapOverrule::getOsnapPoints (AcDbEntity*, AcDb... |
| `SetCustomFilter` | Enables the use of the IsApplicable method in determining whether an overrule applies. |
| `SetExtensionDictionaryEntryFilter(String)` | Enables the use of extension dictionary lookups to determine whether overrules apply. |
| `SetIdFilter(ObjectId[])` | Enables the use of id lookups to determine whether overrules apply. |
| `SetNoFilter` | Disables all of the filter methods (SetCustomFilter, SetExtensionDictionaryEntryFilter, SetIdFilt... |
| `SetXDataFilter(String)` | Enables the use of xdata in determining whether overrules apply. |

---

### `PaperOrientationStates`
> An enum which retrieves the current value of the paper orientation property on an annotative object.

---

### `ParallelConstraint`
> This class represents a Parallel constraint node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `ParallelConstraint()` — Default constructor.

---

### `ParseOption`
> This .NET class wraps the AcValue::ParseOption ObjectARX enum.

---

### `PasswordOptions`
> This .NET class wraps the AcDbHostApplicationServices::PasswordOptions ObjectARX enum.

---

### `PathOption`
> This .NET class wraps the AcDb::PathOption ObjectARX class.

---

### `PathRef`
> This wraps the ObjectARX AcDbPathRef class.

**Constructors:**

- `PathRef(FullSubentityPath[], FullSubentityPath[])` — This wraps the ObjectARX AcDbPathRef::AcDbPathRef () method.
- `PathRef(EdgeRef[])` — This wraps the ObjectARX AcDbPathRef::AcDbPathRef() method.
- `PathRef()` — This wraps the ObjectARX AcDbPathRef::AcDbPathRef() method.

**Properties:**

| Property | Description |
|----------|-------------|
| `EdgeRefs` | This wraps the ObjectARX AcDbPathRef::edgeRefs() and AcDbPathRef::setEdgeRefs() methods. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetEntityArray(Boolean)` | This wraps the ObjectARX AcDbPathRef::getEntityArray() method. |
| `IsEqualTo(Curve3d)` | This wraps the ObjectARX AcDbPathRef::isEqualTo() method. |
| `IsReferencePath` | This wraps the ObjectARX AcDbPathRef::isReferencePath() method. |

---

### `PatternDefinition`
> This class encapsulates the data returned by the Hatch.getPatternDefinitionAt() ObjectARX function.

**Constructors:**

- `PatternDefinition(Double, Point2d, Point2d, DoubleCollection)` — Constructs a new object.

**Properties:**

| Property | Description |
|----------|-------------|
| `Angle` | Accesses the pattern angle. |
| `BaseX` | Accesses the baseX coordinate. |
| `BaseY` | Accesses the baseY coordinate. |
| `OffsetX` | Accesses the offsetX coordinate. |
| `OffsetY` | Accesses the offsetY coordinate. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetDashes` | Returns a collection of values that specify the dashes in the pattern definition. |

---

### `PCAdsName`
> This is record Autodesk.AutoCAD.DatabaseServices.PCAdsName.

---

### `PdfDefinition`
> This .NET class wraps the ObjectARX class AcDbPdfDefinition.

**Constructors:**

- `PdfDefinition()` — This is PdfDefinition, a member of class PdfDefinition.

---

### `PdfReference`
> This .NET class wraps the ObjectARX class AcDbPdfReference.

**Constructors:**

- `PdfReference()` — This is PdfReference, a member of class PdfReference.

---

### `PerpendicularConstraint`
> This class represents a Perpendicular constraint node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `PerpendicularConstraint()` — Default constructor.

---

### `PhysicalIntensityMethod`
> This .NET class wraps the AcDbLight::PhysicalIntensityMethod ObjectARX enum.

---

### `PlaceHolder`
> This .NET class wraps the AcDbPlaceHolder ObjectARX class.

**Constructors:**

- `PlaceHolder()` — Default constructor.

---

### `Planarity`
> This .NET class wraps the AcDb::Planarity ObjectARX enum.

---

### `PlaneSurface`
> This .NET class wraps the AcDbPlaneSurface ObjectARX class.

**Constructors:**

- `PlaneSurface()` — Default constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `CreateFromRegion(Region)` | Creates a plane surface from region. |

---

### `PlotPaperUnit`
> This .NET class wraps the AcDbPlotSettings::PlotPaperUnits ObjectARX enum.

---

### `PlotRotation`
> This .NET class wraps the AcDb::PlotRotation ObjectARX class.

---

### `PlotSettings`
> This .NET class wraps the AcDbPlotSettings ObjectARX class.

**Constructors:**

- `PlotSettings(Boolean)` — This constructor allows you to set whether the new plot setup is a model space type (modelType == true) or a paperspace (layout) type (modelType == false).

**Properties:**

| Property | Description |
|----------|-------------|
| `CanonicalMediaName` | Accesses the locale-independent name of the currently configured paper. |
| `CurrentStyleSheet` | Accesses the name of the configured plot style table. |
| `CustomPrintScale` | Accesses the custom scale, a ratio of paperspace units to media units. |
| `DrawViewportsFirst` | Assesses whether the plotting system will plot the objects in paperspace first (if it returns fal... |
| `ModelType` | Assesses whether a named plot setup is a model space type or a paperspace (layout) type. |
| `PlotAsRaster` | Assesses whether or not the viewport will plot as a raster based on the viewport's current shade ... |
| `PlotCentered` | Assesses whether the plot will be centered. |
| `PlotConfigurationName` | Accesses a PC3 file containing the "how to plot" information. |
| `PlotHidden` | Assesses whether or not the objects in paperspace are processed through the hidden line algorithm. |
| `PlotOrigin` | Accesses the plot origin offset that is applied inside of the paper margins. |
| `PlotPaperMargins` | Accesses the printable area of the configured paper. |
| `PlotPaperSize` | Accesses the width and height of the configured paper. |
| `PlotPaperUnits` | Accesses the units used for plotting in the enumeration PlotPaperUnits. |
| `PlotPlotStyles` | Indicates whether plot styles are plotted (as opposed to just displayed). |
| `PlotRotation` | Accesses the rotation of the plot on the paper. |
| `PlotSettingsName` | Accesses the current name of your plot settings. |
| `PlotTransparency` | Indicates whether object transparency is plotted. |
| `PlotType` | Accesses the portion of paperspace to output to the media. |
| `PlotViewName` | Accesses a named view that in turn specifies what portion of the layout to plot. |
| `PlotViewportBorders` | Accesses the floating model space viewport borders are plotted. |
| `PlotWindowArea` | Accesses the portion of the layout to plot. |
| `PlotWireframe` | Assesses whether or not the viewport will plot as vector output based on the viewport's current s... |
| `PrintLineweights` | Assesses whether lineweights will get plotted. |
| `ScaleLineweights` | Assesses whether lineweights will be scaled proportionately with the plot scale. |
| `ShadePlot` | Accesses the type of shade plot specified in the plot settings. |
| `ShadePlotCustomDpi` | Accesses the shade plot custom dpi of the current PlotSettings object. |
| `ShadePlotId` | Accesses the ObjectId of the VisualStyle or RenderSettings object referenced by this object. |
| `ShadePlotResLevel` | Accesses the shade plot resolution level of the current PlotSettings object. |
| `ShowPlotStyles` | Assesses whether the object style is displayed during layout mode. |
| `StdScale` | Accesses the standard scale value as a floating point scale. |
| `StdScaleType` | Accesses the standard scale as a value of the enumerated type StdScaleType. |
| `UseStandardScale` | Assesses whether the layout is currently using the StdScaleType property to calculate the current... |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddToPlotSettingsDictionary(Database)` | Adds plot settings to the dictionary. |
| `SetShadePlot(PlotSettingsShadePlotType, ObjectId)` | Sets the plot settings for shaded or rendered plotting. |

---

### `PlotSettingsShadePlotType`
> This .NET class wraps the AcDbPlotSettings::ShadePlotType ObjectARX enum.

---

### `PlotSettingsValidator`
> This .NET class wraps the AcDbPlotSettingsValidator ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Current` | Accesses the current item. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetCanonicalMediaNameList(PlotSettings)` | Returns all available canonical media names available for the plot device configured on the PlotS... |
| `GetLocaleMediaName(PlotSettings, Int32)` | Given an index into the canonical media name list returned by GetCanonicalMediaNameList(), return... |
| `GetLocaleMediaName(PlotSettings, String)` | Given the canonical (locale-independent) representation for a given media name, returns the local... |
| `GetPlotDeviceList` | Returns a collection of all available plot devices found on the system This list is built only on... |
| `GetPlotStyleSheetList` | Returns an array of all available plot style tables found on the system This list is built only o... |
| `RefreshLists(PlotSettings)` | Rebuilds the plot, canonical media, and plot style table arrays to reflect the current system state. |
| `SetCanonicalMediaName(PlotSettings, String)` | Sets a locale-independent identifier for a specific media size. |
| `SetClosestMediaName(PlotSettings, Double, Double, PlotPaperUnit, Boolean)` | For the configured plot device, sets the closest matching media size on the given PlotSettings ob... |
| `SetCurrentStyleSheet(PlotSettings, String)` | This method is used to set a specific plot style table on a layout. |
| `SetCustomPrintScale(PlotSettings, CustomScale)` | This method sets the custom scale, a ratio of paperspace units to media units. |
| `SetDefaultPlotConfig(PlotSettings)` | Sets default plot configuration values on the given PlotSettings object pointed to by plotSet. |
| `SetPlotCentered(PlotSettings, Boolean)` | Sets whether the plot will be centered. If true, the paper margins are automatically computed to ... |
| `SetPlotConfigurationName(PlotSettings, String, String)` | Specifies a system printer or PC3 file containing the "how to plot" information. |
| `SetPlotOrigin(PlotSettings, Point2d)` | Sets the plot origin offset that is applied inside of the paper margins. |
| `SetPlotPaperUnits(PlotSettings, PlotPaperUnit)` | Sets the units for plotting using the enumeration PlotPaperUnits. |
| `SetPlotRotation(PlotSettings, PlotRotation)` | Sets the rotation of the plot on the paper. |
| `SetPlotType(PlotSettings, PlotType)` | Specifies the area of the model to output to the media. |
| `SetPlotViewName(PlotSettings, String)` | Specifies the named view that in which defines the area of the model to output. |
| `SetPlotWindowArea(PlotSettings, Extents2d)` | Specifies the two points in which define the area to be output to the specified media. |
| `SetStdScale(PlotSettings, Double)` | Sets the standard scale value as a floating point scale. |
| `SetStdScaleType(PlotSettings, StdScaleType)` | Sets the standard scale from a value in the enumerated type StdScaleType. |
| `SetUseStandardScale(PlotSettings, Boolean)` | Determines whether the layout will use the StdScaleType property to calculate the current plot sc... |
| `SetZoomToPaperOnUpdate(PlotSettings, Boolean)` | Sets a flag on an Layout object to indicate that a zoom to the associated paper image represented... |

---

### `PlotStyleDescriptor`
> This class encapsulates a PlotStyleNameType ObjectARX enum value, and the object ID of the associated plot style name dictionary entry.

**Constructors:**

- `PlotStyleDescriptor(ObjectId, PlotStyleNameType)` — Creates a new object.

**Properties:**

| Property | Description |
|----------|-------------|
| `Id` | Accesses the plot ID. |
| `Type` | Accesses the type of plot style name. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `op_Equality(PlotStyleDescriptor, PlotStyleDescriptor)` | Returns true if a equals b. |
| `op_Inequality(PlotStyleDescriptor, PlotStyleDescriptor)` | Returns true if a does not equal b. |
| `ToString` | Returns an equivalent string representation of this object. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |

---

### `PlotStyleNameType`
> This .NET class wraps the AcDb::PlotStyleNameType ObjectARX enum.

---

### `PlotStyleTableChangedEventArgs`
> This class provides data for PlotStyleTableChanged event of the LayoutManager class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Id` | Accesses the object ID of the layout that is changing. |
| `NewName` | Accesses the name of the plot style table that is newly associated with the layout denoted by Id. |

---

### `PlotType`
> This .NET class wraps the PlotType ObjectARX class.

---

### `Point3AngularDimension`
> This .NET class wraps the AcDb3PointAngularDimension ObjectARX class.

**Constructors:**

- `Point3AngularDimension()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ArcPoint` | Accesses This function returns the dimension definition point (in WCS coordinates) that is used t... |
| `CenterPoint` | Accesses the dimension definition point (in WCS coordinates) that is located at the vertex of the... |
| `XLine1Point` | Accesses the. |
| `XLine2Point` | Accesses the dimension definition point (in WCS coordinates) that is used for the start point of ... |

---

### `PointCloud`
> This is class Autodesk.AutoCAD.DatabaseServices.PointCloud.

**Constructors:**

- `PointCloud()` — This is PointCloud, a member of class PointCloud.

**Methods:**

| Method | Description |
|--------|-------------|
| `RegenPointClouds` | This is RegenPointClouds, a member of class PointCloud. |

---

### `PointCloudClassificationColorRamp`
> This is class Autodesk.AutoCAD.DatabaseServices.PointCloudClassificationColorRamp.

**Constructors:**

- `PointCloudClassificationColorRamp()` — This is PointCloudClassificationColorRamp, a member of class PointCloudClassificationColorRamp.

**Properties:**

| Property | Description |
|----------|-------------|
| `Name` | This is Name, a member of class PointCloudClassificationColorRamp. |
| `NumColors` | This is NumColors, a member of class PointCloudClassificationColorRamp. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Color(Int32)` | This is Color, a member of class PointCloudClassificationColorRamp. |
| `SetColor(Int32, EntityColor)` | This is SetColor, a member of class PointCloudClassificationColorRamp. |
| `SetFrom(PointCloudClassificationColorRamp)` | This is SetFrom, a member of class PointCloudClassificationColorRamp. |
| `SetVisibility(Int32, Boolean)` | This is SetVisibility, a member of class PointCloudClassificationColorRamp. |
| `Visibility(Int32)` | This is Visibility, a member of class PointCloudClassificationColorRamp. |

---

### `PointCloudColorMap`
> This is class Autodesk.AutoCAD.DatabaseServices.PointCloudColorMap.

**Properties:**

| Property | Description |
|----------|-------------|
| `ClassificationSchemeGUIDs` | This is ClassificationSchemeGUIDs, a member of class PointCloudColorMap. |
| `ColorSchemeGUIDs` | This is ColorSchemeGUIDs, a member of class PointCloudColorMap. |
| `DefaultClassificationColorScheme` | This is DefaultClassificationColorScheme, a member of class PointCloudColorMap. |
| `DefaultElevationColorScheme` | This is DefaultElevationColorScheme, a member of class PointCloudColorMap. |
| `DefaultIntensityColorScheme` | This is DefaultIntensityColorScheme, a member of class PointCloudColorMap. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ClassificationColorSchemeInUse` | This is ClassificationColorSchemeInUse, a member of class PointCloudColorMap. |
| `ClassificationScheme(String, PointCloudClassificationColorRamp)` | This is ClassificationScheme, a member of class PointCloudColorMap. |
| `ColorScheme(String, PointCloudColorRamp)` | This is ColorScheme, a member of class PointCloudColorMap. |
| `ColorSchemeInUse` | This is ColorSchemeInUse, a member of class PointCloudColorMap. |
| `DeleteClassificationScheme(String)` | This is DeleteClassificationScheme, a member of class PointCloudColorMap. |
| `DeleteColorScheme(String)` | This is DeleteColorScheme, a member of class PointCloudColorMap. |
| `GetColorMapId(Database)` | This is GetColorMapId, a member of class PointCloudColorMap. |
| `HasClassificationScheme(String)` | This is HasClassificationScheme, a member of class PointCloudColorMap. |
| `HasColorScheme(String)` | This is HasColorScheme, a member of class PointCloudColorMap. |
| `SetClassificationScheme(String, PointCloudClassificationColorRamp)` | This is SetClassificationScheme, a member of class PointCloudColorMap. |
| `SetColorScheme(String, PointCloudColorRamp)` | This is SetColorScheme, a member of class PointCloudColorMap. |

**Events:**

| Event | Description |
|-------|-------------|
| `PointCloudColorSchemeChanged` | This is PointCloudColorSchemeChanged, a member of class PointCloudColorMap. |

---

### `PointCloudColorRamp`
> This is class Autodesk.AutoCAD.DatabaseServices.PointCloudColorRamp.

**Constructors:**

- `PointCloudColorRamp()` — This is PointCloudColorRamp, a member of class PointCloudColorRamp.

**Properties:**

| Property | Description |
|----------|-------------|
| `Name` | This is Name, a member of class PointCloudColorRamp. |
| `NumColors` | This is NumColors, a member of class PointCloudColorRamp. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Color(Int32)` | This is Color, a member of class PointCloudColorRamp. |
| `SetColor(Int32, EntityColor)` | This is SetColor, a member of class PointCloudColorRamp. |
| `SetFrom(PointCloudColorRamp)` | This is SetFrom, a member of class PointCloudColorRamp. |
| `SetVisibility(Int32, Boolean)` | This is SetVisibility, a member of class PointCloudColorRamp. |
| `Visibility(Int32)` | This is Visibility, a member of class PointCloudColorRamp. |

---

### `PointCloudCrop`
> This class defines a cropping boundary for the PointCloudEx entity.

**Properties:**

| Property | Description |
|----------|-------------|
| `CropPlane` | Gets or sets the plane on which this cropping boundary is defined. |
| `CropType` | Gets or set the cropping boundary type for this object. |
| `Inside` | Gets or sets whether this cropping boundary is allowing points inside of itself or outside. |
| `Inverted` | Gets or sets whether this cropping region's results are to be inverted. |
| `Vertices` | Gets or sets the points array for point cloud crop boundary. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Clear` | Clears all cropping boundary information. |
| `Create(IntPtr)` | Creates a PointCloudCrop instance. |
| `Dispose` | This is Dispose, a member of class PointCloudCrop. |
| `IsValid` | Checks if this object represents a valid cropping boundary. |

---

### `PointCloudCropType`
> Defines the crop type.

---

### `PointCloudDefEx`
> The PointCloudDefEx object (or "point cloud extension definition object") controls the actual point cloud data associated with one or more PointCloudEx entities (or "point cloud extension entity").

**Constructors:**

- `PointCloudDefEx()` — This is PointCloudDefEx, a member of class PointCloudDefEx.

**Properties:**

| Property | Description |
|----------|-------------|
| `ActiveFileName` | Sets the active path name of the externally referenced point cloud file. |
| `defaultHeight` | Returns the default extent's height of the point cloud file. |
| `defaultLength` | Returns the default extent's length of the point cloud file. |
| `defaultWidth` | Returns the default extent's width of the point cloud file. |
| `EntityCount` | Returns the number of AcDbPointCloudEx entities in the current drawing. |
| `extents` | Gets the whole extents of attached point cloud. |
| `FileType` | Returns the file extension of this definition's point cloud file. |
| `SourceFileName` | Sets the pathname of a externally referenced point cloud file. |
| `totalPointsCount` | Returns the total point count for the point cloud file. |
| `totalRegionsCount` | Returns the total region count for the point cloud file. |
| `totalScansCount` | Returns the total scan count for the point cloud file. |

**Methods:**

| Method | Description |
|--------|-------------|
| `classVersion` | Returns the class version number that indicates which version of AcDbPointCloudEx this object rep... |
| `getAllRcsFilePaths` | Gets the list which contains all RCS filepath. |
| `getRcsFilePath(String)` | Gets the file path of specified RCS. |
| `load` | Loads point cloud data from the source point cloud file. |
| `unload` | Unloads all point cloud data in the AcDbPointCloudDefEx immediately, but does not delete the AcDb... |

---

### `PointCloudDispOptionOutOfRange`
> Defines the display options for the points which are out of intensity/elevation range.

---

### `PointCloudEx`
> The PointCloudEx entity (or "point cloud extension entity") works with the AcDbPointCloudDefEx object (or "point cloud extension definition object") to manage point cloud data inside AutoCAD.

**Constructors:**

- `PointCloudEx()` — This is PointCloudEx, a member of class PointCloudEx.

**Properties:**

| Property | Description |
|----------|-------------|
| `ActiveFileName` | Gets the active path name of the externally referenced point cloud file. |
| `CroppingInverted` | Gets or sets whether cropping on this entity is currently inverted. |
| `CurrentColorScheme` | Gets or sets the current color scheme name that corresponds to the current stylization mode. |
| `ElevationApplyToFixedRange` | Gets or sets whether or not the elevation range update dynamically as the extents of the limit bo... |
| `ElevationGradient` | Gets or sets whether show Elevation in gradient. |
| `ElevationOutOfRangeBehavior` | Gets or sets the current display option for any points which are out of elevation range. |
| `GeomExtents` | Geometry extents of point cloud. |
| `IntensityGradient` | Gets or sets whether show Intensity in gradient. |
| `IntensityOutOfRangeBehavior` | Gets or sets the current display option for the points which are out of intensity range. |
| `LimitBoxBound` | Gets the bound of limit box. |
| `Location` | Get or set the location in the drawing where the base point of the point cloud is attached. |
| `MinMaxElevation` | Get or sets the range (min/max values) of the elevation colorization range. |
| `MinMaxIntensity` | Gets or sets the range (min/max values) of the current intensity colorization range. |
| `NativeExtents` | Returns the non-translated native 3D extent of the point cloud in ECS, which is taken from point ... |
| `PointCloudDefExId` | Object Id of PointCloudDefEx. |
| `Rotation` | Gets or sets the rotation angle of the point cloud in the current UCS. |
| `Scale` | Gets or sets the scale factor of the point cloud. |
| `ShowCropped` | Gets or sets whether or not this entity should show the cropped point cloud. |
| `Stylization` | This is Stylization, a member of class PointCloudEx. |

**Methods:**

| Method | Description |
|--------|-------------|
| `addCroppingBoundary(PointCloudCrop)` | Adds a new cropping boundary to this point cloud entity. |
| `AttachPointCloud(String, Point3d, Double, Double, Database)` | Create a PointCloudEx entity. |
| `clearCropping` | Removes all cropping boundaries on this point cloud entity. |
| `findRegionItem(Int32)` | Gets the region item by its ID in the point cloud. |
| `findScanItem(String)` | Gets a scan item by the scan GUID in the point cloud. |
| `GetColorSchemeForStylization(PointCloudStylizationType)` | Returns the color scheme name based on the given stylization mode. |
| `getCroppingCount` | Returns the number of cropping boundaries that are set on this entity. |
| `getPointCloudCropping(Int32)` | Returns a cropping boundary by index, for editing. |
| `getPointCloudDataList` | Get the list of PointCloudItem, which includes the scan items and region items. |
| `HasProperty(PointCloudProperty)` | Gets the state if the point cloud contains intensity, classification, elevation, etc. |
| `removeLastCropping` | Removes most recently added cropping boundary from this point cloud entity. |
| `setAllRegionsVisibility(Boolean, Boolean)` | Sets whether or not all regions are visible. |
| `setAllScansVisibility(Boolean)` | Sets whether or not all scans are visible. |
| `SetColorSchemeForStylization(String, PointCloudStylizationType)` | Sets the current color scheme based on the given stylization mode. |
| `setRegionVisibility(Int32, Boolean)` | Sets whether or not a specified region is visible. This function can be used to set visibility of... |
| `setScanVisibility(String, Boolean)` | Sets whether or not a scan is visible. This method does nothing if the scan GUID does not exist. |
| `TransformBy(Matrix3d)` | Transform the PointCloudEx with the input matrix. |

---

### `PointCloudItem`
> Class point cloud item, which presents different type of point cloud elements, for example project, scan, region, etc.

**Constructors:**

- `PointCloudItem()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `CategoryId` | Gets or sets the type of the item. |
| `Guid` | Gets or sets the GUID of item. |
| `ItemId` | Gets or sets id of item. |
| `Name` | Gets or sets the name of item. |
| `ProjectName` | Gets or sets the name of project to which the current item belongs. |
| `Visibility` | Gets or sets the visibility of item. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Clone` | Clone a Point Cloud Item. |
| `CompareTo(PointCloudItem)` | Compare two current Point Cloud item to another and check whether they are the same. |
| `CreatePointCloudDataItemCollection(IntPtr)` | Build a point cloud item list from an array of AcPointCloudItem. |
| `ToCmdString` | Serialize the point cloud item to a string. |

---

### `PointCloudItemType`
> Describes the type of point cloud item.

---

### `PointCloudProperty`
> Defines the properties of point cloud data.

---

### `PointCloudPropertyState`
> Defines the current state of supported properties in the point cloud data.

---

### `PointCloudStylizationType`
> Defines colorization mode of the point cloud.

---

### `PointCoincidenceConstraint`
> This class represents a PointCoincidence (coincident) constraint node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `PointCoincidenceConstraint()` — Default constructor.

---

### `PointCurveConstraint`
> This class represents a PointCurve (coincident) constraint node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `PointCurveConstraint()` — Default constructor.

---

### `Poly2dType`
> This .NET class wraps the AcDb::Poly2dType ObjectARX enum.

---

### `Poly3dType`
> This .NET class wraps the AcDb::Poly3dType ObjectARX enum.

---

### `PolyFaceMesh`
> This .NET class wraps the AcDbPolyFaceMesh ObjectARX class.

**Constructors:**

- `PolyFaceMesh()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `NumFaces` | Accesses the number of faces in the PolyFaceMesh. |
| `NumVertices` | Accesses the number of point coordinate vertices in the vertex list of the PolyFaceMesh. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AppendFaceRecord(FaceRecord)` | This function appends the FaceRecord pointed to by toAppend to the end of the facelist of the Pol... |
| `AppendVertex(PolyFaceMeshVertex)` | This function appends the PolyFaceMeshVertex object pointed to by vertexToAppend to the end of th... |
| `GetEnumerator` | Returns an enumerator object for this collection. |

---

### `PolyFaceMeshVertex`
> This .NET class wraps the AcDbPolyFaceMeshVertex ObjectARX class.

**Constructors:**

- `PolyFaceMeshVertex(Point3d)` — Constructs an PolyFaceMeshVertex that uses position as the position point.
- `PolyFaceMeshVertex()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Position` | Accesses the WCS point value of this vertex. |

---

### `PolygonMesh`
> This .NET class wraps the AcDbPolygonMesh ObjectARX class.

**Constructors:**

- `PolygonMesh()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsMClosed` | Assesses if the PolygonMesh is closed in the M direction. |
| `IsNClosed` | Assesses if the PolygonMesh is closed in the N direction. |
| `MSize` | Accesses the vertex count in the M direction. |
| `MSurfaceDensity` | Accesses the surface density in the M direction. |
| `NSize` | Accesses the vertex count in the N direction. |
| `NSurfaceDensity` | Accesses the surface density in the N direction. |
| `PolyMeshType` | Accesses the PolyMeshType of the PolygonMesh. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AppendVertex(PolygonMeshVertex)` | This function appends the PolygonMeshVertex object pointed to by toAppend to the vertex list of t... |
| `GetEnumerator` | Returns an enumerator object for this collection. |
| `MakeMClosed` | This function sets the PolygonMesh to be closed in the M direction. |
| `MakeMOpen` | This function sets the PolygonMesh to be open in the M direction. |
| `MakeNClosed` | This function sets the PolygonMesh to be closed in the N direction. |
| `MakeNOpen` | This function sets the PolygonMesh to be open in the N direction. |
| `Straighten` | This function removes all spline-fit vertices and restores the original control point polygon mesh. |
| `SurfaceFit` | This function will fit a smooth surface to a control point mesh defined by vertices of this polyg... |

---

### `PolygonMeshVertex`
> This .NET class wraps the AcDbPolygonMeshVertex ObjectARX class.

**Constructors:**

- `PolygonMeshVertex(Point3d)` — Constructs a PolygonMeshVertex that uses position as the position point.
- `PolygonMeshVertex()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Position` | Accesses the WCS point value of this vertex. |
| `VertexType` | Accesses the Vertex3dType of this vertex. |

---

### `Polyline`
> This .NET class wraps the AcDbPolyline ObjectARX class.

**Constructors:**

- `Polyline(Int32)` — The Polyline dynamically allocates memory when vertices are added.
- `Polyline()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Closed` | Accesses whether the polyline should be closed (that is, there is a segment drawn from the last v... |
| `ConstantWidth` | Accesses the polyline's constant width. |
| `Elevation` | Accesses the distance of the polyline's plane from the WCS origin. |
| `HasBulges` | Assesses if the polyline has any bulge factors set for any of the segments. |
| `HasWidth` | Assesses if the polyline has any width values set for any of the segments. |
| `IsOnlyLines` | Assesses if there are only lines in the polyline. |
| `Length` | Accesses the total length of the polyline. |
| `Normal` | Accesses the normal (in WCS coordinates) to the plane containing the polyline. |
| `NumberOfVertices` | Accesses the number of vertices in the polyline. |
| `Plinegen` | If true, the polyline displays its linetype across vertices. |
| `Thickness` | Accesses the thickness (extrusion depth or height) of the polyline. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddVertexAt(Int32, Point2d, Double, Double, Double)` | Adds a vertex to the polyline. |
| `ConvertFrom(Entity, Boolean)` | Fills the Polyline with data from the Polyline2d pointed to by entity. entity must point to a Sim... |
| `ConvertTo(Boolean)` | Creates an Polyline2d from the Polyline and returns the newly created Polyline2d. If transferId i... |
| `GetArcSegment2dAt(Int32)` | If the segment at vertex index is an arc, then this function will fill in arc with the 2D arc inf... |
| `GetArcSegmentAt(Int32)` | If the segment at vertex index is an arc, then this function will fill in arc with the 3D arc inf... |
| `GetBulgeAt(Int32)` | Gets the bulge factor value at the index vertex. |
| `GetEndWidthAt(Int32)` | Returns the polyline segment ending width value for the polyline. |
| `GetLineSegment2dAt(Int32)` | If the segment at vertex index is a line, then this functions returns a representative 2D copy of... |
| `GetLineSegmentAt(Int32)` | If the segment at vertex index is a line, then this functions returns a representative 3D copy of... |
| `GetPoint2dAt(Int32)` | Returns the 2D location of the vertex index in the polyline's own object coordinate system (OCS). |
| `GetPoint3dAt(Int32)` | Returns the 3D location of the vertex index in World Coordinates. |
| `GetSegmentType(Int32)` | Returns the type of segment (SegType) that is headed by the vertex index. |
| `GetStartWidthAt(Int32)` | Returns the start width. |
| `MaximizeMemory` | "Decompresses" any memory compression that may currently be used by the polyline. |
| `MinimizeMemory` | Optimizes the memory usage of the polyline. |
| `OnSegmentAt(Int32, Point2d, Double)` | Determines whether or not pt2d (specified in the polyline's Entity Coordinate System) is on the s... |
| `RemoveVertexAt(Int32)` | Removes the vertex at index. |
| `Reset(Boolean, Int32)` | Resets the polyline's vertex data. If reuse is true, then the NumberOfVertices number of vertices... |
| `SetBulgeAt(Int32, Double)` | Sets bulge to be the bulge value for the index vertex. |
| `SetEndWidthAt(Int32, Double)` | Sets the end width for vertex index. |
| `SetPointAt(Int32, Point2d)` | Sets pt (in polyline OCS coordinates) to be the location of the index vertex. |
| `SetStartWidthAt(Int32, Double)` | Sets the start width for vertex index. |

---

### `Polyline2d`
> This .NET class wraps the AcDb2dPolyline ObjectARX class.

**Constructors:**

- `Polyline2d()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Closed` | Assesses if the polyline is to be closed (a line segment will be drawn between the last vertex an... |
| `ConstantWidth` | Accesses the width of the polyline. |
| `DefaultEndWidth` | Accesses the default polyline segment ending width value for the polyline. |
| `DefaultStartWidth` | Accesses the default polyline segment starting width value for the polyline. |
| `Elevation` | Accesses the elevation of the polyline. |
| `Length` | Accesses the total length of the polyline. |
| `LinetypeGenerationOn` | Assesses if linetype generation is turned on for the polyline. |
| `Normal` | Accesses the normal vector of the plane containing the polyline. |
| `PolyType` | Accesses the Poly2dType, which indicates the curve/spline-fit type for this polyline. |
| `Thickness` | Accesses the thickness for the polyline. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AppendVertex(Vertex2d)` | Appends the Vertex2d object to the vertex list of the polyline, establishes the polyline as the v... |
| `ConvertToPolyType(Poly2dType)` | Uses the SplineFit() and/or CurveFit() methods to convert the polyline to the type specified by t... |
| `CurveFit` | Creates a smooth curve consisting of pairs of arcs joining each pair of vertices. |
| `GetEnumerator` | Returns an enumerator object for this collection. |
| `InsertVertexAt(ObjectId, Vertex2d)` | Inserts the Vertex2d object pointed to by newVertex into the vertex list of the polyline just aft... |
| `InsertVertexAt(Vertex2d, Vertex2d)` | Inserts the Vertex2d object pointed to by newVertex into the vertex list of the polyline just aft... |
| `NonDBAppendVertex(Vertex2d)` | Appends the Vertex2d object to the vertex list of the polyline, establishes the polyline as the v... |
| `SplineFit` | Removes any existing spline or curve-fit vertices, converts all remaining vertices to spline-cont... |
| `Straighten` | Removes all spline and curve-fit vertices from the polyline and sets all remaining vertices to be... |
| `VertexPosition(Vertex2d)` | Returns the WCS coordinate position value of vert. |

---

### `Polyline3d`
> This .NET class wraps the AcDb3dPolyline ObjectARX class.

**Constructors:**

- `Polyline3d()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Closed` | Assesses if the polyline to be closed. |
| `Length` | Accesses the total length of the polyline. |
| `PolyType` | Accesses the Poly3dType, which indicates the spline-fit type for this 3D polyline. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AppendVertex(PolylineVertex3d)` | Appends the PolylineVertex3d object pointed to by vertexToAppend to the vertex list of the polyli... |
| `ConvertToPolyType(Poly3dType)` | Uses the SplineFit() method to convert the polyline to the type specified by the type argument va... |
| `GetEnumerator` | Returns an enumerator object for this collection. |
| `InsertVertexAt(ObjectId, PolylineVertex3d)` | Inserts the PolylineVertex3d object pointed to by newVertex into the vertex list of the polyline ... |
| `InsertVertexAt(PolylineVertex3d, PolylineVertex3d)` | Inserts the PolylineVertex3d object pointed to by newVertex into the vertex list of the polyline ... |
| `SplineFit` | Removes any existing spline or curve-fit vertices, converts all remaining vertices to spline-cont... |
| `Straighten` | Removes all spline and curve-fit vertices from the polyline or mesh and sets all remaining vertic... |

---

### `PolylineVertex3d`
> This .NET class wraps the AcDb3dPolylineVertex ObjectARX class.

**Constructors:**

- `PolylineVertex3d(Point3d)` — Constructs an PolylineVertex3d that uses position as the position point.
- `PolylineVertex3d()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Position` | Accesses the WCS point value of this vertex. |
| `VertexType` | Accesses the the Vertex3dType of this vertex. |

---

### `PolyMeshType`
> This .NET class wraps the AcDb::PolyMeshType ObjectARX enum.

---

### `Profile3d`
> This wraps the ObjectARX AcDb3dProfile class.

**Constructors:**

- `Profile3d(Profile3d)` — This wraps the ObjectARX AcDb3dProfile::AcDb3dProfile () method.
- `Profile3d(VertexRef)` — This wraps the ObjectARX AcDb3dProfile::AcDb3dProfile () method.
- `Profile3d(PathRef)` — This wraps the ObjectARX AcDb3dProfile::AcDb3dProfile () method.
- `Profile3d(FullSubentityPath)` — This wraps the ObjectARX AcDb3dProfile::AcDb3dProfile() method.
- `Profile3d(Entity)` — This wraps the ObjectARX AcDb3dProfile::AcDb3dProfile () method.
- `Profile3d()` — This wraps the ObjectARX AcDb3dProfile::AcDb3dProfile () method.

**Properties:**

| Property | Description |
|----------|-------------|
| `Entity` | This wraps the ObjectARX AcDb3dProfile::entity() and AcDb3dProfile::set() methods. |
| `IsClosed` | This wraps the ObjectARX AcDb3dProfile::isClosed () method. |
| `IsEdge` | This wraps the ObjectARX AcDb3dProfile::isEdge () method. |
| `IsFace` | This wraps the ObjectARXAcDb3dProfile::isFace () method. |
| `IsPlanar` | This wraps the ObjectARX AcDb3dProfile::isPlanar () method. |
| `IsSubent` | This wraps the ObjectARX AcDb3dProfile::isSubent () method. |
| `IsValid` | This wraps the ObjectARX AcDb3dProfile::isValid () method. |
| `ProfilePathRef` | This wraps the ObjectARX AcDb3dProfile::getPathRef() and AcDb3dProfile::set() methods. |
| `ProfileVertexRef` | This wraps the ObjectARX AcDb3dProfile::getVertexRef() and AcDb3dProfile::set() methods. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ConvertProfile(PathRef[])` | This wraps the ObjectARX AcDb3dProfile::convertProfile() method. |
| `ConvertProfile(Boolean, Boolean, Boolean, Boolean)` | This wraps the ObjectARX AcDb3dProfile::convertProfile() method. |
| `CopyFrom(Profile3d)` | This wraps the ObjectARX AcDb3dProfile::operator =() method. |

---

### `PropertiesOverrule`
> This .NET class wraps the ObjectARX class AcDbPropertiesOverrule.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetClassID(DBObject)` | This .NET method wraps the ObjectARX method AcDbPropertiesOverrule::getClassID(). |
| `List(Entity)` | This .NET method wraps the ObjectARX method AcDbPropertiesOverrule::list(). |
| `SetCustomFilter` | Enables the use of the IsApplicable method in determining whether an overrule applies. |
| `SetExtensionDictionaryEntryFilter(String)` | Enables the use of extension dictionary lookups to determine whether overrules apply. |
| `SetIdFilter(ObjectId[])` | Enables the use of id lookups to determine whether overrules apply. |
| `SetNoFilter` | Disables all of the filter methods (SetCustomFilter, SetExtensionDictionaryEntryFilter, SetIdFilt... |
| `SetXDataFilter(String)` | Enables the use of xdata in determining whether overrules apply. |

---

### `ProxyEntity`
> This .NET class wraps the AcDbProxyEntity ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `ApplicationDescription` | Accesses the string that represents the application description of the class stored within the pr... |
| `GraphicsMetafileType` | Accesses the value indicating what kind of data is in the proxy's graphics metafile (if it has one). |
| `OriginalClassName` | Accesses the string that is the C++ class name of the custom object stored in the proxy. |
| `OriginalDxfName` | Accesses the string that is the DXF name of the custom entity stored in the proxy. |
| `ProxyFlags` | Accesses the. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetReferences` | This function appends to the ids array all reference objectIds in the data of the custom entity c... |

---

### `ProxyObject`
> This .NET class wraps the AcDbProxyObject ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `ApplicationDescription` | Accesses the string that represents the application description of the class stored within the pr... |
| `OriginalClassName` | Accesses the class name of the custom object stored in the proxy. |
| `OriginalDxfName` | Accesses the DXF name of the custom object stored in the proxy. |
| `ProxyFlags` | Accesses the proxy edit flags bit settings for the class of the custom object contained in the pr... |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetReferences` | This function appends to the ids collection all reference objectIds in the data of the custom obj... |
| `ResurrectMeNow(ObjectId)` | If id represents a proxy object, and the application that defines the class of the object within ... |

---

### `ProxyResurrectionCompletedEventArgs`
> This class provides data for the ProxyResurrectionCompleted event of the database.

**Properties:**

| Property | Description |
|----------|-------------|
| `ApplicationName` | Accesses the name of the application. |
| `Ids` | Accesses the objects that were resurrected. |

---

### `RadialDimension`
> This .NET class wraps the AcDbRadialDimension ObjectARX class.

**Constructors:**

- `RadialDimension()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Center` | Accesses the center point (in WCS coordinates) of the curve being dimensioned. |
| `ChordPoint` | Accesses the point (in WCS coordinates) where the dimension line intersects the curve being dimen... |
| `LeaderLength` | Accesses the leader length. |

---

### `RadialDimensionLarge`
> This .NET class wraps the AcDbRadialDimensionLarge ObjectARX class.

**Constructors:**

- `RadialDimensionLarge()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Center` | Accesses the center point of the arc dimensioned by the jogged radius dimension. |
| `ChordPoint` | Accesses the chord point on the arc dimensioned by the jogged radius dimension. |
| `JogAngle` | Accesses the jog angle used by the jogged radius dimension. |
| `JogPoint` | Accesses the jog point used by the jogged radius dimension. |
| `OverrideCenter` | Accesses the overridden center point used by the jogged radius dimension. |

---

### `RadiusDiameterConstraint`
> This class represents a radius or diameter constraint node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `RadiusDiameterConstraint()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ConstrType` | Gets the constraint type of this constraint. |

---

### `RapidRTRenderSettings`
> Container for all properties relating to the rapid RT renderer.

**Constructors:**

- `RapidRTRenderSettings()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `FilterHeight` | Returns the filter height. |
| `FilterType` | Returns the filter type. |
| `FilterWidth` | Returns the filter width. |
| `LightingModel` | Returns the lighting model. |
| `RenderLevel` | Returns the render level. |
| `RenderTarget` | Return the render target. |
| `RenderTime` | Get the render time of the RapidRT render settings. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(RapidRTRenderSettings)` | Copy all the render settings from an AcDbRapidRTRenderSettings object. |

---

### `RapidRTRenderTarget`
> This is record RapidRTRenderSettings::RenderTarget.

---

### `RasterImage`
> This .NET class wraps the AcDbRasterImage ObjectARX class.

**Constructors:**

- `RasterImage()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Brightness` | Accesses the current brightness value of the image. |
| `ClipBoundaryType` | Accesses the current clip boundary type. |
| `Contrast` | Accesses the current contrast value of the image. |
| `DisplayOptions` | Accesses the image display options. |
| `Fade` | Accesses the current fade value of the image. |
| `Height` | Accesses the height of the raster image in drawing units. |
| `ImageDefId` | Accesses the objectId of an image entity's image definition object. |
| `ImageHeight` | Accesses the image's height. |
| `ImageTransparency` | Assesses if the image is transparent or not. |
| `ImageWidth` | Accesses the image's width. |
| `IsClipped` | Assesses if the image is clipped. |
| `Name` | Accesses the name of the image. |
| `Orientation` | Accesses the position and orientation of an image entity. |
| `Path` | Accesses the filename of the image. |
| `PixelToModelTransform` | Accesses an affine transformation from image source pixels to model coordinates. |
| `Position` | Accesses the insertion point. |
| `ReactorId` | Accesses the objectId of an image entity's reactor. |
| `Rotation` | Accesses the rotation in radians. |
| `Scale` | Accesses the effective XY scale factor for this image entity, expressed as image size in user uni... |
| `ShowImage` | Accesses the show parameter of the display options. |
| `Width` | Accesses the width of the raster image. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AssociateRasterDef(RasterImageDef)` | Associates the raster image def with this object. |
| `EnableReactors(Boolean)` | Assesses if reactors ought to be enabled or not. |
| `GetClipBoundary` | Returns a collection of clip boundary vertices in image pixel coordinates. |
| `GetVertices` | Returns the image frame vertices to it. |
| `ImageSize(Boolean)` | Gets the raw image size in pixels. (The image size is also available directly from the RasterImag... |
| `SetClipBoundary(Vector2d)` | Specifies a polygonal clip boundary. |
| `SetClipBoundaryToWholeImage` | Sets the clip boundary to coincide with the image borders. |

---

### `RasterImageDef`
> This .NET class wraps the AcDbRasterImageDef ObjectARX class.

**Constructors:**

- `RasterImageDef()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ActiveFileName` | Accesses the path name of the actual file being currently used to define the image. |
| `ColorDepth` | Accesses the number of bits per pixel for the source image data. |
| `FileDescCopy` | Accesses a copy to this object's Atil.FileReadDescriptor member. |
| `FileType` | Accesses the type of image file, such as BMP for a Windows bitmap. |
| `ImageModified` | Accesses the state of the internal "image data modified" flag, which is true if the image has bee... |
| `IsEmbedded` | Assesses if the image is embedded in the drawing file. |
| `IsLoaded` | Assesses if the image is loaded. Note Due to lazy loading, the image may not be physically loaded... |
| `Organization` | Accesses the pixel organization scheme of the source image file. |
| `ResolutionMMPerPixel` | Accesses the default physical size of a single image pixel in millimeters. |
| `ResolutionUnits` | Accesses the units in which the image resolution was specified in the source image file. |
| `SearchForActivePath` | This searches the local drives and network for a valid image file that matches the source file na... |
| `Size` | Accesses the raw image size in pixels. |
| `SourceFileName` | Accesses the path name of the externally referenced image file name. |
| `UndoStoreSize` | Accesses the current value of the Undo store size. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CloseImage` | Closes the associated image data object, and updates any changes to the image instances in AutoCAD. |
| `CreateImageDictionary(Database)` | Creates a new image dictionary if the function RasterImageDef.GetImageDictionary returns 0, indic... |
| `Embed` | This function is currently unimplemented, but may appear in a future release. |
| `GetEntityCount(Boolean)` | Returns the number of RasterImage entities in the current drawing that are dependent upon this ob... |
| `GetImageDictionary(Database)` | Returns the object ID of the image dictionary in the specified drawing database or 0 if the dicti... |
| `ImageCopy(Boolean)` | Creates a copy of the image data, and returns a pointer to it. Note Since the ATIL Engine doesn't... |
| `Load` | Enables "lazy loading" of the image pixel data from the source image file (specified by RasterIma... |
| `LocateActivePath` | Returns the path name of the actual file being currently used to define the image. |
| `OpenImage` | Returns the associated image data object for writing. |
| `SetImage(IntPtr, IntPtr, Boolean)` | Directly specifies an in-memory Atil.Image or a custom Atil.FileReadDescriptor to be used. Either... |
| `SuggestName(DBDictionary, String)` | Operates on the original image file name to produce a string as similar as possible to the origin... |
| `Unload(Boolean)` | Immediately unloads the image data in RasImageDef from the Image Engine's working memory, but doe... |
| `UpdateEntities` | Causes all the RasterImage entities in the current drawing that are dependent upon this object to... |

---

### `RasterVariables`
> This .NET class wraps the AcDbRasterVariables ObjectARX class.

**Constructors:**

- `RasterVariables()` — Constructs an RasterVariables object and initializes itself to default values.

**Properties:**

| Property | Description |
|----------|-------------|
| `ImageFrame` | Accesses the current image frame visibility setting. |
| `ImageQuality` | Accesses the current image display quality setting. |
| `UserScale` | Accesses the real-world unit representing one AutoCAD drawing unit. |

---

### `Ray`
> This .NET class wraps the AcDbRay ObjectARX class.

**Constructors:**

- `Ray()` — The default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `BasePoint` | Accesses the base point of the ray. |
| `SecondPoint` | Accesses the second alignment point. |
| `UnitDir` | Accesses the unit direction vector of the ray. |

---

### `Rectangle3d`
> This .NET class loosely wraps the CRectangle3d ObjectARX class.

**Constructors:**

- `Rectangle3d(Point3d, Point3d, Point3d, Point3d)` — Constructs a new rectangle.

**Properties:**

| Property | Description |
|----------|-------------|
| `LowerLeft` | Accesses the lower left point. |
| `LowerRight` | Accesses the lower right point. |
| `UpperLeft` | Accesses the upper left point. |
| `UpperRight` | Accesses the upper right point. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ToString` | Returns an equivalent string representation of this object. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |

---

### `RegAppTable`
> This .NET class wraps the AcDbRegAppTable ObjectARX class.

---

### `RegAppTableRecord`
> This .NET class wraps the AcDbRegAppTableRecord ObjectARX class.

**Constructors:**

- `RegAppTableRecord()` — Default constructor.

---

### `Region`
> This .NET class wraps the AcDbRegion ObjectARX class.

**Constructors:**

- `Region()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Area` | Accesses the surface area of the region. |
| `GeometricExtents` | Accesses the corner points (in WCS coordinates) of a box (with edges parallel to the WCS X, Y, an... |
| `IsNull` | Assesses if the region has no ShapeManager object within itself. |
| `Normal` | Accesses the normal vector of the region. |
| `NumChanges` | Accesses the number of changes that have occurred to this region since it was first created. |
| `Perimeter` | Accesses the perimeter length (in drawing units) of the region. |
| `UsesGraphicsCache` | This property is a wrapper for the AcDbRegion::usesGraphicsCache() method which is used by AutoCA... |

**Methods:**

| Method | Description |
|--------|-------------|
| `AreaProperties(Point3d, Vector3d, Vector3d)` | This function calculates the area properties of the Region. |
| `BooleanOperation(BooleanOperationType, Region)` | Performs Boolean operation between this region and otherRegion. |
| `CreateFromCurves(DBObjectCollection)` | Overloads for the Region.CreateFromCurves method. |

---

### `RegionAreaProperties`
> This class encapsulates the data returned by the AcDbRegion::getAreaProp()ObjectARX function.

**Properties:**

| Property | Description |
|----------|-------------|
| `Area` | Returns the area of the Region. |
| `Centroid` | Returns the centroid point of the Region. |
| `Extents` | Returns the extents of the Region. |
| `MomentsOfInertia` | Returns the moments of inertia of the Region. |
| `Perimeter` | Returns the perimeter of the Region. |
| `PrincipalMoments` | Returns the principal moments of the Region. |
| `ProductOfInertia` | Returns the product of inertia of the Region. |
| `RadiiOfGyration` | Returns the radii of gyration of the Region. |

---

### `RenderEnvironment`
> This .NET class wraps the AcDbRenderEnvironment ObjectARX class.

**Constructors:**

- `RenderEnvironment()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Distances` | Accesses the near and far distances of the fog effect. |
| `EnvironmentImageEnabled` | Assesses whether to use an image for the environment. |
| `EnvironmentImageFileName` | Accesses the full path and file name of the environment image. |
| `FogBackgroundEnabled` | Assesses whether the fog affects the background. |
| `FogColor` | Accesses the color of the fog effect. |
| `FogDensity` | Accesses the density of the fog effect. |
| `FogEnabled` | Assesses whether a fog effect is enabled. |

---

### `RenderGlobal`
> This .NET class wraps the AcDbRenderGlobal ObjectARX class.

**Constructors:**

- `RenderGlobal()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Dimensions` | Accesses the dimensions of the rendered image. |
| `HighInfoLevel` | Assesses whether settings/statistics are shown in higher level of detail in the user interface. |
| `PredefinedPresetsFirst` | Assesses whether predefined (factory) presets appear before the user-defined presets in the user ... |
| `ProcedureAndDestination` | Accesses the type of view content to render (the procedure) and the desired output target for ren... |
| `SaveEnabled` | Assesses whether to save an image to disk after rendering. |
| `SaveFileName` | Accesses the full path and file name of the value returned by SaveEnabled. |

---

### `RenderSettings`
> This .NET class wraps the AcDbRenderSettings ObjectARX class.

**Constructors:**

- `RenderSettings()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `BackFacesEnabled` | Assesses whether back-facing faces are rendered. |
| `Description` | Accesses the description of the render settings. |
| `DiagnosticBackgroundEnabled` | Assesses whether the diagnostic (checker) background is used for rendering. |
| `DisplayIndex` | Accesses the display index of this render setting. |
| `IsPredefined` | Specifies if the settings are predefined or not. |
| `MaterialsEnabled` | Assesses whether materials are used per-object. |
| `Name` | Accesses the user-defined name of the render settings. |
| `PreviewImageFileName` | Accesses the full path and file name of the preview image. |
| `ShadowsEnabled` | Assesses whether shadows are rendered or not. |
| `TextureSampling` | Assesses whether sampling (filtering) of image textures is on or off. |

---

### `ResultBuffer`
> This .NET class wraps the resbuf ObjectARX struct.

**Constructors:**

- `ResultBuffer()` — Default constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(Object)` | Adds value to the end of this ResultBuffer's list. |
| `Add(TypedValue)` | If value can be coerced to type TypedValue , then it is added to the end of this ResultBuffer's l... |
| `AsArray` | This method returns an array of typed values representing the nodes in the resbuf chain. |
| `Create(IntPtr, Boolean)` | This method creates a managed ResultBuffer object from an unmanaged resbuf pointer. |
| `Equals(Object)` | Returns true if this object is identical to the argument object.. |
| `GetEnumerator` | Returns an enumerator object for this ResultBuffer object. |
| `GetHashCode` | Returns the hash code for this object. |
| `op_Equality(ResultBuffer, ResultBuffer)` | Returns true if a equals b. |
| `op_Inequality(ResultBuffer, ResultBuffer)` | Returns true if a does not equal b. |
| `ToString` | Returns an equivalent string representation of this object. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString(String, IFormatProvider)` | Returns an equivalent string representation of this object, in a specific format, with the cultur... |

---

### `ResultBufferEnumerator`
> This enumerator walks the linked list of an underlying resbuf ObjectARX structure.

**Properties:**

| Property | Description |
|----------|-------------|
| `Current` | Accesses the current item. |

**Methods:**

| Method | Description |
|--------|-------------|
| `MoveNext` | Advances this enumerator to the next node in the ResultBuffer list, or to the first node if the c... |
| `Reset` | Sets the current ResultBuffer node to null. |

---

### `RevolvedSurface`
> This .NET class wraps the AcDbRevolvedSurface ObjectARX class.

**Constructors:**

- `RevolvedSurface()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AxisDirection` | Accesses the axis direction. |
| `AxisPoint` | Accesses the axis point around which the entity will be revolved. |
| `RevolveAngle` | Accesses the angle of revolution, in radians. |
| `RevolveEntity` | Accesses the entity which is being revolved. |
| `RevolveOptions` | Accesses the revolve options for this surface. |
| `RevolveProfile` | This wraps the ObjectARX AcDbRevolvedSurface::revolveProfile() method. |
| `StartAngle` | Accesses the starting angle. |

---

### `RevolveOptions`
> This .NET class wraps the AcDbRevolveOptions ObjectARX class.

**Constructors:**

- `RevolveOptions(RevolveOptions)` — Copy constructor.
- `RevolveOptions()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `CloseToAxis` | Accesses the close to axis option. |
| `DraftAngle` | Accesses the draft angle in radians. |
| `TwistAngle` | Accesses the angle by which the profile will be twisted as it revolves around the axis in radians. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CheckRevolveCurve(Entity, Point3d, Vector3d, Boolean)` | Checks whether the entity is valid for revolve operation. This function is called by CreateRevolv... |
| `Clone` | Clones the object. |

---

### `RevolveOptionsBuilder`
> This class is used to edit the properties of the RevolveOptions class, which is an immutable value type.

**Constructors:**

- `RevolveOptionsBuilder(RevolveOptions)` — Copy constructor.
- `RevolveOptionsBuilder()` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `CloseToAxis` | Accesses the close to axis option. |
| `DraftAngle` | Accesses the draft angle in radians. |
| `TwistAngle` | Accesses the angle by which the profile will be twisted as it revolves around the axis. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ToRevolveOptions` | Accesses the starting angle. |

---

### `RevolveOptionsCheckRevolveCurveOut`
> This class encapsulates the values output by the RevolveOptions.CheckRevolveCurve() method.

**Constructors:**

- `RevolveOptionsCheckRevolveCurveOut()` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Closed` | Assesses whether the region is closed. |
| `EndPointsOnAxis` | Assesses whether whether the curve is open and its endpoints lie on the axis of revolution. |
| `Planar` | Assesses whether the curve is planar. |

---

### `RigidSetTypeInfo`
> Rigid set type.

---

### `RotatedDimension`
> This class wraps the AcDbRotatedDimension ObjectARX class.

**Constructors:**

- `RotatedDimension()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `DimLinePoint` | Accesses the definition point (in WCS coordinates) that specifies where the dimension line will b... |
| `Oblique` | Accesses the extension line obliquing angle (in radians) for the dimension. |
| `Rotation` | Accesses the dimension's rotation angle in radians. |
| `XLine1Point` | Accesses the dimension to use (in WCS coordinates) as the definition point that's used as the sta... |
| `XLine2Point` | Accesses the definition point (in WCS coordinates) that's used as the start point for the second ... |

---

### `RotationAngle`
> This .NET class wraps the AcDb::RotationAngle ObjectARX enum.

---

### `RowType`
> This .NET enum wraps the AcDb::RowType ObjectARX enum.

---

### `SaveType`
> This .NET enum wraps the AcDb::SaveType ObjectARX enum.

---

### `Section`
> This .NET class wraps the AcDbSection ObjectARX class.

**Constructors:**

- `Section(Point3dCollection, Vector3d, Vector3d)` — Constructor.
- `Section(Point3dCollection, Vector3d)` — Constructs a section plane using the specified points and vector.
- `Section()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `BottomPlane` | Returns the BottomPlane property value. |
| `Boundary` | Assesses the section plane that is bounded by the section line, two side lines, and a back line. |
| `Elevation` | Specifies elevation of the plane. |
| `HasJogs` | Returns if the section has jogs. |
| `IndicatorFillColor` | Returns the fill color of the section plane indicator. |
| `IndicatorTransparency` | Returns the transparency value for the section plane indicator. |
| `IsLiveSectionEnabled` | Returns true if live sectioning is enabled in the section plane. |
| `IsSlice` | Specifies if a section object is a slice type. |
| `Name` | Returns the name of the section plane. |
| `Normal` | Returns the normal vector. |
| `NumVertices` | Returns the number of vertices on the section line of the section plane. |
| `SectionPlaneOffset` | Returns the section plane offset distance. |
| `Settings` | Returns the setting property value. |
| `State` | Returns the state of this section object. |
| `ThicknessDepth` | Returns the thickness depth of a slice type section. |
| `TopPlane` | Returns TopPlane property value. |
| `VerticalDirection` | Returns a unit vector specifying the vertical direction of the section plane. |
| `Vertices` | Returns the 3D vertices of the section plane. |
| `ViewingDirection` | Returns a unit vector that specifies the viewing direction of the section plane. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddVertex(Int32, Point3d)` | Inserts or adds a new vertex to the section plane. |
| `CreateJog(Point3d)` | Creates a jog in the section plane at the specified point. |
| `GenerateSectionGeometry(Entity, Array, Array, Array, Array, Array)` | Generates 2D or 3D section geometry. |
| `GetVertex(Int32)` | Gets the position of the specified vertex. |
| `GetVertices(Point3dCollection)` | Returns all section plane vertices in the pts array. |
| `Height(SectionHeight)` | Returns the height of the section plane above or below the section line. |
| `HitTest(Point3d)` | Performs a hit test on the section plane and returns the result. |
| `RemoveVertex(Int32)` | Removes a vertex from the section plane. |
| `SetHeight(SectionHeight, Double)` | Sets the height of the section plane above or below the section line. |
| `SetVertex(Int32, Point3d)` | Sets the position of the specified vertex. |

---

### `SectionGeneration`
> This .NET class wraps the AcDbSectionSettings::Generation ObjectARX enum.

---

### `SectionGeometry`
> This .NET enum wraps the AcDbSectionSettings::Geometry ObjectARX enum.

---

### `SectionHeight`
> This .NET class wraps the AcDbSection::Height ObjectARX enum.

---

### `SectionHitTestInfo`
> This class is a container for the hit test information returned by DatabaseServices.Section.HitTest()> .

**Constructors:**

- `SectionHitTestInfo()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Index` | Returns the zero-based index of the segment on the section line, which passes near or through the... |
| `PtOnSegment` | Returns the pointer to receive the actual point on the section plane geometry, or null if this is... |
| `SubItem` | Returns or null if this is not required. |

---

### `SectionManager`
> This .NET class wraps the AcDbSectionManager ObjectARX class.

**Constructors:**

- `SectionManager()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `LiveSection` | Gets the currently enabled live section plane in the database. |
| `NumSections` | Returns the number of section planes in the database. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetEnumerator` | Returns an enumerator for this collection. |
| `GetSection(String)` | Gets the section plane in the database by name. |
| `GetUniqueSectionName(String)` | Gets a unique section plane name. |

---

### `SectionSettings`
> This .NET class wraps the AcDbSectionSettings ObjectARX class.

**Constructors:**

- `SectionSettings()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `CurrentSectionType` | Returns the current section type set in the section plane, expressed as an SectionSettings.Sectio... |

**Methods:**

| Method | Description |
|--------|-------------|
| `Color(SectionType, SectionGeometry)` | Returns the color of the specified section geometry. |
| `DestinationBlock(SectionType)` | Returns the ID of the block which will be replaced during section generation when the generation ... |
| `DestinationFile(SectionType)` | Returns the output file name to which the generated section will be written when the generation o... |
| `DivisionLines(SectionType, SectionGeometry)` | Returns the visibility of division lines in the specified section geometry. |
| `EdgeTransparency(SectionType, SectionGeometry)` | Returns the edge transparency of the specified section geometry. |
| `FaceTransparency(SectionType, SectionGeometry)` | Returns the face transparency of the specified section geometry. |
| `GenerationOptions(SectionType)` | Returns the section generation options flag expressed as an Generation> enumerator. |
| `GetHatchPatternName(SectionType, SectionGeometry)` | Gets the hatch pattern name of the specified section geometry. |
| `GetHatchPatternType(SectionType, SectionGeometry)` | Gets the hatch pattern type of the specified section geometry. |
| `GetSourceObjects(SectionType, ObjectIdCollection)` | Gets the source object IDs which are used to generate the section when the generation option is S... |
| `HatchAngle(SectionType, SectionGeometry)` | Returns the hatch angle of the specified section geometry. |
| `HatchScale(SectionType, SectionGeometry)` | Returns the hatch scale of the specified section geometry. |
| `HatchSpacing(SectionType, SectionGeometry)` | Returns the hatch spacing of the specified section geometry. |
| `HatchVisibility(SectionType, SectionGeometry)` | Returns the visibility of hatch in the specified section geometry. |
| `HiddenLine(SectionType, SectionGeometry)` | Returns the hidden line visibility of the specified section geometry. |
| `Layer(SectionType, SectionGeometry)` | Returns the layer name of the specified section geometry. |
| `Linetype(SectionType, SectionGeometry)` | Returns the linetype of the specified section geometry. |
| `LinetypeScale(SectionType, SectionGeometry)` | Returns the linetype scale of the specified section geometry. |
| `LineWeight(SectionType, SectionGeometry)` | Returns the line weight of the specified section geometry. |
| `PlotStyleName(SectionType, SectionGeometry)` | Returns the plot style name of the specified section geometry. |
| `Reset(SectionType)` | Resets the settings for the specified section type to defaults based on the section type nSecType... |
| `Reset` | Resets the settings for all section types. |
| `SetDestinationBlock(SectionType, ObjectId)` | Sets the block name that will be replaced during section generation when the generation option is... |
| `SetDestinationFile(SectionType, String)` | Sets the output file name to which the generated section will be written when the generation opti... |
| `SetDivisionLines(SectionType, SectionGeometry, Boolean)` | Sets the division line visibility of the specified section geometry. |
| `SetEdgeTransparency(SectionType, SectionGeometry, Int32)` | Sets the edge transparency of the specified section geometry. |
| `SetFaceTransparency(SectionType, SectionGeometry, Int32)` | Sets the face transparency of the specified section geometry. |
| `SetGenerationOptions(SectionType, SectionGeneration)` | Sets the generation options flag. |
| `SetHatchAngle(SectionType, SectionGeometry, Double)` | Sets the hatch angle of the specified section geometry. |
| `SetHatchPatternName(SectionType, SectionGeometry, String)` | Sets the hatch pattern name of the specified section geometry. |
| `SetHatchPatternType(SectionType, SectionGeometry, HatchPatternType)` | Sets the hatch pattern type of the specified section geometry. |
| `SetHatchScale(SectionType, SectionGeometry, Double)` | Sets the hatch scale of the specified section geometry. |
| `SetHatchSpacing(SectionType, SectionGeometry, Double)` | Sets the hatch spacing of the specified section geometry. |
| `SetHatchVisibility(SectionType, SectionGeometry, Boolean)` | Sets the hatch visibility of the specified section geometry. |
| `SetHiddenLine(SectionType, SectionGeometry, Boolean)` | Sets the hidden line visibility of the specified section geometry. |
| `SetLayer(SectionType, SectionGeometry, String)` | Sets the layer of the specified section geometry. |
| `SetLinetype(SectionType, SectionGeometry, String)` | Sets the linetype of the specified section geometry. |
| `SetLinetypeScale(SectionType, SectionGeometry, Double)` | Sets the linetype scale of the specified section geometry. |
| `SetPlotStyleName(SectionType, SectionGeometry, String)` | Sets the plot style name of the specified section geometry. |
| `SetSourceObjects(SectionType, ObjectIdCollection)` | Sets the source object IDs, which are used to generate a section when the generation option is So... |
| `SetVisibility(SectionType, SectionGeometry, Boolean)` | Sets the visibility of the specified section geometry. |
| `Visibility(SectionType, SectionGeometry)` | Returns true if the specified section geometry is visible, or false if it is not visible. |

---

### `SectionState`
> This .NET class wraps the AcDbSection::State ObjectARX class.

---

### `SectionSubItem`
> This .NET class wraps the AcDbSection::SubItem ObjectARX class.

---

### `SectionSymbol`
> The SectionSymbol class represents the section view symbol entity used by model documentation views in association with a Viewport entity.

**Constructors:**

- `SectionSymbol()` — Constructor for the SectionSymbol class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Identifier` | The identifier of the section symbol. |
| `IsHalfSection` | A flag indicating whether the section symbol annotates is associated to a half section view. |
| `IsViewDirectionLeft` | A flag indicating whether the view direction is to the left. |
| `Scale` | The scale of the section symbol entity. |
| `SectionPointsCount` | The number of points in the section symbol. |
| `SymbolStyleId` | The object ID of the SectionViewStyle object associated with this entity. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddSectionPoint(Point3d, Double)` | This .NET method wraps the ObjectARX method. |
| `GetBulgeAt(Int32)` | Gets the section point bulge factor at the specified index (zero-based). |
| `GetLabelNameAt(Int32)` | Gets the label at the point identified by the specified index. |
| `GetLabelOffsetAt(Int32)` | Gets the offset vector for the section symbol point at the specified index. |
| `GetLabelOffsets` | Gets all of the label offset vectors for the section symbol. |
| `GetSectionPointAt(Int32)` | Gets the section point at the specified index (zero-based). |
| `GetSectionPoints` | Gets a collection of all the section points. |
| `RemoveSectionPointAt(Int32)` | This .NET method wraps the ObjectARX method. |
| `SetLabelNameAt(Int32, String)` | This .NET method wraps the ObjectARX method. |
| `SetLabelOffsetAt(Int32, Vector3d)` | This .NET method wraps the ObjectARX method. |
| `SetLabelOffsets(Vector3dCollection)` | This .NET method wraps the ObjectARX method.For internal use only. |
| `SetSectionPointAt(Int32, Point3d, Double)` | This .NET method wraps the ObjectARX method. |

---

### `SectionType`
> This .NET enum wraps the AcDbSectionSettings::SectionType ObjectARX enum.

---

### `SectionViewArrowDirection`
> The type defining section view symbol arrowhead direction.

---

### `SectionViewIdentifierPosition`
> The type of identifier positioning.

---

### `SecurityActions`
> This enumeration encapsulates a corresponding ObjectARX enum that is used by the SecurityParams ObjectARX struct.

---

### `SecurityAlgorithm`
> This enumeration lists the available security algorithms for use in AutoCAD drawings.

---

### `SecurityParameters`
> This .NET class wraps the SecurityParams ObjectARX struct.

**Constructors:**

- `SecurityParameters()` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Action` | Accesses the. |
| `Algorithm` | Returns the algorithm identifier; must be SECURITYPARAMS_ALGID_RC4. |
| `Comment` | Returns the comment to be included with the signature. |
| `Issuer` | Returns the name of the certificate (digital ID) issuer. |
| `Password` | Returns the password, formatted as a zero-terminated "wide-char" string. |
| `ProviderName` | Returns the name of the cryptography provider. |
| `SerialNumber` | Returns the serial number of the certificate (digital ID). |
| `Subject` | Returns the name of the certificate (digital ID) subject. |
| `TimeServer` | Returns the name of the time server used for timestamping. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `op_Equality(SecurityParameters, SecurityParameters)` | Returns true if a equals b. |
| `op_Inequality(SecurityParameters, SecurityParameters)` | Returns true if a does not equal b. |
| `ToString` | Returns an equivalent string representation of this object. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |

---

### `SegmentType`
> This .NET class wraps the AcDbPolyline::SegType ObjectARX class.

---

### `SelectType`
> This .NET class wraps the AcDb::SelectType ObjectARX class.

---

### `SequenceEnd`
> This .NET class wraps the AcDbSequenceEnd ObjectARX class.

**Constructors:**

- `SequenceEnd()` — Constructor.

---

### `ShadePlotResLevel`
> This .NET class wraps the AcDbPlotSettings::ShadePlotResLevel ObjectARX class.

---

### `ShadePlotType`
> This .NET class wraps the AcDbViewport::ShadePlotType ObjectARX class.

---

### `Shape`
> This .NET class wraps the AcDbShape ObjectARX class.

**Constructors:**

- `Shape(Point3d, Double, Double, Double)` — Copy constructor.
- `Shape()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Name` | Returns the name of the shape. |
| `Normal` | Returns the normal vector of the plane containing the shape. |
| `Oblique` | Returns the oblique angle of the shape. |
| `Position` | Returns the insertion point of the shape in WCS coordinates. |
| `Rotation` | Returns the rotation angle of the shape. |
| `ShapeIndex` | Returns the object ID of the font symbol table record containing this shape's SHX font. |
| `ShapeNumber` | Returns the number of the shape. |
| `Size` | Returns the height of the shape. |
| `StyleId` | Returns the object ID of the font symbol table record containing this shape's SHX font. |
| `Thickness` | Returns the thickness of the shape. |
| `WidthFactor` | Returns the width factor (sometimes referred to as the relative X-scale factor). |

---

### `SkyBackground`
> This is class Autodesk.AutoCAD.DatabaseServices.SkyBackground.

**Constructors:**

- `SkyBackground()` — This is SkyBackground, a member of class SkyBackground.

**Properties:**

| Property | Description |
|----------|-------------|
| `SunId` | This is SunId, a member of class SkyBackground. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetDrawableType` | This is GetDrawableType, a member of class SkyBackground. |

---

### `Solid`
> This .Net class wraps AcDbSolid ObjectARX class.

**Constructors:**

- `Solid(Point3d, Point3d, Point3d)` — This constructor uses pointer1-pointer3 as the first three points for the solid and then uses pointer2 as the fourth point as well.
- `Solid(Point3d, Point3d, Point3d, Point3d)` — This constructor uses pointer1-pointer4 as the four points for the solid.
- `Solid()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Normal` | Returns the unit normal vector of the plane containing the solid. |
| `Thickness` | Returns the thickness of the solid. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetPointAt(Int16)` | Fills the output value of the desired point with the value of the point in the solid whose index ... |
| `SetPointAt(Int16, Point3d)` | Sets the index'th point in the solid to the pointValue. |

---

### `Solid3dMassProperties`
> This class encapsulates the data returned by the 3dSolid.getMassProp()ObjectARX function.

**Constructors:**

- `Solid3dMassProperties(Int32)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Centroid` | Returns the centroid of the solid. |
| `Extents` | Returns the extents (bounding box) of the solid. |
| `MomentsOfIntertia` | Returns the X, Y, and Z moments of inertia of the solid. |
| `PrincipalMoments` | Returns the X, Y, and Z principal moments of the solid. |
| `ProductsOfIntertia` | Returns the X, Y, and Z products of inertia of the solid. |
| `RadiiOfGyration` | Returns the X, Y, and Z radii of gyration of the solid. |
| `Volume` | Returns the volume of the solid. |

---

### `SolidBackground`
> This .NET class wraps the AcDbSolidBackground ObjectARX class.

**Constructors:**

- `SolidBackground()` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Color` | Access the solid. |

---

### `SourceType`
> The type of the source of the data for the model documentation view.

---

### `Spline`
> This class implements the AutoCAD SPLINE entity.

**Constructors:**

- `Spline(Point3dCollection, Vector3d, Vector3d, KnotParameterizationEnum, Int32, Double)` — This wraps AcDbSpline::AcDbSpline() method.
- `Spline(Point3dCollection, Boolean, KnotParameterizationEnum, Int32, Double)` — Creates a spline that attempts to fit a curve to the array of points within the tolerance fitTolerance.
- `Spline(Point3dCollection, KnotParameterizationEnum, Int32, Double)` — This wraps AcDbSpline::AcDbSpline() method.
- `Spline(Point3d, Vector3d, Vector3d, Double, Double, Double)` — This constructor creates a spline initialized to be an elliptical arc.
- `Spline(Point3dCollection, Vector3d, Vector3d, Int32, Double)` — Creates a spline that attempts to fit an order degree curve to the array of points within the tolerance fitTolerance.
- `Spline(Point3dCollection, Int32, Double)` — Creates a spline that attempts to fit an order degree curve to the array of points within the tolerance fitTolerance.
- `Spline()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Degree` | Returns the degree of the spline's polynomial representation. |
| `EndFitTangent` | Returns the start point and end point tangent vectors in WCS coordinates. |
| `FitData` | Returns all the fit points (in WCS coordinates), fit tolerance, and, if tangents exist, the start... |
| `FitTolerance` | Returns the tolerance value used for curve fitting. |
| `HasFitData` | Returns true if and only if the spline has fit data associated with it. |
| `IsNull` | Returns true if this Spline object does not have an gelib object within it. |
| `IsPlanar` | Returns true if the object lies completely within a plane. |
| `IsRational` | Returns true if and only if the spline is rational. |
| `NumControlPoints` | Returns the number of control points in the spline. |
| `NumFitPoints` | Returns the number of fit points associated with the spline. |
| `NurbsData` | Replaces any existing spline data with the data passed in via NurbsData parameters. |
| `StartFitTangent` | Returns the start point of tangent vector in WCS coordinates. |
| `Type` | This wraps AcDbSpline::type() and AcDbSpline::setType() methods. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ElevateDegree(Int32)` | Increases the degree (which is the same as the order -1) of the spline to newDegree. |
| `GetControlPointAt(Int32)` | Returns the value of the control point at position index in the list of control points. |
| `GetFitPointAt(Int32)` | Returns the value of the fit point at position index. |
| `InsertControlPointAt(Double, Point3d, Double)` | This wraps the ObjectARX AcDbSpline::insertControlPointAt() method. |
| `InsertFitPointAt(Int32, Point3d)` | Adds point to the list of fit points and refits the spline. |
| `InsertKnot(Double)` | Inserts a new knot into the spline at the location on the spline defined by value. |
| `ModifyPositionAndTangent(Double, Point3d, Vector3d)` | Adjusts the location and tangent of a point on the spline curve with the given parameter. |
| `PurgeFitData` | Purges the fit data if the spline is a fitted spline. |
| `Rebuild(Int32, Int32)` | This wraps the ObjectARX AcDbSpline::rebuild() method. |
| `RemoveControlPointAt(Int32)` | This wraps the ObjectARX AcDbSpline::removeControlPointAt() method. |
| `RemoveFitPointAt(Int32)` | Removes the fit point at index in the list of fit points of the spline and refits the spline. |
| `SetControlPointAt(Int32, Point3d)` | Sets point (in WCS coordinates) to be the control point at the index position in the control poin... |
| `SetFitPointAt(Int32, Point3d)` | Sets point (in WCS coordinates) to be the fit point at the index position in the fit points list ... |
| `SetWeightAt(Int32, Double)` | Changes the weight of the point at the index location in the control points array to weight. |
| `ToPolyline(UInt32, Boolean, Boolean)` | Generates a polyline to approximate a spline without using PLINETYPE and PLINECONVERTMODE. The re... |
| `ToPolyline(Boolean, Boolean)` | Generates a polyline to approximate a spline. |
| `ToPolyline(UInt32)` | Generates a polyline to approximate a spline. |
| `ToPolyline` | Generates a polyline to approximate a spline. |
| `ToPolylineWithPrecision(Int32, Boolean, Boolean)` | Generates a polyline to approximate a spline without using PLINETYPE and PLINECONVERTMODE. The re... |
| `ToPolylineWithPrecision(Int32)` | Generates a polyline to approximate a spline. |
| `UpdateFitData` | Updates the fit data of the spline. |
| `WeightAt(Int32)` | Returns the weight of the control point at index. |

---

### `SplineType`
> This wraps AcDbSpline::SplineType enumeration.

---

### `StandardScaleType`
> This .NET class wraps the AcDbPlotSettings::stdScaleType ObjectARX class.

---

### `StdScaleType`
> This .NET enum wraps AcDbPlotSettings::stdScaleType> ObjectARX enum.

---

### `SubentityGeometry`
> A simple class that just keeps geometry of a vertex or edge subentity.

**Constructors:**

- `SubentityGeometry(Curve3d)` — Constructor initializing with an edge subnetity.
- `SubentityGeometry(Point3d)` — Constructor initializing with a vertex subentity.
- `SubentityGeometry()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Curve` | Gets a reference to the curve of the edge subentity. |
| `Point` | Gets the coordinates of the vertex subentity. |
| `Type` | Gets the SubentityType of the subentity. |

---

### `SubentityOverrule`
> This .NET class wraps the ObjectARX class AcDbSubentityOverrule.

**Methods:**

| Method | Description |
|--------|-------------|
| `AddSubentPaths(Entity, FullSubentityPath[])` | This .NET method wraps the ObjectARX method AcDbSubentityOverrule::addSubentPaths(). |
| `DeleteSubentPaths(Entity, FullSubentityPath[])` | This .NET method wraps the ObjectARX method AcDbSubentityOverrule::deleteSubentPaths(). |
| `GetCompoundObjectTransform(Entity)` | This .NET method wraps the ObjectARX method AcDbSubentityOverrule::getCompoundObjectTransform(). |
| `GetGripPointsAtSubentPath(Entity, FullSubentityPath, GripDataCollection, Double, Int32, Vector3d, GetGripPointsFlags)` | This .NET method wraps the ObjectARX method AcDbSubentityOverrule::getGripPointsAtSubentPath(). |
| `GetGsMarkersAtSubentPath(Entity, FullSubentityPath)` | This .NET method wraps the ObjectARX method AcDbSubentityOverrule::getGsMarkersAtSubentPath(). |
| `GetSubentClassId(Entity, FullSubentityPath)` | This .NET method wraps the ObjectARX method AcDbSubentityOverrule::getSubentClassId(). |
| `GetSubentPathGeomExtents(Entity, FullSubentityPath)` | This .NET method wraps the ObjectARX method AcDbSubentityOverrule::getSubentPathGeomExtents(). |
| `GetSubentPathsAtGsMarker(Entity, SubentityType, IntPtr, Point3d, Matrix3d, ObjectId[])` | This .NET method wraps the ObjectARX method AcDbSubentityOverrule::getSubentPathsAtGsMarker(). |
| `MoveGripPointsAtSubentPaths(Entity, FullSubentityPath[], GripDataCollection, Vector3d, MoveGripPointsFlags)` | This .NET method wraps the ObjectARX method AcDbSubentityOverrule::moveGripPointsAtSubentPaths(). |
| `OnSubentGripStatusChanged(Entity, GripStatus, FullSubentityPath)` | This .NET method wraps the ObjectARX method AcDbSubentityOverrule::subentGripStatus(). |
| `SetCustomFilter` | Enables the use of the IsApplicable method in determining whether an overrule applies. |
| `SetExtensionDictionaryEntryFilter(String)` | Enables the use of extension dictionary lookups to determine whether overrules apply. |
| `SetIdFilter(ObjectId[])` | Enables the use of id lookups to determine whether overrules apply. |
| `SetNoFilter` | Disables all of the filter methods (SetCustomFilter, SetExtensionDictionaryEntryFilter, SetIdFilt... |
| `SetXDataFilter(String)` | Enables the use of xdata in determining whether overrules apply. |
| `SubentPtr(Entity, FullSubentityPath)` | This .NET method wraps the ObjectARX method AcDbSubentityOverrule::subentPtr(). |
| `TransformSubentPathsBy(Entity, FullSubentityPath[], Matrix3d)` | This .NET method wraps the ObjectARX method AcDbSubentityOverrule::transformSubentPathsBy(). |

---

### `SubentityType`
> This .NET enum wraps the AcDb::SubentType ObjectARX enum.

---

### `SubentRef`
> This wraps the ObjectARX AcDbSubentRef class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Entity` | This wraps the ObjectARXAcDbSubentRef::entity() method. |
| `SubentId` | This wraps the ObjectARX AcDbSubentRef::subentId() method. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(SubentRef)` | This wraps the ObjectARX AcDbSubentRef::operator =(const AcDbSubentRef&amp;) method. |
| `CreateEntity` | This wraps the ObjectARX AcDbSubentRef::createEntity() method. |

---

### `Sun`
> This .NET class wraps the AcDbSun ObjectARX class.

**Constructors:**

- `Sun()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Altitude` | Returns the altitude of the Sun object. |
| `Azimuth` | Returns the azimuth of the Sun object. |
| `DateTime` | Returns the date and the time for the Sun Angle Calculator. |
| `Intensity` | Returns the intensity of the Sun object. |
| `IsDaylightSavingsOn` | Gets the Daylight Savings On/Off option for the Sun Angle Calculator. |
| `IsOn` | Gets the Sun's on/off state. |
| `ShadowParameters` | Returns the shadow parameters: shadow type, mapsize, softness, and on/off. |
| `SkyParameters` | Provides access to sky parameters for this light. |
| `SunColor` | Gets the Sun's color. |
| `SunDirection` | Returns the direction (vector) of the sunlight, from the sun to the model. |

---

### `SurfaceTrimInfo`
> This wraps the ObjectARX AcDbSurfaceTrimInfo class.

**Constructors:**

- `SurfaceTrimInfo()` — This wraps the ObjectARX AcDbSurfaceTrimInfo::AcDbSurfaceTrimInfo() method.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsCurve` | This wraps the ObjectARX AcDbSurfaceTrimInfo::isCurve() method. |
| `ProjVector` | This wraps the ObjectARX AcDbSurfaceTrimInfo::projVector() and AcDbSurfaceTrimInfo::setProjVector... |
| `Relation` | This wraps the ObjectARX AcDbSurfaceTrimInfo::relation() and AcDbSurfaceTrimInfo::setRelation () ... |
| `ToolBodyId` | This wraps the ObjectARX AcDbSurfaceTrimInfo::toolBodyId() and AcDbSurfaceTrimInfo::setToolBodyId... |

---

### `SweepOptionsAlignOption`
> This .NET class wraps the AcDbSweepOptions::AlignOption ObjectARX enum.

---

### `SweptSurface`
> This .NET class wraps the AcDbSweptSurface ObjectARX class.

**Constructors:**

- `SweptSurface()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Bank` | The sweep face or curve will be banked along the sweep path. |
| `PathEntity` | Returns the sweep path of this surface. |
| `PathLength` | Returns the length of the path curve. |
| `PathProfile` | This wraps the ObjectARXAcDbSweptSurface::pathProfile() method. |
| `ProfileRotation` | Specifies angle sweep of profile object. |
| `ScaleAlongPath` | Specifies scaling of profile object. |
| `SweepEntity` | Returns the sweep entity that describes this surface. |
| `SweepOptions` | Returns the sweep options associated with this surface. |
| `SweepProfile` | This wraps the ObjectARX AcDbSweptSurface::sweepProfile() method. |
| `TwistAlongPath` | Specifies rotation of profile object. |

---

### `SymbolTable`
> This .NET class wraps the AcDbSymbolTable ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `IncludingErased` | Returns erased SymbolTable entries in addition to any entries already present. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetEnumerator` | Returns an enumerator object for this collection. |
| `Has(ObjectId)` | This function returns true if the table contains a record with an ObjectId that matches id. |
| `Has(String)` | This function returns true if the table contains a record with a name that matches key. |

---

### `SymbolTableEnumerator`
> This .NET class wraps the AcDbSymbolTableIterator ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Current` | Returns the objectId of the current symbol table entry. |

**Methods:**

| Method | Description |
|--------|-------------|
| `MoveNext` | Increments the enumerator to the next entry. |
| `Reset` | Resets the enumerator. |

---

### `SymbolTableRecord`
> This .NET class wraps the AcDbSymbolTableRecord ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsDependent` | Returns true when the SymbolTableRecord is a dependent (that is, part of) of an attached xref dra... |
| `IsResolved` | Returns true if the SymbolTableRecord is part of an xref which has been successfully "resolved" (... |
| `Name` | Returns the name of the symbol table record. |

---

### `SymbolUtilityServices`
> This .NET class wraps the Services ObjectARX class within the AcDbSymbolUtilities namespace.

**Properties:**

| Property | Description |
|----------|-------------|
| `BlockModelSpaceName` | Returns the string used as the value for the predefined symbol record. |
| `BlockPaperSpaceName` | Returns the string used as the value for the predefined symbol record. |
| `LayerDefpointsName` | Returns the string used as the value for the predefined symbol record. |
| `LayerZeroName` | Returns the string used as the value for the predefined symbol record. |
| `LinetypeByBlockName` | Returns the string used as the value for the predefined symbol record. |
| `LinetypeByLayerName` | Returns the string used as the value for the predefined symbol record. |
| `LinetypeContinuousName` | Returns the string used as the value for the predefined symbol record. |
| `RegAppAcadName` | Returns the string used as the value for the predefined symbol record. |
| `TextStyleStandardName` | Returns the string used as the value for the predefined symbol record. |
| `ViewportActiveName` | Returns the string used as the value for the predefined symbol record. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetBlockModelSpaceId(Database)` | Returns the ObjectId of the predefined symbol table record for the specified database. |
| `GetBlockNameFromInsertPathName(String)` | Extract a suitable block name from a pathname. |
| `GetBlockPaperSpaceId(Database)` | Returns the ObjectId of the predefined symbol table record for the specified database. |
| `GetInsertPathNameFromBlockName(String)` | This function copies the string pointed to by blockName (or an empty string if blockName is null)... |
| `GetLayerDefpointsId(Database)` | Returns the ObjectId of the predefined symbol table record for the specified database. |
| `GetLayerZeroId(Database)` | Returns the ObjectId of the predefined symbol table record for the specified database. |
| `GetLinetypeByBlockId(Database)` | Returns the ObjectId of the predefined symbol table record for the specified database. |
| `GetLinetypeByLayerId(Database)` | Returns the ObjectId of the predefined symbol table record for the specified database. |
| `GetLinetypeContinuousId(Database)` | Returns the ObjectId of the predefined symbol table record for the specified database. |
| `GetMaxSymbolNameLength(Boolean, Boolean)` | Returns the maximum allowed length for symbol names, if applicable. Compatibility Mode (Value for... |
| `GetPathNameFromSymbolName(String, String)` | This function copies the string pointed to by symbolName (or an empty string if symbolName is nul... |
| `GetRegAppAcadId(Database)` | Returns the ObjectId of the predefined symbol table record for the specified database. |
| `GetSymbolNameFromPathName(String, String)` | Extracts a suitable symbol name from a path name. |
| `GetTextStyleStandardId(Database)` | Returns the ObjectId of the predefined symbol table record for the specified database. |
| `IsBlockLayoutName(String)` | Returns true if the name is a name of a layout’s block-table record or the name of the main paper... |
| `IsBlockModelSpaceName(String)` | Returns true if name matches a predefined symbol name. |
| `IsBlockPaperSpaceName(String)` | Returns true if name matches a predefined symbol name. |
| `IsCompatibilityMode(Database)` | Retrieve the EXTNAMES setting of the specified database. |
| `IsLayerDefpointsName(String)` | Returns true if name matches a predefined symbol name. |
| `IsLayerZeroName(String)` | Returns true if name matches a predefined symbol name. |
| `IsLinetypeByBlockName(String)` | Returns true if name matches a predefined symbol name. |
| `IsLinetypeByLayerName(String)` | Returns true if name matches a predefined symbol name. |
| `IsLinetypeContinuousName(String)` | Returns true if name matches a predefined symbol name. |
| `IsRegAppAcadName(String)` | Returns true if name matches a predefined symbol name. |
| `IsTextStyleStandardName(String)` | Returns true if name matches a predefined symbol name. |
| `IsViewportActiveName(String)` | Returns true if name matches a predefined symbol name. |
| `MakeDependentName(String, String)` | Performs the necessary concatenation of the specified drawing name and symbol name to create a de... |
| `PreValidateSymbolName(String, Boolean)` | Perform any "pre-validation" steps on a string that will be validated as a symbol name: Normalize... |
| `RepairPreExtendedSymbolName(String, Boolean)` | This method returns a "repaired" copy of the specified string. The method uses the same symbol na... |
| `RepairSymbolName(String, Boolean)` | This method returns a "repaired" copy of the specified string. The method uses the same symbol na... |
| `ValidateCompatibleSymbolName(String, Boolean, Boolean, Boolean)` | Validates name as a symbol name. If name is valid, it is then checked to see if it is within any ... |
| `ValidatePreExtendedSymbolName(String, Boolean)` | This method validates name according to the rules for legacy (AutoCAD Release 14 and earlier) sym... |
| `ValidateSymbolName(String, Boolean)` | This method validates name according to the rules for extended (AutoCAD 2000 and later) symbol na... |

---

### `SymmetricConstraint`
> This class represents a Symmetric constraint node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `SymmetricConstraint()` — Default constructor.

---

### `TableBreakFlowDirection`
> This .NET class wraps the AcDb::TableBreakFlowDirection ObjectARX class.

---

### `TableBreakOptions`
> This .NET class wraps the AcDb::TableBreakOptions ObjectARX class.

---

### `TableCellType`
> This enumeration defines the types of cells in a table.

---

### `TableContent`
> This .NET class wraps the AcDbTableContent ObjectARX class.

**Constructors:**

- `TableContent()` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `TableStyleId` | Returns the table style id. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetCellStyle(Int32, Int32)` | Gets the cell style of cell, row, or column. |
| `GetColumnWidth(Int32)` | Returns the column width. |
| `GetRowHeight(Int32)` | Returns the row height. |
| `SetCellStyle(Int32, Int32, String)` | Sets the cell style of cell, row, or column. |
| `SetColumnWidth(Int32, Double)` | Sets the column width. |
| `SetRowHeight(Int32, Double)` | Sets the row height. |

---

### `TableCopyOptions`
> This .NET enum wraps AcDb::TableCopyOption ObjectARX enum.

---

### `TableEnumerator`
> This .NET class wraps the AcDbTableIterator ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Current` | Input cell at which to position the iterator. |

**Methods:**

| Method | Description |
|--------|-------------|
| `MoveNext` | Returns true if the target moves to next row, column or cell. |
| `Reset` | Resets the current target row, column or cell. |

---

### `TableEnumeratorOption`
> This .NET class wraps the AcDb::TableIteratorOption ObjectARX class.

---

### `TableFillOptions`
> This .NET enum wraps AcDb::TableFillOption ObjectARX enum.

---

### `TableHitTestInfo`
> This class encapsulates the data returned in the output parameters of the Table.hitTest() ObjectARX function.

**Properties:**

| Property | Description |
|----------|-------------|
| `Column` | Returns column index of the selected cell. |
| `Row` | Returns column index of the selected cell. |
| `Type` | Returns the type of table hit test performed. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ToString` | Returns an equivalent string representation of this object. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |

---

### `TableHitTestType`
> This enumeration lists the possible results of a Table hit test.

---

### `TableStyle`
> This .NET class wraps the AcDbTableStyle ObjectARX class.

**Constructors:**

- `TableStyle()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `BitFlags` | Accesses an integer representing the operation bit SetFlowDirection flags set for the TableStyle ... |
| `CellStyles` | Accesses the cell styles in the table style. |
| `Description` | Accesses the description of the table style. |
| `FlowDirection` | Accesses the flow direction of the table. |
| `HorizontalCellMargin` | Accesses the horizontal cell margin value used by the table style. |
| `IsHeaderSuppressed` | Assesses if the header is suppressed. |
| `IsTitleSuppressed` | Assesses if the title is suppressed. |
| `Name` | Accesses the name of the table style. |
| `Template` | Accesses the ID of the Template object in the table style. |
| `VerticalCellMargin` | Accesses the vertical cell margin value used by the table style. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Alignment(RowType)` | Returns the cell alignment for a given row type of the table style object. |
| `BackgroundColor(RowType)` | Returns the background color for a given row type of the table style object. |
| `CellClass(String)` | Returns the cell classification value for the specified cell style. |
| `Color(RowType)` | Returns the text color for a given row type of the table style object. |
| `DataType(RowType)` | Returns the data type for a given row type of the table style object. |
| `Format(RowType)` | Returns the string format for a given row type of the table style object. |
| `GridColor(GridLineType, RowType)` | Returns the grid color for a given grid line type of the table style object. |
| `GridDoubleLineSpacing(GridLineType, String)` | Gets the grid double line spacing in the specified cell style. |
| `GridLineStyle(GridLineType, String)` | Gets the grid line style of the specified cell style. |
| `GridLinetype(GridLineType, String)` | Gets the grid double line spacing in the specified cell style. |
| `GridLineWeight(GridLineType, RowType)` | Returns the grid color for a given grid line weight of the table style object. |
| `GridVisibility(GridLineType, RowType)` | Returns the grid color for a given grid line visibility of the table style object. |
| `IsBackgroundColorNone(RowType)` | Returns true if the background color for a given row type of the table style object is set to no ... |
| `Margin(CellMargins, String)` | This .NET method wraps the ObjectARX method AcDbTableStyle::margin(). |
| `PostTableStyleToDatabase(Database, String)` | Adds a table style to the specified database. |
| `SetAlignment(CellAlignment, Int32)` | Sets the cell alignment for the specified cell style. |
| `SetBackgroundColorNone(Boolean, Int32)` | Enables or disables the background color for the specified row types. Different row types can be ... |
| `SetFormat(String, RowType)` | Sets the format string of the specified cell style. |
| `SetGridDoubleLineSpacing(Double, GridLineType, String)` | Sets the grid double line spacing in the specified cell style. |
| `SetGridLinetype(ObjectId, GridLineType, String)` | Sets the grid double line spacing in the specified cell style. |
| `SetGridLineWeight(LineWeight, Int32, Int32)` | Sets the lineweight for the specified grid line types and row types. |
| `SetGridVisibility(Boolean, Int32, Int32)` | Sets the grid visibility for the specified grid line types and row types. Different grid line and... |
| `SetMargin(CellMargins, Double, String)` | This .NET method wraps the ObjectARX method AcDbTableStyle::setMargin(). |
| `SetTextHeight(Double, String)` | This is SetTextHeight, a member of class TableStyle. |
| `SetTextHeight(Double, Int32)` | Sets the text height for the specified row types. |
| `SetTextStyle(ObjectId, String)` | Sets the text style for a cell style. |
| `SetTextStyle(ObjectId, Int32)` | Sets the table object to use the TextStyleTableRecord specified by ID for the specified row types. |
| `TextHeight(String)` | This is TextHeight, a member of class TableStyle. |
| `TextHeight(RowType)` | Returns the text height for a given row type of the table style object. |
| `TextStyle(String)` | Returns the textstyle id of the specified cell style. |
| `TextStyle(RowType)` | Returns the object ID of the text style for a given row type currently referenced by the TableSty... |
| `UnitType(RowType)` | Gets the unit type. |

---

### `TableStyleFlags`
> This .NET class wraps the AcDb::TableStyleFlags ObjectARX class.

---

### `TableStyleOverride`
> This .NET class wraps the AcDbTable::TableStyleOverrides ObjectARX class.

---

### `TableTemplate`
> This .NET class wraps the AcDbTableTemplate ObjectARX class.

**Constructors:**

- `TableTemplate(Table, TableCopyOptions)` — Copy constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `Capture(Table, TableCopyOptions)` | Captures table template. |
| `CreateTable(TableCopyOptions)` | Creates a table template. |

---

### `TangentConstraint`
> This class represents a Tangent constraint node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `TangentConstraint()` — Default constructor.

---

### `TextAlignment`
> This is record Autodesk.AutoCAD.DatabaseServices.TextAlignment.

---

### `TextAlignmentType`
> This .NET enum wraps the AcDbMLeaderStyle::TextAlignmentType ObjectARX enum.

---

### `TextAngleType`
> This .NET class wraps the AcDbMLeaderStyle::TextAngleType ObjectARX class.

---

### `TextAttachmentDirection`
> This .NET enum wraps the ObjectARX enum AcDbMLeaderStyle::TextAttachmentDirection.

---

### `TextAttachmentType`
> This .NET class wraps the AcDbMLeaderStyle::TextAttachmentType ObjectARX enum.

---

### `TextEditor`
> This wraps the ObjectARX AcDbTextEditor class.

**Properties:**

| Property | Description |
|----------|-------------|
| `ActualHeight` | This wraps the ObjectARX AcDbTextEditor::actualHeight() method. |
| `ActualWidth` | This wraps the ObjectARX AcDbTextEditor::actualWidth() method. |
| `Attachment` | Gets and sets the attachment point for the editor. |
| `AutoCAPS` | Gets and sets the auto CAPS flag. |
| `AutoListEnabled` | This wraps the ObjectARX AcDbTextEditor::autolistEnabled() and AcDbTextEditor::setAutolistEnabled... |
| `Columns` | This wraps the ObjectARX AcDbTextEditor::columns() method. |
| `Cursor` | This wraps the ObjectARX AcDbTextEditor::cursor() method. |
| `DefaultStackAlignment` | Gets and sets the default stack alignment for selection object. |
| `DefaultStackScale` | Gets and sets the default stack scale factor for selection object. |
| `DefinedHeight` | Gets and sets the defined height for the editor. |
| `DefinedWidth` | Gets and sets the defined width for the editor. |
| `EndOfText` | This wraps the ObjectARX AcDbTextEditor::endOfText() method. |
| `FontCount` | This wraps the ObjectARX AcDbTextEditor::getFontCount() method. |
| `IsAnnotativeStyle` | Indicates whether the current text editor style is annotative. |
| `NumberingEnabled` | Gets and sets the flag to enable all the paragraphs numbering. |
| `Paragraphs` | Gets the TextEditorParagraph array of TextEditor. |
| `Selection` | This wraps the ObjectARX AcDbTextEditor::selection() method. |
| `StackCount` | This wraps the ObjectARX AcDbTextEditor::stackCount() method. |
| `StartOfText` | This wraps the ObjectARX AcDbTextEditor::startOfText() method. |
| `Style` | Gets and sets the current text editor text style object Id. |
| `StyleCount` | This wraps the ObjectARX AcDbTextEditor::getStyleCount() method. |
| `TabOnlyDelimiter` | This wraps the ObjectARX AcDbTextEditor::tabOnlyDelimiter() and AcDbTextEditor::setTabOnlyDelimit... |
| `TextHeight` | Gets and sets the text height for the editor. |
| `VerticalSHX` | This wraps the ObjectARX AcDbTextEditor::isVerticalSHX() method. |
| `VerticalTTF` | This wraps the ObjectARX AcDbTextEditor::isVerticalTTF() method. |
| `Wipeout` | This wraps the ObjectARX AcDbTextEditor::wipeout() method. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ClearSelection` | This wraps the ObjectARX AcDbTextEditor::clearSelection() method. |
| `CreateTextEditor(MText)` | This wraps the ObjectARX AcDbTextEditor::createDbTextEditor() method. |
| `GetFont(Int32)` | This wraps the ObjectARX AcDbTextEditor::getFontName() and AcDbTextEditor::isTrueTypeFont() methods. |
| `MakeSelection(TextEditorLocation, TextEditorLocation)` | This wraps the ObjectARX AcDbTextEditor::makeSelection() method. |
| `Redraw` | This wraps the ObjectARX AcDbTextEditor::redraw() method. |
| `SelectAll` | This wraps the ObjectARX AcDbTextEditor::selectAll() method. |

---

### `TextEditorColumn`
> This wraps the ObjectARX AcDbTextEditorColumn class.

**Properties:**

| Property | Description |
|----------|-------------|
| `EndOfText` | This wraps the ObjectARX AcDbTextEditorColumn::endOfText() method. |
| `Height` | Gets and sets the height of the column object. |
| `StartOfText` | This wraps the ObjectARX AcDbTextEditorColumn::startOfText() method. |

---

### `TextEditorColumns`
> This wraps the ObjectARX AcDbTextEditorColumns class.

**Properties:**

| Property | Description |
|----------|-------------|
| `AutoHeight` | Gets and sets the flag of auto height for all the column objects. |
| `Count` | Gets and sets the count of the column objects in text editor. |
| `Gutter` | Gets and sets the gutter value of the column object in editor. |
| `IsFlowReversed` | Gets and sets if the flows of all the column objects in editor are reversed. |
| `MaxCount` | This wraps the ObjectARX AcDbTextEditorColumns::maxCount() method. |
| `TotalWidth` | Gets and sets the total width for all the column objects in editor. |
| `Type` | Gets and sets the type for the column object. |
| `Width` | Gets and sets the width of the column object in editor. |

---

### `TextEditorCursor`
> This wraps the ObjectARX AcDbTextEditorCursor class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Column` | This wraps the ObjectARX AcDbTextEditorCursor::column() method. |
| `Location` | Gets and sets the current cursor location. |
| `Paragraph` | This wraps the ObjectARX AcDbTextEditorCursor::paragraph() method. |

---

### `TextEditorLocation`
> This wraps the ObjectARX AcDbTextEditorLocation class.

---

### `TextEditorParagraph`
> This wraps the ObjectARX AcDbTextEditorParagraph class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Alignment` | Gets and sets the alignment type for the paragraph. |
| `EndOfText` | This wraps the ObjectARX AcDbTextEditorParagraph::endOfText() method. |
| `FirstIndent` | Gets and sets the first indent value for the paragraph. |
| `LeftIndent` | Gets and sets the left indent value for the paragraph. |
| `LineSpaceFactor` | Gets and sets the line space factor for the paragraph. |
| `LineSpaceStyle` | Gets and sets the line space style for the paragraph. |
| `MaxLineSpacingFactor` | This wraps the ObjectARX AcDbTextEditorParagraph::maxLineSpacingFactor() method. |
| `MaxSpacingValue` | Maximum allowable after/before space value. |
| `MinLineSpacingFactor` | This wraps the ObjectARX AcDbTextEditorParagraph::minLineSpacingFactor() method. |
| `MinSpacingValue` | Minimum allowable after/before space value. |
| `ParaNumberingType` | Gets and sets the numbering type for the paragraph. |
| `RightIndent` | Gets and sets the right indent value for the paragraph. |
| `SpaceAfter` | Gets and sets the after space for the paragraph. |
| `SpaceBefore` | Gets and sets the before space for the paragraph. |
| `StartOfText` | This wraps the ObjectARX AcDbTextEditorParagraph::startOfText() method. |
| `TabsCount` | This wraps the ObjectARX AcDbTextEditorParagraph::tabsCount() method. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddTab(TextEditorParagraphTab)` | This wraps the ObjectARX AcDbTextEditorParagraph::addTab() method. |
| `ContinueNumbering` | This wraps the ObjectARX AcDbTextEditorParagraph::continueNumbering() method. |
| `GetTab(Int32)` | This wraps the ObjectARX AcDbTextEditorParagraph::getTab() method. |
| `RemoveTab(TextEditorParagraphTab)` | This wraps the ObjectARX AcDbTextEditorParagraph::removeTab() method. |
| `RestartNumbering` | This wraps the ObjectARX AcDbTextEditorParagraph::restartNumbering() method. |

---

### `TextEditorParagraphTab`
> This wraps the ObjectARX AcDbTextEditorParagraphTab class.

**Properties:**

| Property | Description |
|----------|-------------|
| `DecimalChar` | Gets and sets the paragraph tab decimal char. |
| `Offset` | Gets and sets the paragraph tab off set value. |
| `Type` | Gets and sets the tab type. |

---

### `TextEditorSelection`
> This wraps the ObjectARX AcDbTextEditorSelection class.

**Properties:**

| Property | Description |
|----------|-------------|
| `CanChangeCase` | This wraps the ObjectARX AcDbTextEditorSelection::canChangeCase() method. |
| `CanStack` | This wraps the ObjectARX AcDbTextEditorSelection::canStack() method. |
| `CanUnStack` | This wraps the ObjectARX AcDbTextEditorSelection::canUnStack() method. |
| `FieldObject` | This wraps the ObjectARX AcDbTextEditorSelection::field() method. |
| `Paragraphs` | This wraps the ObjectARX AcDbTextEditorSelection::paragraph() method. |
| `SelectionString` | This wraps the ObjectARX AcDbTextEditorSelection::getSelectionText() method. |
| `SingleFieldSelected` | This wraps the ObjectARX AcDbTextEditorSelection::singleFieldSelected() method. |
| `SingleStackSelected` | This wraps the ObjectARX AcDbTextEditorSelection::singleStackSelected() method. |
| `StackSettings` | Gets and sets the selected stack object. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CanSupportFont(Font)` | This wraps the ObjectARX AcDbTextEditorSelection::fontSupported() method. |
| `CanSupportLanguage(Int32)` | This wraps the ObjectARX AcDbTextEditorSelection::languageSupported() method. |
| `ChangeToLowercase` | This wraps the ObjectARX AcDbTextEditorSelection::changeToLowercase() method. |
| `ChangeToUppercase` | This wraps the ObjectARX AcDbTextEditorSelection::changeToUppercase() method. |
| `CombineParagraphs` | This wraps the ObjectARX AcDbTextEditorSelection::combineParagraphs() method. |
| `ConvertToPlainText` | This wraps the ObjectARX AcDbTextEditorSelection::convertToPlainText() method. |
| `RemoveAllFormatting` | This wraps the ObjectARX AcDbTextEditorSelection::removeAllFormatting() method. |
| `RemoveCharacterFormatting` | This wraps the ObjectARX AcDbTextEditorSelection::removeCharacterFormatting() method. |
| `RemoveParagraphFormatting` | This wraps the ObjectARX AcDbTextEditorSelection::removeParagraphFormatting() method. |
| `Stack` | This wraps the ObjectARX AcDbTextEditorSelection::stack() method. |
| `UnStack` | This wraps the ObjectARX AcDbTextEditorSelection::unStack() method. |
| `UpdateField` | This wraps the ObjectARX AcDbTextEditorSelection::updateField() method. |

---

### `TextEditorSelectionbase`
> This wraps the ObjectARX AcDbTextEditorSelectionBase class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Bold` | Gets and sets the bold property for the current selection or cursor. |
| `Bold` | Gets and sets the bold property for the current selection or cursor. |
| `Color` | Gets and sets the color for the current selection or cursor. |
| `Color` | Gets and sets the color for the current selection or cursor. |
| `FlowAlignment` | Gets and sets the flow alignment for the current selection or cursor. |
| `FlowAlignment` | Gets and sets the flow alignment for the current selection or cursor. |
| `Font` | Gets and sSets the font for the current selection or cursor. |
| `Font` | Gets and sSets the font for the current selection or cursor. |
| `Height` | Gets and sets the text height for the current selection or cursor. |
| `Height` | Gets and sets the text height for the current selection or cursor. |
| `Italic` | Gets and sets the italic property for the current selection or cursor. |
| `Italic` | Gets and sets the italic property for the current selection or cursor. |
| `Language` | Gets and sets the language for the current selection or cursor. |
| `Language` | Gets and sets the language for the current selection or cursor. |
| `MaxObliqueAngle` | This wraps the ObjectARX AcDbTextEditorSelectionBase::maxObliqueAngle() method. |
| `MaxTrackingFactor` | This wraps the ObjectARX AcDbTextEditorSelectionBase::maxTrackingFactor() method. |
| `MaxWidthScale` | This wraps the ObjectARX AcDbTextEditorSelectionBase::maxWidthScale() method. |
| `MinObliqueAngle` | This wraps the ObjectARX AcDbTextEditorSelectionBase::minObliqueAngle() method. |
| `MinTrackingFactor` | This wraps the ObjectARX AcDbTextEditorSelectionBase::minTrackingFactor() method. |
| `MinWidthScale` | This wraps the ObjectARX AcDbTextEditorSelectionBase::minWidthScale() method. |
| `ObliqueAngle` | Gets and sets the oblique angle for the current selection or cursor. |
| `ObliqueAngle` | Gets and sets the oblique angle for the current selection or cursor. |
| `Overline` | Gets and sets the overline property for the current selection or cursor. |
| `Overline` | Gets and sets the overline property for the current selection or cursor. |
| `Strikethrough` | Get current strikethrough state. |
| `Strikethrough` | Get current strikethrough state. |
| `TrackingFactor` | Gets and sets the tracking factor for the current selection or cursor. |
| `TrackingFactor` | Gets and sets the tracking factor for the current selection or cursor. |
| `Underline` | Gets and sets the underline property for the current selection or cursor. |
| `Underline` | Gets and sets the underline property for the current selection or cursor. |
| `WidthScale` | Gets and sets the width scale factor for the current selection or cursor. |
| `WidthScale` | Gets and sets the width scale factor for the current selection or cursor. |

**Methods:**

| Method | Description |
|--------|-------------|
| `InsertColumnBreak` | This wraps the ObjectARX AcDbTextEditorSelectionBase::insertColumnBreak() method. |
| `InsertColumnBreak` | This wraps the ObjectARX AcDbTextEditorSelectionBase::insertColumnBreak() method. |
| `InsertString(String)` | This wraps the ObjectARX AcDbTextEditorSelectionBase::insertString() method. |
| `InsertString(String)` | This wraps the ObjectARX AcDbTextEditorSelectionBase::insertString() method. |

---

### `TextEditorStack`
> This wraps the ObjectARX AcDbTextEditorStack class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Bottom` | Gets and sets the stack bottom string. |
| `DecimalChar` | Gets and sets the stack decimal char. |
| `FlowAlign` | Gets and sets the stack flow alignment. |
| `MaxStackScale` | This wraps the ObjectARX AcDbTextEditorStack::maxStackScale() method. |
| `MinStackScale` | This wraps the ObjectARX AcDbTextEditorStack::minStackScale() method. |
| `Scale` | Gets and sets the stack scale factor. |
| `Top` | Gets and sets the stack top string. |
| `Type` | Gets and sets the stack type. |

---

### `TextEditorWipeout`
> This wraps the ObjectARX AcDbTextEditorWipeout class.

**Properties:**

| Property | Description |
|----------|-------------|
| `BackgroundFillColor` | Gets and sets the background fill color. |
| `BackgroundFillEnabled` | Gets and sets the flag to enable the background fill. |
| `BackgroundScaleFactor` | Gets and sets the background scale factor. |
| `MaxBackgroundScaleFactor` | This wraps the ObjectARX AcDbTextEditorWipeout::maxBackgroundScaleFactor() method. |
| `MinBackgroundScaleFactor` | This wraps the ObjectARX AcDbTextEditorWipeout::minBackgroundScaleFactor() method. |
| `UseBackgroundColor` | Gets and sets the flag to use the background color. |

---

### `TextHorizontalMode`
> This .NET enum wraps the AcDb::TextHorzMode ObjectARX enum.

---

### `TextStyleTable`
> This .NET class wraps the AcDbTextStyleTable ObjectARX class.

---

### `TextStyleTableRecord`
> This .NET class wraps the AcDbTextStyleTableRecord ObjectARX class.

**Constructors:**

- `TextStyleTableRecord()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `BigFontFileName` | Returns with string, file name, pointing to the name of the big font file for this text style. |
| `FileName` | Returns with file name pointing to a copy of the name of the font file for this text style. |
| `FlagBits` | Returns the textStyleflagBits value. |
| `Font` | Returns the font definition data from the text style record. |
| `IsShapeFile` | Returns true when the text font file is interpreted as a shape record, otherwise it returns false... |
| `IsVertical` | Returns true if and only if text drawn with this text style is drawn vertically. |
| `ObliquingAngle` | Returns the obliquing angle for the TextStyleTableRecord. |
| `PriorSize` | Returns the text height used for the last text created using this Text Style. |
| `TextSize` | Returns the default text size for text drawn with this textStyle. |
| `XScale` | Returns the width factor (also referred to as the relative X-scale factor) for the TextStyleTable... |

---

### `TextVerticalMode`
> This .NET class wraps the AcDb::TextVertMode ObjectARX class.

---

### `ThreePointAngleConstraint`
> This class represents an angle constraint node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `ThreePointAngleConstraint(AngularSectorType)` — Constructor.
- `ThreePointAngleConstraint()` — Default constructor.

---

### `Transaction`
> This .NET class wraps the AcTransaction ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `NumberOfOpenedObjects` | Returns the number of objects opened by the transaction. |
| `TransactionManager` | Accesses the associated transaction manager. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Abort` | Aborts the transaction. |
| `AddNewlyCreatedDBObject(DBObject, Boolean)` | obj must point to an object that is newly created (that is, it has never been closed) and is alre... |
| `Commit` | Commits the changes made in all the DBObjects opened during the Transaction, and then closes them. |
| `GetAllObjects` | Returns all the objects currently open in the transaction. |
| `GetObject(ObjectId, OpenMode, Boolean, Boolean)` | Calls the Open() function of the top transaction passing on all the arguments it has received. Ob... |
| `GetObject(ObjectId, OpenMode, Boolean)` | Calls the Open() function of the top transaction passing on all the arguments it has received. Ob... |
| `GetObject(ObjectId, OpenMode)` | Calls the Open() function of the top transaction passing on all the arguments it has received. |

---

### `TransactionManager`
> This .NET class wraps the AcDbTransactionManager ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `NumberOfActiveTransactions` | Returns the number of active transactions. |
| `NumberOfOpenedObjects` | Returns the number of objects opened by all transactions. |
| `TopTransaction` | Accesses the the Transaction object that is at the top of the transaction stack (that is, the mos... |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddNewlyCreatedDBObject(DBObject, Boolean)` | This method wraps the AcDbTransactionManager::addNewlyCreatedDBRObject ObjectARX function. obj mu... |
| `GetAllObjects` | Searches all currently existing transaction objects and returns an objects collection with pointe... |
| `GetObject(ObjectId, OpenMode, Boolean, Boolean)` | Calls the GetObject() function of the top transaction passing on all the arguments it has receive... |
| `GetObject(ObjectId, OpenMode, Boolean)` | Calls the GetObject() function of the top transaction passing on all the arguments it has receive... |
| `GetObject(ObjectId, OpenMode)` | Calls the GetObject() function of the top transaction passing on all the arguments it has received. |
| `QueueForGraphicsFlush` | Queues up the graphics changes of all transaction-resident modified entities from any existing tr... |
| `StartOpenCloseTransaction` | Instantiates, initializes, and returns an OpenCloseTransaction object. |
| `StartTransaction` | Begins a new transaction. |

---

### `TransformOverrule`
> This .NET class wraps the ObjectARX class AcDbTransformOverrule.

**Methods:**

| Method | Description |
|--------|-------------|
| `CloneMeForDragging(Entity)` | This .NET method wraps the ObjectARX method AcDbTransformOverrule::cloneMeForDragging(). |
| `Explode(Entity, DBObjectCollection)` | This .NET method wraps the ObjectARX method AcDbTransformOverrule::explode(). |
| `GetTransformedCopy(Entity, Matrix3d)` | This .NET method wraps the ObjectARX method AcDbTransformOverrule::getTransformedCopy(). |
| `HideMeForDragging(Entity)` | This .NET method wraps the ObjectARX method AcDbTransformOverrule::hideMeForDragging(). |
| `SetCustomFilter` | Enables the use of the IsApplicable method in determining whether an overrule applies. |
| `SetExtensionDictionaryEntryFilter(String)` | Enables the use of extension dictionary lookups to determine whether overrules apply. |
| `SetIdFilter(ObjectId[])` | Enables the use of id lookups to determine whether overrules apply. |
| `SetNoFilter` | Disables all of the filter methods (SetCustomFilter, SetExtensionDictionaryEntryFilter, SetIdFilt... |
| `SetXDataFilter(String)` | Enables the use of xdata in determining whether overrules apply. |
| `TransformBy(Entity, Matrix3d)` | This .NET method wraps the ObjectARX method AcDbTransformOverrule::transformBy(). |

---

### `TypedValue`
> This value type may contain objects of various types.

**Constructors:**

- `TypedValue(Int32, Object)` — Constructs an object given a type code and a value.
- `TypedValue(Int32)` — Constructs an object given a type code.

**Properties:**

| Property | Description |
|----------|-------------|
| `TypeCode` | Returns the TypeCode property value. |
| `Value` | Returns the Value property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `op_Equality(TypedValue, TypedValue)` | Returns true if a equals b. |
| `op_Inequality(TypedValue, TypedValue)` | Returns true if a does not equal b. |
| `ToString(String, IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |

---

### `UcsTable`
> This .NET class wraps the AcDbUCSTable ObjectARX class.

---

### `UcsTableRecord`
> This .NET class wraps the AcDbUCSTableRecord ObjectARX class.

**Constructors:**

- `UcsTableRecord()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Origin` | Accesses the origin of the table record. |
| `XAxis` | Accesses the X-axis of the table record. |
| `YAxis` | Accesses the Y-axis of the table record. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetUcsBaseOrigin(OrthographicView)` | Returns the origin point of the input orthographic view when UCSBASE is set to this UCS. |
| `SetUcsBaseOrigin(Point3d, OrthographicView)` | Sets the origin point of the input orthographic view when UCSBASE is set to this UCS. |

---

### `UnderlayDefinition`
> This .NET class wraps the AcDbUnderlayDefinition ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `ActiveFileName` | Returns the name of the file that this underlay references. |
| `ItemName` | Returns a pointer to the internal data member that holds the name of the underlay item that this ... |
| `Loaded` | Returns a Boolean value indicating whether the underlay is currently loaded. |
| `SourceFileName` | Returns a pointer to the internal data member that holds the name of the file that this underlay ... |
| `UnderlayItem` | Returns a pointer to the internal data member that holds the underlay item that this underlay cur... |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetDictionaryKey(Type)` | Returns the name of the dictionary that holds the UnderlayDefinition objects in the named objects... |
| `Load(String)` | Attempts to load the file returned by the UnderlayDefinition.ActiveFileName property. |
| `Unload` | Unloads the underlay file. |

---

### `UnderlayFile`
> This .NET class wraps the AcDbUnderlayFile ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Items` | Returns the underlay items that should be referenced. |

---

### `UnderlayHost`
> This .NET class wraps the AcDbUnderlayHost ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `DgnDocHost` | Returns the current DGN underlay host that uses the current document for OLE entities. |
| `DgnHost` | Reserved for future use. |
| `DwfHost` | Returns the current DWF underlay host. |
| `PdfHost` | Accesses the current UnderlayHost for managing PDF underlays. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetFile(String, String)` | Gets an underlay file. |

---

### `UnderlayItem`
> This .NET class wraps the AcDbUnderlayItem ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Extents` | Returns the item's extents in item-model coordinates. |
| `Name` | Returns the name for the item. |
| `Thumbnail` | Returns the preview bitmap for the item. |
| `Units` | Returns the units used by the item. |
| `UsingPartialContent` | Returns whether or not the item is using only some of the content of the sheet/model represented ... |

---

### `UnderlayItemCollection`
> This class provides a collection for UnderlayItem objects.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | Returns the number of items in the collection. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyTo(UnderlayItem[], Int32)` | Copies the underlay items to the collection from the specified index. |
| `GetEnumerator` | Returns an enumerator object for this collection. |

---

### `UnderlayLayer`
> This .NET class wraps the AcUnderlayLayer ObjectARX class.

**Constructors:**

- `UnderlayLayer()` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Name` | Returns the name of the underlay layer. |
| `State` | Returns the state of the underlay layer. |

---

### `UnderlayLayerCollection`
> This class provides a collection for UnderlayLayer objects.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | Returns the number of layers in the collection. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyTo(UnderlayLayer[], Int32)` | Copies the underlay layers to the collection from the specified index. |
| `GetEnumerator` | Returns an enumerator object for this collection. |

---

### `UnderlayLayerState`
> State of underlay layer, whether it's enabled or disabled.

---

### `UnderlayReference`
> This .NET class wraps AcDbUnderlayReference ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `AdjustColorForBackground` | Sets or returns a Boolean indicating whether the underlay content is adjusted for the current bac... |
| `Contrast` | Returns the contrast value for the underlay ([0-100]). |
| `ContrastLowerLimit` | Returns the lower limit of the legal contrast values. |
| `ContrastUpperLimit` | Returns the upper limit of the legal contrast values. |
| `DefaultContrast` | Returns the default contrast value. |
| `DefaultFade` | Returns the default fade value. |
| `DefinitionId` | Returns the object ID of the UnderlayDefinition that this underlay references. |
| `Fade` | Returns the fade value for the underlay ([0-100]). |
| `FadeLowerLimit` | Returns the lower limit of the legal fade values. |
| `FadeUpperLimit` | Returns the upper limit of the legal fade values. |
| `Height` | Accesses the height of the underlay reference. |
| `IsClipInverted` | Accesses the value of the inverted clip flag. |
| `IsClipped` | Returns a Boolean value indicating whether the clip boundary should be used. |
| `IsOn` | Returns a Boolean indicating whether the underlay content is shown. |
| `Monochrome` | Returns a Boolean value indicating whether the underlay content is shown in monochrome. |
| `Name` | Returns the name of the object. |
| `NameOfSheet` | Returns the sheet name. |
| `Normal` | Returns the normal of the underlay. |
| `Path` | Returns the full path of the underlay. |
| `Position` | Returns the position of the underlay in WCS (or block space coordinates if the reference is part ... |
| `Rotation` | Returns the rotation value around the axis defined by the point returned by position()> and the v... |
| `ScaleFactors` | Returns the scale factors used to scale the underlay. |
| `Transform` | Gets the transformation matrix from the underlay coordinate system to the world coordinate system... |
| `UnderlayLayerCollection` | Returns underlay layers from the database. |
| `Width` | Accesses the width of the underlay reference. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GenerateClipBoundaryFromPline(ObjectId)` | Generates the clip boundary from a polyline. |
| `GetClipBoundary` | Returns an array of points that specify the clip boundary of the underlay. |
| `SetClipBoundary(Point2d[])` | Sets the clip boundary of the underlay. |

---

### `Unit`
> This .NET class wraps the AcDbRasterImageDef::Units ObjectARX class.

---

### `UnitsConverter`
> This class implements the System.ComponentModel.TypeConverter interface.

**Methods:**

| Method | Description |
|--------|-------------|
| `CanConvertFrom(ITypeDescriptorContext, Type)` | Returns true if the object can be converted within the context. |
| `ConvertFrom(ITypeDescriptorContext, CultureInfo, Object)` | This method is used to convert a string to a Units value. |
| `ConvertTo(ITypeDescriptorContext, CultureInfo, Object, Type)` | Returns the result of converting value to destinationType in the specified culture and context. |
| `GetConversionFactor(UnitsValue, UnitsValue)` | Computes the conversion factor between the block's units and the current drawing's units. |

---

### `UnitsValue`
> This .NET class wraps AcDb::UnitsValue ObjectARX class.

---

### `UnitType`
> This .NET class wraps the AcValue::UnitType ObjectARX class.

---

### `UnitTypeAttribute`
> This is class Autodesk.AutoCAD.DatabaseServices.UnitTypeAttribute.

**Constructors:**

- `UnitTypeAttribute(UnitType)` — This is UnitTypeAttribute, a member of class UnitTypeAttribute.

**Properties:**

| Property | Description |
|----------|-------------|
| `UnitType` | This is UnitType, a member of class UnitTypeAttribute. |

---

### `UpdateDirection`
> This .NET enum wraps AcDb::UpdateDirection ObjectARX enum.

---

### `UpdateOption`
> This .NET enum wraps AcDb::UpdateOption ObjectARX enum.

---

### `Vertex`
> This .NET class wraps the AcDbVertex ObjectARX class.

---

### `Vertex2d`
> This .NET class wraps the AcDb2dVertex ObjectARX class.

**Constructors:**

- `Vertex2d(Point3d, Double, Double, Double, Double)` — Copy constructor.
- `Vertex2d()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Bulge` | Returns the vertex’s bulge value. |
| `EndWidth` | Returns the end width for the vertex. |
| `Position` | Returns the position value of the vertex. |
| `StartWidth` | Returns the start width for the vertex. |
| `Tangent` | Returns the curve-fit tangent direction for the vertex. |
| `TangentUsed` | Checks whether the curve-fit tangent direction is in use by this vertex. |
| `VertexType` | Returns the .Vertex2dType of this vertex. |

---

### `Vertex2dType`
> This .NET enum wraps the AcDb::Vertex2dType ObjectARX enum.

---

### `Vertex3dType`
> This .NET class wraps the AcDb::Vertex3dType ObjectARX class.

---

### `VertexRef`
> This wraps the ObjectARX AcDbVertexRef class.

**Constructors:**

- `VertexRef(Point3d)` — This wraps the ObjectARX AcDbVertexRef::AcDbVertexRef(const AcGePoint3d *pGePoint) method.
- `VertexRef(Entity)` — This wraps the ObjectARX AcDbVertexRef::VertexRef() method.
- `VertexRef(FullSubentityPath)` — This wraps the ObjectARX AcDbVertexRef::AcDbVertexRef() method.
- `VertexRef(CompoundObjectId, SubentityId, Point3d)` — This wraps the ObjectARX AcDbVertexRef::AcDbVertexRef() method.
- `VertexRef(CompoundObjectId, SubentityId)` — This wraps the ObjectARX AcDbVertexRef::AcDbVertexRef() method.
- `VertexRef(CompoundObjectId)` — This wraps the ObjectARX AcDbVertexRef::AcDbVertexRef() method.
- `VertexRef()` — This wraps the ObjectARX AcDbVertexRef::AcDbVertexRef() method.

**Properties:**

| Property | Description |
|----------|-------------|
| `Point` | This wraps the ObjectARX AcDbVertexRef::point() method. |

---

### `VerticalConstraint`
> This class represents a Vertical constraint node in the owning Assoc2dConstraintGroup.

**Constructors:**

- `VerticalConstraint()` — Default constructor.

---

### `ViewBorder`
> The ViewBorder class represents the border entity used by model documentation views in association with a Viewport entity.

**Constructors:**

- `ViewBorder()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Height` | Gets the height of the model documentation view border. |
| `InsertionPoint` | Gets the center of the view border in WCS coordinates (in paperspace). |
| `InventorFileReference` | This method wraps AcDbViewBorder::inventorFileReference method. |
| `IsFirstAngleProjection` | to indicate whether the projection type is first angle or third angle. |
| `RotationAngle` | Gets the rotation angle (in radians) of the model documentation view in the viewport. |
| `Scale` | Gets the scale used by the model documentation view. |
| `ShadedDPI` | Gets the DPI of the image generated for the shaded view style. |
| `ViewportId` | Returns the ObjectID of the associated model documentation view's Viewport entity. |
| `Width` | Gets the width of the model documentation view border. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetSourceType` | Gets the SourceType of the model documentation view - undefined, Inventor, Fusion, or model space. |
| `GetViewStyleType` | Gets the style type of the model documentation view -- from the base view, wireframe with visible... |

---

### `ViewportTable`
> This .NET class wraps the AcDbViewportTable ObjectARX class.

---

### `ViewportTableRecord`
> This .NET class wraps the AcDbViewportTableRecord ObjectARX class.

**Constructors:**

- `ViewportTableRecord()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `CircleSides` | Returns the circle zoom percent of the ViewportTableRecord. |
| `FastZoomsEnabled` | This function always returns true. |
| `GridAdaptive` | Returns true if the grid adapts to display fewer lines in the viewport than specified by the GRID... |
| `GridBoundToLimits` | Returns true if the grid is drawn beyond the limits for the WCS and user-defined UCS in the viewp... |
| `GridEnabled` | This function returns true if the grid is set on in the ViewportTableRecord; otherwise, returns f... |
| `GridFollow` | Returns true of the grid will follow a dynamic UCS change in the viewport. |
| `GridIncrements` | Returns an Vector2d in which the X value represents the X spacing (in drawing units) of the grid ... |
| `GridMajor` | Returns the number of minor grid lines between each major grid line in the viewport. |
| `GridSubdivisionRestricted` | Returns true if the grid adapts to display more lines that specified in the GRIDUNIT setting. |
| `IconAtOrigin` | Returns true if the ViewportTableRecord is currently set to have the UCS icon follow the current ... |
| `IconEnabled` | Returns true if the ViewportTableRecord is currently set to have the UCS icon display; otherwise,... |
| `IsometricSnapEnabled` | Returns true if snap mode is currently set to isometric in the ViewportTableRecord; otherwise, re... |
| `LowerLeftCorner` | Returns an Point2d object containing the lower left corner of the viewport window. |
| `Number` | This is Number, a member of class ViewportTableRecord. |
| `SnapAngle` | Returns the snap angle setting (in radians) for the ViewportTableRecord. |
| `SnapBase` | Returns the snap basepoint (in UCS coordinates) for the ViewportTableRecord. |
| `SnapEnabled` | Returns true if snap mode is currently set on in the ViewportTableRecord; otherwise, returns false. |
| `SnapIncrements` | Returns an Point2d in which the X value represents the X spacing of the snap grid and the Y value... |
| `SnapPair` | Returns the snap IsoPair setting for the ViewportTableRecord. |
| `ToneOperatorParameters` | Accesses the tone operator parameters. |
| `UcsFollowMode` | Returns true if the ViewportTableRecord is set to generate and display a plan view whenever the U... |
| `UcsSavedWithViewport` | Returns the value of UCSVP for the viewport. |
| `UpperRightCorner` | Returns an Point2d object containing the upper right corner of the viewport window. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetPreviousBackground(DrawableType)` | Returns the viewport's previously set background based on the specified type. |
| `SetPreviousBackground(ObjectId, DrawableType)` | Sets the viewport's previously set background to the specified type based on the objectId value o... |

---

### `ViewRepBlockReference`
> The ViewRepBlockReference class represents the AcDbViewRepBlockReference entity used by model documentation views in association with a Viewport entity.

**Constructors:**

- `ViewRepBlockReference()` — This is ViewRepBlockReference, a member of class ViewRepBlockReference.

**Properties:**

| Property | Description |
|----------|-------------|
| `OwnerViewportId` | This property returns the ObjectID of the associated model documentation view's Viewport entity. |

---

### `ViewStyleType`
> The type of the view style.

---

### `ViewTable`
> This .NET class wraps the AcDbViewTable ObjectARX class.

---

### `ViewTableRecord`
> This .NET class wraps the AcDbViewTableRecord ObjectARX class.

**Constructors:**

- `ViewTableRecord()` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AnnotationScale` | This function returns a pointer to the AnnotationScale object associated with the viewport. |
| `CategoryName` | Returns the name of the category of the view. |
| `IsPaperspaceView` | Returns true if this ViewTableRecord is a Paper Space view. |
| `IsUcsAssociatedToView` | Returns true if this view table record has an associated ucs. |
| `LayerState` | Returns the name of the layer state. |
| `Layout` | Returns the layout of the view. |
| `LiveSection` | Returns a live section to be associated with a view. |
| `Thumbnail` | Returns the packed BITMAPINFO structure of the thumbnail with the thumbnail data following it imm... |
| `ViewAssociatedToViewport` | Returns a flag to indicate whether or not the view is associated with a paperspace viewport. |

**Methods:**

| Method | Description |
|--------|-------------|
| `DisassociateUcsFromView` | Disassociates the ucs from this view. |

---

### `Visibility`
> This .NET class wraps the AcDb::Visibility ObjectARX class.

---

### `VisibilityOverrule`
> Wraps the ObjectARX AcDbVisibilityOverrule class.

**Methods:**

| Method | Description |
|--------|-------------|
| `Visibility(Entity)` | Wraps the ObjectARX AcDbVisibilityOverrule::visibility() method. |

---

### `WblockNoticeEventArgs`
> This class provides data for the WblockNotice event of the database.

**Properties:**

| Property | Description |
|----------|-------------|
| `From` | Gets the source database. |
| `To` | Obsolete Gets the database being written to. |

---

### `Wipeout`
> This .NET class wraps the AcDbWipeout ObjectARX class.

**Constructors:**

- `Wipeout()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `HasFrame` | Assesses if the wipeout has a frame. |

**Methods:**

| Method | Description |
|--------|-------------|
| `SetFrom(Point2dCollection, Vector3d)` | Sets a new wipeout from existing coordinates. |

---

### `Xline`
> This .NET class wraps the AcDbXline ObjectARX class.

**Constructors:**

- `Xline()` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `BasePoint` | Returns the base point of the xline. |
| `SecondPoint` | Returns the second point of the xline. |
| `UnitDir` | Returns the unit direction vector of the xline. |

---

### `Xrecord`
> This .NET class wraps the AcDbXrecord ObjectARX class.

**Constructors:**

- `Xrecord()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Data` | Accesses the XRecord data. |
| `MergeStyle` | Sets the merge style for insert operations. |
| `XlateReferences` | Returns a Boolean indicating whether references are to be translated. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Append(ResultBuffer)` | Allows custom applications to add to the Xrecord without getting the existing data, appending to ... |
| `GetEnumerator` | This is GetEnumerator, a member of class Xrecord. |
| `IEnumerableGetEnumerator` | This is IEnumerableGetEnumerator, a member of class Xrecord. |
| `IEnumerableTypedValueGetEnumerator` | This is IEnumerableTypedValueGetEnumerator, a member of class Xrecord. |

---

### `XrecordEnumerator`
> This is class Autodesk.AutoCAD.DatabaseServices.XrecordEnumerator.

**Properties:**

| Property | Description |
|----------|-------------|
| `Current` | Allows callers to modify the resbuf chain inside the AcDbXrecord without having to get/set the wh... |
| `CurrentTypeCode` | This is CurrentTypeCode, a member of class XrecordEnumerator. |
| `IEnumeratorCurrent` | This is IEnumeratorCurrent, a member of class XrecordEnumerator. |

**Methods:**

| Method | Description |
|--------|-------------|
| `InsertAtCurrent(ResultBuffer)` | Allows callers to insert one or more resbufs into the AcDbXrecord without having to get/set the w... |
| `MoveNext` | This is MoveNext, a member of class XrecordEnumerator. |
| `RemoveCurrent` | Allows callers to delete an item from the AcDbXrecord without having to get/set the whole chain. |
| `Reset` | This is Reset, a member of class XrecordEnumerator. |

---

### `XrefBeginOperationEventArgs`
> This class provides data for the XrefBeginRestore, XrefBeginAttached and XrefBeginOtherAttached events of the database.

**Properties:**

| Property | Description |
|----------|-------------|
| `FileName` | Gets the name of the file being xrefed. |
| `From` | Gets the database being xref. |

---

### `XrefComandeeredEventArgs`
> This class provides data for the XrefComandeered event of the database.

**Properties:**

| Property | Description |
|----------|-------------|
| `From` | Gets the database being xrefed. |
| `Id` | Gets the object ID of the object being commandeered. |

---

### `XrefGraph`
> This .NET class wraps the AcDbXrefGraph ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `HostDrawing` | Returns the node associated with the host drawing. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetXrefNode(Int32)` | Searches for the node that corresponds to its passed in parameter, and returns NULL if no nodes m... |
| `GetXrefNode(Database)` | Returns a pointer to the host drawing's database. |
| `GetXrefNode(ObjectId)` | Returns a pointer to the Terminator Block, if there is one. |
| `GetXrefNode(String)` | Searches for the node that corresponds to its passed in parameter, and returns NULL if no nodes m... |
| `MarkUnresolvedTrees` | This method marks all unresolved xrefs and their nested xrefs with the GraphNode.UnresTree flag. |

---

### `XrefGraphNode`
> This .NET class wraps the AcDbXrefGraphNode ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `BlockTableRecordId` | Returns the object ID of the BlockTableRecord associated with this node. |
| `Database` | Returns a pointer to the database relevant to this node. |
| `IsNested` | Returns True if this node represents a nested xref that is not directly referenced in the host dr... |
| `Name` | Returns the name for this node. |
| `XrefNotificationStatus` | Returns the node's xref notification status. |
| `XrefStatus` | Returns the node's xref status. |

---

### `XrefNotificationStatus`
> This .NET class wraps the AcDb::XrefNotificationStatus ObjectARX class.

---

### `XrefObjectId`
> This .NET class wraps the AcDbXrefObjectId ObjectARX class.

**Constructors:**

- `XrefObjectId(ObjectId, Handle)` — Constructor.
- `XrefObjectId(ObjectId)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Handle` | Handle of the object within the Xref data. |
| `IsNull` | Returns true if this object does not refer to any other object. |
| `IsValid` | This returns true if the xref is loaded and the handle is valid within that xref. |
| `IsXref` | . |
| `ObjectId` | Object ID of the object local to the host database. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Deserialize(ResultBuffer, ResultBuffer)` | Turns the sequence of data between rbStart and rbEnd back into this object. |
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `op_Equality(XrefObjectId, XrefObjectId)` | Returns true if a is equal to b. |
| `op_Inequality(XrefObjectId, XrefObjectId)` | Returns true if a does not equal b. |
| `ResolveObjectId` | Returns the ID of the object within the xref. |
| `Serialize` | Serializes or files out DBObject. |

---

### `XrefOperation`
> This class enumerates the XREF subcommands.

---

### `XrefPreXrefLockFileEventArgs`
> This class provides data for the XrefPreXrefLockFile event.

**Properties:**

| Property | Description |
|----------|-------------|
| `btrId` | Returns the btrId property value. |

---

### `XrefRedirectedEventArgs`
> This class provides data for the XrefRedirected event of the database.

**Properties:**

| Property | Description |
|----------|-------------|
| `NewId` | Gets the object ID of the symbol table record that the xref symbol table record is redirected to. |
| `OldId` | Gets the object ID of the symbol table record in the xref that is being redirected. |

---

### `XrefStatus`
> This .NET enum wraps the AcDb::XrefStatus ObjectARX enum.

---

### `XrefSubCommandEventArgs`
> This class provides data for the XrefSubCommand event.

**Properties:**

| Property | Description |
|----------|-------------|
| `btrIds` | Returns the block table record id collection. |
| `btrNames` | Returns the block table record names. |
| `paths` | Returns the path of block table records. |
| `xrefOp` | Returns the xrefOp property value. |

---

### `XrefVetoableSubCommandEventArgs`
> This class provides data for the XrefVetoableSubCommand event.

**Properties:**

| Property | Description |
|----------|-------------|
| `abortOp` | Returns a Boolean indicating whether the operation is aborted or not. |

---

