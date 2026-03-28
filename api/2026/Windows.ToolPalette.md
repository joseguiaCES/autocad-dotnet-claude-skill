# Windows.ToolPalette

> Namespace: `Autodesk.AutoCAD.Windows.ToolPalette`  
> AutoCAD 2026 (net8.0)

## Large Classes (separate files)

- **[`CatalogItem`](Windows.ToolPalette.CatalogItem.md)** (150 members) — This .NET class wraps the AcTcCatalogItem ObjectARX class.

---

### `AccessRight`
> This .NET class wraps the AccessRight ObjectARX class.

---

### `Catalog`
> This .NET class wraps the AcTcCatalog ObjectARX class.

**Constructors:**

- `Catalog()` — Default constructor.

---

### `CatalogItemCollection`
> This collection provides a container for catalog items.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | Returns the Count property value; number of items in the collection. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(CatalogItem)` | Appends item to the catalog item list. |
| `CopyTo(CatalogItem[], Int32)` | Copies objects in array to this collection. |
| `GetEnumerator` | Returns an enumerator object for this collection. |
| `Remove(CatalogItem)` | Removes the object represented by catalogItem from the collection. |

---

### `CatalogItemType`
> This .NET class wraps the CatalogItemType ObjectARX class.

---

### `CatalogSet`
> This .NET class wraps the AcTcCatalogSet ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `CatalogPath` | Returns the CatalogPath property value. |
| `Catalogs` | Returns the Catalogs property value. |
| `Scheme` | Returns the Scheme property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `LoadCatalogs` | Loads the catalogs from the paths set in the catalog set. |
| `LoadCatalogs(LoadFlags)` | Loads the catalogs from the paths set in the catalog set. |
| `SaveCatalogs` | Saves the catalogs in the catalog set. |
| `SaveCatalogs(SaveFlags)` | Saves the catalogs in the catalog set. |
| `UnloadCatalogs` | Unloads the catalogs in the catalog set. |

---

### `CatalogTypeFlags`
> This .NET enum wraps the AcTc::CatalogType ObjectARX enum.

---

### `Category`
> This .NET class wraps the AcTcCategory ObjectARX class.

**Constructors:**

- `Category()` — Default constructor.

---

### `ContextMenuMode`
> This enum defines contexts from which a tool palette context menu might be launched.

---

### `CustomToolBase`
> This abstract class defines a general custom tool that can be used to implement any type of tool supported by tool palettes.

**Properties:**

| Property | Description |
|----------|-------------|
| `CurrentShapeId` | Returns the CurrentShapeId property value. |
| `EditMode` | Returns the EditMode property value. |
| `FlyoutPackageID` | Returns the FlyoutPackageID property value. |
| `ToolGuid` | Returns the ToolGuid property value. |
| `ToolImage` | Returns the ToolImage property value. |
| `ToolName` | Returns the ToolName property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `BeginEdit` | Called by the framework before displaying the dialog to edit the tool properties. |
| `CreateFlyoutTool(Package, Package, String)` | Creates a Flyout tool, which can contain packages of other tools. |
| `CreatePalette(Catalog, String)` | Creates a Palette, and adds it to the catalog passed in. |
| `CreateShapeCatalog(String)` | Returns the singleton shape catalog, which contains the shape packages. |
| `CreateStockTool(String)` | Returns the StockTool associated with the tool. |
| `CreateTool` | Creates the tool object. |
| `DragLeave` | Called by the framework on a stock tool when a dragged object leaves a palette containing tools. |
| `DropCallback(Entity)` | Determines the application's response when a user drops entities on the Tool Palettes window from... |
| `GetDropTarget` | The framework calls this method to get the IDropTarget interface from the tool. |
| `GetStockTool` | Returns the StockTool pointer associated with the tool, and returns NULL if the stock tool is not... |
| `GetToolProperties` | Gets the IUnknown of IAcadToolProperties. |
| `New` | The framework calls this method to create a new tool. |
| `ValidateEditChanges` | Called by the framework when a tool is edited in the framework's default tool properties editor a... |

---

### `DownloadFlags`
> This .NET enum wraps the AcTc.DownloadOption ObjectARX enum.

---

### `DrawImageOption`
> This enum defines possible styles that can be used to render an image in a tool palette.

---

### `ExecutionContext`
> This .NET class wraps the ExecutionContext ObjectARX class.

---

### `FlyoutEntryAttribute`
> This attribute identifies flyout entries.

**Properties:**

| Property | Description |
|----------|-------------|
| `DispId` | Returns the dispatch ID value. |

---

### `IAcadStockTool`
> This .NET class wraps the IAcadStockTool ObjectARX class.

**Methods:**

| Method | Description |
|--------|-------------|
| `CreateTool` | This .NET method corresponds to the IAcadStockTool.CreateTool() COM interface method of AutoCAD. |

---

### `IAcadTool`
> This .NET class wraps the IAcadTool ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `EditMode` | Returns EditMode property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `BeginEdit` | This .NET method corresponds to the IAcadTool.BeginEdit() COM interface method of AutoCAD. |
| `GetDropTarget` | This .NET method corresponds to the IAcadTool.GetDropTarget() COM interface method of AutoCAD. |
| `GetStockTool` | This .NET method corresponds to the IAcadTool.GetStockTool() COM interface method of AutoCAD. |
| `GetToolProperties` | This .NET method corresponds to the IAcadTool.GetToolProperties() COM interface method of AutoCAD. |
| `New` | This .NET method corresponds to the IAcadTool.New() COM interface method of AutoCAD. |
| `ValidateEditChanges` | This .NET method corresponds to the IAcadTool.ValidateEditChanges() COM interface method of AutoCAD. |

---

### `IAcadToolContextMenu`
> This .NET class wraps the IAcadToolContextMenu ObjectARX class.

---

### `IAcadToolDragSource`
> This .NET class wraps the IAcadToolDragSource ObjectARX class.

**Methods:**

| Method | Description |
|--------|-------------|
| `DragLeaveDrawing` | This .NET method corresponds to the IAcadToolDragSource.DragLeaveDrawing() COM interface method o... |

---

### `IAcadToolDropTarget`
> This .NET class wraps the IAcadToolDropTarget ObjectARX class.

**Methods:**

| Method | Description |
|--------|-------------|
| `DragLeave` | This .NET method corresponds to the IAcadToolDropTarget.DragLeave() COM interface method of AutoCAD. |

---

### `IAcadToolFlyoutShape`
> This .NET class wraps the IAcadToolFlyoutShape ObjectARX class.

---

### `IAcadToolProperties`
> This .NET class wraps the IAcadToolProperties ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `ActiveShapeIds` | Returns the ActiveShapeIds of the tool. |
| `CurrentShapeId` | Returns the CurrentShapeId of the tool. |
| `Description` | Returns the Description of the property. |
| `HelpCommand` | Sets the Help command that specifies how the Help is displayed, whether through a HTML Help windo... |
| `HelpData` | Returns the additional Help data required to display the Help. |
| `HelpFile` | Returns the Help file, which can be an HTML file, a URL, or a compiled HTML file. |
| `ID` | Returns the ID of the tool. |
| `IsFlyoutEnabled` | Returns true if the flyout tool property is enabled, else returns false. |
| `IsReadOnly` | Determines if the tool is read-only and marks the properties as read-only when the tool propertie... |
| `Name` | Returns the name of the property. |
| `ShapePackageId` | Returns the ShapePackageId property value. |
| `ToolTipText` | Returns the tool tip text. |
| `ToolType` | Returns the type of the tool. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetAcTcTool` | This .NET method corresponds to the IAcadToolProperties.GetTool() COM interface method of AutoCAD. |
| `GetCustomData` | This .NET method corresponds to the IAcadToolProperties.GetCustomData() COM interface method of A... |

