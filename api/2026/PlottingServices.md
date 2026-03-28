# PlottingServices

> Namespace: `Autodesk.AutoCAD.PlottingServices`  
> AutoCAD 2026 (net8.0)

---

### `AppPlotStatus`
> This enumeration wraps the AcPlHostAppServices::PlotStatus ObjectARX enum.

---

### `BeginDocumentEventArgs`
> This class encapsulates the plot-specific information required by the BeginDocument event.

**Properties:**

| Property | Description |
|----------|-------------|
| `DocumentName` | Returns the DocumentName property value. |
| `FileName` | Returns the FileName property value. |
| `PlotInfo` | Returns the PlotInfo property value. |
| `PlotToFile` | Returns the PlotToFile property value. |

---

### `BeginPageEventArgs`
> This class encapsulates the plot-specific information required by the BeginPage event.

**Properties:**

| Property | Description |
|----------|-------------|
| `LastPage` | Returns the LastPage property value. |
| `PlotInfo` | Returns the PlotInfo property value. |
| `PlotPageInfo` | Returns the PlotPageInfo property value. |

---

### `BeginPlotEventArgs`
> This class encapsulates the plot-specific information required by the BeginPlot event.

**Properties:**

| Property | Description |
|----------|-------------|
| `PlotProgress` | Returns the PlotProgress property value. |
| `PlotType` | Returns the PlotType property value. |

---

### `CustomSizeResults`
> This enumeration wraps the AcPlPlotInfoValidator::eCustomSizeResult ObjectARX enum.

---

### `DeviceType`
> This enumeration wraps the GS::DeviceType ObjectARX enumeration.

---

### `DsdData`
> This .NET class wraps the AcPlDSDData ObjectARX class.

**Constructors:**

- `DsdData()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `CategoryName` | Allows to group a publish job into individual categories. |
| `DestinationName` | Gives the output DWF file path. |
| `Dwf3dOptions` | Returns the 3D DWF options object. |
| `InitializeLayouts` | Determines whether the publish process attempts to initialize uninitialized layouts. |
| `IsHomogeneous` | Returns a Boolean indicating whether all the sheets in the sheet set are homogenous (in other wor... |
| `IsSheetSet` | Returns a Boolean indicating whether the DSD data is sheet set information. |
| `LogFilePath` | Returns the path to the file to which the publish operation logs errors. |
| `MajorVersion` | Returns the major version number of the DSD file (if one was already read using the readDSD() met... |
| `MinorVersion` | Returns the minor version number of the DSD file (if one was already read using the readDSD() met... |
| `NoOfCopies` | Returns the quantity of each sheet or layout to be plotted. |
| `Password` | Returns the password or phrase used to protect the contents of the output DWF file. |
| `PlotStampOn` | Returns a Boolean indicating whether plot stamping is on. |
| `ProjectPath` | Returns the output folder name. |
| `SelectionSetName` | Returns the name of a named selection set. |
| `SheetSetName` | Returns the sheet set name, which will be valid only if a sheet set is being published. |
| `SheetType` | Returns the sheet type field, which is stored in the DSD file and indicates whether the publish o... |
| `UnrecognizedDataSectionNames` | Allows users of Data objects to store a collection of customized DSD sections and data. |
| `UnrecognizedDataSections` | Allows users of Data objects to store a collection of customized DSD sections and data. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Copy` | Copies sheet data from the DSD file. |
| `GetDsdEntryCollection` | Gets the array of sheets configured for publishing, which is stored in the DSD file. |
| `ReadDsd(String)` | Reads a DSD file. |
| `SetDsdEntryCollection(DsdEntryCollection)` | Sets the array of sheets configured for publishing, which is stored in the DSD file. |
| `SetUnrecognizedData(String, String)` | When a DSD file is read, sections that are not understood are collected as "unrecognized" data. |
| `WriteDsd(String)` | Writes information to a DSD file. |

---

### `DsdEntry`
> This .NET class wraps the AcPlDSDEntry ObjectARX class.

**Constructors:**

