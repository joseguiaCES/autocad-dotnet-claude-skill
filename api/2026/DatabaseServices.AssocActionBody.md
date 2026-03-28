# DatabaseServices.AssocActionBody

> Namespace: `Autodesk.AutoCAD.DatabaseServices`  
> AutoCAD 2026 (net8.0)  
> 58 members

### `AssocActionBody`
> Abstract base class for deriving custom action body classes that implement functionality of custom actions.

**Properties:**

| Property | Description |
|----------|-------------|
| `OwnedParams` | This wraps the ObjectARX AcDbAssocParamBasedActionBody::ownedParams () method. |
| `OwningNetwork` | Just a shortcut, calls the method on the parent AssocAction that owns this action body object. |
| `ParamCount` | This wraps the ObjectARX AcDbAssocParamBasedActionBody::paramCount () method. |
| `ParentAction` | Returns ObjectId of the parent AssocAction that owns this action body object. |
| `Status` | Just a shortcut, calls the method on the parent AssocAction that owns this action body object. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddDependency(ObjectId, Boolean)` | Just a shortcut, calls the method on the parent AssocAction that owns this action body object. |
| `AddMoreObjectsToDeepCloneOverride(IdMapping, ObjectIdCollection)` | Called from the corresponding method of the parent AssocAction class that owns this action body o... |
| `AddParam(ObjectId, Int32)` | This wraps the ObjectARX AcDbAssocParamBasedActionBody::addParam () method. |
| `AreDependenciesEqualOverride(AssocDependency, AssocDependency)` | Called from the corresponding method of the parent AssocAction class that owns this action body o... |
| `AreDependenciesOnTheSameThingOverride(AssocDependency, AssocDependency)` | Called from the corresponding method of the parent AssocAction class that owns this action body o... |
| `CreateActionAndActionBodyAndPostToDatabase(RXClass, ObjectId, ObjectId, ObjectId)` | This wraps the ObjectARX AcDbAssocActionBody::createActionAndActionBodyAndPostToDatabase() method. |
| `currentEvaluationCallback` | Just a shortcut, calls the method on the parent AssocAction that owns this action body object. |
| `DependentObjectClonedOverride(AssocDependency, DBObject, DBObject)` | Called from the corresponding method of the parent AssocAction class that owns this action body o... |
| `DragStatusOverride(DragStatus)` | Called from the corresponding method of the parent AssocAction class that owns this action body o... |
| `DwgInFields(DwgFiler)` | The standard filing protocol. |
| `DwgOutFields(DwgFiler)` | The standard filing protocol. |
| `DxfInFields(DxfFiler)` | The standard filing protocol. |
| `DxfOutFields(DxfFiler)` | The standard filing protocol. |
| `EvaluateDependencies` | Just a shortcut, calls the method on the parent AssocAction that owns this action body object. |
| `EvaluateDependencyOverride(AssocDependency)` | Called from the corresponding method of the parent AssocAction class that owns this action body o... |
| `EvaluateOverride` | Called from the corresponding method of the parent AssocAction class that owns this action body o... |
| `EvaluationPriorityOverride(AssocEvaluationPriority)` | Called from the corresponding method of the parent AssocAction class that owns this action body o... |
| `GetDependencies(Boolean, Boolean)` | Just a shortcut, calls the method on the parent AssocAction that owns this action body object. |
| `GetDependenciesOverride(Boolean, Boolean)` | Called from the corresponding method of the parent AssocAction class that owns this action body o... |
| `GetDependentActionsToEvaluateOverride(ActionsToEvaluateCallback)` | Called from the corresponding method of the parent AssocAction class that owns this action body o... |
| `GetDependentObjectsOverride(Boolean, Boolean)` | Called from the corresponding method of the parent AssocAction class that owns this action body o... |
| `GetParentAction(ObjectId)` | This wraps the ObjectARX AcDbAssocActionBody::parentAction() method. |
| `GetValueParam(String, Int32)` | This wraps the ObjectARX AcDbAssocParamBasedActionBody::getValueParam() method. |
| `GetValueParam(String)` | This wraps the ObjectARX AcDbAssocParamBasedActionBody::getValueParam() method. |
| `GetValueParamArray(String)` | This wraps the ObjectARX AcDbAssocParamBasedActionBody::getValueParamArray() method. |
| `GetValueParamUnitType(String)` | This wraps the ObjectARX AcDbAssocParamBasedActionBody::valueParamUnitType() method. |
| `HasAnyErasedOrBrokenDependencies` | This wraps the ObjectARX AcDbAssocActionBody::hasAnyErasedOrBrokenDependencies() method. |
| `HasDependencyCachedValueOverride(AssocDependency)` | Called from the corresponding method of the parent AssocAction class that owns this action body o... |
| `IsActionEvaluationInProgress` | Just a shortcut, calls the method on the parent AssocAction that owns this action body object. |
| `IsEqualToOverride(AssocAction)` | Called from the corresponding method of the parent AssocAction class that owns this action body o... |
| `IsExternalDependencyOverride(AssocDependency)` | Called from the corresponding method of the parent AssocAction class that owns this action body o... |
| `IsOwnedDependencyOverride(AssocDependency)` | Called from the corresponding method of the parent AssocAction class that owns this action body o... |
| `IsRelevantDependencyChangeOverride(AssocDependency)` | Called from the corresponding method of the parent AssocAction class that owns this action body o... |
| `OwnedDependencyStatusChangedOverride(AssocDependency, AssocStatus)` | Called from the corresponding method of the parent AssocAction class that owns this action body o... |
| `OwnedValueParamNames` | This wraps the ObjectARX AcDbAssocParamBasedActionBody::ownedValueParamNames() method. |
| `ParamAtIndex(Int32)` | This wraps the ObjectARX AcDbAssocParamBasedActionBody::paramAtIndex() method. |
| `ParamAtName(String, Int32)` | This wraps the ObjectARX AcDbAssocParamBasedActionBody::paramAtName () method. |
| `ParamAtName(String)` | This wraps the ObjectARX AcDbAssocParamBasedActionBody::paramAtName () method. |
| `ParamsAtName(String)` | This wraps the ObjectARX AcDbAssocParamBasedActionBody::paramsAtName () method. |
| `PostProcessAfterDeepCloneCancelOverride(IdMapping)` | Called from the corresponding method of the parent AssocAction class that owns this action body o... |
| `PostProcessAfterDeepCloneOverride(IdMapping)` | Called from the corresponding method of the parent AssocAction class that owns this action body o... |
| `RemoveAllDependencies(Boolean)` | Just a shortcut, calls the method on the parent AssocAction that owns this action body object. |
| `RemoveAllDependenciesOverride(Boolean)` | Called from the corresponding method of the parent AssocAction class that owns this action body o... |
| `RemoveAllParams(Boolean)` | This wraps the ObjectARX AcDbAssocParamBasedActionBody::removeAllParams() method. |
| `RemoveDependency(ObjectId, Boolean)` | Just a shortcut, calls the method on the parent AssocAction that owns this action body object. |
| `RemoveParam(ObjectId, Boolean)` | This wraps the ObjectARX AcDbAssocParamBasedActionBody::removeParam () method. |
| `RemoveValueParam(String)` | This wraps the ObjectARX AcDbAssocParamBasedActionBody::removeValueParam() method. |
| `SetStatus(AssocStatus, Boolean, Boolean)` | Just a shortcut, calls the method on the parent AssocAction that owns this action body object. |
| `SetValueParam(String, ValueParam, Boolean)` | This wraps the ObjectARX AcDbAssocParamBasedActionBody::setValueParam() method. |
| `SetValueParam(String, ValueParam, Boolean, Int32)` | This wraps the ObjectARX AcDbAssocParamBasedActionBody::setValueParam() method. |
| `SetValueParamArray(String, ValueParam[], Boolean)` | This wraps the ObjectARX AcDbAssocParamBasedActionBody::setValueParamArray() method. |
| `SetValueParamUnitType(String, UnitType)` | This wraps the ObjectARX AcDbAssocParamBasedActionBody::setValueParamUnitType() method. |
| `TransformActionByOverride(Matrix3d)` | Called from the corresponding method of the parent AssocAction class that owns this action body o... |

---