---

### `IAcPiCategorizeProperties`
> This .NET class wraps the IAcPiCategorizeProperties ObjectARX class.

---

### `IAcPiPropertyDisplay`
> This .NET class wraps the IAcPiPropertyDisplay ObjectARX class.

---

### `IAcPiPropertyUnspecified`
> This .NET class wraps the IAcPiPropertyUnspecified ObjectARX class.

---

### `IDropTarget`
> This class provides .NET access to the IDropTarget COM interface.

**Methods:**

| Method | Description |
|--------|-------------|
| `DragLeave` | Called by the framework on a stock tool when a dragged object leaves a palette containing tools. |

---

### `Image`
> This .NET class wraps the AcTcImage ObjectARX class.

**Constructors:**

- `Image()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Icon` | Returns the Icon property value. |
| `IsLoaded` | Returns true if the image is loaded, else false. |
| `SaveType` | Returns the image type to save. |
| `Size` | Returns size of the image. |
| `Type` | Returns the image type. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ConvertTo(ImageType, Boolean)` | This is ConvertTo, a member of class Image. |
| `GetBitmap(Color)` | This .NET method corresponds to Image.GetHBITMAP() COM interface method of AutoCAD. |
| `Load(IStream)` | This .NET method corresponds to Image.Load() COM interface method of AutoCAD. |
| `Load(IntPtr)` | This .NET method corresponds to Image.Load() COM interface method of AutoCAD. |
| `Load(String)` | This .NET method corresponds to Image.Load() COM interface method of AutoCAD. |
| `Save(IStream)` | This .NET method corresponds to Image.Save() COM interface method of AutoCAD. |
| `Save(String, ImageType)` | This is Save, a member of class Image. |
| `Save(String)` | This .NET method corresponds to Image.Save() COM interface method of AutoCAD. |

---

### `ImageInfo`
> This .NET class wraps the ACTC_IMAGE_INFO ObjectARX struct.

**Constructors:**

- `ImageInfo()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ResourceFile` | Returns the ResourceFile property value. |
| `ResourceName` | Returns the ResourceName property value. |
| `Size` | Returns the Size property value. |

---

### `ImageList`
> This .NET class wraps the AcTcImageList ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | The number of images in the list. |
| `ImageOptions` | Returns the image option flags. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Delete(Int32)` | Deletes the image at the specified index. |
| `DeleteAllImages` | Deletes all of the images in the image list. |
| `GetImage(Int32, Boolean)` | Returns the image at the specified index. The image is loaded if it is not already loaded. It ret... |
| `GetImageIndex(Size, Boolean, Boolean)` | If exactMatch is FALSE, and if the image with the same size is not found, then the index of the i... |
| `GetImageInfo(Int32, Boolean)` | This function will fail if a valid index is not passed. Copies the information of the image at th... |
| `LoadImageW(Int32, Boolean)` | This is LoadImageW, a member of class ImageList. |