- `DsdEntry()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `DwgName` | Returns the name of the DWG file that holds the sheet to be published. |
| `Layout` | Returns the name of the layout in the DWG file returned by a call to dwgName(). |
| `Nps` | Returns the named page setup string. |
| `NpsSourceDwg` | Returns the path for the drawing file that contains the named page setup, which is identified by ... |
| `OriginalSheetPath` | Path of the original sheet to be published. |
| `Title` | Returns the title of the DSD entry. |
| `TraceSession` | Determines whether the trace session associated with the sheet is included as part of the plotted... |

**Methods:**

| Method | Description |
|--------|-------------|
| `Copy` | Description. |

---

### `DsdEntryCollection`
> This .NET class wraps the AcPlDSDEntries ObjectARX class.

**Constructors:**

- `DsdEntryCollection()` — Copies sheet entries from the DSD file.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | Returns the number of objects in this collection. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(DsdEntry)` | Adds the object represented by value to this collection. |
| `Clear` | Removes all objects from the collection. |
| `CopyTo(DsdEntry[], Int32)` | Copies objects in array to this collection. |
| `GetEnumerator` | Returns an enumerator object for this collection. |
| `Insert(Int32, DsdEntry)` | Inserts value at position index in the collection. |
| `RemoveAt(Int32)` | Removes the object whose index in the collection is index. |

---

### `Dwf3dOptions`
> This .NET class wraps the AcPl3DDwfOptions ObjectARX struct.

**Properties:**

| Property | Description |
|----------|-------------|
| `GroupByXrefHierarchy` | Groups the DWF 3d object by Xref hierarchy. |
| `PublishWithMaterials` | Publishes the DWF 3d object with materials. |

---

### `EndDocumentEventArgs`
> This class encapsulates the plot-specific information required by the EndDocument event.

**Constructors:**

- `EndDocumentEventArgs(PlotCancelStatus)` — Constructs a new object with the given status.

**Properties:**

| Property | Description |
|----------|-------------|
| `Status` | Accesses the Status property value. |

---

### `EndPageEventArgs`
> This class encapsulates the plot-specific information required by the EndPage event.

**Constructors:**

- `EndPageEventArgs(SheetCancelStatus)` — Constructs a new object with the given status.

**Properties:**

| Property | Description |
|----------|-------------|
| `Status` | Accesses the Status property value. |

---

### `EndPlotEventArgs`
> This class encapsulates the plot-specific information required by the EndPlot event.

**Constructors:**

- `EndPlotEventArgs(PlotCancelStatus)` — Constructs a new object with the given status.

**Properties:**

| Property | Description |
|----------|-------------|
| `Status` | Accesses the Status property value. |

---

### `HostAppServices`
> This .NET class wraps the AcPlHostAppServices ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `PlotLogger` | Applications implement this to return a PlotLogger object. |

**Methods:**

| Method | Description |
|--------|-------------|
| `UpdatePlotJobStatus(AppPlotStatus, String)` | Application implements this function to communicate plotting events, conditions, and results to t... |

---

### `MatchingPolicy`
> This .NET class wraps the MatchingPolicy ObjectARX class.

---

### `MediaBounds`
> This class provides properties that describe the boundaries of the media in terms of page size, lower left printable area, and upper right printable area.

**Constructors:**

- `MediaBounds(Point2d, Point2d, Point2d)` — Constructs the media bounds with given corner points.

**Properties:**

| Property | Description |
|----------|-------------|
| `LowerLeftPrintableArea` | . |
| `PageSize` | Returns the PageSize property value. |
| `UpperRightPrintableArea` | Returns the UpperRightPrintableArea property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `IsEqualTo(MediaBounds)` | This method calls MediaBounds.IsEqualTo(MediaBounds a, Tolerance tolerance) with tolerance set to... |
| `IsEqualTo(MediaBounds, Tolerance)` | This method tests a for equality to this object by comparing LowerLeftPrintableArea, PageSize, an... |
| `op_Equality(MediaBounds, MediaBounds)` | Returns true if a equals b. |
| `op_Inequality(MediaBounds, MediaBounds)` | Returns true if a does not equal b. |
| `ToString` | Returns an equivalent string representation of this object. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |

---

### `MergeStatus`
> This .NET class wraps the AcPlPlotInfo::MergeStatus ObjectARX enum.

---

### `PlotCancelStatus`
> This .NET class wraps the PlotCancelStatus ObjectARX class.

---

### `PlotConfig`
> This .NET class wraps the AcPlPlotConfig ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `CanonicalMediaNames` | Returns a list of media sizes that are supported for the current device or the PC3 files. |
| `Comment` | Returns a list of media sizes that are supported for the current device or the PC3 files. |
| `DefaultFileExtension` | Returns a character string containing the default file extensions for plot files created by this ... |
| `DeviceName` | Returns the device name or PC3 file name. |
| `DriverName` | Returns DriverName property value. |
| `FullPath` | Returns the current device or PC3 file name. |
| `IsPlotToFile` | Returns true if the device is currently configured to plot to a file. |
| `LocationName` | Returns the localized media name for the canonical media name that is passed in. |
| `PlotToFileCapability` | Returns the device's inherent capabilities for plotting to a file. |
| `PortName` | Returns the PortName property value. |
| `ServerName` | Returns the ServerName property value. |
| `TagLine` | Returns the TagLine property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetLocalMediaName(String)` | Returns the localized media name for the canonical media name that is passed in. |
| `GetMediaBounds(String)` | Returns the media bounds (page size and printable bounds) corresponding to a canonical media name. |
| `RefreshMediaNameList` | Refreshes the media information for the current device or PC3 file. |
| `SaveToPC3(String)` | Saves the current plotter configuration to the specified PC3 file name. |

---

### `PlotConfigInfo`
> This .NET class wraps the AcPlPlotConfigInfo ObjectARX class.

**Constructors:**

- `PlotConfigInfo()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `DeviceName` | Returns the device name or PC3 file name. |
| `DeviceType` | . |
| `FullPath` | Returns the current device or PC3 file name. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Clone` | Clones PlotConfigInfo data and returns it. |

---

### `PlotConfigInfoCollection`
> This .NET class wraps the AcArray > ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | Returns the number of objects in this collection. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyTo(PlotConfigInfo[], Int32)` | Copies objects in array to this collection. |
| `GetEnumerator` | Returns an enumerator object for this collection. |

---

### `PlotConfigManager`
> This .NET class wraps the AcPlPlotConfigManager ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `ColorDependentPlotStyles` | Accesses the ColorDependentPlotStyles property value. |
| `CurrentConfig` | Returns the currently loaded plotting device through PlotConfig , or null if no device is current... |
| `Devices` | Returns a list of plot devices installed on the system. |
| `NamedPlotStyles` | . |

**Methods:**

| Method | Description |
|--------|-------------|
| `SetCurrentConfig(String)` | Attempts to load the specified device or device configuration file and make it the current device. |

---

### `PlotEngine`
> This .NET class wraps the AcPlPlotEngine ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsBackgroundPackaging` | Determines whether the engine is packaging for a background plot. |

**Methods:**

| Method | Description |
|--------|-------------|
| `BeginGenerateGraphics(Object)` | Call this function when plotting a page but not already generating graphics. |
| `BeginPage(PlotPageInfo, PlotInfo, Boolean, Object)` | Call this function when plotting a document but not already in a page. Close by calling endPage()... |
| `BeginPlot(PlotProgress, Object)` | Call this function when not already plotting. |
| `Destroy` | Destroys the plot engine and unlocks the plotting pipeline. |
| `EndDocument(Object)` | Closes a call to BeginDocument(). |
| `EndGenerateGraphics(Object)` | Closes a call to BeginGenerateGraphics(). |
| `EndPage(Object)` | Closes a call to BeginPage(). |
| `EndPlot(Object)` | Closes a call to BeginPlot(). |

---

### `PlotFactory`
> This .NET class wraps the AcPlPlotFactory ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `ProcessPlotState` | . |

**Methods:**

| Method | Description |
|--------|-------------|
| `CreatePublishEngine` | Creates and returns an engine for plotting to a device (or to a file). |

---

### `PlotInfo`
> This .NET class wraps the AcPlPlotInfo ObjectARX class.

**Constructors:**

- `PlotInfo()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `DeviceOverride` | Provides an PlotConfig object to use in place of other settings. |
| `IsValidated` | Returns true if the device has been validated. |
| `Layout` | Returns the ObjectId of the layout represented by the plot info object. |
| `OverrideSettings` | Returns the current plot settings override stored in the object; may be null if no overrides have... |
| `ValidatedConfig` | Accesses the PlotConfig that will be used if the info object is plotted. |
| `ValidatedSettings` | . |

