# Publishing

> Namespace: `Autodesk.AutoCAD.Publishing`  
> AutoCAD 2025 (net8.0)

## Large Classes (separate files)

- **[`PublishSheetEventArgs`](Publishing.PublishSheetEventArgs.md)** (55 members) — This class provides data for the PublishSheet event.

---

### `AboutToBeginBackgroundPublishingEventArgs`
> This class provides data for the AboutToBeginBackgroundPublishing event.

**Properties:**

| Property | Description |
|----------|-------------|
| `DsdData` | Returns the DsdData property value. |
| `JobWillPublishInBackground` | Returns the JobWillPublishInBackground property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ReadPrivateSection(String)` | Reads the private section. |

---

### `AboutToBeginPublishingEventArgs`
> This class provides data for the AboutToBeginPublishing event.

**Properties:**

| Property | Description |
|----------|-------------|
| `DsdData` | Assesses the DsdData property value. |
| `JobWillPublishInBackground` | Returns the JobWillPublishInBackground property value. |
| `PlotLogger` | Assesses the PlotLogger property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ReadPrivateSection(String)` | Reads the private section. |

---

### `BeginAggregationEventArgs`
> This class provides data for the BeginAggregation event.

**Properties:**

| Property | Description |
|----------|-------------|
| `DwfFileName` | Returns the DwfFileName property value. |
| `DwfPassword` | Returns the DwfPassword property value. |
| `PlotLogger` | Returns the PlotLogger property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddGlobalPropertyRange(EPlotProperty[])` | Adds a global property range. |
| `AddGlobalResourceRange(EPlotResource[])` | Adds a global resource range. |

---

### `BeginPublishingSheetEventArgs`
> This class provides data for the BeginPublishingSheet event.

**Properties:**

| Property | Description |
|----------|-------------|
| `DsdEntry` | Returns the DsdEntry property value. |
| `PlotLogger` | Returns the PlotLogger property value. |
| `UniqueId` | Returns the UniqueId property value. |

---

### `Dwf3dNavigationTreeNode`
> This .NET class wraps the Ac3dDwfNavTreeNode ObjectARX class.

**Constructors:**

- `Dwf3dNavigationTreeNode()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Children` | Returns an array of all the children in the tree node. |
| `DisplayName` | Returns the name of the tree node. |
| `IsBlock` | Returns true if the node is grouped by block. |
| `IsGroup` | Returns true if the tree node is a group. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetKeys` | Returns the graphic identifiers included in this tree node. |
| `SetKeys(Int32[])` | Sets the graphic identifiers included in this tree node. |

---

### `Dwf3dNavigationTreeNodeCollection`
> This class contains a collection of Dwf3dNavigationTreeNode objects.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | Returns the number of objects in this collection. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(Dwf3dNavigationTreeNode)` | Adds a node to this collection. |
| `Remove(Dwf3dNavigationTreeNode)` | Removes the object represented by value from this collection. |

---

### `DwfNode`
> This class is similar to the AcDMMNode ObjectARX class.

**Constructors:**

- `DwfNode()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `NodeId` | Returns the NodeId property. |
| `NodeName` | Returns the NodeName property value. |

---

### `EPlotAttribute`
> This class is a container for EPlot attributes.

**Constructors:**

- `EPlotAttribute()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Name` | Returns the Name property value. |
| `Ns` | Returns the Ns property value. |
| `NsUrl` | Returns the NsUrl property value. |
| `Value` | Returns the Value property value. |

---

### `EPlotAttributeCollection`
> This class contains a collection of Publishing.EPlotAttribute objects.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | Number of EPlotAttributes in the collection. |
| `IsSynchronized` | Returns true if the EPlotAttributes are synchronized, esle false. |
| `SyncRoot` | Returns SyncRoot property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(EPlotAttribute)` | Adds this value to the attribute collection. |
| `Clear` | Deletes the attribute collection objects. |
| `CopyTo(Array, Int32)` | Copies the entire collection to another zero-based array. |
| `GetEnumerator` | Returns an enumerator object for this collection. |

---

### `EPlotProperty`
> This .NET class corresponds to the AcDMMEPlotProperty ObjectARX class.

**Constructors:**

- `EPlotProperty()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Attributes` | Accesses the Attributes property value. |
| `Category` | Returns the Category property value. |
| `Name` | Returns the Name property value. |
| `Type` | Returns the Type property value. |
| `Units` | Returns the Units property value. |
| `Value` | Returns the Value property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddEplotAttribute(EPlotAttribute)` | Adds a new XMLAttribute object to the internal vector of XML Attributes. |
| `AddEPlotAttribute(String, String, String, String)` | Creates and adds a new XMLAttribute object to the internal vector of XML Attributes. |