---

### `ImageOptionFlags`
> Image option flags.

---

### `ImageType`
> This .NET enum wraps the ImageType ObjectARX enum.

---

### `IOPMPropertyDialog`
> This .NET class wraps the IOPMPropertyDialog ObjectARX class.

---

### `IOPMPropertyExtension`
> This .NET class wraps the IOPMPropertyExtension ObjectARX class.

---

### `IPerPropertyBrowsing`
> IPerPropertyBrowsing is a standard Microsoft interface.

---

### `ItemOptionFlags`
> This .NET enum wraps the AcTc.ItemOption ObjectARX enum.

---

### `LoadFlags`
> This .NET enum wraps the AcTc.LoadOption ObjectARX enum.

---

### `Package`
> This .NET class wraps the AcTcPackage ObjectARX class.

**Constructors:**

- `Package()` — Constructor.

---

### `Palette`
> This .NET class wraps the AcTcPalette ObjectARX class.

**Constructors:**

- `Palette()` — Default constructor.

---

### `PerPropertyBrowsingEntryAttribute`
> This class encapsulates properties of IPerPropertyBrowsing objects implemented for a tool palette.

**Properties:**

| Property | Description |
|----------|-------------|
| `EllipsisBmpResource` | Returns the EllipsisBmpResource property value. |
| `EllipsisBmpType` | Returns the EllipsisBmpType property value. |
| `IsFullView` | Returns the IsFullView property value. |
| `LefIconResource` | Returns the LefIconResource property value. |
| `LeftIconType` | Returns the LeftIconType property value. |
| `ProgId` | Returns the ProgId property value. |

---

### `POINTL`
> This .NET struct wraps the POINTL struct of the Windows API.

---

### `RefreshFlags`
> This .NET enum wraps the AcTc.RefreshOption ObjectARX enum.

---

### `ReturnStatus`
> This enum lists possible return status values for tool palette context menus.

---

### `SaveFlags`
> This .NET enum wraps the AcTc.SaveOption ObjectARX enum.

---

### `Scheme`
> This .NET class wraps the AcTcScheme ObjectARX class.

**Constructors:**

- `Scheme(String)` — Constructs a new scheme.

**Properties:**

| Property | Description |
|----------|-------------|
| `Name` | The name of the scheme. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetCatalogSet(CatalogTypeFlags)` | Gets the catalog set for the specified catalog type. |
| `LoadCatalogs` | Loads all the catalogs. |
| `LoadCatalogs(CatalogTypeFlags, LoadFlags)` | Loads the specified catalogs. |
| `SaveCatalogs` | Saves all the catalogs. |
| `SaveCatalogs(CatalogTypeFlags, SaveFlags)` | Saves the specified catalogs. |
| `UnloadCatalogs` | Unloads all the catalogs. |
| `UnloadCatalogs(CatalogTypeFlags)` | Unloads the specified catalogs. |

---

### `SchemeCollection`
> This collection encapsulates the schemes currently owned by the ToolPaletteManager object.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | The number of scheme collections available. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(String)` | Adds scheme collection as per the specified name. |
| `CopyTo(Scheme[], Int32)` | Copies the array of schemes starting at the specified source index. |
| `Find(String)` | Finds the scheme collection as per the specified name. |
| `GetEnumerator` | Returns an enumerator object for this collection. |
| `Remove(Scheme)` | Removes the scheme collection as per the specified name. |
| `Remove(String)` | Removes the scheme collection as per the specified name. |