**Methods:**

| Method | Description |
|--------|-------------|
| `IsCompatibleDocument(PlotInfo)` | Returns true if the other plot info object is document compatible with this plot info object. |

---

### `PlotInfoValidator`
> This .NET class wraps the AcPlPlotInfoValidator ObjectARX class.

**Constructors:**

- `PlotInfoValidator()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `DimensionalWeight` | Returns the current dimensional weight. |
| `MediaBoundsWeight` | Returns the current media bounds weight. |
| `MediaGroupWeight` | Returns the current media group weight. |
| `MediaMatchingPolicy` | Returns the new media matching policy used by the validator for validating media sizes. |
| `MediaMatchingThreshold` | Returns the current media matching threshold, which is the maximum total of error values allowed ... |
| `PrintableBoundsWeight` | Returns the current printable bounds weight. |
| `SheetDimensionalWeight` | Returns the current sheet dimensional weight. |
| `SheetMediaGroupWeight` | Returns the current sheet media group weight. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Validate(PlotInfo)` | The validator performs validation of the layout, plot settings overrides, and plot device overrid... |

---

### `PlotLogger`
> This .NET class wraps the AcPlPlotLogger ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `ErrorHasHappenedInJob` | Indicates that an error occurred between the call to StartJob() and the call to EndJob(). |
| `ErrorHasHappenedInSheet` | Indicates that an error occurred between the call to StartSheet() and the call to EndSheet(). |
| `WarningHasHappenedInJob` | Indicates that a warning occurred between the call to StartJob() and the call to EndJob(). |
| `WarningHasHappenedInSheet` | Indicates that a warning occurred between the call to startSheet() and the call to endSheet(). |

**Methods:**

| Method | Description |
|--------|-------------|
| `EndJob` | Indicates to the PlotLogger that the entire job has been completed. |
| `EndSheet` | Indicates to the PlotLogger that an individual sheet within a job has been completed. |
| `LogAbortRetryIgnoreError(String)` | This method typically is called by the PlotLoggingErrorHandler. |
| `LogError(String)` | This method may be called directly by the application or by some part of the plot engine through ... |
| `LogInformation(String)` | This method typically is called directly by the application. |
| `LogMessage(String)` | This method may be called directly by the application or by some part of the plot engine through ... |
| `LogSevereError(String)` | This method typically is called by the PlotLoggingErrorHandler. |
| `LogTerminalError(String)` | This method typically is called by the PlotLoggingErrorHandler. |
| `LogWarning(String)` | This method may be called directly by the application or by some part of the plot engine through ... |
| `StartJob` | Indicates to the PlotLogger that the plot job has started. |
| `StartSheet` | Indicates to the PlotLogger that an individual sheet within a job has started. |

---

### `PlotMessageIndex`
> This enumeration wraps the AcPlPlotProgressDialog::PlotMSGIndex ObjectARX enum.

---

### `PlotPageInfo`
> This .NET class wraps the AcPlPlotPageInfo ObjectARX class.

**Constructors:**

- `PlotPageInfo()` — Constructor.

---

