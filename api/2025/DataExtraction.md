# DataExtraction

> Namespace: `Autodesk.AutoCAD.DataExtraction`  
> AutoCAD 2025 (net8.0)

---

### `AdoOutput`
> This is a helper class for exporting a System.Data objects to various formats.

**Methods:**

| Method | Description |
|--------|-------------|
| `DeleteDataFile(String)` | Deletes a data file. |

---

### `DxDrawingDataExtractor`
> This class represents the actual data extraction engine.

**Properties:**

| Property | Description |
|----------|-------------|
| `DiscoveredTypesAndProperties` | Accesses the collection of data types that were discovered after calling the DiscoverTypesAndProp... |
| `ExtractedData` | Stores the extracted data after calling the ExtractData() method. |
| `Settings` | Accesses the current settings that will be used to perform the data extraction. |

**Methods:**

| Method | Description |
|--------|-------------|
| `DiscoverTypesAndProperties(String)` | Initializes the current extractor engine by scanning the drawing database(s) specified in the Set... |
| `ExtractData(String)` | Starts the data extraction. |
| `FromJsonNode(JsonNode)` | Gets data for this object from a JsonNode object. |
| `ToJsonNode` | Creates a new JsonNode object based on this object. |

---

### `DxDrawingDataExtractorSettings`
> This class contains settings that will be used by the data extractor object.

**Constructors:**

- `DxDrawingDataExtractorSettings()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `DrawingList` | Accesses a list of drawings from which the data will be extracted. |
| `ExtractFlags` | Accesses flags which control how the extraction will be performed. |
| `SelectedObjects` | Accesses a list of handles that represent the selected objects for which the data will be extracted. |
| `SelectedTypesAndProperties` | Accesses the list of types and properties that will be extracted. |

**Methods:**

| Method | Description |
|--------|-------------|
| `FromJsonNode(JsonNode)` | Gets data for this object from a JsonNode object. |
| `ToJsonNode` | Creates a new JsonNode object based on this object. |

---

### `DxExtractionSettings`
> Represents the data extraction settings file (.DXE file).

**Constructors:**

- `DxExtractionSettings()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `DrawingDataExtractor` | Accesses the extraction engine object. |
| `Filename` | Accesses the filename associated with the settings object. |

**Methods:**

| Method | Description |
|--------|-------------|
| `FromBlkFile(String, Boolean, Boolean)` | Method is used to load and return the extraction settings from a BLK file. |
| `FromDXEXFile(String)` | Method is used to load and return the extraction settings from a DXEX file. |
| `FromFile(String, Boolean, Boolean)` | Method is used to load and return the extraction settings from a DXE file. |
| `FromJsonNode(JsonNode)` | Gets data for this object from a JsonNode object. |
| `Save(String)` | This method saves the settings to a file. |
| `ToJsonNode` | Creates a new JsonNode object based on this object. |

---

### `DxFileList`
> This class represents a collection of files, folders, and possible subfolders.

**Constructors:**

- `DxFileList()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `CurrentFile` | Accesses the IDxFileReference object in the DxFileList to which the enumerator is pointing. |
| `Files` | Accesses an array of IDxFileReference objects in the collection. |
| `Folders` | Accesses an array of IDxFolder objects in the collection. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddFile(IDxFileReference)` | Adds a new file object to the collection. |
| `AddFolder(IDxFolder)` | Adds a new folder object to the collection. |
| `FromJsonNode(JsonNode)` | Gets data for this object from a JsonNode object. |
| `GetAllFiles(String)` | This function returns a flat array of file objects based on the current collection. |
| `GetEnumerator(String)` | Returns an object that can be used to iterate through the collection. |
| `RemoveFile(IDxFileReference)` | Removes a file from the collection. |
| `RemoveFolder(IDxFolder)` | Removes a folder from the collection. |
| `ToJsonNode` | Creates a new JsonNode object based on this object. |

---

### `DxFileReference`
> This class acts as a wrapper to a file reference.

**Constructors:**

- `DxFileReference()` — Default constructor.
- `DxFileReference(String, String)` — This constructor initializes the file reference instance by capturing the relative and absolute paths to the specified file.

**Methods:**

| Method | Description |
|--------|-------------|
| `FromJsonNode(JsonNode)` | Gets data for this object from a JsonNode object. |
| `Resolve(String)` | Returns the full path to the file referenced by this instance. |
| `Set(String, String)` | Initializes the file reference instance by capturing the relative and absolute paths to the speci... |
| `ToJsonNode` | Creates a new JsonNode object based on this object. |
| `ToString` | Converts and returns the value of this instance to its equivalent string representation. |

---

### `DxFolder`
> This class acts as a wrapper to a folder reference.

**Constructors:**

- `DxFolder(IDxFileReference, String, Boolean, Boolean, Boolean)` — This constructor initializes a new instance of the DxFolder class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Folder` | Accesses the reference object for the folder. |
| `IncludeSubFolders` | Assesses whether subfolders are included or not. |
| `LiveFolder` | Assesses whether the live folder option is enabled or not. |
| `SelectedFiles` | Accesses the list of IDxFileReference objects for this folder object. |
| `UnSelectedFiles` | Accesses the list of IDxFileReference objects that should explicitly be excluded from the current... |
| `UsingWildcard` | Assesses whether wildcard matching is enabled or not. |
| `WildcardPattern` | Accesses the wildcard pattern used for matching filenames. |

**Methods:**

| Method | Description |
|--------|-------------|
| `FromJsonNode(JsonNode)` | Gets data for this object from a JsonNode object. |
| `GetEnumerator(String)` | Returns an object that can be used to iterate through the collection. |
| `ToJsonNode` | Creates a new JsonNode object based on this object. |

---

