# Customization

> Namespace: `Autodesk.AutoCAD.Customization`  
> AutoCAD 2025 (net8.0)

---

### `AbstractRibbonSubPanel`
> This is the base class of RibbonRowPanel and RibbonFoldPanel.

**Constructors:**

- `AbstractRibbonSubPanel(RibbonItem)` — For Internal use only (Constructor,ResizePriority is set to 100; TopJustify is set to true by default.).

**Properties:**

| Property | Description |
|----------|-------------|
| `ContainerCollection` | Returns the RibbonItemsCollectionBase within this class. |
| `Items` | Collection of ribbon items. |
| `ResizePriority` | Range 0-1000. |
| `TopJustify` | Default to true. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(RibbonItem)` | Copies the AbstractRibbonSubPanel data from an item source to this item. |
| `Replace(CustomizationElement)` | For internal use only. |

---

### `AcceleratorCollection`
> This class contains a collection of accelerators.

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(MenuAccelerator)` | Adds an item to the collection. |
| `Contains(MenuAccelerator)` | Determines if an item is contained in the collection. |
| `CopyTo(MenuAccelerator[], Int32)` | Copies the entire collection to another zero-based array. |
| `IndexOf(MenuAccelerator)` | Finds the index of an item in the collection. |
| `Insert(Int32, MenuAccelerator)` | Inserts an item at a specified index. |
| `Remove(Int32)` | Removes an item from the collection. |
| `Remove(MenuAccelerator)` | Removes an item from the collection. |

---

