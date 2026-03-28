# Runtime

> Namespace: `Autodesk.AutoCAD.Runtime`  
> AutoCAD 2026 (net8.0)

---

### `AngularUnitFormat`
> This enum indexes the available formats for expressing angular units.

---

### `CommandClassAttribute`
> This custom attribute class is used to mark a type as the application's command class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Type` | Returns the Type property value. |

---

### `CommandFlags`
> Members of this enumeration represent values that can be passed as the commandFlags argument of the AcEdCommandStack.addCommand() ObjectARX function.

---

### `CommandMethodAttribute`
> This class marks an instance or static function as a command.

**Constructors:**

- `CommandMethodAttribute(String)` — Constructs an object with a global name.
- `CommandMethodAttribute(String, CommandFlags)` — Constructs an object with a global name and command flags.
- `CommandMethodAttribute(String, String, CommandFlags)` — Constructs an object with a global name, command flags, and a group name.
- `CommandMethodAttribute(String, String, String, CommandFlags)` — Constructs an object with a global name, command flags, group name, and localized ID name.
- `CommandMethodAttribute(String, String, String, CommandFlags, Type)` — Constructs an object with a global name, command flags, group name, localized ID name, and context menu flags.
- `CommandMethodAttribute(String, String, String, CommandFlags, String)` — Constructs an object with a global name, command flags, group name, localized ID name, and help topic.
- `CommandMethodAttribute(String, String, String, CommandFlags, Type, String, String)` — Constructs an object with a global name, command flags, group name, localized ID name, help topic, help file name, and context menu flags.

**Properties:**

| Property | Description |
|----------|-------------|
| `ContextMenuExtensionType` | Returns the ContextMenuExtensionType property value. |
| `Flags` | Returns the Flags property value. |
| `GlobalName` | Returns the GlobalName property value. |
| `GroupName` | Returns the GroupName property value. |
| `HelpFileName` | Returns the HelpFileName property value. |
| `HelpTopic` | Returns the HelpTopic property value. |
| `LocalizedNameId` | Returns the LocalizedNameId property value. |

---

### `Converter`
> This class converts angular and distance numerical values to string values, and vice versa.

**Methods:**

| Method | Description |
|--------|-------------|
| `AngleToString(Double, AngularUnitFormat, Int32)` | Converts an angle to a string using the given units and precision. |
| `AngleToString(Double)` | Calls the Converter.AngleToString(Double value, AngularUnitFormat units, Int32 precision) method ... |
| `DistanceToString(Double, DistanceUnitFormat, Int32)` | Converts a distance to a string value using the given units and precision. |
| `DistanceToString(Double)` | Calls the Converter.DistanceToString(Double value, DistanceUnitFormat units, Int32 precision) met... |
| `RawAngleToString(Double, AngularUnitFormat, Int32)` | Converts a raw angle to a string using the given units and precision. |
| `RawAngleToString(Double)` | Calls the Converter.RawAngleToString(Double value, AngularUnitFormat units, Int32 precision) meth... |
| `StringToAngle(String, AngularUnitFormat)` | Converts a string to an angle using the current units. |
| `StringToAngle(String)` | Calls the Converter.StringToAngle(String value, AngularUnitFormat units) using the current angula... |
| `StringToDistance(String, DistanceUnitFormat)` | Converts a string to a distance value. |
| `StringToDistance(String)` | Calls the Converter.StringToDistance(String value, DistanceUnitFormat units) method using the cur... |
| `StringToRawAngle(String, AngularUnitFormat)` | Converts a string to a raw angle using the current units. |
| `StringToRawAngle(String)` | Calls the Converter.StringToRawAngle(String value, AngularUnitFormat units) using the current ang... |

---

### `DeferredAssemblyLoadEventArgs`
> This is class Autodesk.AutoCAD.Runtime.DeferredAssemblyLoadEventArgs.

**Properties:**

| Property | Description |
|----------|-------------|
| `LoadedAssembly` | This is LoadedAssembly, a member of class DeferredAssemblyLoadEventArgs. |
| `MayHaveCommands` | This is MayHaveCommands, a member of class DeferredAssemblyLoadEventArgs. |
| `MayHaveExtensionApplication` | This is MayHaveExtensionApplication, a member of class DeferredAssemblyLoadEventArgs. |