---

### `EPlotPropertyBag`
> This .NET class corresponds to the AcDMMEPlotProperties ObjectARX class.

**Constructors:**

- `EPlotPropertyBag()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Id` | Returns the Id property value. |
| `NamespaceLocation` | Returns the NameSpaceLocation property value. |
| `NamespaceUrl` | Returns the NameSpaceUrl property value. |
| `Properties` | Accesses the Properties property value. |
| `References` | Returns the References property value. |

---

### `EPlotPropertyCollection`
> This class contains a collection of EPlotPropertyobjects.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | Returns the number of objects in this collection. |
| `IsSynchronized` | Assesses if the object is synchronized. |
| `SyncRoot` | Accesses the synchronized root. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(EPlotProperty)` | Adds an EPlotProperty object to this collection. |
| `Clear` | Removes all objects from the collection. |
| `CopyTo(Array, Int32)` | Copies objects in array to this collection. |
| `GetEnumerator` | Returns an enumerator object for this collection. |

---

### `EPlotResource`
> This .NET class corresponds to the AcDMMResourceInfo ObjectARX class.

**Constructors:**

- `EPlotResource()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Mime` | Returns the Mime property value. |
| `Path` | Returns the Path property value. |
| `Role` | Returns the Role property value. |

---

### `OptionsDialogResult`
> This class represents the return value of the Publisher.ShowDwfOptionsDialog method.

**Properties:**

| Property | Description |
|----------|-------------|
| `DsdData` | Accesses the DsdData property value. |
| `PlotConfig` | Accesses the PlotConfig property value. |
| `Status` | Returns the Status property value. |

---

### `PublishEntityEventArgs`
> This class provides data for the PublishEntity event.

**Properties:**

| Property | Description |
|----------|-------------|
| `EffectiveBlockLayerId` | Accesses the EffectiveBlockLayerId property value. |
| `Entity` | Accesses the Entity property value. |
| `IsCancelled` | Returns the Iscanceled property value. |
| `PlotLogger` | Accesses the PlotLogger property value. |
| `UniqueEntityId` | Returns the UniqueEntityId property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add3DDwfProperty(String, String, String)` | Call this method to add 3D DWF properties to entities when Reactor.OnBeginEntity notification is ... |
| `AddNodeToMap(ObjectId, ObjectIdCollection, Int32)` | Assigns a node ID to any entity ID. |
| `AddPropertiesIds(EPlotPropertyBag, DwfNode)` | Assigns EPlot properties ID to a node. |
| `AddPropertyBag(EPlotPropertyBag)` | Adds a property bag. |
| `Cancel` | Cancels the entire plot operation. |
| `Flush` | Forces the graphic pipeline to be flushed, to ensure synchronization. |
| `GetCurrentEntityNode(ObjectIdCollection)` | Determines if this entity has already been assigned a node. |
| `getEntityBlockRefPath` | Returns the block ref path for the current entity. |
| `GetEntityNode(ObjectId, ObjectIdCollection)` | Looks up any entity ID in the map of ID-to-node to determine whether the node has already been as... |
| `GetGraphicIDs` | Returns an array of graphic node IDs associated with this entity. |
| `GetNextAvailableNode` | Returns the next unused integer node number. |
| `SetCurrentNode(Int32, ObjectIdCollection)` | Determines which node is assigned to the current entity. |
| `SetNodeName(Int32, String)` | Allows a client to change the node name but not the node number. |

---

### `Publisher`
> This .NET class implements events defined by the AcDMMReactor, AcPublishReactor, and AcPublishUiReactor ObjectARX classes.

**Properties:**

