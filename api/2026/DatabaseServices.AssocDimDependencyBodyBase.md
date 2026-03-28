# DatabaseServices.AssocDimDependencyBodyBase

> Namespace: `Autodesk.AutoCAD.DatabaseServices`  
> AutoCAD 2026 (net8.0)  
> 67 members

### `AssocDimDependencyBodyBase`
> AssocDimDependencyBodyBase ties together the following objects that define a dimensional constraint: AssocVariable Keeps dimensional constraint name and expression.

**Properties:**

| Property | Description |
|----------|-------------|
| `ConstrainedGeoms` | Gets all ConstrainedGeometries constrained by this dimensional constraint. |
| `ConstrainedGeoms` | Gets all ConstrainedGeometries constrained by this dimensional constraint. |
| `EntityMeasurementOverride` | Derived classes needs to override this pure virtual read only property to provide the current mea... |
| `EntityTextOverride` | Derived classes needs to override this pure virtual property. |
| `GetCurrentlyUsedEntityNameFormat` | Gets the format that is used to display the entity name and expression by looking at the currentl... |
| `GetCurrentlyUsedEntityNameFormat` | Gets the format that is used to display the entity name and expression by looking at the currentl... |
| `GetMeasuredValue` | Gets the current dimensional constraint based on the current positions and sizes of the constrain... |
| `GetMeasuredValue` | Gets the current dimensional constraint based on the current positions and sizes of the constrain... |
| `IsConstraintActive` | Indicates whether the constraint is active. |
| `IsConstraintActive` | Indicates whether the constraint is active. |
| `IsEntityAttachmentChangedOverride` | Derived classes need to override this pure virtual read only property to inform whether the attac... |
| `IsReferenceOnly` | Sets whether the constraint is reference only. |
| `IsReferenceOnly` | Sets whether the constraint is reference only. |
| `IsRelevantChangeOverride` | Overridden property from AssocDependencyBody base class. |
| `IsRelevantChangeOverride` | Overridden property from AssocDependencyBody base class. |
| `SubentityConstrainedGeoms` | Gets all constrained subentities of Entities constrained by this dimensional constraint. |
| `SubentityConstrainedGeoms` | Gets all constrained subentities of Entities constrained by this dimensional constraint. |
| `Variable` | Gets the object id of the corresponding AssocVariable. |
| `Variable` | Gets the object id of the corresponding AssocVariable. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ComposeEntityText(Int32)` | Composes the text that the managed entity should display. |
| `ComposeEntityText(Int32)` | Composes the text that the managed entity should display. |
| `Constraint` | Returns the corresponding dimensional constraint node. |
| `Constraint` | Returns the corresponding dimensional constraint node. |
| `DeactivateConstraint` | Deactivates the constraint. |
| `DeactivateConstraint` | Deactivates the constraint. |
| `DwgInFields(DwgFiler)` | The standard filing protocol. |
| `DwgInFields(DwgFiler)` | The standard filing protocol. |
| `DwgOutFields(DwgFiler)` | The standard filing protocol. |
| `DwgOutFields(DwgFiler)` | The standard filing protocol. |
| `DxfInFields(DxfFiler)` | The standard filing protocol. |
| `DxfInFields(DxfFiler)` | The standard filing protocol. |
| `DxfOutFields(DxfFiler)` | The standard filing protocol. |
| `DxfOutFields(DxfFiler)` | The standard filing protocol. |
| `EntityAttachmentPointMoved(SubentityGeometry[], Double)` | Updates the constraint geometry when dimension grip points are moved. |
| `EntityAttachmentPointMoved(SubentityGeometry[], Double)` | Updates the constraint geometry when dimension grip points are moved. |
| `ErasedOverride(DBObject, Boolean)` | When the dependent-on object (such as an Dimension) is erased, the corresponding AssocVariable is... |
| `ErasedOverride(DBObject, Boolean)` | When the dependent-on object (such as an Dimension) is erased, the corresponding AssocVariable is... |
| `EvaluateOverride` | This function sets the name and expression in the controlled entity text to be the same as the na... |
| `EvaluateOverride` | This function sets the name and expression in the controlled entity text to be the same as the na... |
| `FormatToCurrentPrecision(String, Boolean)` | Formats the given expression to current precision. |
| `GetEntityNameAndExpression(String, String)` | Returns name and expression from the text that the managed entity is displaying. |
| `GetEntityNameAndExpression(String, String)` | Returns name and expression from the text that the managed entity is displaying. |
| `GetEraseDimensionIfDependencyIsErased` | Under normal circumstances an associated Dimension object is erased if the AssocDimDependencyBody... |
| `GetFromEntity(ObjectId)` | Gets the AssocDimDependencyBodyBase from the dependent-on Entity, such as from the AcDbDimension ... |
| `GetNameAndExpressionFromEntityText(String, Boolean, Double, Boolean, String, String)` | Parses the given entityText string and extracts name and expression components from it. It is mai... |
| `GetSubentityGeoms(Vector3d)` | Returns all constrained subentities of Entities constrained by this dimensional constraint. |
| `GetSubentityGeoms(Vector3d)` | Returns all constrained subentities of Entities constrained by this dimensional constraint. |
| `GetVariableNameAndExpression(String, String, String)` | Returns name, expression and current value of the AssocVariable that corresponds to this dimensio... |
| `GetVariableNameAndExpression(String, String, String)` | Returns name, expression and current value of the AssocVariable that corresponds to this dimensio... |
| `ModifiedOverride(DBObject)` | If the controlled entity text changed, this function sets the name and expression of the AssocVar... |
| `ModifiedOverride(DBObject)` | If the controlled entity text changed, this function sets the name and expression of the AssocVar... |
| `ReactivateConstraint` | Reactivates the constraint. |
| `ReactivateConstraint` | Reactivates the constraint. |
| `SetEntityNameAndExpression(String, String, String)` | Sets name and expression that the managed entity should display. |
| `SetEntityNameAndExpression(String, String, String)` | Sets name and expression that the managed entity should display. |
| `SetEraseDimensionIfDependencyIsErased(Boolean)` | Under normal circumstances the controlled Dimension object is erased if the AssocDimDependencyBod... |
| `SetNameAndExpression(String, String)` | Sets name and expression on both the AssocVariable that corresponds to this dimensional constrain... |
| `SetNameAndExpression(String, String)` | Sets name and expression on both the AssocVariable that corresponds to this dimensional constrain... |
| `SetVariableNameAndExpression(String, String)` | Sets new name and expression of the AssocVariable that corresponds to this dimensional constraint. |
| `SetVariableNameAndExpression(String, String)` | Sets new name and expression of the AssocVariable that corresponds to this dimensional constraint. |
| `SetVariableValueToMeasuredValue` | Measures the current dimensional constraint based on the current positions and sizes of the const... |
| `SetVariableValueToMeasuredValue` | Measures the current dimensional constraint based on the current positions and sizes of the const... |
| `SubErase(Boolean)` | Overridden method from the DBObject base class. It erases the controlled entity, such as the Dime... |
| `SubErase(Boolean)` | Overridden method from the DBObject base class. It erases the controlled entity, such as the Dime... |
| `UpdateDependentOnObjectOverride` | This method needs to be overriden and implemented by derived classes. |
| `ValidateEntityText(String)` | Checks if the given entityTextToValidate can be used as the text the managed entity displays. |
| `ValidateEntityText(String)` | Checks if the given entityTextToValidate can be used as the text the managed entity displays. |

---