### `PlotProgress`
> This .NET class wraps the AcPlPlotProgress ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsPlotCancelled` | Clients of the plot progress dialog (like the plot engine) call this function to decide whether t... |
| `IsSheetCancelled` | Clients of the plot progress dialog (like the plot engine) call this function to decide whether t... |
| `IsVisible` | Returns true if the plot progress dialog is visible; otherwise, returns false. |
| `LowerPlotProgressRange` | Sets the lower limit of the plot progress range in a multi-sheet scenario. |
| `LowerSheetProgressRange` | Accesses the lower limit of the sheet progress range for a sheet to be plotted. |
| `PlotCancelStatus` | Clients of the plot progress dialog use this function to identify the cancel status of a plot job... |
| `PlotProgressPos` | Returns the current plot progress position, which typically falls within the plot progress range. |
| `SheetCancelStatus` | Clients of the plot progress dialog use this function to identify the cancel status of the sheet ... |
| `SheetProgressPos` | Returns the current sheet progress position, which typically falls within the sheet progress range. |
| `StatusMsgString` | The plotting pipeline uses this method to return the status string of the sheet currently being p... |
| `UpperPlotProgressRange` | Sets the upper limit of the plot progress range in a multi-sheet scenario. |
| `UpperSheetProgressRange` | Sets the upper limit of the sheet progress range for a sheet to be plotted. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Heartbeat` | Called periodically by the plotting framework during PlotEngine.BeginGenerateGraphics() and PlotE... |

---

### `PlotProgressDialog`
> This .NET class wraps the AcPlPlotProgressDialog ObjectARX class.

**Constructors:**

- `PlotProgressDialog(Boolean, Int32, Boolean)` — Constructs a plot progress dialog with the AutoCAD frame window as the parent.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsSingleSheetPlot` | Returns true if the plot progress dialog was created to handle single-sheet plots and previews. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Destroy` | Destroys the dialog. |
| `OnBeginPlot` | Indicates whether the begin plot notification was successful. |
| `OnBeginSheet` | Indicates whether the begin sheet notification was successful. |
| `OnEndPlot` | Indicates whether the end plot notification was successful. |
| `OnEndSheet` | Indicates whether the end sheet notification was successful. |

---

### `PlotReactorManager`
> This .NET class wraps the AcPlPlotReactorMgr ObjectARX class.

**Events:**

| Event | Description |
|-------|-------------|
| `BeginDocument` | Called by the plotting framework when PlotEngine.BeginDocument() has been called by an application. |
| `BeginPage` | Called by the plotting framework when PlotEngine.BeginPage() has been called by an application. |
| `BeginPlot` | Called by the plotting framework when PlotEngine.BeginPlot() has been called by an application. |
| `EndDocument` | Called by the plotting framework when PlotEngine.EndDocument() has been called by an application. |
| `EndPage` | Called by the plotting framework when PlotEngine.EndPage() has been called by an application. |
| `EndPlot` | Called by the plotting framework when PlotEngine.endPlot() has been called by an application. |
| `PageCancelled` | Called by the framework when the user has canceled the current page. |
| `PlotCancelled` | Called by the framework when the user has canceled the plot. |

---

### `PlotToFileCapability`
> This .NET enum wraps the PlotToFileCapability ObjectARX enum.

---

### `PreviewEndPlotInfo`
> This .NET class wraps the ACPL_PREVIEWENDPLOT ObjectARX class.

**Constructors:**

- `PreviewEndPlotInfo()` — Description Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Status` | Returns the Status property value. |

---

### `PreviewEndPlotStatus`
> This enumeration wraps the PreviewStatus ObjectARX enum.

---

### `PreviewEngineFlags`
> This .NET class wraps the AcPlPlotFactory::PreviewEngineFlags ObjectARX class.

---

### `ProcessPlotState`
> This .NET class wraps the AcPlPlotFactory::ProcessPlotState ObjectARX class.

---

### `RefreshCode`
> This .NET enum wraps the AcPlPlotConfigManager.RefreshCode ObjectARX enum.

---

### `SheetCancelStatus`
> This .NET enum wraps the PlotProgress::SheetCancelStatus ObjectARX enum.

---

### `SheetType`
> This .NET enum wraps the AcPlDSDEntry::SheetType ObjectARX enum.

---

### `StdConfiguration`
> This enumeration wraps the AcPlPlotConfigManager::StdConfigs ObjectARX enum.

---