---

### `StockTool`
> This .NET class wraps the AcTcStockTool ObjectARX class.

**Constructors:**

- `StockTool()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ComClassID` | Returns the class ID of the COM class that implements the stock tool by implementing the IAcadSto... |
| `ModuleFileName` | Returns the file name (with the relative or full path) of the DLL that contains the COM object im... |
| `ModuleInstallArguments` | Returns the commandline options of msiexec.exe that are used during the installation of the stock... |
| `ModuleInstallUrl` | Returns the URL of the stock tool binary that contains the MSI file for installing the stock tool. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CreateAcadStockTool` | Creates the COM object that implements the IAcadStockTool interface. |
| `CreateAcadTool` | Creates the COM object which implements the IAcadTool interface. |
| `CreateTool` | Creates the tool object. |
| `CreateTool(Boolean)` | Creates the tool object. The returned pointer is allocated in the heap and should be deleted afte... |

---

### `TargetProductInfo`
> This .NET class wraps the ACTC_TARGET_PRODUCT_INFO ObjectARX struct.

**Constructors:**

- `TargetProductInfo()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `LocaleId` | Returns the LocaleId property value. |
| `MaximumVersion` | Returns the MaximumVersion property value. |
| `MinimumVersion` | Returns the MinimumVersion property value. |
| `ProductName` | Returns the ProductName property value. |

---

### `Tool`
> This .NET class wraps the AcTcTool ObjectARX class.

**Constructors:**

- `Tool()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `CurrentShape` | Returns the current shape selected in the shape palette. |
| `CurrentShapeGuid` | Returns the current shape in the flyout tool. |
| `IsFlyoutEnabled` | Returns true if the flyout tool is enabled. |
| `ShapePackage` | Returns the shape package associated with the flyout tool. |
| `StockTool` | Returns the StockTool pointer associated with the tool. |
| `StockToolFileUrl` | Copies the stock tool file URL for downloading the stock tool file. |
| `StockToolId` | Returns the ID of the stock tool associated to the tool. |
| `ToolData` | Returns the XML node that contains the tool's custom data. |
| `ToolType` | Returns the tool type. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CreateAcadTool(Boolean)` | Creates the COM object that implements IAcadTool.If loadData is true, loads the tool’s data. If t... |
| `EnableFlyout(Boolean)` | Enables or disables a flyout tool. Set UseFlyout to true to enable the flyout, or false to disabl... |
| `GetActiveShapes` | Stores the shape tools that are currently visible in the shape palette in the array. |

---

### `ToolAttribute`
> This class contains a tool's name and the name of its image.

**Constructors:**

- `ToolAttribute(String, String)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ToolImage` | Returns the ToolImage property value. |
| `ToolName` | Returns the ToolName property value. |

---

### `ToolEditFlags`
> This enum lists types of tool edit operations.

---

### `ToolPaletteManager`
> This .NET class wraps the AcTcManager ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `CatalogPath` | Returns the absolute paths where the product's workspace catalog files are stored. |
| `Catalogs` | Returns the pointer to the workspace catalog at the specified index. |
| `Manager` | Returns the Manager property value. |
| `Schemes` | Returns the scheme object at the specified index. |
| `ShapeCatalog` | Returns the singleton shape catalog, which contains the shape packages. |
| `ShapeCatalogFile` | Copies the shape catalog file name and path to the buffer. |
| `StockToolCatalogPath` | Returns the absolute path of the location where the product's stock tool catalog files are stored. |
| `StockToolCatalogs` | Returns the stock tool catalog at the specified index. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetShapePackage(String)` | Returns the shape package stored in the shape catalog whose name matches value. |
| `LoadCatalogs` | Loads the workspace catalogs and stock tool catalogs. |
| `LoadCatalogs(CatalogTypeFlags, LoadFlags)` | Loads the workspace catalogs and stock tool catalogs. |
| `SaveCatalogs` | Saves the workspace catalogs and stock tool catalogs. |
| `SaveCatalogs(CatalogTypeFlags, SaveFlags)` | Saves the workspace catalogs and stock tool catalogs. |
| `UnloadCatalogs` | Unloads the workspace catalogs and stock tool catalogs. |
| `UnloadCatalogs(CatalogTypeFlags)` | Unloads the workspace catalogs and stock tool catalogs. |

---

### `ToolType`
> This .NET enum wraps the ToolType ObjectARX enum.

---

