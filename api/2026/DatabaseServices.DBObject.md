# DatabaseServices.DBObject

> Namespace: `Autodesk.AutoCAD.DatabaseServices`  
> AutoCAD 2026 (net8.0)  
> 77 members

### `DBObject`
> This .NET class wraps the AcDbObject ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Annotative` | Accesses the annotative status. |
| `ClassID` | Accesses the class ID for the object. |
| `Database` | Accesses the database used by the object. |
| `Drawable` | Accesses the Drawable object. |
| `ExtensionDictionary` | Accesses the extension dictionary for the object. |
| `Handle` | Accesses the associated handle object. |
| `HasFields` | Returns true if the object has one or more fields. |
| `HasSaveVersionOverride` | Accesses if the object has the bit set to override the filer version. |
| `Id` | Returns the Id property value. |
| `IsAProxy` | Returns true if the object is a proxy. |
| `IsCancelling` | Returns true if the object is currently in the middle of a Cancel() call (that is, an open is bei... |
| `IsErased` | Returns true if the object associated with this object ID is erased. |
| `IsEraseStatusToggled` | Returns true if the object's erase bit has been toggled since it was opened. |
| `IsModified` | Returns true if the object has had an AssertWriteEnabled() called since it was opened (which woul... |
| `IsModifiedGraphics` | Returns true if the object is derived from Entity nabled() called since it was opened (which woul... |
| `IsModifiedXData` | Returns true if the object has had an AssertWriteEnabled() called since it was opened (which woul... |
| `IsNewObject` | Returns true if the object has not yet been closed since it was first created. |
| `IsNotifyEnabled` | Returns true if the object is currently open OpenMode.ForNotify. |
| `IsNotifying` | Returns true if the object is in the process of sending notification. |
| `IsObjectIdsInFlux` | This refers to a condition that occurs during deep clone operations. |
| `IsPersistent` | Returns true if the Drawable object is database resident (belongs to an Model that requires the u... |
| `IsReadEnabled` | Returns true if the object is currently open OpenMode.ForRead. |
| `IsReallyClosing` | Returns true if calling Close() at this time would really close the object completely. |
| `IsTransactionResident` | Returns true if the object is currently part of a transaction. |
| `IsUndoing` | Returns true if the object is involved in an Undo operation at this time. |
| `IsWriteEnabled` | Returns true if the object is currently /c> and is not currently sending notification. |
| `MergeStyle` | Accesses the merge style of the dictionary. |
| `ObjectBirthVersion` | Accesses the birth version of an object. |
| `ObjectId` | Accesses the object ID. |
| `OwnerId` | Accesses the owner ID. |
| `PaperOrientation` | Accesses the current value of the paper orientation property on an annotative object. |
| `UndoFiler` | Accesses the undo filer for the object. |
| `XData` | Accesses the xdata on the object. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddContext(ObjectContext)` | Adds a copy of a context to the object. |
| `ApplyPaperOrientationTransform(Viewport)` | Transforms the object to align it to the paper-space viewport if the object supports the paper or... |
| `ApplyPartialUndo(DwgFiler, RXClass)` | This function is called by AutoCAD whenever an Undo operation is performed on the DBObject object... |
| `Audit(AuditInfo)` | This function is called by AutoCAD when the AUDIT command is executed. |
| `Cancel` | Terminates the current open operation. |
| `Close` | Closes the object. |
| `CloseAndPage(Boolean)` | Closes the object and pages it if the object pager is turned on. All changes made to the object s... |
| `CreateExtensionDictionary` | Creates a DBDictionary object and sets it up as the extension dictionary for the DBObject. |
| `DecomposeForSave(DwgVersion)` | This member function is used to control behavior for custom objects and entities when saving to p... |
| `DeepClone(DBObject, IdMapping, Boolean)` | This function gives control of deep clone operations to the object. In the default implementation... |
| `DisableUndoRecording(Boolean)` | Turns off or on the Undo recording for the object. If disable is set to true, then Undo recording... |
| `DowngradeOpen` | Downgrades the object from being open OpenMode.ForWrite, to being OpenMode.ForRead. |
| `DowngradeToNotify(Boolean)` | Restores an object from being open both OpenMode.ForNotify and OpenMode.ForWrite, to being open j... |
| `DwgIn(DwgFiler)` | This function does some internal bookkeeping, calls the object's DBObject.dwgInFields() function,... |
| `DwgOut(DwgFiler)` | This function does some internal bookkeeping, calls the object's DBObject.dwgOutFields() function... |
| `DxfIn(DxfFiler)` | This function does some internal book keeping by reading in any xdata that comes before the main ... |
| `DxfOut(DxfFiler)` | This function does some internal bookkeeping, calls the object's DBObject.dxfOutFields() function... |
| `Erase` | Sets the erase bit of the object. |
| `Erase(Boolean)` | Sets the erase bit of the object. |
| `GetBinaryDataForKey(String)` | This function reads a chunk of binary data from this object's extension dictionary. |
| `GetField(String)` | This function provides access to Field objects associated with a database object and the supplied... |
| `GetField` | This function provides access to Field objects associated with a database object by returning the... |
| `GetObjectSaveVersion(DxfFiler)` | Override this function to specify which version the object data needs to be stored in. |
| `GetObjectSaveVersion(DwgFiler)` | Override this function to specify which version the object data needs to be stored in. |
| `GetPersistentReactorIds` | Returns the persistent reactor collection list. |
| `GetReactors` | This function is obsolete. |
| `GetTransientReactors` | Retrieves the transient reactors. |
| `GetXDataForApplication(String)` | Gets the xdatafrom the identified application. |
| `HasContext(ObjectContext)` | Determines whether a context with the specified name exists in the collection. |
| `ReleaseExtensionDictionary` | Removes the object's extension dictionary (that is, removes the object as the owner of the dictio... |
| `RemoveContext(ObjectContext)` | Removes a context from the collection. |
| `RemoveField(String)` | Removes the specified field. |
| `RemoveField` | Removes the text field. |
| `ResetScaleDependentProperties` | Resets any scale dependent object properties to the default values. |
| `SetBinaryDataForKey(String, Byte[])` | This function copies the binary data in the chunk array into this object's extension dictionary. |
| `SetFromStyle` | Sets the annotative property of an object from its (optionally) associated style. |
| `SetObjectIdsInFlux` | This function must be called on any newly created objects in DBObject.DeepClone or DBObject.Wbloc... |
| `SetPaperOrientation(Boolean)` | Sets the current value of the paper orientation property on an annotative object. |
| `SupportsCollection(String)` | Determines if a particular context type is supported by the object. |
| `SwapReferences(IdMapping)` | The purpose of this method is similar to the object ID reference translations done at the end of ... |
| `UpgradeFromNotify` | Upgrades the object from being at least open OpenMode.ForNotify to being open both OpenMode.ForNo... |
| `UpgradeOpen` | If the object is currently open OpenMode.ForRead with only one reader, then this function upgrade... |
| `WblockClone(RXObject, IdMapping, Boolean)` | This function is almost identical to DBObject.DeepClone, except that a WblockCloneFiler is used a... |
| `XDataTransformBy(Matrix3d)` | This method applies the xform transformation matrix to any XData data types 1011, 1021, 1031, 101... |

---