---

### `DeferredAssemblyLoadEventHandler`
> This is type Autodesk.AutoCAD.Runtime.DeferredAssemblyLoadEventHandler.

---

### `Dictionary`
> This .NET class wraps the AcRxDictionary ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | The number of pointers to the Object. |
| `DeletesObjects` | Returns true if the dictionary calls delete on the contained Object pointers dictionary is deleted. |
| `IsCaseSensitive` | Returns true or false depending on the value of the "ignoreCase" flag passed to the Kernel.newAcR... |
| `IsSorted` | Returns true if the dictionary is sorted. |

**Methods:**

| Method | Description |
|--------|-------------|
| `At(Int32)` | Returns an object at the id or NULL if the id was not found in the dictionary. |
| `At(String)` | Returns an object at the key or NULL if the key was not found in the dictionary. |
| `AtKeyAndIdPut(String, Int32, RXObject)` | Adds value to the dictionary with an existing id. |
| `AtPut(Int32, RXObject)` | Puts value into the dictionary at index id. |
| `AtPut(String, RXObject, Int32)` | Puts value into the dictionary with key as the lookup key and returns the new entry's dictionary ... |
| `AtPut(String, RXObject)` | Puts value into the dictionary with key as the lookup key. |
| `Contains(Int32)` | Returns a value indicating whether the collection contains an object that matches value. |
| `Contains(String)` | Returns a value indicating whether the collection contains an object that matches value. |
| `GetEnumerator` | Returns an enumerator object. |
| `IdAt(String)` | Returns the dictionary ID for the entry indexed by key. |
| `KeyAt(Int32)` | Returns a pointer to the lookup key string for the entry indexed by id. |
| `Remove(Int32)` | Removes the dictionary entry at index id. |
| `Remove(String)` | Removes the dictionary entry with lookup key, key. |
| `ResetKey(Int32, String)` | Makes a copy of the newKey string and sets it to be the lookup key for the entry at index id. |
| `ResetKey(String, String)` | Makes a copy of the newKey string and sets it to be the lookup key for the entry that currently h... |

---

### `DisposableWrapper`
> This class implements the IDisposable interface and is the common base class for all ObjectARX managed wrapper classes.

**Properties:**

| Property | Description |
|----------|-------------|
| `AutoDelete` | Returns the AutoDelete property value. |
| `IsDisposed` | Returns the IsDisposed property value. |
| `UnmanagedObject` | Returns the UnmanagedObject property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `op_Equality(DisposableWrapper, DisposableWrapper)` | Returns true if a is equal to b. |
| `op_Inequality(DisposableWrapper, DisposableWrapper)` | Returns true if a does not equal b. |

---

### `DistanceUnitFormat`
> This enum indexes the available formats for expressing distance units.

---

