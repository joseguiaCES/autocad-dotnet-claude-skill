# ApplicationServices

> Namespace: `Autodesk.AutoCAD.ApplicationServices`  
> AutoCAD 2025 (net8.0)

## Large Classes (separate files)

- **[`InplaceTextEditor`](ApplicationServices.InplaceTextEditor.md)** (57 members) — This .NET class wraps the ObjectARX AcEdInplaceTextEditor...

---

### `Application`
> The Application object is the root object of the AutoCAD .NET API.

**Properties:**

| Property | Description |
|----------|-------------|
| `AcadApplication` | Accesses the AcadApplication. |
| `DocumentWindowCollection` | Accesses the collection of DocumentWindow objects. |
| `InfoCenter` | Accesses the InfoCenter property. |
| `MenuBar` | Accesses the menu bar. |
| `MenuGroups` | Returns the menu groups. |
| `NonInPlaceMainWindow` | Accesses the 'real' AutoCAD main window even when it is running as an in-place server. |
| `Preferences` | Accesses the preferences. |
| `StatusBar` | Accesses the status bar. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddDefaultContextMenuExtension(ContextMenuExtension)` | Adds a default mode context (shortcut) menu. |
| `AddObjectContextMenuExtension(RXClass, ContextMenuExtension)` | Adds a context (shortcut) menu for a given class. |
| `CommitModalWindow(Boolean)` | Dismisses the modal HTML dialog. |
| `InvokeContextHelp(IntPtr, Int32, String)` | Calls context help with a set prefix. |
| `InvokeContextHelp(IntPtr, Int32)` | Calls the context help with a null helpPrefix. |
| `InvokeHelp(String, String)` | Calls the help document with a specific topic. |
| `InvokeHelpForExternal(String)` | This .NET method wraps the ObjectARX acedHelpForExternal function. |
| `LoadMainMenu(String)` | Changes the currently loaded main menu. |
| `LoadPartialMenu(String)` | Adds (loads) a partial menu to the current main menu. |
| `ReloadAllMenus` | Updates the User Interface in AutoCAD to reflect any changes made to the currently loaded menus. |
| `RemoveDefaultContextMenuExtension(ContextMenuExtension)` | Removes a mode context (shortcut) menu for a given class. |
| `RemoveObjectContextMenuExtension(RXClass, ContextMenuExtension)` | Removes a mode context (shortcut) menu for a given class. |
| `SetCurrentWorkspace(String)` | Sets the current workspace. |
| `ShowModalWindow(Uri)` | Launches a modal dialog with the specified URI. |
| `ShowModalWindow(IntPtr, Uri)` | Launches a modal dialog with the specified URI. |
| `ShowModalWindow(IntPtr, Uri, Boolean)` | Launches a modal dialog with the specified URI. The window hosts a browser window which displays ... |
| `ShowModelessWindow(Uri)` | Launches a modeless dialog with the specified URI. |
| `ShowModelessWindow(IntPtr, Uri)` | Launches a modeless dialog with the specified URI. |
| `ShowModelessWindow(IntPtr, Uri, Boolean)` | Launches a modeless dialog with the specified URI. The window hosts a browser window which displa... |
| `ToSystemDrawingPoint(Point)` | This is ToSystemDrawingPoint, a member of class Application. |
| `ToSystemDrawingSize(Size)` | This is ToSystemDrawingSize, a member of class Application. |
| `UnloadPartialMenu(String)` | Removes (unloads) a partial menu from the current main menu. |

---

### `BeginCloseAllEventArgs`
> This is class Autodesk.AutoCAD.ApplicationServices.BeginCloseAllEventArgs.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsVetoed` | This is IsVetoed, a member of class BeginCloseAllEventArgs. |

---

### `BeginExtractionEventArgs`
> This class provides data for the BeginExtraction event of the Application.Core class.

**Constructors:**

- `BeginExtractionEventArgs(BeginExtractionEventArgs*)` — Constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `QueueForExtraction(ObjectId, String)` | Queues an object for property extraction. The properties extracted are subject to change. Note: F... |

---

### `BeginExtractionEventHandler`
> A delegate implemented by observers that are interested in when the DwgExtractor begins.

---