| Property | Description |
|----------|-------------|
| `CurrentPublishedSheetSetPath` | . |

**Methods:**

| Method | Description |
|--------|-------------|
| `FireAboutToBeginBackgroundPublishing(AboutToBeginBackgroundPublishingEventArgs)` | AboutToBeginBackgroundPublishingEventArgs event fired before the background publishing begins. |
| `FireAboutToBeginPublishing(AboutToBeginPublishingEventArgs)` | AboutToBeginBackgroundPublishingEventArgs event fired before publishing begins. |
| `FireAboutToEndPublishing(PublishEventArgs)` | See AboutToEndPublishing event. |
| `FireAboutToMoveFile(PublishEventArgs)` | See AboutToMoveFile event. |
| `FireBeginAggregation(BeginAggregationEventArgs)` | See BeginAggregation event. |
| `FireBeginEntity(PublishEntityEventArgs)` | See BeginEntity event. |
| `FireBeginPublishingSheet(BeginPublishingSheetEventArgs)` | See BeginPublishingSheet event. |
| `FireBeginSheet(PublishSheetEventArgs)` | See BeginSheet event. |
| `FireCancelledOrFailedPublishing(PublishEventArgs)` | See CancelledOrFailedPublishing event. |
| `FireEndEntity(PublishEntityEventArgs)` | See EndEntity event. |
| `FireEndPublish(PublishEventArgs)` | See EndPublish event. |
| `FireEndSheet(PublishSheetEventArgs)` | See EndSheet event. |
| `FireInitPublishOptionsDialog(PublishUIEventArgs)` | See InitPublishOptionsDialog event. |
| `PublishDsd(String, PlotProgressDialog)` | Publishes dsdfile with the status indicated in plotProgressDialog. A DSD file is an INI file used... |
| `PublishExecute(DsdData, PlotConfig)` | Publishes dsdData with the status indicated in plotConfig. |
| `PublishSelectedLayouts(Boolean)` | Publishes the selected layouts. |
| `ShowDwfOptionsDialog(DsdData, PlotConfig, String)` | Returns the DWF options dialog result. |

**Events:**

| Event | Description |
|-------|-------------|
| `AboutToBeginBackgroundPublishing` | Occurs when the plot operation is about to start. |
| `AboutToBeginPublishing` | Occurs when the plot operation is about to start. |
| `AboutToEndPublishing` | Occurs when the publish job is about to end. |
| `AboutToMoveFile` | Occurs after a multipage DWF has been aggregated, but before the temporary DWF file has been move... |
| `BeginAggregation` | Occurs after all of the temporary DWF files for the job have been plotted and aggregation into a ... |
| `BeginEntity` | Occurs before each entity on the sheet is plotted. |
| `BeginPublishingSheet` | Occurs at the start of the plot operation. |
| `BeginSheet` | Occurs before any entities are plotted, to let clients know about the sheet that is about to be p... |
| `CancelledOrFailedPublishing` | Occurs if the job is being canceled or aborted due to user input or due to an error. |
| `EndEntity` | Occurs after each entity on the sheet is plotted. |
| `EndPublish` | Occurs at the end of the publish job. |
| `EndSheet` | Indicates that all entities on the sheet have been plotted, to notify clients that plotting of th... |
| `InitPublishOptionsDialog` | Occurs when the Publish Options dialog is about to be displayed. |

---

### `PublishEventArgs`
> This class provides data for the Publish event.

**Properties:**

| Property | Description |
|----------|-------------|
| `DwfFileName` | Returns the DwfFileName property value. |
| `DwfPassword` | Returns the DwfPassword property value. |
| `IsMultiSheetDwf` | Returns the IsMultiSheetDwf property value. |
| `TemporaryDwfFileName` | Returns the TemporaryDwfFileName property value. |

---

### `PublishUIEventArgs`
> This class provides data for the PublishUI event.

**Properties:**

| Property | Description |
|----------|-------------|
| `DsdData` | . |
| `IUnknown` | Returns the IUnknown property value. |
| `JobWillPublishInBackground` | Returns the JobWillPublishInBackground property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ReadPrivateSection(String)` | Reads the private section. |

---

