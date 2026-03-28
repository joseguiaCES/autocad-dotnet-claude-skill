# Windows.ToolPalette.CatalogItem

> Namespace: `Autodesk.AutoCAD.Windows.ToolPalette`  
> AutoCAD 2026 (net8.0)  
> 150 members

### `CatalogItem`
> This .NET class wraps the AcTcCatalogItem ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `AccessRight` | Returns the access right for the item. |
| `AccessRight` | Returns the access right for the item. |
| `AutoRefresh` | True if AutoRefresh property is enabled; else false. |
| `AutoRefresh` | True if AutoRefresh property is enabled; else false. |
| `CanRefresh` | Checks whether an item can be refreshed. |
| `CanRefresh` | Checks whether an item can be refreshed. |
| `ChildCount` | Number of child members in the catalog item. |
| `ChildCount` | Number of child members in the catalog item. |
| `CreateTime` | Returns the CreateTime property value. |
| `CreateTime` | Returns the CreateTime property value. |
| `CustomData` | Returns the XML node which contains the item's custom data. |
| `CustomData` | Returns the XML node which contains the item's custom data. |
| `Description` | Description of catalog items. |
| `Description` | Description of catalog items. |
| `HasChildren` | Returns a non-zero value if the item has children. |
| `HasChildren` | Returns a non-zero value if the item has children. |
| `HelpInfoCommand` | Returns the HelpInfoCommand property value; the buffer that receives the command. |
| `HelpInfoCommand` | Returns the HelpInfoCommand property value; the buffer that receives the command. |
| `HelpInfoData` | Returns the HelpInfoData property value; additional data required to display the help. |
| `HelpInfoData` | Returns the HelpInfoData property value; additional data required to display the help. |
| `HelpInfoFile` | Returns the HelpInfoFile property value; string specifying an HTML filename, a URL, or a compiled... |
| `HelpInfoFile` | Returns the HelpInfoFile property value; string specifying an HTML filename, a URL, or a compiled... |
| `ID` | Returns the ID property value; ID of the item. |
| `ID` | Returns the ID property value; ID of the item. |
| `ImageList` | Returns the image list associated with the item. |
| `ImageList` | Returns the image list associated with the item. |
| `IsLink` | This function's return value indicates whether the item is a linked item. |
| `IsLink` | This function's return value indicates whether the item is a linked item. |
| `IsLinkLoaded` | Returns true if the item is a linked item, and if the linked file is currently loaded into this i... |
| `IsLinkLoaded` | Returns true if the item is a linked item, and if the linked file is currently loaded into this i... |
| `IsReadOnly` | An item is considered read only if one of the following conditions is satisfied: The access right... |
| `IsReadOnly` | An item is considered read only if one of the following conditions is satisfied: The access right... |
| `IsRoot` | Indicates whether this item is the root item. |
| `IsRoot` | Indicates whether this item is the root item. |
| `ItemOptions` | Returns the ItemOptions property value. |
| `ItemOptions` | Returns the ItemOptions property value. |
| `Keywords` | Returns the Keywords property value. |
| `Keywords` | Returns the Keywords property value. |
| `LastModifiedTime` | Returns the last modified time of the item. |
| `LastModifiedTime` | Returns the last modified time of the item. |
| `LastRefreshedTime` | Returns the last refreshed time of the item. |
| `LastRefreshedTime` | Returns the last refreshed time of the item. |
| `LinkFilePath` | Not implemented. |
| `LinkFilePath` | Not implemented. |
| `LinkUrl` | If this item is a linked item, this function copies the URL of the link to buffer that receives t... |
| `LinkUrl` | If this item is a linked item, this function copies the URL of the link to buffer that receives t... |
| `LocalFile` | Returns the LocalFile property value; the local file from which this item was loaded. |
| `LocalFile` | Returns the LocalFile property value; the local file from which this item was loaded. |
| `Name` | Returns the name of the catalog item. |
| `Name` | Returns the name of the catalog item. |
| `OverlayImage` | Returns the OverlayImage property value. |
| `OverlayImage` | Returns the OverlayImage property value. |
| `OverlayImageFilePath` | Returns the OverlayImageFilePath property value. |
| `OverlayImageFilePath` | Returns the OverlayImageFilePath property value. |
| `OverlayImageInfo` | Returns information about the overlay image. |
| `OverlayImageInfo` | Returns information about the overlay image. |
| `Parent` | Parent item in the catalog. |
| `Parent` | Parent item in the catalog. |
| `ParentDocumentDescription` | Returns the parent document description. |
| `ParentDocumentDescription` | Returns the parent document description. |
| `ParentDocumentName` | Returns the parent document name. |
| `ParentDocumentName` | Returns the parent document name. |
| `ParentDocumentUrl` | Returns the parent document url. |
| `ParentDocumentUrl` | Returns the parent document url. |
| `PublisherCountry` | Returns the publisher country name. |
| `PublisherCountry` | Returns the publisher country name. |
| `PublisherDescription` | Returns description of the publisher. |
| `PublisherDescription` | Returns description of the publisher. |
| `PublisherEmail` | Returns email id of the publisher. |
| `PublisherEmail` | Returns email id of the publisher. |
| `PublisherName` | Returns name of the publisher. |
| `PublisherName` | Returns name of the publisher. |
| `PublisherUrl` | Returns the url of the publisher. |
| `PublisherUrl` | Returns the url of the publisher. |
| `Refresh` | True if the item can be refreshed; else false. |
| `Refresh` | True if the item can be refreshed; else false. |
| `Root` | Returns the Root item of the catalog. |
| `Root` | Returns the Root item of the catalog. |
| `Scheme` | Returns the Scheme property value; the scheme to which this catalog item belongs. |
| `Scheme` | Returns the Scheme property value; the scheme to which this catalog item belongs. |
| `SourceID` | The ID of the source catalog item from which this item can be refreshed. |
| `SourceID` | The ID of the source catalog item from which this item can be refreshed. |
| `SourceUrl` | Returns the source url of the catalog item to the buffer. |
| `SourceUrl` | Returns the source url of the catalog item to the buffer. |
| `TargetProductCount` | Returns the number of target products specified in the item. |
| `TargetProductCount` | Returns the number of target products specified in the item. |
| `ToolTipText` | Returns the ToolTipText property value. |
| `ToolTipText` | Returns the ToolTipText property value. |
| `Url` | Returns the Url property value; URL from which this item was loaded. |
| `Url` | Returns the Url property value; URL from which this item was loaded. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddChild(CatalogItem)` | Appends newItem as the last child of this item. |
| `AddChild(CatalogItem)` | Appends newItem as the last child of this item. |
| `AddTargetProduct(TargetProductInfo)` | Adds a new target product to the target product list. |
| `AddTargetProduct(TargetProductInfo)` | Adds a new target product to the target product list. |
| `AssignNewId(Boolean)` | Creates a new ID and sets it in this item. If recursive is true, new IDs are assigned to the item... |
| `AssignNewId(Boolean)` | Creates a new ID and sets it in this item. If recursive is true, new IDs are assigned to the item... |
| `DeleteAllChildren` | Deletes all of this item's children and their descendants recursively. |
| `DeleteAllChildren` | Deletes all of this item's children and their descendants recursively. |
| `DeleteChild(CatalogItem)` | Removes the specified child item from the list of children and deletes item. |
| `DeleteChild(CatalogItem)` | Removes the specified child item from the list of children and deletes item. |
| `DeleteImageFile(Boolean)` | This function permanently deletes the image file referred to by this item. If recursive is true, ... |
| `DeleteImageFile(Boolean)` | This function permanently deletes the image file referred to by this item. If recursive is true, ... |
| `DeleteLinkFile(Boolean)` | This function permanently deletes the link file if this item is a linked item. If recursive is tr... |
| `DeleteLinkFile(Boolean)` | This function permanently deletes the link file if this item is a linked item. If recursive is tr... |
| `DeleteOverlayImageFile(Boolean)` | Permanently deletes the overlay image file of this item and, optionally, those of its children. I... |
| `DeleteOverlayImageFile(Boolean)` | Permanently deletes the overlay image file of this item and, optionally, those of its children. I... |
| `DeleteTargetProduct(Int32)` | Deletes the target product whose index in the target product list is index. |
| `DeleteTargetProduct(Int32)` | Deletes the target product whose index in the target product list is index. |
| `DetachChild(CatalogItem)` | Removes the specified child item from the list of children without deleting it. |
| `DetachChild(CatalogItem)` | Removes the specified child item from the list of children without deleting it. |
| `DoRefresh(RefreshFlags)` | Refreshes the item from its source. |
| `DoRefresh(RefreshFlags)` | Refreshes the item from its source. |
| `Download(Uri, DownloadFlags, String)` | Downloads a catalog item from the specified URL to a local directory and then loads the file into... |
| `Download(Uri, DownloadFlags, String)` | Downloads a catalog item from the specified URL to a local directory and then loads the file into... |
| `FindInChildren(String, Boolean)` | Finds the item with the specified name. The item from which this function is called is not includ... |
| `FindInChildren(String, Boolean)` | Finds the item with the specified name. The item from which this function is called is not includ... |
| `FromFile(String, Boolean, LoadFlags)` | Finds the catalog item contained in the specified XML file, then creates and returns an appropria... |
| `GetChild(Int32)` | Returns the child at index index. |
| `GetChild(Int32)` | Returns the child at index index. |
| `GetChildCountFor(CatalogItemType)` | Returns the number of children of type type. |
| `GetChildCountFor(CatalogItemType)` | Returns the number of children of type type. |
| `GetImage(Size, Boolean)` | Returns the Image object. The object's width in pixels is specified by the SIZE.cx member of size... |
| `GetImage(Size, Boolean)` | Returns the Image object. The object's width in pixels is specified by the SIZE.cx member of size... |
| `GetImageFilePath(Int32)` | Copies the local image file with absolute path of the image at the specified index to the buffer. |
| `GetImageFilePath(Int32)` | Copies the local image file with absolute path of the image at the specified index to the buffer. |
| `GetNextChild(Int32, CatalogItemType)` | Searches the child array for a child of type type, beginning at index index. |
| `GetNextChild(Int32, CatalogItemType)` | Searches the child array for a child of type type, beginning at index index. |
| `GetReferencePath(Int32)` | Gets the reference path which is used to resolve the relative paths of image files and linked fil... |
| `GetReferencePath(Int32)` | Gets the reference path which is used to resolve the relative paths of image files and linked fil... |
| `GetTargetProduct(Int32)` | Returns information about an entry in the target product list. |
| `GetTargetProduct(Int32)` | Returns information about an entry in the target product list. |
| `GetType(String)` | Checks the root node of the specified XML file and returns the type of catalog item it contains. |
| `GetXml(SaveFlags)` | Gets the XML representation of the item, including the item node and all its children. |
| `GetXml(SaveFlags)` | Gets the XML representation of the item, including the item node and all its children. |
| `InsertChild(Int32, CatalogItem)` | Inserts newItem as the child of this item at the index specified by index. |
| `InsertChild(Int32, CatalogItem)` | Inserts newItem as the child of this item at the index specified by index. |
| `IsValidForProduct(String, Int32, Int32, Int32)` | This function returns a value that indicates whether this item can be used in the specified product. |
| `IsValidForProduct(String, Int32, Int32, Int32)` | This function returns a value that indicates whether this item can be used in the specified product. |
| `Load(Uri, LoadFlags)` | This function loads the catalog item from an XML file. |
| `Load(Uri, LoadFlags)` | This function loads the catalog item from an XML file. |
| `LoadLink` | If this catalog item is a linked item, this function loads the linked file into this item. |
| `LoadLink` | If this catalog item is a linked item, this function loads the linked file into this item. |
| `Save(Uri, SaveFlags)` | This function saves the catalog item to the XML file specified by url. |
| `Save(Uri, SaveFlags)` | This function saves the catalog item to the XML file specified by url. |
| `SetHelpInfo(String, String, String)` | Sets the URL of the help file to be used by the item. |
| `SetHelpInfo(String, String, String)` | Sets the URL of the help file to be used by the item. |
| `SetItemOrder(CatalogItem[])` | This method rearranges the order of the items in the view. |
| `SetItemOrder(CatalogItem[])` | This method rearranges the order of the items in the view. |
| `SetReferencePath(String, Int32)` | Sets the reference path. |
| `SetReferencePath(String, Int32)` | Sets the reference path. |

---