### `BeginQuitEventArgs`
> This is class Autodesk.AutoCAD.ApplicationServices.BeginQuitEventArgs.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsVetoed` | This is IsVetoed, a member of class BeginQuitEventArgs. |

---

### `CommandEventArgs`
> This class provides data for various events of a Document.

**Constructors:**

- `CommandEventArgs()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `GlobalCommandName` | Accesses the name of the command that raised this event. |

---

### `ConfigurationSectionNameAttribute`
> This class defines an attribute that is used to define and retrieve a configuration section name.

**Constructors:**

- `ConfigurationSectionNameAttribute(String)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Name` | Accesses the name property value. |

---

### `DatabaseExtension`
> This is an extension class for Database.

---

### `Document`
> This class wraps the AcApDocument ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `CommandInProgress` | Accesses the command name string. |
| `Database` | Wraps the AcApDocument.database() ObjectARX function, which returns the database object (Database... |
| `Editor` | Accesses the Editor associated with this document. |
| `FormatForSave` | The DocumentSaveFormat for the document. |
| `GraphicsManager` | Accesses the graphics manager. |
| `IsActive` | Assesses if the document is active or not. |
| `IsNamedDrawing` | Returns true if the drawing for this document is a named file on the disk (as opposed to a new dr... |
| `IsReadOnly` | Accesses if the document is read-only or not. |
| `Name` | Accesses the name of the document. |
| `TransactionManager` | Accesses the TransactionManager object for this Document. |
| `UserData` | Accesses the user data. |
| `Window` | Accesses the window. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Create(IntPtr)` | Creates a new managed object from an unmanaged pointer. |
| `DowngradeDocOpen(Boolean)` | Converts the document status from writeable to read only. If bPromptForSave is true and the drawi... |
| `GetLispSymbol(String)` | This is GetLispSymbol, a member of class Document. |
| `LockDocument` | Locks the document. |
| `LockDocument(DocumentLockMode, String, String, Boolean)` | Locks the document using a specific mode. |
| `LockMode(Boolean)` | This function provides a way for an application to determine if it could have permission to set a... |
| `LockMode` | This function provides a way for an application to determine if it could have permission to set a... |
| `SendStringToExecute(String, Boolean, Boolean, Boolean)` | Executes a particular string. |
| `SetLispSymbol(String, Object)` | This is SetLispSymbol, a member of class Document. |
| `UpgradeDocOpen` | Converts the document status from read only to write, if possible. |

**Events:**

| Event | Description |
|-------|-------------|
| `BeginDocumentClose` | Wraps the AcEditorReactor2.beginDocClose() ObjectARX function. |
| `CloseAborted` | Wraps the AcEditorReactor2.docCloseAborted() ObjectARX function. |
| `CloseWillStart` | Wraps the AcEditorReactor2.docCloseWillStart() ObjectARX function. |
| `CommandCancelled` | Wraps the AcEditorReactor.commandcanceled() ObjectARX function. |
| `CommandEnded` | Wraps the AcEditorReactor.commandEnded() ObjectARX function. |
| `CommandFailed` | Wraps the AcEditorReactor.commandFailed() ObjectARX function. |
| `CommandWillStart` | Wraps the AcEditorReactor.commandWillStart() ObjectARX function. |
| `ImpliedSelectionChanged` | Wraps the AcEditorReactor2.pickfirstModified() ObjectARX function. |
| `LayoutSwitched` | This event is fired when the layout is switching. |
| `LayoutSwitching` | This event is fired when the layout is switched. |
| `LispCancelled` | Wraps the AcEditorReactor.lispcanceled() ObjectARX function. |
| `LispEnded` | Wraps the AcEditorReactor::lispEnded() ObjectARX function. |
| `LispWillStart` | Wraps the AcEditorReactor.lispWillStart() ObjectARX function. |
| `ModelessOperationEnded` | Wraps the AcEditorReactor.modelessOperationEnded() ObjectARX function. |
| `ModelessOperationWillStart` | Wraps the AcEditorReactor.modelessOperationWillStart() ObjectARX function. |
| `UnknownCommand` | Wraps the AcEditorReactor.unknownCommand() ObjectARX function. This event allows applications to ... |
| `ViewChanged` | This is ViewChanged, a member of class Document. |

---

### `DocumentActivationChangedEventArgs`
> This class provides data for the DocumentActivationChanged event of the DocumentCollection class.

**Properties:**

| Property | Description |
|----------|-------------|
| `NewValue` | Assesses if the document is activated. |

---

### `DocumentBeginCloseEventArgs`
> This class provides data for the BeginDocumentClose event of a Document.

**Methods:**

| Method | Description |
|--------|-------------|
| `Veto` | Vetoes the close process. |

---

### `DocumentClosedEventArgs`
> This is class Autodesk.AutoCAD.ApplicationServices.DocumentClosedEventArgs.

**Properties:**

| Property | Description |
|----------|-------------|
| `RecentDocument` | This is RecentDocument, a member of class DocumentClosedEventArgs. |

---

### `DocumentCollection`
> This .NET class wraps the AcApDocManager ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | Accesses the number of documents. |
| `CurrentDocument` | This is CurrentDocument, a member of class DocumentCollection. |
| `DefaultFormatForSave` | Gets or sets the default DocumentSaveFormat for AutoCAD. |
| `DocumentActivationEnabled` | Accesses the status of document activation. |
| `IsApplicationContext` | Assesses if a function is executing in the application context. |
| `MdiActiveDocument` | Accesses the MDI active document. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AppContextNewDocument(String)` | This function allows synchronous access to the NEW drawing operation. |
| `AppContextOpenDocument(String)` | This function allows synchronous access to the OPEN drawing operation. |
| `AppContextRecoverDocument(String)` | This is AppContextRecoverDocument, a member of class DocumentCollection. |
| `CopyTo(Document[], Int32)` | Copies the DocumentCollection to a one-dimensional array. |
| `ExecuteInApplicationContext(ExecuteInApplicationContextCallback, Object)` | Allows a void function to be called from the application context. |
| `GetDocument(Database)` | Returns the Document. |
| `GetEnumerator` | Returns an enumerator object for this collection. |
| `GetPendingDocumentForSwitch` | This is GetPendingDocumentForSwitch, a member of class DocumentCollection. |

**Events:**

| Event | Description |
|-------|-------------|
| `DocumentActivated` | Wraps the AcApDocManagerReactor.documentActivated() ObjectARX function. |
| `DocumentActivationChanged` | Wraps the AcApDocManagerReactor.documentActivationChanged() ObjectARX function. |
| `DocumentBecameCurrent` | Wraps the AcApDocManagerReactor.documentBecameCurrent() ObjectARX function. |
| `DocumentCreated` | Wraps the AcApDocManagerReactor.documentCreated() ObjectARX function. |
| `DocumentCreateStarted` | Wraps the AcApDocManagerReactor.documentCreateStarted() ObjectARX function. |
| `DocumentCreationCanceled` | Wraps the AcApDocManagerReactor.documentCreationCanceled() ObjectARX function. |
| `DocumentDestroyed` | Wraps the AcApDocManagerReactor.documentDestroyed() ObjectARX function. |
| `DocumentLockModeChanged` | Wraps the AcApDocManagerReactor.documentLockModeChanged() ObjectARX function. |
| `DocumentLockModeChangeVetoed` | Wraps the AcApDocManagerReactor.documentLockModeChangeVetoed() ObjectARX function. |
| `DocumentLockModeWillChange` | Wraps the AcApDocManagerReactor.documentLockModeWillChange() ObjectARX function. |
| `DocumentToBeActivated` | Wraps the AcApDocManagerReactor.documentToBeActivated() ObjectARX function. |
| `DocumentToBeDeactivated` | Wraps the AcApDocManagerReactor.documentToBeDeactivated() ObjectARX function. |
| `DocumentToBeDestroyed` | Wraps the AcApDocManagerReactor.documentToBeDestroyed() ObjectARX function. This notification is ... |

---

### `DocumentCollectionEventArgs`
> This class provides data for various events of the DocumentCollection class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Document` | Wraps the AcApDocManager.document() function. |

---

### `DocumentCollectionExtension`
> .

---

### `DocumentDestroyedEventArgs`
> This class provides data for the DocumentDestroyed event of the DocumentCollection class.

**Properties:**

| Property | Description |
|----------|-------------|
| `FileName` | Accesses the name of the document that was destroyed. |

---

### `DocumentExtension`
> .

**Methods:**

| Method | Description |
|--------|-------------|
| `FromAcadDocument(Object)` | Converts an object into a Document. |

---

### `DocumentLock`
> This class represents a locked document.

---

### `DocumentLockMode`
> This .NET enumeration wraps the AcAp::DocLockMode ObjectARX enum.

---

### `DocumentLockModeChangedEventArgs`
> This class provides data for the DocumentLockModeChanged event of the DocumentCollection class.

**Properties:**

| Property | Description |
|----------|-------------|
| `CurrentMode` | Accesses the current lock mode of the document. |
| `Document` | Wraps the AcApDocManager::document() ObjectARX function, which returns the document that the inpu... |
| `GlobalCommandName` | Accesses the name of the command that is requesting the change. |
| `MyCurrentMode` | Accesses the current locks that this fiber has on the document. |
| `MyPreviousMode` | Accesses the previous locks of this fiber. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Veto` | This function can be called during a DocumentLockModeChanged callback if it is a callback for a l... |

---

### `DocumentLockModeChangeVetoedEventArgs`
> This class provides data for the DocumentLockModeChangeVetoed event of the DocumentCollection class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Document` | Wraps the AcApDocManager::document() ObjectARX function, which returns the document that the inpu... |
| `GlobalCommandName` | Accesses the name of the command that was requesting the change. |

---

### `DocumentLockModeWillChangeEventArgs`
> This class provides data for the DocumentLockModeWillChange event of the DocumentCollection class.

**Properties:**

| Property | Description |
|----------|-------------|
| `CurrentMode` | Accesses the current lock mode of the document. |
| `Document` | Wraps the AcApDocManager::document() ObjectARX function, which returns the document that the inpu... |
| `GlobalCommandName` | Accesses the name of the command that is requesting the change. |
| `MyCurrentMode` | Accesses the current locks that this fiber has on the document. |
| `MyNewMode` | Accesses the new lock mode being requested. |

---

### `DocumentPinStateChangedEventArgs`
> This is class Autodesk.AutoCAD.ApplicationServices.DocumentPinStateChangedEventArgs.

**Properties:**

| Property | Description |
|----------|-------------|
| `RecentDocument` | This is RecentDocument, a member of class DocumentPinStateChangedEventArgs. |

---

### `DocumentSaveFormat`
> Save formats possible for documents.

---

### `DocumentWindowActivatedEventArgs`
> Used in DocumentWindowActivated event as event args.

**Properties:**

| Property | Description |
|----------|-------------|
| `DocumentWindow` | Identify of the document window that was just activated. |

---

### `DocumentWindowCollection`
> Wrapper (wraps AcApDocWindowManager).

**Properties:**

| Property | Description |
|----------|-------------|
| `ActiveDocumentWindow` | Gets which document window is currently activated. |
| `Count` | Gets the count of all the document windows. |
| `IsSynchronized` | This is IsSynchronized, a member of class DocumentWindowCollection. |
| `SyncRoot` | This is SyncRoot, a member of class DocumentWindowCollection. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddDocumentWindow(String, Uri)` | Add a web page as a document window to the document window collection. |
| `AddDocumentWindow(DocumentWindow)` | Add the document to the document window collection. |
| `ArrangeIcons` | Arrange icons for MDI child windows. |
| `Cascade` | Cascade for MDI child windows. |
| `CopyTo(Array, Int32)` | This is CopyTo, a member of class DocumentWindowCollection. |
| `Dispose` | This is Dispose, a member of class DocumentWindowCollection. |
| `FindDocumentWindowByHandle(IntPtr)` | Searches all document windows for a window with the specified handle. |
| `GetEnumerator` | Get the enumerator used to iterate document windows inside document window collection. |
| `MoveDocumentWindow(DocumentWindow, Int32)` | Changes the order of a document window. |
| `TileHorizontally` | Tile horizontally for MDI child windows. |
| `TileVertically` | Tile vertically for MDI child windows. |

**Events:**

| Event | Description |
|-------|-------------|
| `DocumentWindowActivated` | Event triggered when a document window is activated. |
| `DocumentWindowDocked` | Fired when a document window is docked from a floating state back to the MDI child frame. |
| `DocumentWindowFloated` | Fired when a document window is dragged out from the MDI child frame into a floating window. |
| `DocumentWindowToBeDocked` | Fired when a document window is about to be docked from a floating state back to the MDI child fr... |

---

### `DocumentWindowDockedEventArgs`
> This class provides data for the DocumentWindowDocked event of the DocumentWindowCollection class.

---

### `DocumentWindowDockedEventHandler`
> A delegate implemented by observers that are interested in document window docked events.

---

### `DocumentWindowFloatedEventArgs`
> This class provides data for the DocumentWindowFloated event of the DocumentWindowCollection class.

---

### `DocumentWindowFloatedEventHandler`
> A delegate implemented by observers that are interested in document window floated events.

---

### `DocumentWindowFloatedOrDockedEventArgs`
> This is the base class for the DocumentWindowDockedEventArgs,DocumentWindowFloatedEventArgs, and DocumentWindowToBeDockedEventArgs classes.

**Properties:**

| Property | Description |
|----------|-------------|
| `DocumentWindow` | Identify of the document window that was docked or floated. |

---

### `DocumentWindowToBeDockedEventArgs`
> This class provides data for the DocumentWindowToBeDocked event of the DocumentWindowCollection class.

---

### `DocumentWindowToBeDockedEventHandler`
> A delegate implemented by observers that are interested in document window to be docked events.

---

### `EndExtractionEventArgs`
> This class provides data for the EndExtraction event of the Application.Core class.

**Constructors:**

- `EndExtractionEventArgs(EndExtractionEventArgs*)` — Constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `AddProperty(ObjectId, String, String, Object, String, Boolean)` | Adds a property to the property database. |

---

### `EndExtractionEventHandler`
> A delegate implemented by observers that are interested in when the DwgExtractor ends.

---

### `IConfigurationSection`
> This interface can be implemented to create, store, and manage application configuration data in whatever format the application requires.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsReadOnly` | Assesses whether the object is read-only. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Close` | This method should be implemented to close the configuration section. |
| `Contains(String)` | Returns a value indicating whether the collection contains an object that matches name. |
| `ContainsSubsection(String)` | This method should be implemented to verify whether the configuration section contains a subsecti... |
| `CreateSubsection(String)` | Creates a configuration subsection named name. |
| `Delete(String)` | This method should be implemented to delete the value named name in the configuration section. |
| `DeleteSubsection(String)` | This method should be implemented to delete the configuration subsection named name. |
| `OpenSubsection(String)` | This method should be implemented to open the configuration subsection named name. |
| `ReadProperty(String, Object)` | This method should be implemented to return the value of a property named name. |
| `WriteProperty(String, Object)` | This method should be implemented to assign the value value to the property named name. |

---

### `InplaceTextEditorSettings`
> This wraps the ObjectARX AcEdInplaceTextEditorSettings class.

**Constructors:**

- `InplaceTextEditorSettings()` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `DefinedHeight` | This wraps the ObjectARX AcEdInplaceTextEditorSettings::definedHeight() and AcEdInplaceTextEditor... |
| `Flags` | This wraps the ObjectARX AcEdInplaceTextEditorSettings::editFlags() and AcEdInplaceTextEditorSett... |
| `SimpleMText` | This wraps the ObjectARX AcEdInplaceTextEditorSettings::simpleMText() and AcEdInplaceTextEditorSe... |
| `TabSupported` | This wraps the ObjectARX AcEdInplaceTextEditorSettings::tabSupported() and AcEdInplaceTextEditorS... |
| `Type` | This wraps the ObjectARX AcEdInplaceTextEditorSettings::sourceEntityType() and AcEdInplaceTextEdi... |

---

### `LayoutSwitchedEventArgs`
> This is class Autodesk.AutoCAD.ApplicationServices.LayoutSwitchedEventArgs.

**Properties:**

| Property | Description |
|----------|-------------|
| `NewLayout` | This is NewLayout, a member of class LayoutSwitchedEventArgs. |

---

### `LayoutSwitchingEventArgs`
> This is class Autodesk.AutoCAD.ApplicationServices.LayoutSwitchingEventArgs.

**Properties:**

| Property | Description |
|----------|-------------|
| `NewLayout` | This is NewLayout, a member of class LayoutSwitchingEventArgs. |
| `OldLayout` | This is OldLayout, a member of class LayoutSwitchingEventArgs. |

---

### `LispWillStartEventArgs`
> Provides data for the LispWillStart event of the Document.

**Properties:**

| Property | Description |
|----------|-------------|
| `FirstLine` | Accesses the first line of the lisp routine about to execute. |

---

### `LongTransactionManager`
> This wraps the ObjectARX AcApLongTransactionManager class.

**Methods:**

| Method | Description |
|--------|-------------|
| `AbortLongTransaction(ObjectId, Boolean)` | This .NET method wraps the ObjectARX AcApLongTransactionManager::abortLongTransaction() method. |
| `AddClassFilter(RXClass)` | This .NET method wraps the ObjectARX wraps the AcApLongTransactionManager::addClassFilter() method. |
| `CheckIn(ObjectId, IdMapping, Boolean)` | This .NET method wraps the ObjectARX AcApLongTransactionManager::checkIn() method. |
| `CheckOut(ObjectIdCollection, ObjectId, IdMapping, ObjectId)` | This .NET method wraps the ObjectARX AcApLongTransactionManager::checkOut() method. |
| `CurrentLongTransactionFor(Document)` | This .NET method wraps the ObjectARX AcApLongTransactionManager::currentLongTransactionFor() method. |
| `IsFiltered(RXClass)` | This wraps the ObjectARX AcApLongTransactionManager.isFiltered() method. |

**Events:**

| Event | Description |
|-------|-------------|
| `Aborted` | Event handler for aborted events. |
| `CheckedIn` | Event handler for checked in events. |
| `CheckedOut` | Event handler for checked out events. |
| `CheckingIn` | Event handler for checking in events. |
| `CheckingOut` | Event handler for checking out events. |

---

### `ModelessOperationEventArgs`
> Provides data for the ModelessOperationEnded and ModelessOperationWillStart events.

**Properties:**

| Property | Description |
|----------|-------------|
| `Context` | Accesses the current context of the operation. |

---

### `RecentDocument`
> Class represents a recently opened document or drawing.

**Properties:**

| Property | Description |
|----------|-------------|
| `CurrentlyOpenBy` | Returns true if the document is currently open in the application. |
| `IsClosed` | Returns true if the document is currently closed in the application. |
| `IsPinned` | Returns true if the document is pinned on the Start page or Application menu. |
| `LastSavedBy` | Returns the Last Saved By value assigned to the document. |
| `Path` | Returns the path to the file associated with the document. |
| `Preview` | Returns the bitmap of the preview associated with the document. |
| `Version` | Returns the version of the document. |

**Methods:**

| Method | Description |
|--------|-------------|
| `FromPath(String)` | Searches the specified path for a recent document file. |

---

### `RecentDocumentCollection`
> This is class Autodesk.AutoCAD.ApplicationServices.RecentDocumentCollection.

**Properties:**

| Property | Description |
|----------|-------------|
| `Instance` | This is Instance, a member of class RecentDocumentCollection. |
| `UsePinnedItems` | This is UsePinnedItems, a member of class RecentDocumentCollection. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Dispose` | This is Dispose, a member of class RecentDocumentCollection. |
| `Remove(String)` | This is Remove, a member of class RecentDocumentCollection. |

**Events:**

| Event | Description |
|-------|-------------|
| `DocumentClosed` | This is DocumentClosed, a member of class RecentDocumentCollection. |
| `DocumentPinStateChanged` | This is DocumentPinStateChanged, a member of class RecentDocumentCollection. |

---

### `SystemVariableChangedEventArgs`
> Contains parameters related to system variable events.

**Properties:**

| Property | Description |
|----------|-------------|
| `Changed` | Assesses if the system variable has been changed successfully. |
| `Name` | Accesses the system variable name being changed. |

---

### `SystemVariableChangingEventArgs`
> Contains parameters related to system variable events.

**Properties:**

| Property | Description |
|----------|-------------|
| `Name` | Accesses the system variable name being changed. |

---

### `TabbedDialogEventArgs`
> This class contains parameters and operations related to tabbed dialog related events.

**Methods:**

| Method | Description |
|--------|-------------|
| `AddTab(String, TabbedDialogExtension)` | Add user defined page to the tabbed dialog firing this event. |

---

### `TabbedDialogExtension`
> This class contains information necessary to extend a tabbed dialog.

**Properties:**

| Property | Description |
|----------|-------------|
| `Control` | Accesses the control that fills the client area of the tab. |
| `OnApply` | Accesses the event handler that is called when the user clicks the Apply button in the main dialo... |
| `OnCancel` | Accesses the event handler that is called when the main dialog is canceled. |
| `OnHelp` | Accesses the event handler that is called when the user clicks the Help button in the main dialog. |
| `OnOk` | Accesses the event handler that is called when the user clicks the OK button in the main dialog t... |

---

### `UnknownCommandEventArgs`
> Provides data for the UnknownCommand event of the Document.

**Properties:**

| Property | Description |
|----------|-------------|
| `GlobalCommandName` | Accesses the name of the command that raised this event. |

---

### `UserConfigurationManager`
> This class manages global, user profile, and dialog sections of the Windows registry for AutoCAD host applications.

**Methods:**

| Method | Description |
|--------|-------------|
| `OpenCurrentProfile` | This method attempts to open the registry section corresponding the current user profile. |
| `OpenDialogSection(Object)` | This method attempts to open the registry section corresponding the input dialog name in the curr... |
| `OpenGlobalSection` | This method opens the product's root key in the HKEY_CURRENT_USER section of the registry. |

**Events:**

| Event | Description |
|-------|-------------|
| `CurrentProfileChanged` | This event is fired when the current profile has changed. |
| `CurrentProfileChanging` | This event is fired when the current profile is changing. |
| `CurrentProfileReset` | This event is fired when the current profile has been reset. |
| `CurrentProfileResetting` | This event is fired when the current profile is resetting. |
| `CurrentProfileSaved` | This event is fired when the current profile has saved. |
| `CurrentProfileSaving` | This event is fired when the current profile is saving. |
| `ProfileReset` | This event is fired when the profile has been reset. |
| `ProfileResetting` | This event is fired when the profile is resetting. |
| `ProfileSaved` | This event is fired when the profile has saved. |
| `ProfileSaving` | This event is fired while the profile is saving. |

---

### `WhoHasInfo`
> This value class containing information returned from Application.GetWhoHasInfo().

**Properties:**

| Property | Description |
|----------|-------------|
| `ComputerName` | Accesses the computer name of the system being used to edit the drawing if the file is opened for... |
| `IsFileLocked` | Assesses if the file is currently locked for editing by this or another AutoCAD session. |
| `OpenTime` | Accesses a string detailing the date and time the drawing file was opened if the file is opened f... |
| `UserName` | Accesses the user name (login name) of the user editing the drawing if the file is opened for edi... |

---

### `XrefFileLock`
> This .NET class is a wrapper for the ObjectARX AcEdXrefFileLock class.

**Properties:**

| Property | Description |
|----------|-------------|
| `OutOfSyncBlockIds` | Accesses the internal out of sync BTR Ids that the object may be maintaining. |
| `XloadCtlType` | Accesses the XLOADCTL system variable type/mode of the Xref file referenced by the current BTR Id... |

**Methods:**

| Method | Description |
|--------|-------------|
| `ConsistencyCheck(ObjectId)` | By providing a selected Xref block table record (BTR) ID, this method determines if its Xref file... |
| `ConsistencyCheck` | By providing a selected Xref block table record (BTR) ID, this method determines if its Xref file... |
| `ConsistencyCheckLocal(ObjectId)` | This method is basically the same as the ConsistencyCheck() method, with one exception. |
| `GetXloadCtlType(ObjectId)` | This method returns the XLOADCTL system variable value of the currently locked object. |
| `LockFile(ObjectId)` | The Xref file referenced by the selected BTR Id is exclusively write locked. |
| `ReleaseFile` | Releases, saves, and reloads the xref file with the new (edited) changes. |
| `ReloadFile` | Reloads the corresponding Xref file(s) from the list of Xref BTR Ids (out of sync) to the current... |
| `ReloadFile(Int32)` | Reloads the corresponding Xref file(s) from the list of Xref BTR Ids (out of sync) to the current... |

---