### `AliasCollection`
> This class provides a collection for aliases.

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(String)` | Add an item to the collection. |
| `Add(String, String)` | Add an item to the collection. |
| `Contains(String)` | Determines if an item is contained in the collection. |
| `CopyTo(String[], Int32)` | Copies the entire collection to another zero-based array. |
| `IndexOf(String)` | Find the index of an item in the collection. |
| `Insert(Int32, String)` | Inserts an item at a specified index. |
| `Remove(Int32)` | Removes an item from the collection. |
| `Remove(String)` | Remove a partial CUI file from the list of files to load. |
| `Replace(String, String)` | Replace a partial CUI file with a different one. |

---

### `ApplicationAndDrawingStatusBarsToggle`
> An enum of possible values for application and drawing status bars.

---

### `ButtonGroup`
> This class defines a group that contains button items.

**Constructors:**

- `ButtonGroup(ButtonGroup, MenuGroup, Int32, BUTTONPREFIX)` — This constructor duplicates the data from one group to another.

**Properties:**

| Property | Description |
|----------|-------------|
| `Aliases` | Accesses a collection of strings to use as aliases. |
| `ContainerCollection` | Accesses the CustomizationCollection within this class. |
| `Parent` | Accesses the parent. |

---

### `ButtonGroupCollection`
> This is the base class for collections of mouse and digitizer button groups.

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(ButtonGroup)` | Add an item to the collection. |
| `Contains(ButtonGroup)` | Determines if an item is contained in the collection. |
| `CopyTo(ButtonGroup[], Int32)` | Copies the entire collection to another zero-based array. |
| `GetCustomGroups` | Returns an ArrayList of aliases that do not match AUX1-4 (Mouse Buttons) or BUTTONS1-4 (Tablet Bu... |
| `GetGroupByAlias(String)` | Finds the group with the alias specified. |
| `GetGroupByNumber(Int32)` | Finds the group with an alias of AUX1-4 (Mouse Buttons) or BUTTONS1-4 (Tablet Buttons). |
| `IndexOf(ButtonGroup)` | Find the index of an item in the collection. |
| `Insert(Int32, ButtonGroup)` | Insert an item at a specified index. |
| `NextAlias` | Returns a string for the next available alias based on sequential numbering starting with AUX1 or... |
| `Remove(Int32)` | Remove an item from the collection. |
| `Remove(ButtonGroup)` | Remove an item from the collection. |

---

### `ButtonItem`
> This class represents a menu item that references a macro.

**Constructors:**

- `ButtonItem(ButtonGroup)` — Constructor.
- `ButtonItem(ButtonGroup, MenuMacro)` — This constructor allows you to execute a macro on creation.
- `ButtonItem(ButtonGroup, MenuMacro, Int32)` — This constructor allows you to execute a macro, and also position the ButtonItem in the parent's collection array.
- `ButtonItem(ButtonGroup, ButtonItem, Int32)` — This constructor sets the parent and copies data from another ButtonItem.

**Properties:**

| Property | Description |
|----------|-------------|
| `BlankLine` | Assesses if the ButtonItem does not reference a macro. |
| `Parent` | Accesses the parent. |

---

### `ButtonItemCollection`
> This class provides a collection for ButtonItem objects.

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(ButtonItem)` | Add an item to the collection. |
| `Contains(ButtonItem)` | Determines if an item is contained in the collection. |
| `CopyTo(ButtonItem[], Int32)` | Copies the entire collection to another zero-based array. |
| `IndexOf(ButtonItem)` | Find the index of an item in the collection. |
| `Insert(Int32, ButtonItem)` | Overloads for the ButtonItemCollection.Insert method. |
| `Remove(Int32)` | Remove an item from the collection. |
| `Remove(ButtonItem)` | Remove an item from the collection. |

---

### `BUTTONPREFIX`
> This enum distinguishes a ButtonGroup as either an AUX (mouse button) or a BUTTONS (digitizer button) group.

---

### `ContextualTabDisplayType`
> This enumeration defines the display of contextual tabs.

---

### `ControlType`
> This enum lists available toolbar controls.

---

### `CuiFileCollectionBase`
> This is the base class for CUI file collections.

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(String)` | Adds an item to the collection. |
| `Add(String, Object)` | Adds a filename to the collection. |
| `Contains(String)` | Determines if an item is contained in the collection. |
| `GetFileNameByIndex(Int32)` | Gets the file name at a given index. |
| `IndexOf(String)` | Finds the index of a file; this search is not case sensitive. |
| `Insert(Int32, String)` | Inserts a filename at the specified index. |
| `Remove(String)` | Removes a file from the list. |
| `Replace(String, String)` | Replaces a filename in the collection with a different path/filename. |

---

### `CustomizationCollection`
> This is the base class for all collections within the CUI file.

**Methods:**

| Method | Description |
|--------|-------------|
| `Contains(CustomizationElement)` | Returns true if the collection contains an element with the same unique ID. |
| `IndexOf(String)` | Returns the index of an element with the same elementId if one exists in the collection. |
| `Replace(CustomizationElement, CustomizationElement)` | Replaces an existing element in the collection with the new element. |

---

### `CustomizationElement`
> This is the base class for CUISerializer elements that can be versioned.

**Constructors:**

- `CustomizationElement(ElementBase)` — This constructor sets the parent.
- `CustomizationElement(ElementBase, Version)` — This constructor sets the parent and element revision.

**Properties:**

| Property | Description |
|----------|-------------|
| `ElementID` | Accesses the element ID. |
| `PreserveTargetElementID` | Indicates that the element ID should be preserved during migration. |

---

### `CustomizationReference`
> This is the base class for elements that reference MenuMacro objects.

**Properties:**

| Property | Description |
|----------|-------------|
| `MacroID` | Accesses the MacroID property value. |
| `MenuMacroReference` | Accesses the MenuMacroReference property value. |

---

### `CustomizationSection`
> This class represents the root element of the CUI file.

**Constructors:**

- `CustomizationSection()` — Default constructor.
- `CustomizationSection(String)` — The constructor for opening a CUI file.
- `CustomizationSection(String, Boolean)` — This constructor opens a CUI file.
- `CustomizationSection(String, Boolean, Boolean)` — This constructor opens a CUI file, with additional options.
- `CustomizationSection(String, String)` — This constructor creates a new CUI file.
- `CustomizationSection(String, String[])` — For internal use only.
- `CustomizationSection(String, String, Boolean, Boolean, String[])` — For internal use only.

**Properties:**

| Property | Description |
|----------|-------------|
| `CUIFileBaseName` | Accesses the CUIFileBaseName property value. |
| `CUIFileName` | Accesses the CUIFileName property value. |
| `CuiFileVersion` | Accesses the current FileVersion. |
| `CUIParseError` | This is CUIParseError, a member of class CustomizationSection. |
| `CurrMajorVer` | Accesses the Major version number that will be written to all revision elements. |
| `CurrMinorVer` | Accesses the Minor version number that will be written to all revision elements. |
| `HostServices` | Interface for HostServices. |
| `IsModified` | Assesses if the file has been modified since it was opened. |
| `MenuGroup` | Accesses the MenuGroup property value. |
| `MenuGroupDisplayName` | Accesses the name displayed for this MenuGroup in the toolbar right click menu and CUI dialog. |
| `MenuGroupName` | Accesses the name of the MenuGroup for this CUI file.The MenuGroup element for this CUI file. |
| `PartialCuiFiles` | This collection contains a list of the partial menus referenced from this menu. |
| `ReadOnly` | Returns true if the file is opened as ReadOnly. |
| `Workspaces` | Used to Add and Remove Workspace objects. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddPartialMenu(String)` | Adds (loads) a partial menu. |
| `CloneMenuMacro(MenuMacro, Boolean)` | Clones a macro from a different file. |
| `FindMenuMacro(String)` | Returns the MenuMacro object (a Command in the CUI dialog) associated with the macroId. |
| `FireModifiedEvent` | Event to signal that CUI file has been modified. |
| `LookupElement(String)` | Given an ID, the corresponding element is returned. |
| `RemovePartialMenu(String, String)` | Removes (unloads) a partial menu from the instance of the object on which this method is called. |
| `Save` | Saves the current file. |
| `Save(Boolean)` | Save the current file to a different name. |

---

### `DefaultDisplay`
> This enum specifies the possible values for a default display: AddToWorkspace or DoNotAddToWorkspace.

---

### `DigitizerButtonGroupCollection`
> This class provides a collection for digitizer buttons.

---

### `DockableWindowOrient`
> This class provides an enum of possible values for a dockable window's orientation.

---

### `DockedFloatingIgnoreToggle`
> This class provides an enum of dockable toolbar states.

---

### `DoubleClickAction`
> This class provides access to the action that occurs on a double click.

**Constructors:**

- `DoubleClickAction()` — Default constructor.
- `DoubleClickAction(MenuGroup)` — Construct a default DoubleClickAction, giving it a parent.
- `DoubleClickAction(MenuGroup, Int32)` — Constructs a DoubleClickAction and specifies its array position.
- `DoubleClickAction(MenuGroup, String)` — Constructs a DoubleClickAction and sets its name.
- `DoubleClickAction(MenuGroup, String, Int32)` — Constructs a DoubleClickAction, specifying its name and array position.
- `DoubleClickAction(MenuGroup, String, String, String)` — Constructs a DoubleClickAction, specifying its name, description, and dxfname.
- `DoubleClickAction(MenuGroup, String, String, String, Int32)` — Constructs a DoubleClickAction, specifying its name, description, dxfname, and array position.
- `DoubleClickAction(MenuGroup, String, String, String, MenuMacro)` — Constructs a DoubleClickAction, specifying its name, description, dxfname, and menu macro.
- `DoubleClickAction(MenuGroup, String, String, String, MenuMacro, Int32)` — Constructs a DoubleClickAction, specifying its name, description, dxfname, menu macro, and array position.
- `DoubleClickAction(MenuGroup, DoubleClickAction)` — Constructs a DoubleClickAction through a copy.
- `DoubleClickAction(MenuGroup, DoubleClickAction, Int32)` — Constructs a DoubleClickAction by making a copy, and specifies its array position.

**Properties:**

| Property | Description |
|----------|-------------|
| `Description` | Accesses the description of the double click action. |
| `DoubleClickCmd` | Accesses the DoubleClickCmd associated with the double click action. |
| `DxfName` | Accesses the DoubleClickCmd associated with the double click action. |
| `Name` | Accesses the name of the double click action. |
| `Parent` | Accesses the parent. |

---

### `DoubleClickCmd`
> This class provides access to the command that is launched by a double click action.

**Constructors:**

- `DoubleClickCmd()` — Default constructor.
- `DoubleClickCmd(DoubleClickAction)` — Constructs a default DoubleClickCmd.
- `DoubleClickCmd(DoubleClickAction, MenuMacro)` — Constructs a DoubleClickCmd with a macro to execute.
- `DoubleClickCmd(DoubleClickAction, DoubleClickCmd)` — Constructs a default DoubleClickCmd, with a copy source.

---

### `DoubleClickCollection`
> This class provides a collection of DoubleClickAction objects.

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(DoubleClickAction)` | Adds an item to the collection. |
| `Contains(DoubleClickAction)` | Determines if an item is contained in the collection. |
| `CopyTo(DoubleClickAction[], Int32)` | Copies the entire collection to another zero-based array. |
| `IndexOf(DoubleClickAction)` | Find the index of an item in the collection. |
| `Insert(Int32, DoubleClickAction)` | Insert an item at a specified index. |
| `Remove(Int32)` | Removes an item from the collection. |
| `Remove(DoubleClickAction)` | Removes an item from the collection. |

---

### `DoubleClickDxfNameChangedEventArgs`
> This class encapsulates arguments provided to the event that is fired when the DXF name of a double click action is modified.

**Constructors:**

- `DoubleClickDxfNameChangedEventArgs(DoubleClickAction, String)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `DoubleClickActionChanged` | Accesses the DoubleClickActionChanged property value. |
| `OldDoubleClickDxfName` | Accesses the OldDoubleClickDxfName property value. |

---

### `ElementBase`
> This class provides an abstract base class from which all CUI elements are derived.

**Properties:**

| Property | Description |
|----------|-------------|
| `Parent` | Accesses the Parent element in the CUI file. |

**Methods:**

| Method | Description |
|--------|-------------|
| `SetIsModified` | Call this inherited method when the object is modified, such as from a property set method, when ... |

---

### `FileOpenException`
> This exception can be thrown when opening a CUI file under certain circumstances (for instance, when the user does not have permission to read the file, when the file is invalid, and so forth).

---

### `FileSaveException`
> This exception can be thrown when saving a CUI file under certain circumstances (for instance, when the user does not have permission to write to that location, when the destination drive is full, and so forth).

---

### `GalleryDisplayMode`
> This enum is used by the RibbonGallery control to determine the display mode of the gallery.

---

### `ICustomizationContainer`
> This interface implemented by all elements that contain a CustomizationCollection.

**Properties:**

| Property | Description |
|----------|-------------|
| `ContainerCollection` | Accesses a CustomizationCollection contained within the class -- such as PopMenuItemCollection wi... |

---

### `IHostServices`
> This interface, which is used by AcCui.dll, lets stand-alone applications register methods that provide support similar to that provided by AutoCAD.

**Methods:**

| Method | Description |
|--------|-------------|
| `DisplayMessage(String, String)` | This method is called for messages that would normally appear in a dialog box. |
| `EnterpriseCUIFile` | This method should always return null. |
| `FindFile(String)` | If files with relative paths are to be properly loaded, the host application must implement this ... |
| `GetDieselEvalString(String)` | Evaluates a DIESEL expression string to provide the actual text that would appear. |
| `GetLoadedMenuGroupNames` | This method should always return null. |
| `InsertMenuOnMenuBar(String, String)` | This method should always return null. |
| `IsOEM` | Host applications should always return false. |
| `RegistryProductRootKey` | If provided, AcCui.dll can modify settings for menus and toolbars in the registry. |
| `WriteMessage(String)` | These are less critical messages that would normally be printed to the AutoCAD command line. |

---

### `IImageContainer`
> This interface is implemented by elements that need to send notification when their image is updated.

**Events:**

| Event | Description |
|-------|-------------|
| `ImageUpdated` | This is a notification fired when the image has been updated. |

---

### `ImageMenu`
> This class contains ImageMenuItem objects in the ImageMenuItemCollection .

**Constructors:**

- `ImageMenu(MenuGroup)` — This constructor creates a new ImageMenu.
- `ImageMenu(MenuGroup, String)` — This constructor creates an ImageMenu and sets the parent as well as the dialog's title.
- `ImageMenu(ImageMenu, MenuGroup)` — This constructor duplicates data from another ImageMenu into the newly created ImageMenu.
- `ImageMenu(ImageMenu, MenuGroup, Int32)` — This constructor duplicates data from another ImageMenu into the newly created ImageMenu.

**Properties:**

| Property | Description |
|----------|-------------|
| `Aliases` | Accesses a collection of aliases for this ImageMenu. |
| `ContainerCollection` | Accesses the CustomizationCollection within this class. |
| `Description` | Accesses a description of the ImageMenu. |
| `DialogTitle` | Accesses the title for the dialog. |
| `ImageMenuItems` | Accesses a collection of ImageMenuItems. |
| `Parent` | Accesses the parent MenuGroup. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddBlankLine` | Adds a blank line to the end of the collection of ImageMenuItems. |

---

### `ImageMenuCollection`
> This class provides a collection for ImageMenu objects.

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(ImageMenu)` | Add an item to the collection. |
| `Contains(ImageMenu)` | Determines if an item is contained in the collection. |
| `CopyTo(ImageMenu[], Int32)` | Copies the entire collection to another zero-based array. |
| `IndexOf(ImageMenu)` | Finds the index of an item in the collection. |
| `Insert(Int32, ImageMenu)` | Inserts an item at a specified index. |
| `Remove(Int32)` | Remove an item from the collection. |
| `Remove(ImageMenu)` | Remove an item from the collection. |

---

### `ImageMenuItem`
> This class represents a cell within an ImageMenu object.

**Constructors:**

- `ImageMenuItem(ImageMenu)` — This constructor sets a parent for the ImageMenuItem.
- `ImageMenuItem(ImageMenu, MenuMacro)` — This constructor sets a macro to execute.
- `ImageMenuItem(ImageMenu, MenuMacro, Int32)` — This constructor sets a macro to execute and sets the array position.
- `ImageMenuItem(ImageMenu, MenuMacro, String, String)` — This constructor sets a macro to execute.
- `ImageMenuItem(ImageMenu, MenuMacro, String, String, Int32)` — This constructor sets a macro to execute and sets the array position.
- `ImageMenuItem(ImageMenu, MenuMacro, String, String, String, Int32)` — This constructor sets a macro to execute and sets the array position.
- `ImageMenuItem(ImageMenu, ImageMenuItem, Int32)` — This constructor sets a parent and copies data from another ImageMenuItem.

**Properties:**

| Property | Description |
|----------|-------------|
| `BlankLine` | Assesses if this menu item does not reference a MenuMacro. |
| `Name` | Accesses the name which displays in the left pane of the image menu. |
| `Parent` | Accesses the parent ImageMenu that contains this element. |
| `SlideLibrary` | Accesses the SlideLibrary from which to retrieve the slide name. |
| `SlideName` | Accesses the name of slide to show in the ImageMenu cell. |

---

### `ImageMenuItemCollection`
> This class represents a collection of ImageMenuItem objects.

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(ImageMenuItem)` | Adds an item to the collection. |
| `Contains(ImageMenuItem)` | Determines if an item is contained in the collection. |
| `CopyTo(ImageMenuItem[], Int32)` | Copies the entire collection to another zero-based array. |
| `IndexOf(ImageMenuItem)` | Find the index of an item in the collection. |
| `Insert(Int32, ImageMenuItem)` | Inserts an item at a specified index. |
| `Remove(Int32)` | Removes an item from the collection. |
| `Remove(ImageMenuItem)` | Remove an item from the collection. |

---

### `ImageUpdatedEventArgs`
> This class provides arguments supplied to the event that is fired when a MenuMacro image is updated.

**Constructors:**

- `ImageUpdatedEventArgs(String, String)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `NewImageName` | Accesses the NewImageName property value. |
| `OldImageName` | Accesses the OldImageName property value. |

---

### `IReference`
> This interface is implemented by all elements that reference a macro.

**Properties:**

| Property | Description |
|----------|-------------|
| `MacroID` | Accesses the UID of the MenuMacro referenced by the element. |
| `MenuMacroReference` | Accesses the MenuMacro referenced by the element. |

---

### `IShortcutKeyCombo`
> This interface is implemented by shortcut keys ( MenuAccelerator and TemporaryOverride objects).

**Methods:**

| Method | Description |
|--------|-------------|
| `ShortcutKey` | Returns the key of the shortcut as a string. |
| `ShortcutName` | Returns the name of the shortcut as a string. |

---

### `LspFileCollection`
> This class provides a collection for LSP files that are loaded with the CUI file.

---

### `MacroCollection`
> This class provides a collection for menu Macro objects.

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(Macro)` | Adds an item to the collection. |
| `Contains(Macro)` | Determines if an item is contained in the collection. |
| `CopyTo(Array, Int32)` | Copies the entire collection to another zero-based array. |
| `IndexOf(Macro)` | Finds the index of an item in the collection. |
| `Remove(Int32)` | Removes an item from the collection. |

---

### `MacroGroup`
> This class contains a collection of macros within a MenuGroup.

**Constructors:**

- `MacroGroup(String, MenuGroup)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `MenuMacros` | Access the menu macros. |
| `Name` | Accesses the name of the macro group. |
| `Parent` | Accesses the Parent element in the CUI file. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddMacro(MenuMacro)` | Adds a MenuMacro to the collection. |
| `CreateMenuMacro(String, String, String)` | Creates a macro and adds it to the MenuMacro collection. |
| `CreateMenuMacro(String, String, String, String, MacroType, String, String, String)` | Creates a Macro and add it to the MenuMacro collection. |
| `IsClassA` | Returns true if this macro group was created by Autodesk. |

---

### `MacroGroupCollection`
> This class provides a collection of MacroGroup objects.

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(MacroGroup)` | Add an item to the collection. |
| `Contains(MacroGroup)` | Determines if an item is contained in the collection. |
| `Contains(String)` | Returns true if a MacroGroup with this name already exists. |
| `CopyTo(MacroGroup[], Int32)` | Copies the entire collection to another zero-based array. |
| `IndexOf(MacroGroup)` | Finds the index of an item in the collection. |
| `Insert(Int32, MacroGroup)` | Insert an item at a specified index. |
| `Remove(Int32)` | Removes a partial CUI file from the list of files to load. |

---

### `MacroNameChangedEventArgs`
> This class represents arguments passed for the event that is fired when the name of a MenuMacro is updated.

**Constructors:**

- `MacroNameChangedEventArgs(Macro, String)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `MacroChanged` | Accesses the macro that changed. |
| `OldMacroName` | Accesses the old macro name. |

---

### `MacroType`
> This enum describes MenuMacro categories.

---

### `MacroUIDChangedEventArgs`
> This class represents arguments passed for the event that fires when the ID of a Macro is updated.

**Constructors:**

- `MacroUIDChangedEventArgs(String, String)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `NewMacroUID` | Accesses the new macro ID. |
| `OldMacroUID` | Accesses the old macro ID. |

---

### `MenuAccelerator`
> This class represents a keyboard shortcut.

**Constructors:**

- `MenuAccelerator(MenuMacro, MenuGroup)` — This constructor creates a new MenuAccelerator.
- `MenuAccelerator(MenuMacro, MenuGroup, Int32)` — This constructor creates a new MenuAccelerator and sets its index.
- `MenuAccelerator(MenuMacro, String, MenuGroup)` — This constructor creates a new MenuAccelerator and sets its AcceleratorShortcutKey.
- `MenuAccelerator(MenuMacro, String, MenuGroup, Int32)` — This constructor creates a new MenuAccelerator, settings its AcceleratorShortcutKey and index position.
- `MenuAccelerator(MenuAccelerator, MenuGroup)` — This constructor duplicates an existing MenuAccelerator.
- `MenuAccelerator(MenuAccelerator, MenuGroup, Int32)` — This constructor duplicates an existing MenuAccelerator and places its index position.

**Properties:**

| Property | Description |
|----------|-------------|
| `Name` | Accesses the name. |
| `Parent` | Accesses the parent. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ShortcutKey` | Returns the Accelerator's key combination as a string. |
| `ShortcutName` | Returns the Accelerator's name as a string. |

---

### `MenuGroup`
> This class contains the collection of macro groups as well as all the sections of the menu file.

**Properties:**

| Property | Description |
|----------|-------------|
| `Accelerators` | Accesses a collection of accelerators. |
| `AnyModified` | When true, at least one of the menu collections managed through MenuGroup has been modified. |
| `DigitizerButtons` | Accesses a collection of DigitizerButtonGroup objects. |
| `DoubleClickActions` | Accesses a collection of DoubleClickAction objects. |
| `ImageMenus` | Accesses a collection of ImageMenu objects. |
| `LspFiles` | Accesses a collection of LspFile objects to load to support this CUI file. |
| `MacroGroups` | Accesses a collection of MacroGroup objects. |
| `MouseButtons` | Accesses a collection of MouseButtonGroup objects. |
| `Name` | Accesses the name of the MenuGroup. |
| `PopMenus` | Accesses a collection of PopMenu objects. |
| `QuickAccessToolbars` | Accesses a collection of QuickAccessToolbar objects. |
| `QuickPropertiesObjectTypes` | Accesses a collection of ObjectType objects supporting quick properties. |
| `RibbonRoot` | Root element for ribbon items. |
| `ScreenMenus` | Accesses a collection of ScreenMenu objects. |
| `TabletMenus` | Accesses a collection of TabletMenu objects. |
| `TemporaryOverrides` | Accesses a collection of TemporaryOverride objects. |
| `Toolbars` | Accesses a collection of Toolbar objects. |
| `ToolPanels` | Accesses a collection of ToolPanel objects. |

**Methods:**

| Method | Description |
|--------|-------------|
| `FindMacroGroup(String)` | Finds a MacroGroup based on the name. |

---

### `MenuGroupItemsCollection`
> This is the base class for collections within the MenuGroup.

**Properties:**

| Property | Description |
|----------|-------------|
| `Owner` | Accesses the MenuGroup object in which this collection resides. |

**Methods:**

| Method | Description |
|--------|-------------|
| `IndexOf(String)` | Returns the index of an element specified by elementId if one exists in the collection. |

---

### `MenuGroupNameChangedEventArgs`
> This class represents arguments passed for the event that is fired when a MenuGroup name changes.

**Constructors:**

- `MenuGroupNameChangedEventArgs(String)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `OldName` | Accesses the previous name. |

---

### `MenuMacro`
> This class is referenced by all menu items that execute a command.

**Constructors:**

- `MenuMacro(MacroGroup, String, String, String)` — Constructor.
- `MenuMacro(MacroGroup, String, String, String, MacroType)` — This constructor sets the MacroType.
- `MenuMacro(MenuMacro, MacroGroup, Boolean)` — This constructor duplicates another MenuMacro object and sets the parent.

**Properties:**

| Property | Description |
|----------|-------------|
| `ElementID` | Accesses the unique ID attribute. |
| `macro` | Accesses the macro property value. |
| `Macros` | Collection of Macro objects. |
| `Parent` | Accesses the parent. |
| `UserData` | Accesses the user data. |

**Methods:**

| Method | Description |
|--------|-------------|
| `isCitizenA` | Returns true if the macro is an original Autodesk macro. |
| `isModified` | Returns true if this MenuMacro has been modified by the user. |
| `isUserSource` | Determines if the macro was originally created by a user; returns true if it is. |
| `ResetToDefault` | Restores the original macro that shipped with the CUI file. |
| `SetRevision` | Updates the Revision element to the current revision. |

---

### `MenuMacroCollection`
> This class provides a collection for MenuMacro objects.

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(MenuMacro)` | Add an item to the collection. |
| `Contains(MenuMacro)` | Determines if an item is contained in the collection. |
| `CopyTo(MenuMacro[], Int32)` | Copies the entire collection to another zero-based array. |
| `IndexOf(MenuMacro)` | Find the index of an item in the collection. |
| `IndexOf(String)` | Find the index of an item in the collection. |
| `Insert(Int32, MenuMacro)` | Insert an item at a specified index. |
| `Remove(Int32)` | Remove an item from the collection. |
| `Remove(MenuMacro)` | Remove an item from the collection. |

---

### `ModelLayoutIgnoreToggle`
> This enum specifies the possible values for model/layout/ignore.

---

### `ObjectProperty`
> This class represents the properties of an object.

**Constructors:**

- `ObjectProperty(ObjectProperty, ObjectType, Int32)` — Copy constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `state` | Accesses the state of this object. |

---

### `ObjectPropertyCategory`
> This class represents the category of an object property.

**Properties:**

| Property | Description |
|----------|-------------|
| `PropertyList` | Accesses the parent property collection for this object. |
| `state` | Accesses the state of this object. |

**Methods:**

| Method | Description |
|--------|-------------|
| `setSubItemState(Int32)` | Sets a new state for the subitem. |

---

### `ObjectType`
> This class represents each object type that needs to be customized for quick properties.

**Properties:**

| Property | Description |
|----------|-------------|
| `ClassName` | Accesses the class name of this object. |
| `ContainerCollection` | Accesses a CustomizationCollection contained within the class -- such as PopMenuItemCollection wi... |
| `DisplayName` | Accesses the display name of this object. |
| `Parent` | Accesses the Parent element in the CUI file. |
| `PropCollection` | Accesses the object's property collection. |
| `SubtypeList` | Accesses the object's subtype list. |

---

### `ObjectTypeCollection`
> This class provides a collection for ObjectType objects.

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(ObjectType)` | Add an item to the collection. |
| `Contains(ObjectType)` | Determines if an item is contained in the collection. |
| `Contains(String)` | Determines if an item is contained in the collection. |
| `CopyTo(ObjectType[], Int32)` | Copies the entire collection to another zero-based array. |
| `FindWithName(String)` | Returns the item with the given class name. |
| `IndexOf(ObjectType)` | Find the index of an item in the collection. |
| `Insert(Int32, ObjectType)` | Insert an item at a specified index. |
| `Remove(Int32)` | Remove an item from the collection. |
| `Remove(ObjectType)` | Remove an item from the collection. |
| `SortByDisplayName` | Sorts the collection by each item's display name. |

---

### `OnOffIgnoreToggle`
> This class provides an enum of values on, off, and ignore.

---

### `Orientation`
> An enum of possible values for orientation.

---

### `OverrideItem`
> This class represents a temporary override item.

**Constructors:**

- `OverrideItem(String, OverrideKeyState, TemporaryOverride)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `KeyState` | Accesses the key state of either Down or Up to determine if this object represents the key Down a... |
| `MacroID` | Accesses the ID of the MenuMacro referenced by this item. |
| `MenuMacroReference` | Accesses the MenuMacro referenced by this item. |
| `Parent` | Accesses the parent of this item. |

---

### `OverrideKeyState`
> This enum elaborates the key state of a TemporaryOverride .

---

### `Panel`
> The Panel class contains two ToolPanel reference, one is on the above of another.

**Constructors:**

- `Panel(PanelSet)` — This constructor assigns a default name to the new Panel starting with Panel1 (that's followed by a one digit) and incrementing until a unique name is found.
- `Panel(String, PanelSet)` — In this constructor, both the toolpanelrefs will be left null.
- `Panel(PanelSet, Panel, Int32)` — This the copy constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Aliases` | Accesses a collection of strings to use for aliases. |
| `Description` | Accesses a description of the panel. |
| `LargeImage` | Accesses the resource ID or the full path to the image to be used as the large icon. |
| `LowerPanel` | Accesses the upper toolpanelref of this panel. |
| `LowerToolPanel` | Accesses the lower tool panel. |
| `Name` | Accesses the name of the panel. |
| `Parent` | Accesses the Parent element in the CUI file. |
| `SmallImage` | Accesses the resource ID or the full path to the image to be used as the small icon. |
| `UpperPanel` | Accesses the the upper toolpanelref of this panel. |
| `UpperToolPanel` | Accesses the upper toolpanel. |

---

### `PanelCollection`
> This class represents a collection of Panels.

**Properties:**

| Property | Description |
|----------|-------------|
| `AllAliases` | Accesses a string collection of all the aliases in all Panels. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(Panel)` | Adds panel to the collection!. |
| `Contains(Panel)` | Returns true of an item is contained in the collection. |
| `CopyTo(Panel[], Int32)` | Copies the entire collection to another zero based array starting at index. |
| `FindPanelWithAlias(String)` | Finds a Panel by its alias. |
| `FindPanelWithName(String)` | Finds a Panel with the same name. |
| `IndexOf(Panel)` | Find the index of an item in the collection. |
| `Insert(Int32, Panel)` | Insert an item at a specified index. |
| `IsNameFree(String)` | Returns true if a Panel with the same name exists in the collection. |
| `Remove(Int32)` | Removes an item from the collection. |
| `Remove(Panel)` | Removes an item from the collection. |

---

### `PanelPosition`
> An enum of possible values for a toolbar's position in a dashboard panel.

---

### `PanelSet`
> This class contains several Dashboard Panels to be shown.

**Properties:**

| Property | Description |
|----------|-------------|
| `ContainerCollection` | Accesses a CustomizationCollection contained within the class -- such as PopMenuItemCollection wi... |
| `Panels` | Accesses the panels contained in this PanelSet. |

---

### `PartialCuiFileCollection`
> This class provides a collection for partial CUI files.

---

### `PopMenu`
> This class is used to define pull-down and shortcut menus and submenus.

**Constructors:**

- `PopMenu(PopMenu, MenuGroup, Int32)` — Copy constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Aliases` | Accesses a string collection of aliases for the PopMenu. |
| `ContainerCollection` | Accesses a CustomizationCollection contained within the class -- such as PopMenuItemCollection wi... |
| `Description` | Accesses a description for this PopMenu. |
| `DisplayName` | Accesses the display name string without any embedded DIESEL (if DIESEL can be evaluated) and wit... |
| `HasDiesel` | Assesses if the name of this PopMenu contains a DIESEL string. |
| `IsShortcut` | Assesses if this is a shortcut menu. |
| `Name` | Assesses the name of this PopMenu. |
| `Parent` | Accesses the Parent element in the CUI file. |
| `PopAlias` | Accesses an alias string for a root level pop menu. |
| `PopMenuItems` | Accesses the list of PopMenuItems. |
| `ShortcutAlias` | Accesses an alias string if its alias either is in the range POP500 - POP999 or is POP0. |
| `TopLevelMenu` | Assesses if this is a pull-down or context menu. |

---

### `PopMenuCollection`
> This is the root collection of PopMenu elements.

**Properties:**

| Property | Description |
|----------|-------------|
| `AllAliases` | Accesses a string collection of all the aliases in all PopMenu objects. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(PopMenu)` | Adds an item to the collection. |
| `AddPopMenu(PopMenu, PopMenu)` | Adds popMenu into the collection before another PopMenu. |
| `Contains(PopMenu)` | Determines if an item is contained in the collection. |
| `CopyTo(PopMenu[], Int32)` | Copies the entire collection to another zero-based array. |
| `FindPopWithAlias(String)` | Finds a PopMenu with the same name, and returns it if found. |
| `FindPopWithName(String)` | Finds a PopMenu with the same name, and returns it if found. |
| `IndexOf(PopMenu)` | Finds the index of an item in the collection. |
| `Insert(Int32, PopMenu)` | Inserts an item at a specified index. |
| `IsNameFree(String)` | Determines if a PopMenu with the same name exists in the collection. |
| `NextAlias(Boolean)` | Returns a string with the next available alias. |
| `Remove(Int32)` | Removes an item from the collection. |
| `Remove(PopMenu)` | Removes an item from the collection. |

---

### `PopMenuItem`
> This class represents items in pull-down menus that execute macros or are separators.

**Constructors:**

- `PopMenuItem(PopMenu)` — This constructor creates a menu item with no macro assigned, which is the equivalent of a separator.
- `PopMenuItem(PopMenu, Int32)` — This constructor creates a menu item with no macro assigned, which is the equivalent of a separator.
- `PopMenuItem(MenuMacro, String, PopMenu, Int32)` — Constructor.
- `PopMenuItem(MenuMacro, String, PopMenuItemBase, PopMenu, Int32)` — A constructor which lets you specify the placement of the PopMenuItem.
- `PopMenuItem(PopMenuItem, PopMenu, Int32)` — This is a copy constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `DisplayName` | Accesses the display name of the PopMenuItem name string without any DIESEL expressions, if DIESE... |
| `HasDiesel` | Assesses if the PopMenuItem has a DIESEL expression in its name. |
| `IsSeparator` | Assesses if this is a separator item. |
| `MacroID` | Accesses the UID of the MenuMacro referenced by the element. |
| `MenuMacroReference` | Accesses the MenuMacro referenced by the element. |
| `Name` | Accesses the name of the PopMenuItem. |

---

### `PopMenuItemBase`
> This is the base class from which PopMenuItem objects derive.

**Properties:**

| Property | Description |
|----------|-------------|
| `Parent` | Accesses the parent. |
| `Parent` | Accesses the parent. |

---

### `PopMenuItemCollection`
> A collection of PopMenuItems.

**Constructors:**

- `PopMenuItemCollection(CustomizationElement)` — Creates a default PopMenuItem collection.

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(PopMenuItemBase)` | Adds an item to the collection. |
| `Contains(PopMenuItemBase)` | Determines if an item is contained in the collection. |
| `CopyTo(PopMenuItemBase[], Int32)` | Copies the entire collection to another zero-based array. |
| `IndexOf(PopMenuItemBase)` | Finds the index of an item in the collection. |
| `Insert(Int32, PopMenuItemBase)` | Inserts an item at a specified index. |
| `Remove(Int32)` | Removes an item from the collection. |
| `Remove(PopMenuItemBase)` | Removes an item from the collection. |
| `Replace(PopMenuItemBase, PopMenuItemBase)` | Replaces an element in the collection with a different element. |

---

### `PopMenuRef`
> This class is used to create a cascading submenu within another menu.

**Constructors:**

- `PopMenuRef(PopMenu, PopMenu, Int32)` — The default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `MenuReference` | Accesses the ID of the PopMenu to use as a submenu. |
| `Parent` | Accesses the parent. |

---

### `PropertyCollection`
> This class represents a collection of properties.

**Constructors:**

- `PropertyCollection(ObjectType)` — Constructs a new collection with a specific type.
- `PropertyCollection(ObjectPropertyBase)` — Constructs a new collection with a parent.

**Properties:**

| Property | Description |
|----------|-------------|
| `Initialized` | Assesses if the collection is initialized. |
| `ObjectTypeInfo` | Returns the item's parent. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(ObjectPropertyBase)` | Adds a new item to the collection. |
| `Contains(ObjectPropertyBase)` | Returns true if the value given exists in the collection. |
| `Contains(String)` | Returns true if an item with the given name exists in the collection. |
| `CopyTo(ObjectPropertyBase[], Int32)` | Copies the items from the collection to the array starting at the given index. |
| `FindWithName(String)` | Returns the object in the collection with the given name. |
| `IndexOf(ObjectPropertyBase)` | Finds the index of an item in the collection. |
| `Insert(Int32, ObjectPropertyBase)` | Inserts an item at a specified index. |
| `Remove(Int32)` | Removes an item from the collection. |
| `Remove(ObjectPropertyBase)` | Removes an item from the collection. |

---

### `QuickAccessToolbar`
> Toolbar Class.

**Constructors:**

- `QuickAccessToolbar(MenuGroup)` — This constructor assigns a default name to the new toolbar, starting with Toolbar1 and incrementing until a unique name is found.
- `QuickAccessToolbar(String, MenuGroup)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Aliases` | Accesses a collection of strings to use as aliases. |
| `Description` | Accesses the Help string for the toolbar. |
| `Name` | Name of the toolbar. |
| `Parent` | Accesses the parent. |
| `RibbonItems` | Accesses the collection of ToolbarItems. |

---

### `QuickAccessToolbarCollection`
> QATToolbar Collection class.

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(QuickAccessToolbar)` | Adds an item to the collection. |
| `AddQATToolbar(QuickAccessToolbar, Object)` | Adds a toolbar to the collection. |
| `Clone(QuickAccessToolbar, QuickAccessToolbar)` | Clones the source into this collection. |
| `Contains(QuickAccessToolbar)` | Determines if an item is contained in the collection. |
| `CopyTo(QuickAccessToolbar[], Int32)` | Copies the entire collection to another zero based array. |
| `FindToolbarWithAlias(String)` | Finds a Toolbar by its alias. |
| `IndexOf(QuickAccessToolbar)` | Finds the index of an item in the collection. |
| `Insert(Int32, QuickAccessToolbar)` | Inserts an item at a specified index. |
| `IsNameFree(String)` | Determines if a QAT Toolbar with the given name exists in the collection. |
| `Remove(Int32)` | Removes an item from the collection. |
| `Remove(QuickAccessToolbar)` | Removes an item from the collection. |

---

### `QuickAccessToolbarOrientation`
> An enum of possible values for the orientation (location) of the Quick Access Toolbar.

---

### `RibbonAutoHideMode`
> Values of the Autodesk.AutoCAD.Customization.RibbonAutoHideMode enumeration.

---

### `RibbonButton`
> This class creates a ribbon button.

**Constructors:**

- `RibbonButton(CustomizationElement)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ButtonStyle` | Accesses the RibbonButtonStyle for the ribbon button display. |
| `KeyTip` | Accesses the keytip character sequence for this control. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(RibbonItem)` | Copies to this item the RibbonCommandToggleButton data from the RibbonItem source. |

---

### `RibbonButtonStyle`
> This enum sets the display mode for the button to display: a large icon and text, a small icon and text, or a small icon without text.

---

### `RibbonCommandButton`
> This class creates a ribbon button that references a menu macro.

**Constructors:**

- `RibbonCommandButton(CustomizationElement)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ButtonStyle` | Accesses the RibbonButtonStyle used to display the ribbon button: a large icon and text, a small ... |
| `GroupName` | Accesses a group name for the ribbon command button. |
| `KeyTip` | Accesses the keytip character sequence for this control. |
| `MacroID` | Accesses the UID of the MenuMacro referenced by the element. |
| `MenuMacroReference` | Accesses the MenuMacro referenced by the element. |
| `TooltipTitle` | Accesses the title of the tooltip associated with this button. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(RibbonItem)` | Copies to this item the RibbonCommandButton data from a RibbonItem source. |

**Events:**

| Event | Description |
|-------|-------------|
| `ImageUpdated` | Event Handler for notification when an image is updated. |

---

### `RibbonControl`
> The RibbonControl class encapsulates the ribbon controls.

**Constructors:**

- `RibbonControl(CustomizationElement)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `KeyTip` | Accesses the keytip character sequence for this control. |
| `LargeImage` | Accesses the resource ID or the full path to the image to be used as the large icon. |
| `MaxWidth` | Accesses the maximum width setting for the control. |
| `MinWidth` | Accesses the minimum width setting for the control. |
| `SmallImage` | Accesses the resource ID or the full path to the image to be used as the small icon. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(RibbonItem)` | Copies to this item the RibbonControl data from a RibbonItem source. |

---

### `RibbonDataBoundDropDown`
> This class encapsulates the RibbonDataBoundDropDown custom controls.

**Properties:**

| Property | Description |
|----------|-------------|
| `ButtonStyle` | Accesses the RibbonButtonStyle for this ribbon item: a large icon and text, a small icon and text... |
| `KeyTip` | Accesses the keytip character sequence for this control. |
| `LargeImage` | Accesses the resource ID or the full path to the image to be used as the large icon. |
| `ListStyle` | Accesses the RibbonSplitButtonListStyle to be used in the drop down list. |
| `SmallImage` | Accesses the resource ID or the full path to the image to be used as the small icon. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(RibbonItem)` | Copies to this item the RibbonSplitButton data from a RibbonItem source. |

---

### `RibbonDialogBoxLauncher`
> This class contains the menu macro that is launched when clicking the Panel Dialog Box Launcher.

**Constructors:**

- `RibbonDialogBoxLauncher(RibbonPanelSource)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `KeyTip` | Specifies the keytip character sequence for this control. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(RibbonItem)` | Copies to this item the RibbonItem data from a RibbonItem source. |

---

### `RibbonFoldPanel`
> Encapsulates the ribbon fold panel.

**Constructors:**

- `RibbonFoldPanel(RibbonItem)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `DefaultSize` | The size of the panel in a floating ribbon. |
| `MaximumSize` | The largest size the panel will fold to. |
| `MinimumSize` | The smallest size the panel will fold to. |
| `ResizeStyle` | Like Panel Resize Styles, these can be combined, and will override resize styles applied to conte... |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(RibbonItem)` | Copies the RibbonFoldPanel data from an item source to this item. |
| `IsAllowedChildType(RibbonItem)` | For internal use only. |
| `IsValidChildType(RibbonItem)` | For internal use only. |
| `Replace(CustomizationElement)` | For internal use only. |

---

### `RibbonFoldPanelItemSize`
> This enum represents the size of the ribbon item in RibbonFoldPanel.

---

### `RibbonFoldPanelResizeStyle`
> This enum is used to specify the resize style for ribbon fold panels.

---

### `RibbonGalleryControl`
> The RibbonGalleryControl class encapsulates the ribbon gallery controls.

**Constructors:**

- `RibbonGalleryControl(CustomizationElement)` — Constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(RibbonItem)` | Copies the RibbonControl data to this item from a RibbonItem source. |

---

### `RibbonItem`
> Base class from which all types of RibbonItem are derived.

**Constructors:**

- `RibbonItem(CustomizationElement)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Id` | Accesses the id of the ribbon item. |
| `Text` | Accesses the text for the ribbon item. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Clone` | Creates and returns a copy of the item. |
| `CopyFrom(RibbonItem)` | Copies to this item the RibbonItem data from a RibbonItem source. |
| `IsAllowedChildType(RibbonItem)` | For Internal use only. |

---

### `RibbonItemCollection`
> This class is a collection of RibbonItem.

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(RibbonItem)` | Adds an item to the collection. |
| `Clone(RibbonItem, RibbonItem)` | Clones and inserts into this collection the source RibbonItem. |
| `Insert(Int32, RibbonItem)` | Inserts an item at a specified index. |

---

### `RibbonLockModes`
> Defines the way the ribbon is locked.

---

### `RibbonPanelBreak`
> .

**Constructors:**

- `RibbonPanelBreak(RibbonPanelSource)` — Constructor.

---

### `RibbonPanelResizeStyle`
> Values of the Autodesk.AutoCAD.Customization.RibbonPanelResizeStyle enumeration.

---

### `RibbonPanelSource`
> This class contains the panel definition for the panels.

**Constructors:**

- `RibbonPanelSource(RibbonRoot)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Aliases` | Accesses the collection of aliases used in this RibbonPanelSource. |
| `ContainerCollection` | Returns the RibbonItemsCollectionBase within this class. |
| `DialogBoxLauncher` | Accesses the RibbonDialogBoxLauncher within this class. |
| `Items` | Accesses the collection of RibbonItems used in this RibbonPanelSource. |
| `KeyTip` | Specifies the keytip character sequence for this control. |
| `Name` | The Name and Title properties are used to store long and short names for the panel. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(RibbonItem)` | Copies to this item the RibbonPanelSource data from the RibbonItem source. |
| `FindItem(String)` | Searches all the ribbon items in the panel source and returns the item whose id matches the speci... |
| `GetMenuMacros` | Returns a collection of MenuMacro; every MenuMacro referenced by a RibbonItem within this RibbonP... |

---

### `RibbonPanelSourceCollection`
> Collection of RibbonPanelSource.

**Methods:**

| Method | Description |
|--------|-------------|
| `Clone(RibbonPanelSource, RibbonPanelSource)` | Clones and inserts into this collection a RibbonPanelSource. |
| `FindRibbonPanelWithText(String)` | Finds a ribbon panel with the given ribbonPanelName. |
| `IsTextFree(String)` | Determines if a ribbon panel with the same Text exists in the collection. |

---

### `RibbonPanelSourceReference`
> This class contains a reference to a RibbonPanelSource.

**Constructors:**

- `RibbonPanelSourceReference(RibbonTabSource)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `PanelId` | Accesses the unique string id corresponding to the referenced RibbonPanelSource. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(RibbonItem)` | Copies to this reference the RibbonPanelSourceReference data from the source RibbonItem. |

---

### `RibbonPanelSourceReferenceCollection`
> This class contains a collection of RibbonPanelSourceReference.

**Methods:**

| Method | Description |
|--------|-------------|
| `Clone(RibbonPanelSourceReference, RibbonPanelSourceReference)` | Clones and inserts into this collection the source RibbonPanelSourceReference. |

---

### `RibbonRoot`
> Contains the collection of RibbonTabSource, the collection of RibbonPanelSource, and the collection of RibbonTabSelector defined by a menu file.

**Properties:**

| Property | Description |
|----------|-------------|
| `RibbonPanelSources` | Accesses the collection of RibbonPanelSource contained in this RibbonRoot. |
| `RibbonTabSelectors` | Accesses the collection of RibbonTabSelector contained in this RibbonRoot. |
| `RibbonTabSources` | Accesses the collection of RibbonTabSource contained in this RibbonRoot. |

**Methods:**

| Method | Description |
|--------|-------------|
| `FindPanel(String)` | Returns the RibbonPanelSource identified by the string id, or null if there is no such RibbonPane... |
| `FindPanelWithAlias(String)` | Returns the RibbonPanelSource which was found, or null if there is no RibbonPanelSource with the ... |
| `FindTab(String)` | Returns the RibbonTabSource in the RibbonRoot that is identified by the string id, or null if the... |
| `FindTabWithAlias(String)` | Returns the RibbonTabSource which was found or null if there is no RibbonTabSource with the speci... |
| `RemovePanel(RibbonPanelSource)` | Removes the panel specified by panelSource from the RibbonRoot. |

---

### `RibbonRowPanel`
> This class is used to encapsulate a sub panel.

**Properties:**

| Property | Description |
|----------|-------------|
| `ResizeStyle` | Like Panel Resize Styles, these can be combined, and will override resize styles applied to conte... |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(RibbonItem)` | Copies to this item the RibbonRowPanel data from the RibbonItem source. |
| `IsValidChildType(RibbonItem)` | This is IsValidChildType, a member of class RibbonRowPanel. |
| `Replace(CustomizationElement)` | For internal use only. |

---

### `RibbonRowPanelResizeStyle`
> This enum is used to specify the resize style for RibbonRowPanel.

---

### `RibbonSeparator`
> This class creates a ribbon separator.

**Constructors:**

- `RibbonSeparator(CustomizationElement)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `SeparatorStyle` | Accesses the value that indicates the separator style. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(RibbonItem)` | Copies to this item the RibbonSeparator data from a RibbonItem source. |

---

### `RibbonSeparatorStyle`
> This enum defines the way ribbons are separated: Line or Spacer.

---

### `RibbonSplitButton`
> This class contains collections of ribbon command buttons.

**Constructors:**

- `RibbonSplitButton(CustomizationElement)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Behavior` | Accesses the behavior of the drop down list. |
| `ButtonStyle` | Accesses the RibbonButtonStyle. |
| `Command` | Returns the RibbonSplitButtonCommand within this class. |
| `ContainerCollection` | Returns the RibbonItemsCollectionBase within this class. |
| `Grouping` | Enables grouping of commands. |
| `Items` | Accesses the collection of contained in this item. |
| `KeyTip` | Accesses the keytip character sequence for this control. |
| `LargeImage` | Accesses the resource ID or the full path to the image to be used as the small icon. |
| `ListStyle` | Accesses the list style to be used in the drop down list. |
| `SmallImage` | Accesses the resource ID or the full path to the image to be used as the small icon. |
| `TooltipTitle` | Accesses the title of the tooltip associated with this button. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(RibbonItem)` | Copies the RibbonSplitButton data from an item source to this item. |

---

### `RibbonSplitButtonBehavior`
> Enum of possible values for split button behavior.

---

### `RibbonSplitButtonListStyle`
> Enum of possible values for split button list style.

---

### `RibbonTabSelector`
> This class contains a collection of RibbonSelector tabs.

**Properties:**

| Property | Description |
|----------|-------------|
| `Rule` | Accesses the unique identification string corresponding to the rule. |
| `Tabs` | Accesses the tabs in the tab selector. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Append(String)` | Appends the specified tab in the tab selector. |
| `Contains(String)` | Determines whether the specified tab is in the tab selector. |
| `CopyFrom(RibbonItem)` | Copies to this item the RibbonTabSelector data from the RibbonItem source. |
| `Insert(String, String)` | Inserts the specified tab in the tab selector. |
| `Remove(String)` | Removes the specified tab from the collection of RibbonSelector tabs. |

---

### `RibbonTabSelectorCollection`
> This class contains a collection of RibbonTabSelector.

**Methods:**

| Method | Description |
|--------|-------------|
| `Clone(RibbonTabSelector, RibbonTabSelector)` | Clones the sourceSelector into this collection. |

---

### `RibbonTabSource`
> This class contains the panel definition for the ribbon tab.

**Constructors:**

- `RibbonTabSource(RibbonRoot)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Aliases` | Accesses the collection of strings to use as aliases. |
| `ContainerCollection` | Accesses the RibbonItemsCollectionBase within this class. |
| `DefaultDisplay` | Accesses the default display: DoNotAddToWorkspace, AddToWorkspace. |
| `DisplayType` | Accesses the display option of the contextual tab associated with the rule. |
| `Items` | Accesses the collection of RibbonPanelSourceReference. |
| `KeyTip` | Accesses the keytip character sequence for this control. |
| `Name` | Accesses the name properties, used to store the name for the tab, which is used in the customizat... |
| `WorkspaceBehavior` | Show/hide setting. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(RibbonItem)` | Copies to this item the RibbonTabSource data from a RibbonItem source. |
| `Find(String)` | Returns the RibbonPanelSourceReference identified by the string id, or null if there is not such ... |

---

### `RibbonTabSourceCollection`
> This class contains a collection of RibbonTabSource.

**Methods:**

| Method | Description |
|--------|-------------|
| `Clone(RibbonTabSource, RibbonTabSource)` | Clones and inserts a RibbonTabSource source into the collection. |

---

### `RibbonToggleButton`
> This class creates a ribbon toggle button.

**Constructors:**

- `RibbonToggleButton(CustomizationElement)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ButtonStyle` | Accesses the RibbonButtonStyle of this item. |
| `KeyTip` | Accesses the keytip character sequence for this control. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(RibbonItem)` | Copies to this item the RibbonToggleButton data from a RibbonItem source. |

---

### `ScreenMenu`
> This class represents the AutoCAD screen menu.

**Constructors:**

- `ScreenMenu(MenuGroup)` — This constructor sets a parent.
- `ScreenMenu(MenuGroup, String)` — This constructor for ScreenMenu sets the parent and name properties of the screen menu.
- `ScreenMenu(ScreenMenu, MenuGroup)` — Creates a screen menu based on the data from another screen menu.
- `ScreenMenu(ScreenMenu, MenuGroup, Int32)` — Creates a screen menu based on the data from another screen menu.

**Properties:**

| Property | Description |
|----------|-------------|
| `Aliases` | Accesses a collection of aliases. |
| `ContainerCollection` | Accesses a CustomizationCollection contained within the class -- such as PopMenuItemCollection wi... |
| `Description` | Accesses the description of the ScreenMenu. |
| `Name` | Accesses the name of the ScreenMenu. |
| `NumLines` | Accesses the total number of lines in the screen menu. |
| `Parent` | Accesses the Parent element in the CUI file. |
| `ScreenMenuItems` | Accesses the collection of screen menu items. |
| `StartLine` | Accesses the line number on which to start the screen menu. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddBlankLine` | Adds a blank line to the end of the collection. |

---

### `ScreenMenuCollection`
> This class provides a collection for ScreenMenu objects.

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(ScreenMenu)` | Adds an item to the collection. |
| `Contains(ScreenMenu)` | Determines if an item is contained in the collection. |
| `CopyTo(ScreenMenu[], Int32)` | Copies the items from the collection to the array starting at the given index. |
| `IndexOf(ScreenMenu)` | Finds the index of an item in the collection. |
| `Insert(Int32, ScreenMenu)` | Inserts an item at a specified index. |
| `Remove(Int32)` | Removes an item from the collection. |
| `Remove(ScreenMenu)` | Removes an item from the collection. |

---

### `ScreenMenuItem`
> This class represents an item in a screen menu that can be clicked to execute a macro.

**Constructors:**

- `ScreenMenuItem(ScreenMenu)` — This constructor sets the parent for the screen menu item.
- `ScreenMenuItem(ScreenMenu, MenuMacro)` — This constructor sets the parent for the screen menu item, as well as a macro to reference.
- `ScreenMenuItem(ScreenMenu, MenuMacro, Int32)` — This constructor sets the parent for the screen menu item, as well as a macro to reference.
- `ScreenMenuItem(ScreenMenu, ScreenMenuItem, Int32)` — This constructor sets the parent property and copies data from another ScreenMenuItem.

**Properties:**

| Property | Description |
|----------|-------------|
| `BlankLine` | Assesses if this item references a MenuMacro. |
| `Name` | Accesses the name which appears on the screen menu item. |
| `Parent` | Accesses the Parent element in the CUI file. |

---

### `ScreenMenuItemCollection`
> This class represents a collection of ScreenMenuItem objects.

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(ScreenMenuItem)` | Adds an item to the collection. |
| `Contains(ScreenMenuItem)` | Determines if an item is contained in the collection. |
| `CopyTo(ScreenMenuItem[], Int32)` | Copies the entire collection to another zero-based array. |
| `IndexOf(ScreenMenuItem)` | Finds the index of an item in the collection. |
| `Insert(Int32, ScreenMenuItem)` | Inserts an item at a specified index. |
| `Remove(Int32)` | Removes an item from the collection. |
| `Remove(ScreenMenuItem)` | Removes an item from the collection. |
| `RemoveRange(Int32, Int32)` | Removes a range of items from the collection. |

---

### `ShortcutKeyChangeAction`
> This class represents the event that is fired when the name or the key of a shortcut key is changed.

---

### `ShortcutKeyChangedEventArgs`
> This class encapsulates the arguments for a ShortcutKeyChanged event.

**Constructors:**

- `ShortcutKeyChangedEventArgs(IShortcutKeyCombo, ShortcutKeyChangeAction)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ShortcutKeyAction` | Accesses the ShortcutKeyAction property value. |
| `ShortcutKeyChanged` | Accesses the ShortcutKeyChanged property value. |

---

### `TabletMenu`
> This class represents one of four possible TabletMenu areas on a digitizer.

**Constructors:**

- `TabletMenu(MenuGroup)` — This constructor adds a tablet menu to its parent.
- `TabletMenu(TabletMenu, MenuGroup)` — This constructor populates the data for this tablet menu from that of another TabletMenu, and sets its parent.
- `TabletMenu(TabletMenu, MenuGroup, Int32)` — This constructor populates the data for this tablet menu from that of another TabletMenu, setting its parent and array position.

**Properties:**

| Property | Description |
|----------|-------------|
| `Aliases` | Accesses a collection of aliases for this object. |
| `Columns` | Accesses the total number of columns in the tablet area. |
| `ContainerCollection` | Accesses a CustomizationCollection contained within the class -- such as PopMenuItemCollection wi... |
| `Parent` | Accesses the Parent element in the CUI file. |
| `Rows` | Accesses the total number of rows in the tablet area. |
| `TabletArea` | Accesses the total number of cells in the tablet area. |
| `TabletMenuItems` | Accesses a collection of TabletMenuItem objects. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddBlankLine` | Appends a new blank line to the end of the collection of tablet menu items. |

---

### `TabletMenuCollection`
> This class provides a collection of TabletMenu objects.

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(TabletMenu)` | Adds an item to the collection. |
| `Contains(TabletMenu)` | Determines if an item is contained in the collection. |
| `CopyTo(TabletMenu[], Int32)` | Copies the entire collection to another zero-based array. |
| `IndexOf(TabletMenu)` | Finds the index of an item in the collection. |
| `Insert(Int32, TabletMenu)` | Inserts an item at a specified index. |
| `Remove(Int32)` | Removes an item from the collection. |
| `Remove(TabletMenu)` | Removes an item from the collection. |

---

### `TabletMenuItem`
> This class represents a cell, or item, in one of the four tablet menu areas.

**Constructors:**

- `TabletMenuItem(TabletMenu)` — This constructor creates an empty TabletMenuItem and sets its parent.
- `TabletMenuItem(TabletMenu, MenuMacro)` — Creates a TabletMenuItem that references a MenuMacro.
- `TabletMenuItem(TabletMenu, MenuMacro, Int32)` — Creates a TabletMenuItem that references a MenuMacro and inserts it at a specific location.
- `TabletMenuItem(TabletMenu, TabletMenuItem, Int32)` — This constructor sets the parent and copies data from another TabletMenuItem.

**Properties:**

| Property | Description |
|----------|-------------|
| `BlankLine` | Assesses if the item does not reference a MenuMacro . |
| `Parent` | Accesses the Parent element in the CUI file. |

---

### `TabletMenuItemCollection`
> This class provides a collection for TabletMenuItem objects.

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(TabletMenuItem)` | Adds an item to the collection. |
| `Contains(TabletMenuItem)` | Determines if an item is contained in the collection. |
| `CopyTo(TabletMenuItem[], Int32)` | Copies the entire collection to another zero-based array. |
| `IndexOf(TabletMenuItem)` | Finds the index of an item in the collection. |
| `Insert(Int32, TabletMenuItem)` | Inserts an item at a specified index. |
| `Remove(Int32)` | Removes an item from the collection. |
| `Remove(TabletMenuItem)` | Removes an item from the collection. |
| `RemoveRange(Int32, Int32)` | Removes a range of items from the collection. |

---

### `TemporaryOverride`
> This class represents a temporary override in the tree view.

**Constructors:**

- `TemporaryOverride(MenuGroup)` — This constructor sets a parent.
- `TemporaryOverride(MenuGroup, MenuMacro)` — This constructor sets a parent and a macro to execute.
- `TemporaryOverride(MenuGroup, MenuMacro, MenuMacro)` — This constructor sets a parent and macros to execute on key down and up.
- `TemporaryOverride(MenuGroup, TemporaryOverride, Int32)` — This constructor duplicates an existing TemporaryOverride object, creates it in the specified parent, and sets its array position.

**Properties:**

| Property | Description |
|----------|-------------|
| `Description` | Accesses the description. |
| `DownOverride` | Accesses the MenuMacro to execute when key is pressed down. |
| `Name` | Accesses the name. |
| `OverrideShortcutKey` | Accesses the OverrideShortcutKey property value. |
| `Parent` | Accesses the Parent element in the CUI file. |
| `UpOverride` | Accesses the MenuMacro to execute when key is released. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ShortcutKey` | Returns the key of the shortcut. |
| `ShortcutName` | Returns the name of the shortcut as a string. |

---

### `TemporaryOverrideCollection`
> This class provides a collection for TemporaryOverride objects.

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(TemporaryOverride)` | Adds an item to the collection. |
| `Contains(TemporaryOverride)` | Determines if an item is contained in the collection. |
| `CopyTo(TemporaryOverride[], Int32)` | Copies the entire collection to another zero-based array. |
| `FindTemporaryOverrideWithName(String)` | Locates a temporary override in this collection with the given name. |
| `IndexOf(TemporaryOverride)` | Finds the index of an item in the collection. |
| `Insert(Int32, TemporaryOverride)` | Inserts an item at a specified index. |
| `IsNameFree(String)` | Returns true if a TemporaryOverride with the same name does not already exist in the collection. |
| `Remove(Int32)` | Removes an item from the collection. |
| `Remove(TemporaryOverride)` | Removes an item from the collection. |

---

### `Toolbar`
> This class represents a toolbar.

**Constructors:**

- `Toolbar(MenuGroup)` — This constructor assigns a default name to the new toolbar, starting with "Toolbar1," and incrementing until a unique name is found.
- `Toolbar(String, MenuGroup)` — This constructor assigns a name and sets the parent.
- `Toolbar(Toolbar, MenuGroup, Int32)` — This constructor copies the data from another toolbar.

**Properties:**

| Property | Description |
|----------|-------------|
| `Aliases` | Accesses the CustomizationCollection within this class. |
| `ContainerCollection` | Accesses a CustomizationCollection contained within the class -- such as PopMenuItemCollection wi... |
| `Description` | Accesses the description of toolbar. |
| `Name` | Accesses the name of the toolbar. |
| `Parent` | Accesses the Parent element in the CUI file. |
| `Rows` | Accesses the number of rows to display when toolbar is floating. |
| `ToolbarItems` | Accesses a collection of toolbar items. |
| `ToolbarOrient` | Assesses whether the toolbar is floating or is docked at top, bottom, left or right. |
| `ToolbarVisible` | Accesses the visibility to show or hide. |
| `XCoordinate` | Accesses the X location on the screen when the toolbar is floating. |
| `YCoordinate` | Accesses the Y location on the screen when the toolbar is floating. |

---

### `ToolbarButton`
> This class represents a toolbar button.

**Constructors:**

- `ToolbarButton(Toolbar)` — This constructor sets a parent.
- `ToolbarButton(Toolbar, Int32)` — This constructor sets a parent and index position.
- `ToolbarButton(String, String, Toolbar, Int32)` — This constructor sets a parent and index position.
- `ToolbarButton(ToolbarButton, Toolbar, Int32)` — This is a copy constructor which sets a parent and index position.

**Properties:**

| Property | Description |
|----------|-------------|
| `DrawSeparator` | Assesses whether or not a separator ought to be drawn. |
| `IsRowBreak` | Accesses the value of a row's break. |
| `IsSeparator` | Assesses if this is a separator between buttons. |
| `Loader` | Accesses the string upon load. |
| `MacroID` | Accesses the UID of the MenuMacro referenced by the element. |
| `MenuMacroReference` | Accesses the MenuMacro referenced by the element. |
| `Name` | Accesses the name that is used as a tool tip for the toolbar button. |

---

### `ToolbarCollection`
> This class provides a collection for Toolbar objects.

**Properties:**

| Property | Description |
|----------|-------------|
| `AllAliases` | Accesses a string collection of all the aliases in all toolbars. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(Toolbar)` | Adds an item to the collection. |
| `AddToolbar(Toolbar, Object)` | Adds a toolbar to the collection. |
| `Contains(Toolbar)` | Determines if an item is contained in the collection. |
| `CopyTo(Toolbar[], Int32)` | Copies the entire collection to another zero-based array. |
| `FindToolbarWithAlias(String)` | Returns a Toolbar by its alias if found. |
| `FindToolbarWithName(String)` | Returns a Toolbar by its name if found. |
| `IndexOf(Toolbar)` | Finds the index of an item in the collection. |
| `Insert(Int32, Toolbar)` | Inserts an item at a specified index. |
| `IsNameFree(String)` | Returns true if a toolbar with the same name exists in the collection. |
| `Remove(Int32)` | Removes an item from the collection. |
| `Remove(Toolbar)` | Removes an item from the collection. |

---

### `ToolbarControl`
> This class represents a control element in a toolbar.

**Constructors:**

- `ToolbarControl(ToolbarControl, Toolbar, Int32)` — This copy constructor duplicates a control type into a different toolbar, giving it a specific index.

**Properties:**

| Property | Description |
|----------|-------------|
| `ControlType` | Accesses ControlType, which is an enum of allowed toolbar controls in AutoCAD. |
| `Loader` | Accesses the string upon load. |

---

### `ToolbarFlyout`
> This class represents a toolbar flyout.

**Constructors:**

- `ToolbarFlyout(Toolbar, Int32)` — This constructor sets the parent and index position.
- `ToolbarFlyout(String, String, String, String, Toolbar, Int32)` — This constructor associates a menu group with the toolbar flyout.
- `ToolbarFlyout(String, String, String, String, String, Boolean, Toolbar, Int32)` — This constructor sets all the possible settings for a toolbar flyout.
- `ToolbarFlyout(ToolbarFlyout, Toolbar, Int32)` — This is a copy constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Description` | Accesses the description which displays as a help string in the status bar. |
| `FlyoutName` | Accesses the name of the flyout which will display as a tool tip. |
| `IsCircular` | Assesses if the flyout contains a reference to any of its parent toolbars. |
| `LargeImage` | Accesses the resource ID or the full path to the image to be used as the large icon. |
| `Loader` | Accesses the string upon load. |
| `MenuGroup` | Accesses the menu group of the toolbar that this flyout references. |
| `SmallImage` | Accesses the resource ID or the full path to the image to be used as the small icon. |
| `ToolbarReference` | Accesses the alias of the toolbar that this flyout references. |
| `UnqualifiedAlias` | Accesses the alias of the toolbar that this flyout references. |
| `UseOwnIcon` | Assesses whether the flyout will define its own icon or use the icon for the last toolbar button ... |

---

### `ToolbarItemBase`
> This is the base class from which all toolbar items derive.

**Properties:**

| Property | Description |
|----------|-------------|
| `Parent` | Accesses the Parent element in the CUI file. |

---

### `ToolbarItemCollection`
> This class provides a collection for ToolbarItemBase.

**Constructors:**

- `ToolbarItemCollection(CustomizationElement)` — This constructor sets an owner.

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(ToolbarItemBase)` | Adds an item to the collection. |
| `Contains(ToolbarItemBase)` | Determines whether an item is contained in the collection. |
| `CopyTo(ToolbarItemBase[], Int32)` | Copies the entire collection to another zero-based array. |
| `IndexOf(ToolbarItemBase)` | Find the index of an item in the collection. |
| `Insert(Int32, ToolbarItemBase)` | Inserts an item at a specified index. |
| `Remove(Int32)` | Removes an item from the collection. |
| `Remove(ToolbarItemBase)` | Removes an item from the collection. |

---

### `ToolbarNameChangedEventArgs`
> This class encapsulates arguments passed to the event that is fired when the name of a toolbar is updated.

**Constructors:**

- `ToolbarNameChangedEventArgs(Toolbar, String)` — This is a default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `OldToolbarName` | Accesses the old name. |
| `ToolbarChanged` | Accesses the modified toolbar. |

---

### `ToolbarOrient`
> This enum provides the possible values for the orientation of a toolbar.

---

### `ToolbarVisible`
> This enum provides the possible values for the visibility of a toolbar.

---

### `ToolPanel`
> ToolbarItems is the collection within this class that contains all the components that make up the ToolPanel.

**Constructors:**

- `ToolPanel(MenuGroup)` — This constructor assigns a default name to the new toolPanel starting with "ToolPanel1" and incrementing until a unique name is found.
- `ToolPanel(MenuGroup, Boolean)` — This constructor allows for flyout additions.
- `ToolPanel(String, MenuGroup)` — This constructor sets a parent and names the tool panel.
- `ToolPanel(String, String, String, MenuGroup)` — This constructor defines the tool panel.
- `ToolPanel(ToolPanel, MenuGroup, Int32)` — This is a copy constructor which sets the parent and array index.

**Properties:**

| Property | Description |
|----------|-------------|
| `Parent` | Accesses the Parent element in the CUI file. |
| `Rows` | Accesses the number of rows to display when toolbar is floating. |

**Methods:**

| Method | Description |
|--------|-------------|
| `indexOfRowBreak(Int32)` | This method is to get the row break's index of a given row in the tool panel's item collection. |
| `indexOfRowStart(Int32)` | Returns the index of the first element of a specific row. |

---

### `ToolPanelCollection`
> This class represents a collection of ToolPanels.

**Properties:**

| Property | Description |
|----------|-------------|
| `AllAliases` | Accesses a string collection of all the aliases in all ToolPanel. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(ToolPanel)` | Adds an item to the collection. |
| `AddToolPanel(ToolPanel, Object)` | Adds a tool panel to the collection. |
| `Contains(ToolPanel)` | Determines if an item is contained in the collection. |
| `CopyTo(ToolPanel[], Int32)` | Copies the entire collection to another zero based array. |
| `FindToolPanelWithAlias(String)` | Finds a ToolPanel by its alias. |
| `FindToolPanelWithName(String)` | Finds a tool panel with the same name. |
| `IndexOf(ToolPanel)` | Find the index of an item in the collection. |
| `Insert(Int32, ToolPanel)` | Insert an item at a specified index. |
| `IsNameFree(String)` | Returns true if a tool panel with the same name does not exist in the collection. |
| `NextName` | Returns the next unique name. |
| `Remove(Int32)` | Removes an item from the collection. |
| `Remove(ToolPanel)` | Removes an item from the collection. |

---

### `ToolPanelNameChangedEventArgs`
> These events are fired when a ToolPanel's name is updated.

**Constructors:**

- `ToolPanelNameChangedEventArgs(ToolPanel, String)` — Creates a new object.

**Properties:**

| Property | Description |
|----------|-------------|
| `OldToolPanelName` | Accesses the old name. |
| `ToolPanelChanged` | Accesses the modified tool panel. |

---

### `ToolPanelRef`
> ToolPanelRef is used to refer to the upper tool panel or lower tool panel in a Dashboard panel.

**Constructors:**

- `ToolPanelRef(ToolPanel, Panel, PanelPosition)` — This constructor sets all the values for a tool panel reference object.

**Properties:**

| Property | Description |
|----------|-------------|
| `PanelReference` | Accesses the alias of the ToolPanel. |
| `Parent` | Accesses the Parent element in the CUI file. |

---

### `ToolTip`
> This class represents tooltip information for commands.

**Constructors:**

- `ToolTip(Macro)` — Creates a new object with the given parent.
- `ToolTip(Macro, ToolTip)` — Creates a new object with the given parent, but the same tool tip info as an existing object.

**Properties:**

| Property | Description |
|----------|-------------|
| `BasicContent` | Accesses the basic content of the tool tip. |
| `CommandName` | Accesses the command name. |
| `EnableHelp` | Assesses of help is enabled. |
| `ExtendedHelpFile` | Accesses the extended help file. |
| `HasBasicContent` | Assesses if the tool tip has basic content. |
| `HasCommandName` | Assesses if the tool tip has a command name. |
| `HasEnableHelp` | Assesses if the tool tip has enabled help. |
| `HasHelpSource` | Assesses if the tool tip has a help source. |
| `HasHelpTopic` | Assesses if the tool tip has a help topic. |
| `HelpSource` | Assesses if the tool tip has a help source. |
| `HelpTopic` | Accesses the help topic. |
| `Parent` | Accesses the parent. |

---

### `ToolTipContent`
> Represents content in the ToolTip class.

**Properties:**

| Property | Description |
|----------|-------------|
| `SourceKey` | Accesses the source key. |
| `UriSource` | Accesses the URI source. |

---

### `UpdateType`
> This is record Autodesk.AutoCAD.Customization.UpdateType.

---

### `Util`
> This class contains simple utility methods.

**Methods:**

| Method | Description |
|--------|-------------|
| `IsEmpty(String)` | Tests if a string is null or empty. |
| `IsEqualNoCase(String, String)` | A simple case insensitive, culture invariant compare of two strings. |

---

### `Version`
> A VersionableElement can be set to one of the release values in this enum with the exception of Unknown.

---

### `VersionableElement`
> This is an abstract base class.

**Properties:**

| Property | Description |
|----------|-------------|
| `ModifiedRevision` | Accesses the version of AutoCAD that last modified this element. |

**Methods:**

| Method | Description |
|--------|-------------|
| `addInternalUseProperties(IPropertyBag)` | This is addInternalUseProperties, a member of class VersionableElement. |
| `FireModifiedEvent` | This event fires when the element is modified. |
| `SetRevision` | Updates the Revision element to the current revision. |
| `UserModified` | Returns true if the element has been modified since the CUI file was originally shipped with the ... |

---

### `Workspace`
> This class represents an AutoCAD workspace.

**Constructors:**

- `Workspace(CustomizationSection, Workspace)` — This is the copy constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `DefaultWorkspace` | If set to true, this is the workspace that gets restored when the CUI file loads. |
| `Description` | Accesses the description of the workspace. |
| `DockableWindows` | Accesses the collection of dockable windows and their settings within this workspace. |
| `LayoutModelTabs` | Assesses whether to turn the layout/model tabs on, off or leave them unchanged. |
| `Name` | Accesses the name of the workspace. |
| `Parent` | Accesses the Parent element in the CUI file. |
| `ScreenMenus` | Assesses whether to turn screen menus on, off or leave them unchanged. |
| `Script` | Accesses the script file to execute when restoring a workspace. |
| `ScrollBars` | Assesses whether to turn scroll bars on, off or leave them unchanged. |
| `StartOn` | Assesses whether to switch to ModelSpace, PaperSpace, or to not change the tab. |
| `StatusBar` | Assesses whether to turn the application/drawing status bar on or off. |
| `WorkspacePopMenus` | Accesses the collection of PopMenu objects and their settings within this workspace. |
| `WorkspaceRibbonRoot` | Accesses the root element for workspace ribbon items. |
| `WorkspaceToolbars` | Accesses the collection of Toolbar objects and their settings within this workspace. |

---

### `WorkspaceCollection`
> This class provides a collection for Workspace objects.

**Properties:**

| Property | Description |
|----------|-------------|
| `Owner` | Accesses the owner. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(Workspace)` | Adds an item to the collection. |
| `Contains(Workspace)` | Determines if an item is contained in the collection. |
| `CopyTo(Workspace[], Int32)` | Copies the entire collection to another zero-based array. |
| `IndexOf(Workspace)` | Finds the index of an item in the collection. |
| `Insert(Int32, Workspace)` | Inserts an item at a specified index. |
| `Remove(Int32)` | Removes an item from the collection. |
| `Remove(Workspace)` | Removes an item from the collection. |
| `SetDefaultWorkspace(String)` | Sets the default workspace to be restored when first starting or when reloading the CUI file. |
| `SetDefaultWorkspaceByName(String)` | Sets the default workspace, using the workspace name. |

---

### `WorkspaceDockableWindow`
> This class encapsulates dockable window settings within a workspace.

**Constructors:**

- `WorkspaceDockableWindow(Workspace, String)` — This constructor sets a parent.
- `WorkspaceDockableWindow(Workspace, String, String, String)` — This constructor sets a parent.
- `WorkspaceDockableWindow(Workspace, WorkspaceDockableWindow)` — This a copy constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AllowDock` | Accesses the docking setting. |
| `AutoHide` | Accesses whether to use the auto-hide feature. |
| `ClassName` | Accesses the GUID of the class that is stored in the registry to identify this dockable window. |
| `DefaultGroup` | Accesses the ToolPalette group to display if this is a ToolPalette window. |
| `Display` | Toggles the display to Yes, No or Ignore. |
| `DockColumn` | Locates the column when docked with several other dockable windows. |
| `DockFloat` | Accesses whether the dockable window is floating or docked. |
| `DockHeight` | Accesses the height of the window when docked. |
| `DockRow` | Locates the row when docked with several other dockable windows. |
| `DockWidth` | Accesses the width of the window when docked. |
| `Height` | Accesses the height of the window when floating. |
| `Name` | Accesses the name of dockable window. |
| `Orientation` | Assesses whether the dockable window is docked at the top, bottom, left or right. |
| `Parent` | Accesses the Parent element in the CUI file. |
| `TransparencyAmount` | Accesses the the amount of transparency. |
| `UseTransparency` | Assesses whether to use the transparency feature. |
| `Width` | Accesses the width of the window when floating. |
| `XCoordinate` | Accesses the X location on screen when dockable window is floating. |
| `YCoordinate` | Accesses theY location on screen when dockable window is floating. |

---

### `WorkspaceDockableWindowCollection`
> This class provides a collection for dockable window settings within a workspace.

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(WorkspaceDockableWindow)` | Adds an item to the collection. |
| `Contains(WorkspaceDockableWindow)` | Determines if an item is contained in the collection. |
| `CopyTo(WorkspaceDockableWindow[], Int32)` | Copies the entire collection to another zero-based array. |
| `FindDockableWindow(String)` | Finds a WorkspaceDockableWindow by name. |
| `IndexOf(WorkspaceDockableWindow)` | Finds the index of an item in the collection. |
| `IndexOfClassName(String)` | Locates the index of the workspace with a given class name. |
| `Insert(Int32, WorkspaceDockableWindow)` | Inserts an item at a specified index. |
| `Remove(Int32)` | Removes an item from the collection. |
| `Remove(WorkspaceDockableWindow)` | Removes an item from the collection. |

---

### `WorkspacePopMenu`
> This class encapsulates PopMenu settings within a workspace.

**Constructors:**

- `WorkspacePopMenu(Workspace, PopMenu)` — This constructor sets a parent.
- `WorkspacePopMenu(Workspace, WorkspacePopMenu)` — This is a copy constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Parent` | Accesses the Parent element in the CUI file. |

---

### `WorkspacePopMenuCollection`
> This class provides a collection for PopMenu settings within a workspace.

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(WorkspacePopMenu)` | Adds an item to the collection. |
| `Contains(WorkspacePopMenu)` | Determines if an item is contained in the collection. |
| `CopyTo(WorkspacePopMenu[], Int32)` | Copies the entire collection to another zero-based array. |
| `FindWorkspacePopMenu(String, String)` | Given a PopMenu element ID and MenuGroup, finds the corresponding WorkspacePopMenu. |
| `IndexOf(WorkspacePopMenu)` | Find the index of an item in the collection. |
| `Insert(Int32, WorkspacePopMenu)` | Inserts an item at a specified index. |
| `Remove(Int32)` | Removes an item from the collection. |
| `Remove(WorkspacePopMenu)` | Removes an item from the collection. |

---

### `WorkspaceQuickAccessToolbar`
> QATToolbar settings within a workspace.

**Constructors:**

- `WorkspaceQuickAccessToolbar(Workspace, QuickAccessToolbar)` — Constructor.
- `WorkspaceQuickAccessToolbar(Workspace, WorkspaceQuickAccessToolbar)` — Copy Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `MenuGroup` | Menu Group that pop menu resides in. |
| `Parent` | The Workspace that contains the Workspace Toolbar. |
| `ToolbarId` | UID of the toolbar id. |

---

### `WorkspaceRibbonPanelCollection`
> .

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(WSRibbonPanelSourceReference)` | Adds a WSRibbonPanelSourceReference to the collection. |
| `Contains(WSRibbonPanelSourceReference)` | Determines if a WSRibbonPanelSourceReference is contained in the collection. |
| `CopyTo(WSRibbonPanelSourceReference[], Int32)` | Copies the entire collection to a zero-based array of WSRibbonPanelSourceReference. |
| `IndexOf(WSRibbonPanelSourceReference)` | Finds the index of a WSRibbonPanelSourceReference in the collection. |
| `Insert(Int32, WSRibbonPanelSourceReference)` | Inserts a WSRibbonPanelSourceReference into the collection at a specified index. |
| `Remove(Int32)` | Removes a WSRibbonPanelSourceReference from the collection. |
| `Remove(WSRibbonPanelSourceReference)` | Removes a WSRibbonPanelSourceReference from the collection. |

---

### `WorkspaceRibbonTabCollection`
> Collection of WorkspaceRibbonTab.

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(WSRibbonTabSourceReference)` | Add an item to the collection. |
| `Contains(WSRibbonTabSourceReference)` | Determines if an item is contained in the collection. |
| `CopyTo(WSRibbonTabSourceReference[], Int32)` | Copies the entire collection to another zero based array. |
| `IndexOf(WSRibbonTabSourceReference)` | Finds the index of an item in the collection. |
| `Insert(Int32, WSRibbonTabSourceReference)` | Inserts an item at a specified index. |
| `Remove(Int32)` | Removes an item from the collection. |
| `Remove(WSRibbonTabSourceReference)` | Removes an item from the collection. |

---

### `WorkspaceToolbar`
> This class contains settings for a toolbar within a workspace.

**Constructors:**

- `WorkspaceToolbar(Workspace, Toolbar)` — This constructor sets a parent.
- `WorkspaceToolbar(Workspace, WorkspaceToolbar)` — This is a copy constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Display` | Accesses the Display property value. |
| `DockColumn` | Accesses the DockColumn. |
| `DockRow` | Accesses the DockRow property value. |
| `MenuGroup` | Accesses the MenuGroup in which the PopMenu resides. |
| `Parent` | Accesses the Parent element in the CUI file. |
| `Rows` | Accesses the Rows property value. |
| `ToolbarId` | Returns the ToolbarId property value. |
| `ToolbarOrient` | Accesses the ToolbarOrient property value. |
| `XCoordinate` | Accesses the XCoordinate property value. |
| `YCoordinate` | Accesses the YCoordinate property value. |

---

### `WorkspaceToolbarCollection`
> This class provides a collection for WorkspaceToolbar objects.

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(WorkspaceToolbar)` | Adds an item to the collection. |
| `Contains(WorkspaceToolbar)` | Determines if an item is contained in the collection. |
| `CopyTo(WorkspaceToolbar[], Int32)` | Copies the entire collection to another zero-based array. |
| `FindWorkspaceToolbar(String, String)` | Finds a workspace toolbar given its element ID and menu group. |
| `IndexOf(WorkspaceToolbar)` | Find the index of an item in the collection. |
| `Insert(Int32, WorkspaceToolbar)` | Inserts an item at a specified index. |
| `Remove(Int32)` | Removes an item from the collection. |
| `Remove(WorkspaceToolbar)` | Removes an item from the collection. |

---

### `WSRibbonPanelSourceReference`
> This class stores the panel settings within a workspace.

**Constructors:**

- `WSRibbonPanelSourceReference(WSRibbonTabSourceReference)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `FloatingGroup` | Accesses a grouping index for the panel. |
| `FloatingOrder` | Accesses the order in the floating group for the panel. |
| `FloatingOrientation` | Accesses the orientation to be used when the panel is floating. |
| `Orientation` | Accesses the floating property of the ribbon panel. |
| `PanelId` | Accesses the unique indentification string corresponding to the RibbonPanelSource. |
| `Show` | Accesses the bool Show setting of the panel. |
| `XCoordinate` | Accesses the X location on screen when the panel is floating. |
| `YCoordinate` | Accesses the Y location on screen when the panel is floating. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(WSRibbonPanelSourceReference)` | Copies to this item the WSRibbonPanelSourceReference data from an item source. |
| `Create(RibbonPanelSourceReference)` | Creates a WSRibbonPanelSourceReference object from a RibbonPanelSourceReference object. |

---

### `WSRibbonRoot`
> Contains the Ribbon settings and the collection of WSRibbonTabSourceReference objects in the workspace.

**Properties:**

| Property | Description |
|----------|-------------|
| `AutoHideMode` | Accesses the AutoHide property of the ribbon. |
| `LockMode` | Accesses the LockMode property of the ribbon. |
| `ShowPanelTitleInHorizontalOrientation` | Accesses the flag to control the visibility of panel title text within a bar's horizontal orienta... |
| `ShowPanelTitleInVerticalOrientation` | Accesses the flag to control the visibility of panel title text within a bar's vertical orientation. |
| `WorkspaceTabs` | Accesses the collection of WSRibbonTabSourceReference objects. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Clone` | Creates a copy of the item and returns it. |
| `CopyFrom(WSRibbonRoot)` | Copies to this item the WSRibbonRoot data from a WSRibbonRoot source. |
| `FindTabReference(String, String)` | Returns the WSRibbonTabSourceReference in a specified menu group identified by the string id, or ... |

---

### `WSRibbonTabSourceReference`
> .

**Constructors:**

- `WSRibbonTabSourceReference(WSRibbonRoot)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsActive` | Accesses the IsActive property of this item. |
| `MenuGroup` | Accesses the name of the menu group in which this item resides. |
| `Panels` | Accesses the collection of WSRibbonPanelSourceReference contained in this item. |
| `Show` | Accesses the show/hide setting of the tab. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(WSRibbonTabSourceReference)` | Copies to this item the WSRibbonTabSourceReference data from a WSRibbonTabSourceReference source. |
| `Create(RibbonTabSource)` | Creates a WSRibbonTabSourceReference object from a RibbonTabSource. |
| `Find(String)` | Returns the WSRibbonPanelSourceReference specified by the string panelId, or null if there is no ... |

---

### `WSToolbarChangedEventArgs`
> This class encapsulates arguments passed to the event that fires when settings are changed for a workspace toolbar.

**Constructors:**

- `WSToolbarChangedEventArgs(WorkspaceToolbar)` — This is a basic constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `WorkspaceToolbarChanged` | Returns the WorkspaceToolbarChanged property value. |

---

### `YesNoIgnoreToggle`
> This enum provides yes/no/ignore values.

---