### `DynamicLinker`
> This .NET class wraps the AcRxDynamicLinker ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `ProductLcid` | Returns the ProductLcid property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetLoadedModules` | Retrieves the loaded modules. |
| `IsAppBusy(String)` | For internal use. |
| `IsApplicationLocked(String)` | Indicates whether the moduleName application is locked and cannot be unloaded, or is unlocked and... |
| `IsAppMdiAware(String)` | Determines if an application already loaded is MDI aware. |
| `IsModuleLoaded(String)` | Returns true if the module is successfully found and loaded; otherwise, returns false. |
| `LoadApp(String, Boolean, Boolean)` | Loads the appName ObjectARX program. appName is the application name as set in the operating syst... |
| `LoadModule(String, Boolean, Boolean)` | Loads the fileName ObjectARX program. fileName is the application name as set in the operating sy... |
| `SetAppBusy(String, Boolean)` | For internal use. |
| `UnloadApp(String, Boolean)` | Unloads the appName ObjectARX program. appName is the application name as set in the operating sy... |
| `UnloadModule(String, Boolean)` | Unloads the fileName ObjectARX program. fileName is the application name as set in the operating ... |

**Events:**

| Event | Description |
|-------|-------------|
| `ModuleLoadAborted` | Occurs when the dynamic linker aborts an unsuccessful attempt to load an application module. |
| `ModuleLoaded` | Occurs when the dynamic linker has successfully finished loading an application module. |
| `ModuleLoading` | Occurs when the dynamic linker is loading an application module. |
| `ModuleUnloadAborted` | Occurs when the dynamic linker aborts an unsuccessful attempt to unload an application module. |
| `ModuleUnloaded` | Occurs when the dynamic linker has successfully finished unloading an application module. |
| `ModuleUnloading` | Occurs when the dynamic linker is unloading an application module. |

---

### `DynamicLinkerEventArgs`
> .

**Constructors:**

- `DynamicLinkerEventArgs(String)` — Constructs a new link to a file.

**Properties:**

| Property | Description |
|----------|-------------|
| `FileName` | Returns the FileName property value. |

---

### `EnvVarExistsConditionAttribute`
> This is class Autodesk.AutoCAD.Runtime.EnvVarExistsConditionAttribute.

**Constructors:**

- `EnvVarExistsConditionAttribute(String, String)` — This is EnvVarExistsConditionAttribute, a member of class EnvVarExistsConditionAttribute.

**Methods:**

| Method | Description |
|--------|-------------|
| `Evaluate` | Implement this function to evaluate a condition. |

---

### `ErrorStatus`
> Defines Acad error statuses.

---

### `Exception`
> This class provides a container for an ObjectARX Acad.ErrorStatus enumerator value.

**Constructors:**

- `Exception()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ErrorStatus` | Specifies the ErrorStatus property value. |

---

### `ExtensionApplicationAttribute`
> This class defines a custom attribute that marks an assembly as an ObjectDBX/AutoCAD extension.

**Properties:**

| Property | Description |
|----------|-------------|
| `Type` | Returns the Type property value. |

---

### `ExtensionLoader`
> Class used to load an extension, the caller can supply an alternative ExtensionApplicationHolder.

**Methods:**

| Method | Description |
|--------|-------------|
| `IsLoaded(String)` | Indicates whether the specified assembly is loaded. |
| `Load(String)` | Loads the specified assembly. |

**Events:**

| Event | Description |
|-------|-------------|
| `DeferredAssemblyLoad` | Listens to the background thread for assemblies to be loaded, and then when it is safe, the assem... |

---

### `ExtractionType`
> Specifies the extraction type: outline or floorplan.

---

### `ExtractOption`
> Specifies the extraction types.

---

### `FileExistsConditionAttribute`
> This class defines a custom attribute that marks an assembly if the file exists.

**Constructors:**

- `FileExistsConditionAttribute(String)` — Constructs an object associated with the given file.

**Methods:**

| Method | Description |
|--------|-------------|
| `Evaluate` | Implement this function to evaluate file exist condition. |

---

### `FileHasClosedEventHandler`
> A delegate implemented by observers that are interested in file closing events.

---

### `FileOpenAbortedEventHandler`
> A delegate implemented by observers that are interested in aborted file opening events.

---

### `FileOperations`
> This .NET class wraps the AcDbFileOperationReactor ObjectARX class which is used to get all DWG/DXF file open and close operations.

**Events:**

| Event | Description |
|-------|-------------|
| `FileHasClosed` | Occurs when the drawing has been closed. |
| `FileOpenAborted` | Occurs when the opening of the drawing has been aborted. |
| `FileWillOpen` | Occurs when the drawing is about to be opened. |

---

### `FileOperationsEventArgs`
> Contains file operations event data.

**Properties:**

| Property | Description |
|----------|-------------|
| `FilePath` | Gets the full path of the file for which the event is occurring. |
| `KnownToBeUnmodified` | This file operation event is for a that is known to be unmodified. |
| `ReadOnly` | This file operation event is for a read-only file or not. |
| `ReferenceFile` | This file operation event is for a reference file (i.e. |
| `ReloadNested` | This file operation event is for a reload triggered by an ancestor being reloaded. |
| `ReloadPrimary` | This file operation event is for a file being explicitly reloaded. |
| `VetoStatus` | Gets the veto status of the file operation event. |

---

### `FileWillOpenEventHandler`
> A delegate implemented by observers that are interested in file opening events.

---

### `IExtensionApplication`
> This is class Autodesk.AutoCAD.Runtime.IExtensionApplication.

**Methods:**

| Method | Description |
|--------|-------------|
| `Initialize` | This is Initialize, a member of class IExtensionApplication. |
| `Terminate` | This is Terminate, a member of class IExtensionApplication. |

---

### `IJavaScriptCallable`
> This is class Autodesk.AutoCAD.Runtime.IJavaScriptCallable.

**Properties:**

| Property | Description |
|----------|-------------|
| `EntryPoint` | This is EntryPoint, a member of class IJavaScriptCallable. |

---

### `IMenuItem`
> This is class Autodesk.AutoCAD.Runtime.IMenuItem.

**Properties:**

| Property | Description |
|----------|-------------|
| `Checked` | This is Checked, a member of class IMenuItem. |
| `Enabled` | This is Enabled, a member of class IMenuItem. |
| `Icon` | This is Icon, a member of class IMenuItem. |
| `Items` | This is Items, a member of class IMenuItem. |
| `Text` | This is Text, a member of class IMenuItem. |
| `Visible` | This is Visible, a member of class IMenuItem. |

**Methods:**

| Method | Description |
|--------|-------------|
| `OnClicked(EventArgs)` | This is OnClicked, a member of class IMenuItem. |

**Events:**

| Event | Description |
|-------|-------------|
| `Click` | This is Click, a member of class IMenuItem. |

---

### `Interop`
> This class provides interoperability capabilities for managed classes.

**Methods:**

| Method | Description |
|--------|-------------|
| `AttachUnmanagedObject(DisposableWrapper, IntPtr, Boolean)` | Attaches the wrapper to an unmanaged resource. The wrapper must be compatible with the unmanaged ... |
| `Check(Int32)` | Checks returnValue and throws an exception if it does not equal to the reference object. |
| `CheckAds(Int32)` | This method throws an InvalidInput exception if returnValue is anything other than RTNORM. |
| `CheckAdsForCancel(Int32)` | This method returns true if returnValue is RTNORM or RTNONE, or false if it is RTCAN. |
| `CheckBool(Boolean)` | This method throws System.InvalidOperationException if returnValue is false. |
| `CheckBoolean(Int32)` | This method throws System.InvalidOperationException if returnValue evaluates to false. |
| `CheckNull(IntPtr)` | If returnValue is null (or System.IntPtr.Zero), this method throws System.NullReferenceException. |
| `DetachUnmanagedObject(DisposableWrapper)` | Detaches the wrapper from the underlying unmanaged resource. |
| `SetAutoDelete(DisposableWrapper, Boolean)` | Sets a Boolean indicating whether the given wrapper object owns the underlying unmanaged resource... |
| `ThrowExceptionForErrorStatus(Int32)` | This method throws a new Autodesk.AutoCAD.Runtime.Exception> exception. |

---

### `IPointCloudExtractionProgressCallback`
> Specifies the call for the point cloud line extraction process.

**Methods:**

| Method | Description |
|--------|-------------|
| `Cancel` | Cancels the progress. |
| `Cancelled` | Specifies whether or not the callback is cancelled. |
| `End` | Specifies the end of the process. |
| `UpdateCaption(String)` | Updates the caption displayed in the progress dialog, if any. |
| `UpdateProgress(Int32)` | Updates the progress, from 0 ~ 99. |
| `UpdateRemainTime(Double)` | Updates the remaining time of the progress, in seconds. |

---

### `JavaScriptCallbackAttribute`
> This is class Autodesk.AutoCAD.Runtime.JavaScriptCallbackAttribute.

**Constructors:**

- `JavaScriptCallbackAttribute(String)` — This is JavaScriptCallbackAttribute, a member of class JavaScriptCallbackAttribute.

**Properties:**

| Property | Description |
|----------|-------------|
| `EntryPoint` | This is EntryPoint, a member of class JavaScriptCallbackAttribute. |

---

### `JavaScriptClassAttribute`
> This is class Autodesk.AutoCAD.Runtime.JavaScriptClassAttribute.

**Properties:**

| Property | Description |
|----------|-------------|
| `Type` | This is Type, a member of class JavaScriptClassAttribute. |

---

### `LispDataType`
> This class enumerates the valid Lisp data types.

---

### `LispFunctionAttribute`
> This class extends the Attribute and ICommandLine interfaces.

**Constructors:**

- `LispFunctionAttribute(String, String, String)` — Constructs an object of the given name, localized ID, and help topic.
- `LispFunctionAttribute(String, String, String, String)` — Constructor.
- `LispFunctionAttribute(String, String)` — Constructs an object of the given name and localized ID.
- `LispFunctionAttribute(String)` — Constructs an object of the given name.

**Properties:**

| Property | Description |
|----------|-------------|
| `GlobalName` | Returns the GlobalName property value. |
| `HelpFileName` | Returns the HelpFileName property value. |
| `HelpTopic` | Returns the HelpTopic property value. |
| `LocalizedNameId` | Returns the LocalizedNameId property value. |

---

### `Marshaler`
> This class provides utility methods for converting bitmaps and subentity paths between managed objects and unmanaged pointers.

**Methods:**

| Method | Description |
|--------|-------------|
| `AcValueToObject(IntPtr)` | Converts acValueObj to Object. |
| `BitmapInfoToBitmap(IntPtr)` | Converts bitmapInfo to Bitmap. |
| `BitmapToBitmapInfo(Bitmap)` | Converts bitmap to BitmapInfo. |
| `CopyToManagedFullSubentityPath(IntPtr)` | Returns the result of converting path to a managed path object. |
| `CopyToUnmanagedFullSubentityPath(FullSubentityPath, IntPtr)` | Converts path to an unmanaged path object. |
| `ObjectToAcValue(Object, IntPtr)` | Overloads for the Marshaler.ObjectToAcValue method. |
| `ObjectToResbuf(Object)` | This is ObjectToResbuf, a member of class Marshaler. |

---

### `ModuleLoadAbortedEventHandler`
> This is type Autodesk.AutoCAD.Runtime.ModuleLoadAbortedEventHandler.

---

### `ModuleLoadedEventHandler`
> This is type Autodesk.AutoCAD.Runtime.ModuleLoadedEventHandler.

---

### `ModuleLoadingEventHandler`
> This is type Autodesk.AutoCAD.Runtime.ModuleLoadingEventHandler.

---

### `ModuleUnloadAbortedEventHandler`
> This is type Autodesk.AutoCAD.Runtime.ModuleUnloadAbortedEventHandler.

---

### `ModuleUnloadedEventHandler`
> This is type Autodesk.AutoCAD.Runtime.ModuleUnloadedEventHandler.

---

### `ModuleUnloadingEventHandler`
> This is type Autodesk.AutoCAD.Runtime.ModuleUnloadingEventHandler.

---

### `Overrule`
> This .NET class wraps the ObjectARX class AcRxOverrule.

**Properties:**

| Property | Description |
|----------|-------------|
| `Overruling` | This .NET property wraps the ObjectARX methods AcRxOverrule::isOverruling() and AcRxOverrule::set... |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddOverrule(RXClass, Overrule, Boolean)` | This .NET method wraps the ObjectARX method AcRxOverrule::addOverrule(). |
| `HasOverrule(RXObject, RXClass)` | This .NET method wraps the ObjectARX method AcRxOverrule::hasOverrule(). |
| `IsApplicable(RXObject)` | This .NET method wraps the ObjectARX method AcRxOverrule::isApplicable(). |
| `RemoveOverrule(RXClass, Overrule)` | This .NET method wraps the ObjectARX method AcRxOverrule::removeOverrule(). |
| `SetCustomFilter` | Enables the use of the IsApplicable method in determining whether an overrule applies. |
| `SetExtensionDictionaryEntryFilter(String)` | Enables the use of extension dictionary lookups to determine whether overrules apply. |
| `SetIdFilter(ObjectId[])` | Enables the use of id lookups to determine whether overrules apply. |
| `SetNoFilter` | Disables all of the filter methods (SetCustomFilter, SetExtensionDictionaryEntryFilter, SetIdFilt... |
| `SetXDataFilter(String)` | Enables the use of xdata in determining whether overrules apply. |

---

### `PerDocumentClassAttribute`
> This custom attribute class is used to mark a type so that an instance of that type will be instantiated for each document open/opened in AutoCAD.

**Properties:**

| Property | Description |
|----------|-------------|
| `Type` | This is Type, a member of class PerDocumentClassAttribute. |

---

### `PointCloudExtractor`
> This wraps the AcPointCloudExtractor, which can extract point cloud in a plan and output line/pline.

**Methods:**

| Method | Description |
|--------|-------------|
| `AppendLineProfile(PointCloudExtractResult, ObjectId, String, Color)` | Appends line according to the extract result. |
| `AppendPolylineProfile(PointCloudExtractResult, ObjectId, String, Color, Double)` | Appends polylines according to the extract result. |
| `Extract(PointCloudEx, Vector3d, Vector3d, Point3d, ExtractOption, IPointCloudExtractionProgressCallback)` | The extract method returns the extract result. |

---

### `PointCloudExtractResult`
> Provides the point cloud line extraction result.

---

### `ProfileCurve2d`
> This wraps the profile curve2d, which is the output of basic elements of point cloud extraction result.

**Constructors:**

- `ProfileCurve2d(CircularArc2d)` — Constructor with an arc.
- `ProfileCurve2d(LineSegment2d)` — Constructor with a line segment.
- `ProfileCurve2d()` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Arc` | Specifies it as an arc. |
| `IsArc` | Returns an arc. |
| `IsSegment` | Returns a segment. |
| `LineSeg` | Specifies it as a line segment. |

---

### `ProfileCurveType`
> Specifies the extraction curve type.

---

### `ProgressMeter`
> This .NET class wraps the AcDbHostApplicationProgressMeter ObjectARX class.

**Methods:**

| Method | Description |
|--------|-------------|
| `MeterProgress` | You should maintain a long data member to count the number of times MeterProgress() has been called. |
| `SetLimit(Int32)` | Called to identify the maximum number of times MeterProgress() is called. |
| `Start` | Sets the progress meter to its initial reading and make it visible. |
| `Start(String)` | Sets the progress meter to its initial reading and make it visible. |
| `Stop` | Cause the meter to cease to be visible. |

---

### `Registry`
> This is class Autodesk.AutoCAD.Runtime.Registry.

**Properties:**

| Property | Description |
|----------|-------------|
| `ClassesRoot` | This is ClassesRoot, a member of class Registry. |
| `CurrentConfig` | This is CurrentConfig, a member of class Registry. |
| `CurrentUser` | This is CurrentUser, a member of class Registry. |
| `LocalMachine` | This is LocalMachine, a member of class Registry. |

---

### `RegistryKey`
> This is class Autodesk.AutoCAD.Runtime.RegistryKey.

**Constructors:**

- `RegistryKey(RegistryKey)` — This is RegistryKey, a member of class RegistryKey.

**Properties:**

| Property | Description |
|----------|-------------|
| `SubKeyCount` | This is SubKeyCount, a member of class RegistryKey. |
| `ValueCount` | This is ValueCount, a member of class RegistryKey. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Close` | This is Close, a member of class RegistryKey. |
| `CreateSubKey(String, RegistryKeyPermissionCheck, RegistryOptions)` | This is CreateSubKey, a member of class RegistryKey. |
| `CreateSubKey(String, RegistryKeyPermissionCheck)` | This is CreateSubKey, a member of class RegistryKey. |
| `CreateSubKey(String)` | This is CreateSubKey, a member of class RegistryKey. |
| `DeleteSubKey(String)` | This is DeleteSubKey, a member of class RegistryKey. |
| `DeleteSubKeyTree(String)` | This is DeleteSubKeyTree, a member of class RegistryKey. |
| `DeleteValue(String)` | This is DeleteValue, a member of class RegistryKey. |
| `Dispose` | This is Dispose, a member of class RegistryKey. |
| `GetBaseKey(RegistryHive)` | This is GetBaseKey, a member of class RegistryKey. |
| `GetSubKeyNames` | This is GetSubKeyNames, a member of class RegistryKey. |
| `GetValue(String, Object, RegistryValueOptions)` | This is GetValue, a member of class RegistryKey. |
| `GetValue(String, Object)` | This is GetValue, a member of class RegistryKey. |
| `GetValue(String)` | This is GetValue, a member of class RegistryKey. |
| `GetValueKind(String)` | This is GetValueKind, a member of class RegistryKey. |
| `GetValueNames` | This is GetValueNames, a member of class RegistryKey. |
| `OpenBaseKey(RegistryHive, RegistryView)` | This is OpenBaseKey, a member of class RegistryKey. |
| `OpenSubKey(String, Boolean)` | This is OpenSubKey, a member of class RegistryKey. |
| `OpenSubKey(String, RegistryKeyPermissionCheck)` | This is OpenSubKey, a member of class RegistryKey. |
| `OpenSubKey(String)` | This is OpenSubKey, a member of class RegistryKey. |
| `SetValue(String, Object, RegistryValueKind)` | This is SetValue, a member of class RegistryKey. |
| `SetValue(String, Object)` | This is SetValue, a member of class RegistryKey. |

---

### `RuntimeSystem`
> This class initializes the application host services and the runtime factories that produce managed ObjectARX objects for an AutoCAD managed application.

**Methods:**

| Method | Description |
|--------|-------------|
| `Initialize(HostApplicationServices, Int32)` | Invoked during runtime initialization. |
| `Main(IntPtr, Int32)` | Initializes the .NET Runtime using ICLRRuntimeHost. |
| `Terminate` | Called only when AutoCAD exits. |

---

### `RXClass`
> This .NET class wraps the AcRxClass ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `AppName` | Returns the application name string which is the last parameter in the ACRX_DXF_DEFINE_MEMBERS ma... |
| `ClassVersion` | Returns DWG_VERSION and MAINTENANCE_VERSION, which must be specified when the class is registered. |
| `DxfName` | Returns the DXF name for the class. |
| `MyParent` | Returns the Class object associated with the base class of the class that is represented by the C... |
| `Name` | Returns a string that is the name of the C++ class represented by this Class object. |
| `ProxyFlags` | Returns the value which was set as the third parameter to either the global newClass() pseudo-con... |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddX(RXClass, RXObject)` | Adds the class protocol extension object protocolObject into the protocol extension object dictio... |
| `Create` | Creates a new instance of the C++ class that this RxClass object represents. |
| `DelX(RXClass)` | Searches the Class object's protocol extension dictionary for an entry with the key protocolClass... |
| `GetRuntimeType` | Gets the type declaration of the class. |
| `GetX(RXClass)` | Returns the protocol extension object stored with the key protocolClass. |
| `IsDerivedFrom(RXClass)` | When an object's isKindOf() method is called, its associated Class object's isDerivedFrom() is ca... |
| `QueryX(RXClass)` | Returns the protocol extension object stored with the key protocolClass. |

**Events:**

| Event | Description |
|-------|-------------|
| `EntityAlignment` | Automatically aligns block instances to adjacent objects. |

---

### `RXObject`
> This .NET class wraps the AcRxObject ObjectARX class.

**Methods:**

| Method | Description |
|--------|-------------|
| `Clone` | Creates a clone of the object and returns a pointer to the clone. |
| `CompareTo(Object)` | Allow classes to provide a means to compare class objects. |
| `CopyFrom(RXObject)` | Copies the contents of other into the messaged object, whenever feasible. |
| `GetClass(Type)` | Looks up and returns the RXClass object that corresponds to type. |
| `GetRXClass` | Returns the RXClass. |
| `QueryX(RXClass)` | Searches for a protocol extension object associated with this object. |
| `X(RXClass)` | Searches for a protocol extension object associated with this class. |

---

### `SecuredApplicationAttribute`
> This attribute is used to grant access to ObjectDBX.

**Constructors:**

- `SecuredApplicationAttribute(String, String, String, String)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ClientPublicKey` | Returns the ClientPublicKey property value. |
| `ClientSignature` | Returns the ClientSingature property value. |
| `License` | Returns the License property value. |
| `OurSignature` | Returns the base64 encoded digital signature computed over the license. |

---

### `SynchronizationContext`
> This is class Autodesk.AutoCAD.Runtime.SynchronizationContext.

**Methods:**

| Method | Description |
|--------|-------------|
| `CreateCopy` | This is CreateCopy, a member of class SynchronizationContext. |
| `OperationCompleted` | This is OperationCompleted, a member of class SynchronizationContext. |
| `OperationStarted` | This is OperationStarted, a member of class SynchronizationContext. |
| `Wait(IntPtr[], Boolean, Int32)` | This is Wait, a member of class SynchronizationContext. |

---

### `SystemObjects`
> This class provides access to the Class Dictionary, Service Dictionary, and Dynamic Linker system objects.

**Properties:**

| Property | Description |
|----------|-------------|
| `ClassDictionary` | Accesses the class dictionary. |
| `DynamicLinker` | Accesses the dynamic linker. |
| `ServiceDictionary` | Accesses the service dictionary. |

---

### `SystemVariableEnumerator`
> This class provides a way to iterator over all of the public system variables and get their names, data type, range (if applicable), read-only status, and how they are stored.

**Constructors:**

- `SystemVariableEnumerator()` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Current` | Returns a Variable object containing the data of the current sysvar in the enumerator. |

**Methods:**

| Method | Description |
|--------|-------------|
| `MoveNext` | This method moves the iterator to the next sysvar and returns true if there are more sysvars afte... |
| `Reset` | This method resets the enumerator to the first sysvar. |

---

### `Variable`
> Represents a variable in the system.

**Constructors:**

- `Variable(IntPtr, Boolean)` — This is Variable, a member of class Variable.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsLocked` | Gets a value indicating whether the variable is locked by a CAD Administrator. |
| `IsReadOnly` | Gets or sets a value indicating whether the variable is read-only, true if the variable is read-o... |
| `Name` | Gets the name of the variable in a String. |
| `PrimaryType` | Gets the primary data type of the variable. |
| `Range` | Gets the RangeInfo object that provides the valid range of the variable or NULL if no range restr... |
| `SecondaryType` | Gets the secondary data type of the variable. |
| `Storage` | Gets the StorageType enum value that reprents the storage type of the variable. |
| `TypeFlags` | Gets the type flags of the variable. |
| `Value` | Gets or sets the value of the variable. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Reset` | Resets this variable to its default value. |

**Events:**

| Event | Description |
|-------|-------------|
| `Changed` | Event fired when the variable changed. |
| `Changing` | Event fired when variable changing. |

---

### `VariableChangedEventArgs`
> Provides more information in conjunction with AcRxVariableReactor::changed event.

**Properties:**

| Property | Description |
|----------|-------------|
| `NewValue` | Gets the new value of the variable. |
| `OldValue` | Gets the old value of the variable. |

---

### `VariableChangedEventHandler`
> A delegate implemented by observers that are interested in variable changed events.

---

### `VariableChangingEventArgs`
> Contains variable changing event data.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsResetting` | Returns true if the value is due to reset. |
| `NewValue` | Gets the new value for the variable. |
| `OldValue` | Gets the old value for the variable. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Veto(String)` | Vetos the variable change. |

---

### `VariableChangingEventHandler`
> A delegate implemented by observers that are interested in variable changing events.

---

### `Variables`
> A singleton instance of this collection represents all variables in the system.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetAllNames` | Retrieves the names of all variables currently registered in the system. |
| `GetEnumerator` | Returns an object that implements the System.Collections.IEnumerator interface that can iterate t... |
| `Reset(StorageType)` | Resets variables in this collection, filtered by "filter", to their default values. |

**Events:**

| Event | Description |
|-------|-------------|
| `Changed` | Event fired when variables changed. |
| `Changing` | Event fired when variables changing. |

---

### `WrapperAttribute`
> This class defines an attribute that identifies the corresponding wrapped ObjectARX class or member.

**Constructors:**

- `WrapperAttribute(String)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `WrappedClass` | Returns the WrappedClass property value. |

---

