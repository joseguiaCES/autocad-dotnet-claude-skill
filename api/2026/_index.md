# AutoCAD 2026 .NET API Index

> Auto-generated from Autodesk NuGet packages (net8.0)  
> Generated: 2026-03-28  
> Packages: AutoCAD.NET 25.1.0, .Core 25.1.0, .Model 25.1.0

**Total:** 1724 types, 12951 members across 32 namespaces

## 

| Class | Members | Description |
|-------|---------|-------------|
| `GeomapType` | 0 | GeoMapType enum is used by both LiveMap and GeomapImage which is a snapshot o... |

## AutoCAD

| Class | Members | Description |
|-------|---------|-------------|
| `UniqueString` | 1 | This wraps the AcUniqueString class. |

## AcInfoCenterConn

| Class | Members | Description |
|-------|---------|-------------|
| `AcInfoCenterConn` | 10 | This class is the connector between the AutoCAD and InfoCenter components. |
| `ClicUiHandler` | 4 | This class is the connector between the AutoCAD and ADLM components. |
| `InfoCenterBalloonHelper` | 1 | This class is related to feature related balloon notifications. |
| `InfoCenterManager` | 4 | This class manages the Palette Manager and is the connection between InfoCent... |
| `SignInHandler` | 3 | This is class Autodesk.AutoCAD.AcInfoCenterConn.SignInHandler. |

## ApplicationServices

| Class | Members | Description |
|-------|---------|-------------|
| `Application` | 30 | The Application object is the root object of the AutoCAD .NET API. |
| `BeginCloseAllEventArgs` | 1 | This is class Autodesk.AutoCAD.ApplicationServices.BeginCloseAllEventArgs. |
| `BeginExtractionEventArgs` | 2 | This class provides data for the BeginExtraction event of the Application.Cor... |
| `BeginExtractionEventHandler` | 0 | A delegate implemented by observers that are interested in when the DwgExtrac... |
| `BeginQuitEventArgs` | 1 | This is class Autodesk.AutoCAD.ApplicationServices.BeginQuitEventArgs. |
| `CommandEventArgs` | 2 | This class provides data for various events of a Document. |
| `ConfigurationSectionNameAttribute` | 2 | This class defines an attribute that is used to define and retrieve a configu... |
| `DatabaseExtension` | 0 | This is an extension class for Database. |
| `Document` | 39 | This class wraps the AcApDocument ObjectARX class. |
| `DocumentActivationChangedEventArgs` | 1 | This class provides data for the DocumentActivationChanged event of the Docum... |
| `DocumentBeginCloseEventArgs` | 1 | This class provides data for the BeginDocumentClose event of a Document. |
| `DocumentClosedEventArgs` | 1 | This is class Autodesk.AutoCAD.ApplicationServices.DocumentClosedEventArgs. |
| `DocumentCollection` | 27 | This .NET class wraps the AcApDocManager ObjectARX class. |
| `DocumentCollectionEventArgs` | 1 | This class provides data for various events of the DocumentCollection class. |
| `DocumentCollectionExtension` | 0 | . |
| `DocumentDestroyedEventArgs` | 1 | This class provides data for the DocumentDestroyed event of the DocumentColle... |
| `DocumentExtension` | 1 | . |
| `DocumentLock` | 0 | This class represents a locked document. |
| `DocumentLockMode` | 0 | This .NET enumeration wraps the AcAp::DocLockMode ObjectARX enum. |
| `DocumentLockModeChangedEventArgs` | 6 | This class provides data for the DocumentLockModeChanged event of the Documen... |
| `DocumentLockModeChangeVetoedEventArgs` | 2 | This class provides data for the DocumentLockModeChangeVetoed event of the Do... |
| `DocumentLockModeWillChangeEventArgs` | 5 | This class provides data for the DocumentLockModeWillChange event of the Docu... |
| `DocumentPinStateChangedEventArgs` | 1 | This is class Autodesk.AutoCAD.ApplicationServices.DocumentPinStateChangedEve... |
| `DocumentSaveFormat` | 0 | Save formats possible for documents. |
| `DocumentWindowActivatedEventArgs` | 1 | Used in DocumentWindowActivated event as event args. |
| `DocumentWindowCollection` | 19 | Wrapper (wraps AcApDocWindowManager). |
| `DocumentWindowDockedEventArgs` | 0 | This class provides data for the DocumentWindowDocked event of the DocumentWi... |
| `DocumentWindowDockedEventHandler` | 0 | A delegate implemented by observers that are interested in document window do... |
| `DocumentWindowFloatedEventArgs` | 0 | This class provides data for the DocumentWindowFloated event of the DocumentW... |
| `DocumentWindowFloatedEventHandler` | 0 | A delegate implemented by observers that are interested in document window fl... |
| `DocumentWindowFloatedOrDockedEventArgs` | 1 | This is the base class for the DocumentWindowDockedEventArgs,DocumentWindowFl... |
| `DocumentWindowToBeDockedEventArgs` | 0 | This class provides data for the DocumentWindowToBeDocked event of the Docume... |
| `DocumentWindowToBeDockedEventHandler` | 0 | A delegate implemented by observers that are interested in document window to... |
| `EndExtractionEventArgs` | 2 | This class provides data for the EndExtraction event of the Application.Core ... |
| `EndExtractionEventHandler` | 0 | A delegate implemented by observers that are interested in when the DwgExtrac... |
| `IConfigurationSection` | 10 | This interface can be implemented to create, store, and manage application co... |
| `InplaceTextEditor` | 57 | This .NET class wraps the ObjectARX AcEdInplaceTextEditor class. |
| `InplaceTextEditorSettings` | 6 | This wraps the ObjectARX AcEdInplaceTextEditorSettings class. |
| `LayoutSwitchedEventArgs` | 1 | This is class Autodesk.AutoCAD.ApplicationServices.LayoutSwitchedEventArgs. |
| `LayoutSwitchingEventArgs` | 2 | This is class Autodesk.AutoCAD.ApplicationServices.LayoutSwitchingEventArgs. |
| `LispWillStartEventArgs` | 1 | Provides data for the LispWillStart event of the Document. |
| `LongTransactionManager` | 11 | This wraps the ObjectARX AcApLongTransactionManager class. |
| `ModelessOperationEventArgs` | 1 | Provides data for the ModelessOperationEnded and ModelessOperationWillStart e... |
| `RecentDocument` | 8 | Class represents a recently opened document or drawing. |
| `RecentDocumentCollection` | 6 | This is class Autodesk.AutoCAD.ApplicationServices.RecentDocumentCollection. |
| `SystemVariableChangedEventArgs` | 2 | Contains parameters related to system variable events. |
| `SystemVariableChangingEventArgs` | 1 | Contains parameters related to system variable events. |
| `TabbedDialogEventArgs` | 1 | This class contains parameters and operations related to tabbed dialog relate... |
| `TabbedDialogExtension` | 5 | This class contains information necessary to extend a tabbed dialog. |
| `UnknownCommandEventArgs` | 1 | Provides data for the UnknownCommand event of the Document. |
| `UserConfigurationManager` | 13 | This class manages global, user profile, and dialog sections of the Windows r... |
| `WhoHasInfo` | 4 | This value class containing information returned from Application.GetWhoHasIn... |
| `XrefFileLock` | 10 | This .NET class is a wrapper for the ObjectARX AcEdXrefFileLock class. |

## ApplicationServices.Core

| Class | Members | Description |
|-------|---------|-------------|
| `Application` | 43 | This is class Autodesk.AutoCAD.ApplicationServices.Core.Application. |

## BoundaryRepresentation

| Class | Members | Description |
|-------|---------|-------------|
| `BoundaryLoop` | 6 | This class wraps the AcBrLoop ObjectARX class. |
| `Brep` | 11 | This .NET class wraps the AcBrBrep ObjectARX class. |
| `BrepComplexCollection` | 1 | This class represents a collection of complexes corresponding to the Brep. |
| `BrepComplexEnumerator` | 1 | This class represents an enumeration of complexes corresponding to the Brep. |
| `BrepEdgeCollection` | 1 | This class represents a collection of edges corresponding to the Brep. |
| `BrepEdgeEnumerator` | 1 | This class represents an enumeration of edges corresponding to the Brep. |
| `BrepEntity` | 46 | This .NET class wraps the AcBrEntity ObjectARX class. |
| `BrepFaceCollection` | 1 | This class represents a collection of faces corresponding to the Brep. |
| `BrepFaceEnumerator` | 1 | This class represents an enumeration of faces corresponding to the Brep. |
| `BrepShellCollection` | 1 | This class represents a collection of shells corresponding to the Brep. |
| `BrepShellEnumerator` | 1 | This class represents an enumeration of shells corresponding to the Brep. |
| `BrepVertexCollection` | 1 | This class represents a collection of vertices corresponding to the Brep. |
| `BrepVertexEnumerator` | 1 | This class represents an enumeration of vertices corresponding to the Brep. |
| `Complex` | 3 | This .NET class wraps the AcBrComplex ObjectARX class. |
| `ComplexShellCollection` | 1 | This class represents a collection of shells corresponding to the complex. |
| `ComplexShellEnumerator` | 1 | This class represents an enumeration of shells corresponding to the complex. |
| `Edge` | 10 | This .NET class wraps the AcBrEdge ObjectARX class. |
| `EdgeLoopCollection` | 1 | This class represents a collection of loops corresponding to the edge. |
| `EdgeLoopEnumerator` | 1 | This class represents an enumeration of loops corresponding to the edge. |
| `Element` | 0 | This .NET class wraps the AcBrElement ObjectARX class. |
| `Element2d` | 3 | This .NET class wraps the AcBrElement2d ObjectARX class. |
| `Element2dNodeCollection` | 1 | This class represents a collection of nodes corresponding to an Element2d obj... |
| `Element2dNodeEnumerator` | 1 | This class represents an enumeration of nodes corresponding to an Element2d o... |
| `Element2dShape` | 0 | This enum defines the shapes of the 2D elements. |
| `EnumeratorBase` | 5 | This .NET class wraps the AcBrTraverser ObjectARX class. |
| `ErrorStatus` | 0 | The ErrorStatus enumerated values are used by all BREP functions. |
| `Exception` | 4 | This class provides a container for BREP errors. |
| `Face` | 13 | This .NET class wraps the AcBrFace ObjectARX class. |
| `FaceLoopCollection` | 1 | This class represents a collection of loops corresponding to the face. |
| `FaceLoopEnumerator` | 1 | This class represents an enumeration of loops corresponding to the face. |
| `Hit` | 9 | This .NET class wraps the AcBrHit ObjectARX class. |
| `LoopEdgeCollection` | 1 | This class represents a collection of edges corresponding to the loop. |
| `LoopEdgeEnumerator` | 1 | This class represents an enumeration of edges corresponding to the loop. |
| `LoopType` | 0 | The LoopType enum classifies a loop as interior, exterior, and so on. |
| `LoopVertexCollection` | 1 | This class represents a collection of vertices corresponding to the loop. |
| `LoopVertexEnumerator` | 1 | This class represents an enumeration of vertices corresponding to the loop. |
| `MassProperties` | 7 | This .NET class wraps the AcBrMassProps ObjectARX struct. |
| `Mesh` | 0 | This .NET class wraps the AcBrMesh ObjectARX class. |
| `Mesh2d` | 3 | This .NET class wraps the AcBrMesh2d ObjectARX class. |
| `Mesh2dControl` | 2 | This .NET class wraps the AcBrMesh2dControl ObjectARX class. |
| `Mesh2dElement2dCollection` | 1 | This class represents a collection of Element2d objects corresponding to the ... |
| `Mesh2dElement2dEnumerator` | 1 | This class represents an enumeration of Element2d objects corresponding to th... |
| `Mesh2dFilter` | 1 | This .NET class wraps the AcBrMesh2dFilter ObjectARX class.The Mesh2dFilter c... |
| `MeshControl` | 6 | This .NET class wraps the AcBrMeshControl ObjectARX class. |
| `MeshEntity` | 12 | This .NET class wraps the AcBrMeshEntity ObjectARX class. |
| `Node` | 1 | This .NET class wraps the AcBrNode ObjectARX class. |
| `PointContainment` | 0 | Defines how the points are contained. |
| `Shell` | 4 | This .NET class wraps the AcBrShell ObjectARX class. |
| `ShellFaceCollection` | 1 | This class represents a collection of faces corresponding to the shell. |
| `ShellFaceEnumerator` | 1 | This class represents an enumeration of faces corresponding to the shell. |
| `ShellType` | 0 | The ShellType enum classifies a shell as interior, exterior, and so on. |
| `ValidationLevel` | 0 | The ValidationLevel enum sets the level of validation for a BREP object. |
| `Vertex` | 6 | This .NET class wraps the AcBrVertex ObjectARX class. |
| `VertexEdgeCollection` | 1 | This class represents a collection of edges corresponding to the vertex. |
| `VertexEdgeEnumerator` | 1 | This class represents an enumeration of edges corresponding to the vertex. |
| `VertexLoopCollection` | 1 | This class represents a collection of loops corresponding to the vertex. |
| `VertexLoopEnumerator` | 1 | This class represents an enumeration of loops corresponding to the vertex. |

## Colors

| Class | Members | Description |
|-------|---------|-------------|
| `Color` | 41 | This .NET class wraps the AcCmColor ObjectARX class. |
| `ColorConverter` | 3 | This class performs conversions between Autodesk.AutoCAD.Colors.Color objects... |
| `ColorMethod` | 0 | This .NET class wraps the AcCmEntityColor::ColorMethod ObjectARX enum. |
| `EntityColor` | 24 | This .NET class wraps the AcCmEntityColor ObjectARX class. |
| `Transparency` | 15 | This .NET class wraps the AcCmTransparency ObjectARX class. |
| `TransparencyMethod` | 0 | This .NET class wraps the AcCmTransparency::transparencyMethod ObjectARX enum... |

## ComponentModel

| Class | Members | Description |
|-------|---------|-------------|
| `IPropertyProvider` | 1 | Provides access to optional or "per-instance" properties. |
| `ITypeDescriptor` | 7 | This interface is implemented by TypeDescriptor and provides facilities for a... |
| `PropertyProviderAttribute` | 2 | This attribute can be applied to a class and is used to associate IPropertyPr... |
| `TypeDescriptor` | 8 | This class implements Autodesk.AutoCAD.ComponentModel Classes.ITypeDescriptor... |
| `TypeManager` | 1 | Manages a collection of TypeDescriptor objects. |

## Customization

| Class | Members | Description |
|-------|---------|-------------|
| `AbstractRibbonSubPanel` | 7 | This is the base class of RibbonRowPanel and RibbonFoldPanel. |
| `AcceleratorCollection` | 7 | This class contains a collection of accelerators. |
| `AliasCollection` | 9 | This class provides a collection for aliases. |
| `ApplicationAndDrawingStatusBarsToggle` | 0 | An enum of possible values for application and drawing status bars. |
| `ButtonGroup` | 4 | This class defines a group that contains button items. |
| `ButtonGroupCollection` | 11 | This is the base class for collections of mouse and digitizer button groups. |
| `ButtonItem` | 6 | This class represents a menu item that references a macro. |
| `ButtonItemCollection` | 7 | This class provides a collection for ButtonItem objects. |
| `BUTTONPREFIX` | 0 | This enum distinguishes a ButtonGroup as either an AUX (mouse button) or a BU... |
| `ContextualTabDisplayType` | 0 | This enumeration defines the display of contextual tabs. |
| `ControlType` | 0 | This enum lists available toolbar controls. |
| `CuiFileCollectionBase` | 8 | This is the base class for CUI file collections. |
| `CustomizationCollection` | 3 | This is the base class for all collections within the CUI file. |
| `CustomizationElement` | 4 | This is the base class for CUISerializer elements that can be versioned. |
| `CustomizationReference` | 2 | This is the base class for elements that reference MenuMacro objects. |
| `CustomizationSection` | 29 | This class represents the root element of the CUI file. |
| `DefaultDisplay` | 0 | This enum specifies the possible values for a default display: AddToWorkspace... |
| `DigitizerButtonGroupCollection` | 0 | This class provides a collection for digitizer buttons. |
| `DockableWindowOrient` | 0 | This class provides an enum of possible values for a dockable window's orient... |
| `DockedFloatingIgnoreToggle` | 0 | This class provides an enum of dockable toolbar states. |
| `DoubleClickAction` | 16 | This class provides access to the action that occurs on a double click. |
| `DoubleClickCmd` | 4 | This class provides access to the command that is launched by a double click ... |
| `DoubleClickCollection` | 7 | This class provides a collection of DoubleClickAction objects. |
| `DoubleClickDxfNameChangedEventArgs` | 3 | This class encapsulates arguments provided to the event that is fired when th... |
| `ElementBase` | 2 | This class provides an abstract base class from which all CUI elements are de... |
| `FileOpenException` | 0 | This exception can be thrown when opening a CUI file under certain circumstan... |
| `FileSaveException` | 0 | This exception can be thrown when saving a CUI file under certain circumstanc... |
| `GalleryDisplayMode` | 0 | This enum is used by the RibbonGallery control to determine the display mode ... |
| `ICustomizationContainer` | 1 | This interface implemented by all elements that contain a CustomizationCollec... |
| `IHostServices` | 9 | This interface, which is used by AcCui.dll, lets stand-alone applications reg... |
| `IImageContainer` | 1 | This interface is implemented by elements that need to send notification when... |
| `ImageMenu` | 11 | This class contains ImageMenuItem objects in the ImageMenuItemCollection . |
| `ImageMenuCollection` | 7 | This class provides a collection for ImageMenu objects. |
| `ImageMenuItem` | 12 | This class represents a cell within an ImageMenu object. |
| `ImageMenuItemCollection` | 7 | This class represents a collection of ImageMenuItem objects. |
| `ImageUpdatedEventArgs` | 3 | This class provides arguments supplied to the event that is fired when a Menu... |
| `IReference` | 2 | This interface is implemented by all elements that reference a macro. |
| `IShortcutKeyCombo` | 2 | This interface is implemented by shortcut keys ( MenuAccelerator and Temporar... |
| `LspFileCollection` | 0 | This class provides a collection for LSP files that are loaded with the CUI f... |
| `MacroCollection` | 5 | This class provides a collection for menu Macro objects. |
| `MacroGroup` | 8 | This class contains a collection of macros within a MenuGroup. |
| `MacroGroupCollection` | 7 | This class provides a collection of MacroGroup objects. |
| `MacroNameChangedEventArgs` | 3 | This class represents arguments passed for the event that is fired when the n... |
| `MacroType` | 0 | This enum describes MenuMacro categories. |
| `MacroUIDChangedEventArgs` | 3 | This class represents arguments passed for the event that fires when the ID o... |
| `MenuAccelerator` | 10 | This class represents a keyboard shortcut. |
| `MenuGroup` | 19 | This class contains the collection of macro groups as well as all the section... |
| `MenuGroupItemsCollection` | 2 | This is the base class for collections within the MenuGroup. |
| `MenuGroupNameChangedEventArgs` | 2 | This class represents arguments passed for the event that is fired when a Men... |
| `MenuMacro` | 13 | This class is referenced by all menu items that execute a command. |
| `MenuMacroCollection` | 8 | This class provides a collection for MenuMacro objects. |
| `ModelLayoutIgnoreToggle` | 0 | This enum specifies the possible values for model/layout/ignore. |
| `ObjectProperty` | 2 | This class represents the properties of an object. |
| `ObjectPropertyCategory` | 3 | This class represents the category of an object property. |
| `ObjectType` | 6 | This class represents each object type that needs to be customized for quick ... |
| `ObjectTypeCollection` | 10 | This class provides a collection for ObjectType objects. |
| `OnOffIgnoreToggle` | 0 | This class provides an enum of values on, off, and ignore. |
| `Orientation` | 0 | An enum of possible values for orientation. |
| `OverrideItem` | 5 | This class represents a temporary override item. |
| `OverrideKeyState` | 0 | This enum elaborates the key state of a TemporaryOverride . |
| `Panel` | 13 | The Panel class contains two ToolPanel reference, one is on the above of anot... |
| `PanelCollection` | 11 | This class represents a collection of Panels. |
| `PanelPosition` | 0 | An enum of possible values for a toolbar's position in a dashboard panel. |
| `PanelSet` | 2 | This class contains several Dashboard Panels to be shown. |
| `PartialCuiFileCollection` | 0 | This class provides a collection for partial CUI files. |
| `PopMenu` | 13 | This class is used to define pull-down and shortcut menus and submenus. |
| `PopMenuCollection` | 13 | This is the root collection of PopMenu elements. |
| `PopMenuItem` | 11 | This class represents items in pull-down menus that execute macros or are sep... |
| `PopMenuItemBase` | 2 | This is the base class from which PopMenuItem objects derive. |
| `PopMenuItemCollection` | 9 | A collection of PopMenuItems. |
| `PopMenuRef` | 3 | This class is used to create a cascading submenu within another menu. |
| `PropertyCollection` | 13 | This class represents a collection of properties. |
| `QuickAccessToolbar` | 7 | Toolbar Class. |
| `QuickAccessToolbarCollection` | 11 | QATToolbar Collection class. |
| `QuickAccessToolbarOrientation` | 0 | An enum of possible values for the orientation (location) of the Quick Access... |
| `RibbonAutoHideMode` | 0 | Values of the Autodesk.AutoCAD.Customization.RibbonAutoHideMode enumeration. |
| `RibbonButton` | 4 | This class creates a ribbon button. |
| `RibbonButtonStyle` | 0 | This enum sets the display mode for the button to display: a large icon and t... |
| `RibbonCommandButton` | 9 | This class creates a ribbon button that references a menu macro. |
| `RibbonControl` | 7 | The RibbonControl class encapsulates the ribbon controls. |
| `RibbonDataBoundDropDown` | 6 | This class encapsulates the RibbonDataBoundDropDown custom controls. |
| `RibbonDialogBoxLauncher` | 3 | This class contains the menu macro that is launched when clicking the Panel D... |
| `RibbonFoldPanel` | 9 | Encapsulates the ribbon fold panel. |
| `RibbonFoldPanelItemSize` | 0 | This enum represents the size of the ribbon item in RibbonFoldPanel. |
| `RibbonFoldPanelResizeStyle` | 0 | This enum is used to specify the resize style for ribbon fold panels. |
| `RibbonGalleryControl` | 2 | The RibbonGalleryControl class encapsulates the ribbon gallery controls. |
| `RibbonItem` | 6 | Base class from which all types of RibbonItem are derived. |
| `RibbonItemCollection` | 3 | This class is a collection of RibbonItem. |
| `RibbonLockModes` | 0 | Defines the way the ribbon is locked. |
| `RibbonPanelBreak` | 1 | . |
| `RibbonPanelResizeStyle` | 0 | Values of the Autodesk.AutoCAD.Customization.RibbonPanelResizeStyle enumeration. |
| `RibbonPanelSource` | 10 | This class contains the panel definition for the panels. |
| `RibbonPanelSourceCollection` | 3 | Collection of RibbonPanelSource. |
| `RibbonPanelSourceReference` | 3 | This class contains a reference to a RibbonPanelSource. |
| `RibbonPanelSourceReferenceCollection` | 1 | This class contains a collection of RibbonPanelSourceReference. |
| `RibbonRoot` | 8 | Contains the collection of RibbonTabSource, the collection of RibbonPanelSour... |
| `RibbonRowPanel` | 4 | This class is used to encapsulate a sub panel. |
| `RibbonRowPanelResizeStyle` | 0 | This enum is used to specify the resize style for RibbonRowPanel. |
| `RibbonSeparator` | 3 | This class creates a ribbon separator. |
| `RibbonSeparatorStyle` | 0 | This enum defines the way ribbons are separated: Line or Spacer. |
| `RibbonSplitButton` | 13 | This class contains collections of ribbon command buttons. |
| `RibbonSplitButtonBehavior` | 0 | Enum of possible values for split button behavior. |
| `RibbonSplitButtonListStyle` | 0 | Enum of possible values for split button list style. |
| `RibbonTabSelector` | 7 | This class contains a collection of RibbonSelector tabs. |
| `RibbonTabSelectorCollection` | 1 | This class contains a collection of RibbonTabSelector. |
| `RibbonTabSource` | 11 | This class contains the panel definition for the ribbon tab. |
| `RibbonTabSourceCollection` | 1 | This class contains a collection of RibbonTabSource. |
| `RibbonToggleButton` | 4 | This class creates a ribbon toggle button. |
| `ScreenMenu` | 13 | This class represents the AutoCAD screen menu. |
| `ScreenMenuCollection` | 7 | This class provides a collection for ScreenMenu objects. |
| `ScreenMenuItem` | 7 | This class represents an item in a screen menu that can be clicked to execute... |
| `ScreenMenuItemCollection` | 8 | This class represents a collection of ScreenMenuItem objects. |
| `ShortcutKeyChangeAction` | 0 | This class represents the event that is fired when the name or the key of a s... |
| `ShortcutKeyChangedEventArgs` | 3 | This class encapsulates the arguments for a ShortcutKeyChanged event. |
| `TabletMenu` | 11 | This class represents one of four possible TabletMenu areas on a digitizer. |
| `TabletMenuCollection` | 7 | This class provides a collection of TabletMenu objects. |
| `TabletMenuItem` | 6 | This class represents a cell, or item, in one of the four tablet menu areas. |
| `TabletMenuItemCollection` | 8 | This class provides a collection for TabletMenuItem objects. |
| `TemporaryOverride` | 12 | This class represents a temporary override in the tree view. |
| `TemporaryOverrideCollection` | 9 | This class provides a collection for TemporaryOverride objects. |
| `Toolbar` | 14 | This class represents a toolbar. |
| `ToolbarButton` | 11 | This class represents a toolbar button. |
| `ToolbarCollection` | 12 | This class provides a collection for Toolbar objects. |
| `ToolbarControl` | 3 | This class represents a control element in a toolbar. |
| `ToolbarFlyout` | 14 | This class represents a toolbar flyout. |
| `ToolbarItemBase` | 1 | This is the base class from which all toolbar items derive. |
| `ToolbarItemCollection` | 8 | This class provides a collection for ToolbarItemBase. |
| `ToolbarNameChangedEventArgs` | 3 | This class encapsulates arguments passed to the event that is fired when the ... |
| `ToolbarOrient` | 0 | This enum provides the possible values for the orientation of a toolbar. |
| `ToolbarVisible` | 0 | This enum provides the possible values for the visibility of a toolbar. |
| `ToolPanel` | 9 | ToolbarItems is the collection within this class that contains all the compon... |
| `ToolPanelCollection` | 13 | This class represents a collection of ToolPanels. |
| `ToolPanelNameChangedEventArgs` | 3 | These events are fired when a ToolPanel's name is updated. |
| `ToolPanelRef` | 3 | ToolPanelRef is used to refer to the upper tool panel or lower tool panel in ... |
| `ToolTip` | 14 | This class represents tooltip information for commands. |
| `ToolTipContent` | 2 | Represents content in the ToolTip class. |
| `UpdateType` | 0 | This is record Autodesk.AutoCAD.Customization.UpdateType. |
| `Util` | 2 | This class contains simple utility methods. |
| `Version` | 0 | A VersionableElement can be set to one of the release values in this enum wit... |
| `VersionableElement` | 5 | This is an abstract base class. |
| `Workspace` | 15 | This class represents an AutoCAD workspace. |
| `WorkspaceCollection` | 10 | This class provides a collection for Workspace objects. |
| `WorkspaceDockableWindow` | 22 | This class encapsulates dockable window settings within a workspace. |
| `WorkspaceDockableWindowCollection` | 9 | This class provides a collection for dockable window settings within a worksp... |
| `WorkspacePopMenu` | 3 | This class encapsulates PopMenu settings within a workspace. |
| `WorkspacePopMenuCollection` | 8 | This class provides a collection for PopMenu settings within a workspace. |
| `WorkspaceQuickAccessToolbar` | 5 | QATToolbar settings within a workspace. |
| `WorkspaceRibbonPanelCollection` | 7 | . |
| `WorkspaceRibbonTabCollection` | 7 | Collection of WorkspaceRibbonTab. |
| `WorkspaceToolbar` | 12 | This class contains settings for a toolbar within a workspace. |
| `WorkspaceToolbarCollection` | 8 | This class provides a collection for WorkspaceToolbar objects. |
| `WSRibbonPanelSourceReference` | 11 | This class stores the panel settings within a workspace. |
| `WSRibbonRoot` | 8 | Contains the Ribbon settings and the collection of WSRibbonTabSourceReference... |
| `WSRibbonTabSourceReference` | 8 | . |
| `WSToolbarChangedEventArgs` | 2 | This class encapsulates arguments passed to the event that fires when setting... |
| `YesNoIgnoreToggle` | 0 | This enum provides yes/no/ignore values. |

## DatabaseServices

| Class | Members | Description |
|-------|---------|-------------|
| `AbstractViewTable` | 0 | This .NET class wraps the AcDbAbstractViewTable ObjectARX class. |
| `AbstractViewTableRecord` | 32 | This .NET class wraps the AcDbAbstractViewTableRecord ObjectARX class. |
| `ActionsToEvaluateCallback` | 2 | AcDbActionsToEvaluateCallback Wrapper This callback is used by AssocAction::g... |
| `AlignedDimension` | 5 | This .NET class wraps the AcDbAlignedDimension ObjectARX class. |
| `AngleConstraint` | 0 | This .NET enum wraps the AcDbMLeaderStyle::SegmentAngleType ObjectARX enum. |
| `AngularConstraint` | 4 | This class represents an angle constraint node in the owning Assoc2dConstrain... |
| `AnnotationScale` | 8 | This .NET class wraps the AcDbAnnotationScale ObjectARX class. |
| `AnnotationType` | 0 | This .NET class wraps the AcDbLeader::AnnoType ObjectARX enum. |
| `AnnotativeStates` | 0 | This class determines the state of the annotation (whether it exists or not). |
| `ApplicationLoadReasons` | 0 | This .NET class wraps the AcadApp::LoadReasons ObjectARX enum. |
| `Arc` | 11 | This .NET class wraps the AcDbArc ObjectARX class. |
| `ArcDimension` | 12 | This .NET class wraps the AcDbArcDimension ObjectARX class. |
| `Assoc2dConstraintCallback` | 3 | Client code can register callbacks derived from Assoc2dConstraintCallback tha... |
| `Assoc2dConstraintGroup` | 28 | The Assoc2dConstraintGroup class represents a set of geometric constraint rel... |
| `AssocAction` | 39 | Any object that wants to exhibit associative behavior, i.e. |
| `AssocActionBody` | 58 | Abstract base class for deriving custom action body classes that implement fu... |
| `AssocActionParam` | 8 | Abstract base class for all derived AcDbAssocXxxActionParam classes. |
| `AssocArray` | 15 | AssocArray wraps the ObjectARX class AcDbAssocArrayActionBody. |
| `AssocArrayCommonParameters` | 18 | AssocArrayCommonParameters wraps the ObjectARX AcDbAssocArrayCommonParameters... |
| `AssocArrayParameters` | 2 | AssocArrayParameters wraps the ObjectARX AcDbAssocArrayParameters class. |
| `AssocArrayPathParameters` | 18 | AssocArrayPathParameters wraps the ObjectARX AcDbAssocArrayPathParameters class. |
| `AssocArrayPolarParameters` | 19 | AssocArrayPolarParameters wraps the ObjectARX AcDbAssocArrayPolarParameters c... |
| `AssocArrayRectangularParameters` | 13 | AssocArrayRectangularParameters wraps the ObjectARX AcDbAssocArrayRectangular... |
| `AssocAsmBodyActionParam` | 4 | This is class Autodesk.AutoCAD.DatabaseServices.AssocAsmBodyActionParam. |
| `AssocBlendSurfaceActionBody` | 17 | This is class Autodesk.AutoCAD.DatabaseServices.AssocBlendSurfaceActionBody. |
| `AssocCompoundActionParam` | 10 | This is class Autodesk.AutoCAD.DatabaseServices.AssocCompoundActionParam. |
| `AssocConstraintType` | 0 | This enum describes dimensional constraint type. |
| `AssocDependency` | 32 | AssocDependencies represent information about which AssocActions depend on or... |
| `AssocDependencyBody` | 21 | Abstract base class for deriving custom dependency body classes that implemen... |
| `AssocDependencyPE` | 2 | Wrapper AcRx protocol extension base class that allows objects and entities t... |
| `AssocDimDependencyBody` | 6 | Wrapper AssocDimDependencyBody manages a Dimension entity that serves as the ... |
| `AssocDimDependencyBodyBase` | 67 | AssocDimDependencyBodyBase ties together the following objects that define a ... |
| `AssocDraggingState` | 0 | While in the middle of evaluation, the action may inquire the client code whe... |
| `AssocEdgeActionParam` | 5 | This wraps the ObjectARX AcDbAssocEdgeActionParam class. |
| `AssocEdgeChamferActionBody` | 7 | This wraps the ObjectARX AcDbAssocEdgeChamferActionBody class. |
| `AssocEdgeFilletActionBody` | 5 | This wraps the ObjectARX AcDbAssocEdgeFilletActionBody class. |
| `AssocEvaluationCallback` | 11 | This wraps the ObjectARX AcDbAssocEvaluationCallback class. |
| `AssocEvaluationMode` | 0 | At the beginning of AssocActionBody.EvaluateOverride() implementation, the cu... |
| `AssocEvaluationPriority` | 0 | Negative numbers mean that an AssocAction cannot be evaluated at this time, p... |
| `AssocExtendSurfaceActionBody` | 5 | This wraps the ObjectARX AcDbAssocExtendSurfaceActionBody class. |
| `AssocExtrudedSurfaceActionBody` | 8 | This wraps the ObjectARX AcDbAssocExtrudedSurfaceActionBody class. |
| `AssocFaceActionParam` | 5 | This wraps the ObjectARX AcDbAssocFaceActionParam class. |
| `AssocFilletSurfaceActionBody` | 9 | This wraps the ObjectARX AcDbAssocFilletSurfaceActionBody class. |
| `AssocGeomDependency` | 12 | This class represents a dependency on a subentity (face/edge/vertex) of a geo... |
| `AssocGlobalUtility` | 4 | A Utility class to wrap all global utility methods. |
| `AssocLoftedSurfaceActionBody` | 2 | This wraps the ObjectARX AcDbAssocLoftedSurfaceActionBody class. |
| `AssocManager` | 8 | This wraps the ObjectARX AcDbAssocManager class. |
| `AssocNetwork` | 11 | The AssocNetwork class keeps a network of AssocActions. |
| `AssocNetworkSurfaceActionBody` | 10 | This wraps the ObjectARX AcDbAssocNetworkSurfaceActionBody class. |
| `AssocObjectTransaction` | 6 | This wraps the ObjectARX AcDbAssocObjectPointer template. |
| `AssocOffsetSurfaceActionBody` | 5 | This wraps the ObjectARX AcDbAssocOffsetSurfaceActionBody class. |
| `AssocParamBasedActionBody` | 0 | This wraps the ObjectARX AcDbAssocParamBasedActionBody class. |
| `AssocPatchSurfaceActionBody` | 12 | This wraps AcDbAssocPatchSurfaceActionBody class. |
| `AssocPathActionParam` | 4 | This wraps the ObjectARX AcDbAssocPathActionParam class. |
| `AssocPathBasedSurfaceActionBody` | 8 | This wraps AcDbAssocPathBasedSurfaceActionBody class. |
| `AssocPersSubentityId` | 14 | Abstract base class used to persistently identify an SubentityId of an Entity. |
| `AssocPersSubentityIdPE` | 17 | This wraps the ObjectARX AcDbAssocPersSubentIdPE class. |
| `AssocPlaneSurfaceActionBody` | 2 | This wraps the ObjectARX AcDbAssocPlaneSurfaceActionBody class. |
| `AssocRevolvedSurfaceActionBody` | 5 | This wraps the ObjectARX AcDbAssocRevolvedSurfaceActionBody class. |
| `AssocSimplePersSubentId` | 11 | The concrete derived AssocPersSubentityId class that simply keeps the Subenti... |
| `AssocSingleEdgePersSubentId` | 5 | The concrete derived AssocPersSubentId class that identifies an edge subentit... |
| `AssocStatus` | 0 | The status of AssocActions and AssocDependencies. |
| `AssocSurfaceActionBody` | 8 | This wraps the ObjectARX AcDbAssocSurfaceActionBody class. |
| `AssocSweptSurfaceActionBody` | 11 | This wraps the ObjectARX AcDbAssocSweptSurfaceActionBody class. |
| `AssocTransformationType` | 0 | Information about what type of transformation (which AutoCAD command) has bee... |
| `AssocTrimSurfaceActionBody` | 6 | This wraps the ObjectARX AcDbAssocTrimSurfaceActionBody class. |
| `AssocValueDependency` | 3 | A concrete dependency class that represents a dependency on a scalar value, s... |
| `AssocValueProviderPE` | 5 | AcRx protocol extension pure virtual base class that defines protocol to get ... |
| `AssocVariable` | 14 | AssocVariable keeps a name, value and expression. |
| `AssocVariableCallback` | 3 | This wraps the ObjectARX AcDbAssocVariableCallback class. |
| `AssocVertexActionParam` | 4 | This wraps the ObjectARX AcDbAssocVertexActionParam class. |
| `AttachmentPoint` | 0 | This .NET class wraps the AttachmentPoint ObjectARX enum. |
| `AttributeCollection` | 3 | This collection class provides a container for block reference attributes. |
| `AttributeDefinition` | 12 | This .NET class wraps the AcDbAttributeDefinition ObjectARX class. |
| `AttributeReference` | 13 | This .NET class wraps the AcDbAttribute ObjectARX class. |
| `AuditInfo` | 13 | This .NET class wraps the AcDbAuditInfo ObjectARX class. |
| `AuditPass` | 0 | This .NET class wraps the AcDbAuditInfo::AuditPass ObjectARX enumeration, whi... |
| `AutoConstrainEvaluationCallback` | 4 | Client needs to implement this callback to provide constraint priorities and ... |
| `Background` | 1 | This .NET class wraps the AcDbBackground ObjectARX class. |
| `BeginInsertEventArgs` | 1 | This class provides data for the BeginInsert event of the database. |
| `BeginWblockBlockEventArgs` | 2 | This class provides data for the BeginWblockBlock event of the database. |
| `BeginWblockEntireDatabaseEventArgs` | 1 | This class provides data for the BeginWblockEntireDatabase event of the datab... |
| `BeginWblockObjectsEventArgs` | 2 | This class provides data for the BeginWblockObjects event of the database. |
| `BeginWblockSelectedObjectsEventArgs` | 2 | This class provides data for the BeginWblockSelectedObjects event of the data... |
| `BlendOptions` | 7 | The wraps the ObjectARX AcDbBlendOptions class. |
| `BlendOptionsBuilder` | 7 | Used to build the BlendOptions. |
| `BlockBegin` | 1 | This .NET class wraps the AcDbBlockBegin ObjectARX class. |
| `BlockConnectionType` | 0 | This .NET class wraps the AcDbMLeaderStyle::BlockConnectionType ObjectARX enu... |
| `BlockEnd` | 1 | This .NET class wraps the AcDbBlockEnd ObjectARX class. |
| `BlockInsertionPointsEventArgs` | 3 | This class provides data for the BlockInsertionPoints event of the database. |
| `BlockReference` | 22 | This .NET class wraps the AcDbBlockReference ObjectARX class. |
| `BlockScaling` | 0 | This .NET class wraps the AcDbBlockTableRecord::BlockScaling ObjectARX enumer... |
| `BlockTable` | 0 | This .NET class wraps the AcDbBlockTable ObjectARX class, which is the symbol... |
| `BlockTableRecord` | 31 | This .NET class wraps the AcDbBlockTableRecord ObjectARX class. |
| `BlockTableRecordEnumerator` | 1 | This .NET class wraps the AcDbBlockTableRecordIterator ObjectARX class. |
| `Body` | 6 | This .NET class wraps the AcDbBody ObjectARX class. |
| `BooleanOperationType` | 0 | This .NET class wraps the AcDb::BoolOperType ObjectARX enum. |
| `BulgeVertex` | 3 | This class contains a bulge value and the 2D coordinates of the associated ve... |
| `BulgeVertexCollection` | 7 | This collection provides a container for Autodesk.AutoCAD.DatabaseServices.Bu... |
| `CallerMustCloseAttribute` | 0 | This is class Autodesk.AutoCAD.DatabaseServices.CallerMustCloseAttribute. |
| `Cell` | 2 | This class represents table cells. |
| `CellAlignment` | 0 | This .NET class wraps the CellAlignment ObjectARX enum. |
| `CellBorder` | 8 | This is class Autodesk.AutoCAD.DatabaseServices.CellBorder. |
| `CellClass` | 0 | This .NET class wraps the CellClass ObjectARX enum. |
| `CellContentLayout` | 0 | This .NET class wraps the CellContentLayout ObjectARX enum. |
| `CellContentTypes` | 0 | This .NET class wraps the CellContentType ObjectARX enum. |
| `CellEdgeMasks` | 0 | This .NET class wraps the CellEdgeMasks ObjectARX enum. |
| `CellMargins` | 0 | This .NET class wraps the CellMargins ObjectARX enum. |
| `CellOption` | 0 | This .NET class wraps the CellOption ObjectARX enum. |
| `CellProperties` | 0 | This .NET class wraps the CellProperty ObjectARX enum. |
| `CellRange` | 18 | This class represents ranges of table cells. |
| `CellStates` | 0 | This .NET class wraps the CellState ObjectARX enum. |
| `CellType` | 0 | This .NET class wraps the AcDbDataCell::CellType ObjectARX enum. |
| `CenterPointConstraint` | 0 | This class represents a Concentric constraint node in the owning Assoc2dConst... |
| `Circle` | 8 | This .NET class wraps the AcDbCircle ObjectARX class. |
| `ClipBoundaryType` | 0 | This .NET class wraps the AcDbRasterImage::ClipBoundaryType ObjectARX ebum. |
| `ColinearConstraint` | 1 | This class represents a Colinear (coincident) constraint node in the owning A... |
| `CollisionType` | 0 | This .NET class wraps the AcDbEntity::collisionType ObjectARX enum. |
| `ColumnType` | 0 | This .NET enum wraps the AcDbMText::ColumnType ObjectARX enum. |
| `CompositeConstraint` | 1 | This class represents a composite constraint node in the owning Assoc2dConstr... |
| `CompoundObjectId` | 26 | Class used to identify an Object in an Database when the object is references... |
| `ConcentricConstraint` | 1 | This class represents a Concentric constraint node in the owning Assoc2dConst... |
| `Constrained2PointsConstructionLine` | 2 | This class represents a constrained unbounded construction line node in the o... |
| `ConstrainedArc` | 5 | This class represents a constrained arc node in the owning Assoc2dConstraintG... |
| `ConstrainedBoundedEllipse` | 4 | This class represents a constrained ellipse arc node in the owning Assoc2dCon... |
| `ConstrainedBoundedLine` | 6 | This class represents a constrained bounded line node in the owning Assoc2dCo... |
| `ConstrainedCircle` | 4 | This class represents a constrained circle node in the owning Assoc2dConstrai... |
| `ConstrainedConstructionLine` | 0 | This class represents a constrained unbounded construction line node in the o... |
| `ConstrainedCurve` | 2 | This class represents a constrained curve node in the owning Assoc2dConstrain... |
| `ConstrainedDatumLine` | 2 | This class represents a constrained datum unbounded line node in the owning A... |
| `ConstrainedEllipse` | 6 | This class represents a constrained ellipse node in the owning Assoc2dConstra... |
| `ConstrainedGeometry` | 7 | This class represents a constrained geometry node in the owning Assoc2dConstr... |
| `ConstrainedImplicitPoint` | 6 | This class represents a constrained implicit point node in the owning Assoc2d... |
| `ConstrainedLine` | 4 | This class represents a constrained unbounded line node in the owning Assoc2d... |
| `ConstrainedPoint` | 3 | This class represents a constrained point node in the owning Assoc2dConstrain... |
| `ConstrainedRigidSet` | 5 | This class represents a constrained rigid set node in the owning Assoc2dConst... |
| `ConstrainedSpline` | 5 | This class represents a constrained NURBS spline node in the owning Assoc2dCo... |
| `ConstraintGroupNode` | 2 | This class represents a node owned by Assoc2dConstraintGroup. |
| `ConstrainType` | 0 | This .NET class wraps the AcDbHelix::ConstrainType ObjectARX enum. |
| `ContentType` | 0 | This .NET class wraps the AcDbMLeaderStyle::ContentType ObjectARX enum. |
| `Curve` | 39 | This .NET class wraps the AcDbCurve ObjectARX class. |
| `CustomObjectSnapMode` | 13 | This .NET class wraps the AcDbCustomOsnapMode and AcDbCustomOsnapManager Obje... |
| `CustomScale` | 11 | This class encapsulates the numerator and denominator values that define a cu... |
| `DataAdapterProvider` | 1 | This .NET class wraps the AcDbDataAdapterProvider ObjectARX class. |
| `Database` | 449 | This .NET class wraps the AcDbDatabase ObjectARX class. |
| `DatabaseIOEventArgs` | 1 | This class provides data for the DwgFileOpened, BeginSave and SaveComplete ev... |
| `DatabaseSummaryInfo` | 15 | This .NET class wraps the AcDbDatabaseSummaryInfo ObjectARX class. |
| `DatabaseSummaryInfoBuilder` | 13 | This class is required to build instances of Autodesk.AutoCAD.DatabaseService... |
| `DataCell` | 15 | This .NET class wraps the AcDbDataCell ObjectARX class. |
| `DataCellCollection` | 11 | This .NET class is a wrapper for the typedef AcArray ObjectARX class. |
| `DataColumn` | 15 | This .NET class wraps the AcDbDataColumn ObjectARX class. |
| `DataLink` | 12 | This .NET class wraps the AcDbDataLink ObjectARX class. |
| `DataLinkGetSourceContext` | 0 | Describes where the data link source is contexted. |
| `DataLinkManager` | 8 | This .NET class wraps the AcDbDataLinkManager ObjectARX class. |
| `DataLinkOption` | 0 | This .NET class wraps the DataLinkOption ObjectARX class. |
| `DataTable` | 23 | This .NET class wraps the AcDbDataTable ObjectARX class. |
| `DataType` | 0 | This .NET class wraps the DataType ObjectARX class. |
| `DBDictionary` | 14 | This .NET class wraps the AcDbDictionary ObjectARX class. |
| `DBDictionaryEntry` | 5 | This lightweight class represents an entry in a DatabaseServices.DBDictionary... |
| `DbDictionaryEnumerator` | 6 | This .NET class wraps the AcDbDictionaryIterator ObjectARX class. |
| `DbHomeView` | 11 | This .NET class wraps the AcDbHomeView ObjectARX class. |
| `DBObject` | 77 | This .NET class wraps the AcDbObject ObjectARX class. |
| `DBObjectCollection` | 11 | An interface to a collection of DBObjects. |
| `DBObjectReference` | 3 | This class contains an object's ID and the DXF group code that represents the... |
| `DBObjectReferenceCollection` | 6 | This class provides a container for Autodesk.AutoCAD.DatabaseServices.DBObjec... |
| `DBPoint` | 6 | This .NET class wraps the AcDbPoint ObjectARX class. |
| `DBText` | 21 | This .NET class wraps the AcDbText ObjectARX class. |
| `DBVisualStyle` | 14 | This is a .NET wrapper for the AcDbVisualStyle ObjectARX class. |
| `DecomposeForSaveReplacementRecord` | 4 | This class encapsulates the three output parameters used by the Object.decomp... |
| `DeepCloneType` | 0 | This .NET class wraps the AcDb::DeepCloneType ObjectARX enum. |
| `DefaultLightingType` | 0 | This .NET enum wraps the AcGiViewportTraits.DefaultLightingTypeObjectARX enum. |
| `DetailSymbol` | 16 | The DetailSymbol class represents the detail view symbol entity used by model... |
| `DetailSymbolBoundaryType` | 0 | An enum defining the type of the detail symbol boundary. |
| `DetailSymbolOverriddenProperty` | 0 | An enum to indicate which property of the style is overridden. |
| `DetailViewIdentifierPlacement` | 0 | The type of detail view identifier placement. |
| `DetailViewModelEdge` | 0 | The type of the detail view model edge. |
| `DetailViewStyle` | 37 | The wrapper class for the AcDbDetailViewStyle class. |
| `DgnDefinition` | 5 | This .NET class wraps the AcDbDgnDefinition ObjectARX class. |
| `DgnReference` | 1 | This .NET class wraps the AcDbDgnReference ObjectARX class. |
| `DgnUnderlayItem` | 3 | This .NET class wraps the AcDbDgnUnderlayItem ObjectARX class. |
| `DiametricDimension` | 4 | This .NET class wraps the AcDbDiametricDimension ObjectARX class. |
| `DictionaryWithDefaultDictionary` | 3 | This .NET class wraps the AcDbDictionaryWithDefault ObjectARX class. |
| `DimArrowFlag` | 0 | This .NET class wraps the AcDb::DimArrowFlags ObjectARX enum. |
| `Dimension` | 128 | This .NET class wraps the AcDbDimension ObjectARX class. |
| `DimensionCenterMarkType` | 0 | Describes the type of dimension center mark. |
| `DimensionStyleOverrule` | 10 | This .NET class wraps ObjectARX class AcDbDimensionStyleOverrule. |
| `DimStyleTable` | 0 | This .NET class wraps the AcDbDimStyleTable ObjectARX class. |
| `DimStyleTableRecord` | 76 | This .NET class wraps the AcDbDimStyleTableRecord ObjectARX class. |
| `DistanceConstraint` | 5 | This class represents a distance constraint node in the owning Assoc2dConstra... |
| `DragStatus` | 0 | This .NET class wraps the AcDb::DragStat ObjectARX enum. |
| `DrawLeaderOrderType` | 0 | This .NET class wraps the AcDbMLeaderStyle::DrawLeaderOrderType ObjectARX enum. |
| `DrawMLeaderOrderType` | 0 | This .NET class wraps the AcDbMLeaderStyle::DrawMLeaderOrderType ObjectARX cl... |
| `DrawOrderTable` | 11 | This .NET class wraps the AcDbSortentsTable ObjectARX class. |
| `DuplicateRecordCloning` | 0 | This .NET class wraps the DuplicateRecordCloning ObjectARX enum. |
| `DwfDefinition` | 2 | This .NET class wraps the AcDbDwfDefinition ObjectARX class. |
| `DwfReference` | 1 | This .NET class wraps the AcDbDwfReference ObjectARX class. |
| `DwgFiler` | 53 | This abstract class provides the interface for derived classes that are used ... |
| `DwgVersion` | 0 | This .NET class wraps the AcDb::AcDbDwgVersion ObjectARX enum. |
| `DxfCode` | 0 | This .NET class wraps the AcDb::DxfCode ObjectARX enum. |
| `DxfFiler` | 43 | This .NET class wraps the AcDbDxfFiler ObjectARX class. |
| `DynamicBlockReferenceProperty` | 10 | This .NET class wraps the AcDbDynBlockReferenceProperty ObjectARX class. |
| `DynamicBlockReferencePropertyCollection` | 3 | This class provides a container for Autodesk.AutoCAD.DatabaseServices.Dynamic... |
| `DynamicBlockReferencePropertyCollectionEnumerator` | 3 | This class enumerates the properties in a DynamicBlockReferencePropertyCollec... |
| `DynamicBlockReferencePropertyUnitsType` | 0 | This .NET class wraps the AcDbDynBlockReferenceProperty::UnitsType ObjectARX ... |
| `DynamicDimensionChangedEventArgs` | 3 | This class provides data for the OnDimensionValueChanged function of the Jig ... |
| `DynamicDimensionData` | 7 | This .NET class wraps the AcDbDimData ObjectARX class. |
| `DynamicDimensionDataCollection` | 6 | This class represents a collection of DynamicDimenionData objects. |
| `EdgeRef` | 10 | This wraps the ObjectARX AcDbEdgeRef class. |
| `Ellipse` | 17 | This .NET class wraps the AcDbEllipse ObjectARX class. |
| `EndCap` | 0 | This .NET class wraps the AcDb::EndCaps ObjectARX enum. |
| `Entity` | 80 | This .NET class wraps the AcDbEntity ObjectARX class. |
| `EntityAlignmentEventArgs` | 6 | This class provides data for the EntityAlignment event. |
| `EqualCurvatureConstraint` | 1 | This class represents a EqualCurvature constraint node in the owning Assoc2dC... |
| `EqualDistanceConstraint` | 1 | This class represents a EqualDistance constraint node in the owning Assoc2dCo... |
| `EqualHelpParameterConstraint` | 2 | This class represents a EqualHelpParameter constraint node in the owning Asso... |
| `EqualLengthConstraint` | 1 | This class represents a EqualLength constraint node in the owning Assoc2dCons... |
| `EqualRadiusConstraint` | 1 | This class represents a EqualRadius constraint node in the owning Assoc2dCons... |
| `ExplicitConstraint` | 3 | This class represents a dimensional constraint node in the owning Assoc2dCons... |
| `Extents2d` | 13 | This class encapsulates values of simple 2D extents used in layouts and plot ... |
| `Extents3d` | 19 | This .NET class wraps the AcDbExtents ObjectARX class. |
| `ExtrudedSurface` | 7 | This class represents an extruded surface entity. |
| `Face` | 7 | This .NET class wraps the AcDbFace ObjectARX class. |
| `FaceRecord` | 7 | This .NET class wraps the AcDbFaceRecord ObjectARX class. |
| `FaceRef` | 3 | This wraps the ObjectARX AcDbFaceRef class. |
| `FeatureControlFrame` | 21 | This .NET class wraps the AcDbFcf ObjectARX class. |
| `Field` | 30 | This .NET class wraps the AcDbField ObjectARX class. |
| `FieldCodeFlags` | 0 | This .NET class wraps the AcDbField::FieldCodeFlag ObjectARX enum. |
| `FieldCodeWithChildren` | 4 | This class contains a field code plus its embedded or nested (child) fields. |
| `FieldEvaluationContext` | 0 | This .NET enum wraps the AcDbField::EvalContext ObjectARX enum. |
| `FieldEvaluationOptions` | 0 | This .NET enum wraps the AcDbField::EvalOption ObjectARX enum. |
| `FieldEvaluationResult` | 2 | This is class Autodesk.AutoCAD.DatabaseServices.FieldEvaluationResult. |
| `FieldEvaluationStatus` | 0 | This .NET enum wraps the AcDbField::EvalStatus ObjectARX enum. |
| `FieldEvaluationStatusResult` | 4 | This class is used to return the codes that describe the results of a field e... |
| `FieldFilingOptions` | 0 | This .NET enum wraps the AcDbField::FilingOption ObjectARX enum. |
| `FieldState` | 0 | This .NET enum wraps the AcDbField::State ObjectARX enum. |
| `FileOpenMode` | 0 | This .NET enum wraps the AcDbDatabase::OpenMode ObjectARX enum. |
| `FilerType` | 0 | This .NET class wraps the FilerType ObjectARX enum. |
| `FilletTrimMode` | 0 | This wraps the ObjectARX AcDb::FilletTrimMode enum. |
| `FindFileHint` | 0 | This .NET class wraps the AcDbHostApplicationServices::FindFileHint ObjectARX... |
| `FitData` | 12 | This class encapsulates the data returned by the Spline.getFitData() ObjectAR... |
| `FixedConstraint` | 1 | This class represents a Fixed constraint node in the owning Assoc2dConstraint... |
| `FlowDirection` | 0 | This .NET class wraps the AcDbMText::FlowDirection ObjectARX class. |
| `Font` | 3 | This structure represent the font information needed in the text editor. |
| `FormattedTableData` | 35 | This .NET class wraps the AcDbFormattedTableData ObjectARX class. |
| `FrameSetting` | 0 | This .NET class wraps the AcDbRasterVariables::FrameSettings ObjectARX class. |
| `FullDwgVersion` | 8 | This class encapsulates major and minor DWG versions. |
| `FullSubentityPath` | 9 | This .NET class wraps the AcDbFullSubentPath ObjectARX class. |
| `G2SmoothConstraint` | 1 | This class represents a G2Smooth composite constraint node in the owning Asso... |
| `GeoCoordinateCategory` | 4 | This is class Autodesk.AutoCAD.DatabaseServices.GeoCoordinateCategory. |
| `GeoCoordinateSystem` | 19 | The GeoCoordinate class represents a coordinate reference system (CRS) defini... |
| `GeoCoordinateTransformer` | 7 | This is class Autodesk.AutoCAD.DatabaseServices.GeoCoordinateTransformer. |
| `GeoCSProjectionCode` | 0 | This is record Autodesk.AutoCAD.DatabaseServices.GeoCSProjectionCode. |
| `GeoCSType` | 0 | This is record Autodesk.AutoCAD.DatabaseServices.GeoCSType. |
| `GeoCSUnit` | 0 | This is record Autodesk.AutoCAD.DatabaseServices.GeoCSUnit. |
| `GeoLocationData` | 31 | This .NET class wraps the AcDbGeoData ObjectARX class. |
| `GeomapImage` | 18 | The GeomapImage class represents an embedded raster image which is captured f... |
| `GeometricalConstraint` | 10 | This class represents a constraint node in the owning Assoc2dConstraintGroup. |
| `GeometryOverrule` | 8 | This .NET class wraps the ObjectARX class AcDbGeometryOverrule. |
| `GeomRef` | 3 | This wraps the ObjectARX AcDbGeomRef class. |
| `GeoPositionMarker` | 14 | The GeoPositionMarker class represents a Geographical location aware marker o... |
| `GradientBackground` | 7 | This .NET class wraps the AcDbGradientBackground ObjectARX class. |
| `GradientColor` | 1 | This class is a container for the gradient colors used by the Hatch object. |
| `GradientPatternType` | 0 | This .NET class wraps the AcDbHatch::GradientPatternType ObjectARX enum. |
| `Graph` | 14 | This .NET class wraps the AcDbGraph ObjectARX class. |
| `GraphicsMetafileType` | 0 | This .NET class wraps the AcDbProxyEntity::GraphicsMetafileType ObjectARX enum. |
| `GraphNode` | 21 | This .NET class wraps the AcDbGraphNode ObjectARX class. |
| `GraphNodeCollection` | 11 | This class contains a collection of graph nodes. |
| `GridLineStyle` | 0 | This .NET class wraps the AcDb::GridLineStyle ObjectARX enum. |
| `GridLineType` | 0 | This .NET class wraps the AcDb::GridLineType ObjectARX enum. |
| `GridProperties` | 0 | This .NET class wraps the AcDb::GridProperty ObjectARX enum. |
| `GridPropertyParameter` | 0 | This .NET class wraps the AcGridProp ObjectARX struct, which stores grid line... |
| `GripData` | 15 | This .NET class wraps the ObjectARX class GripData class. |
| `GripDataCollection` | 9 | This is class Autodesk.AutoCAD.DatabaseServices.GripDataCollection. |
| `GripMode` | 10 | The type that contains all information to present a single mode. |
| `GripModeCollection` | 9 | The collection that wraps AcArray of AcDbMultiModesGripPE::GripMode. |
| `GripOverrule` | 12 | This .NET class wraps the ObjectARX class AcDbGripOverrule. |
| `GripStatus` | 0 | This .NET class wraps the AcDb::GripStat ObjectARX enum. |
| `GroundPlaneBackground` | 7 | This .NET class wraps the AcDbGroundPlaneBackground ObjectARX class. |
| `Group` | 35 | This .NET class wraps the AcDbGroup ObjectARX class. |
| `GsMarkType` | 0 | This .NET class wraps the AcDbMLeader::gsMarkType ObjectARX enum. |
| `Handle` | 9 | This .NET class wraps the AcDbHandle ObjectARX class. |
| `Hatch` | 48 | This .NET class wraps the Hatch ObjectARX class. |
| `HatchEdgeType` | 0 | This .NET class wraps the AcDbHatch::HatchEdgeType ObjectARX enum. |
| `HatchLoop` | 5 | This class encapsulates data for defining a hatch boundary loop. |
| `HatchLoopTypes` | 0 | This .NET class wraps the AcDbHatch::HatchLoopType ObjectARX enum. |
| `HatchObjectType` | 0 | This .NET class wraps the AcDbHatch::HatchObjectType ObjectARX enum. |
| `HatchPatternType` | 0 | This .NET class wraps the AcDbHatch::HatchPatternType ObjectARX class. |
| `HatchStyle` | 0 | This .NET class wraps the AcDbHatch::HatchStyle ObjectARX enum. |
| `Helix` | 15 | This .NET class wraps the AcDbHelix ObjectARX class. |
| `HelpParameter` | 5 | This class represents a help parameter node in the owning Assoc2dConstraintGr... |
| `HighlightOverrule` | 7 | This .NET class wraps the ObjectARX class AcDbHighlightOverrule. |
| `HighlightStateOverrule` | 3 | This wraps the ObjectARX AcDbHighlightStateOverrule class. |
| `HorizontalConstraint` | 1 | This class represents a Horizontal constraint node in the owning Assoc2dConst... |
| `HostApplicationServices` | 26 | This .NET class wraps the AcDbHostApplicationServices ObjectARX class. |
| `HyperLink` | 9 | This .NET class wraps the AcDbHyperlink ObjectARX class. |
| `HyperLinkCollection` | 10 | This .NET class wraps the AcDbHyperlinkCollection ObjectARX class. |
| `IBLBackground` | 6 | Image based lighting background. |
| `IdMapping` | 11 | IdMapping is used by the deep clone operation to map ObjectIds between origin... |
| `IdMappingEventArgs` | 1 | This class provides data for the various events of the database. |
| `IdPair` | 12 | This .NET class wraps the AcDbIdPair ObjectARX class. |
| `Image` | 0 | This .NET class wraps the AcDbImage ObjectARX class. |
| `ImageBackground` | 7 | This .NET class wraps the AcDbImageBackground ObjectARX class. |
| `ImageDisplayOptions` | 0 | This .NET class wraps the AcDbRasterImage::ImageDisplayOpt ObjectARX enum. |
| `ImageQuality` | 0 | This .NET class wraps the AcDbRasterVariables::ImageQuality ObjectARX enum. |
| `ImplicitPointType` | 0 | The type of a constrained implicit point. |
| `IndexCreation` | 0 | This .NET enum wraps the AcDb::IndexCreation ObjectARX enumeration. |
| `InterferenceProtocolExtension` | 1 | This .NET class wraps the AcDbInterferencePE ObjectARX class. |
| `Intersect` | 0 | This .NET class wraps the AcDb::Intersect ObjectARX class. |
| `ItemLocator` | 4 | ItemLocator wraps the ObjectARX class AcDbItemLocator. |
| `ITextEditorSelectable` | 0 | This wraps the ObjectARX ITextEditorSelectable interface. |
| `JoinStyle` | 0 | This .NET class wraps the AcDb::JoinStyle ObjectARX class. |
| `LampColorPreset` | 0 | This .NET class wraps the AcDbLight::LampColorPreset ObjectARX enum. |
| `LampColorType` | 0 | This .NET class wraps the AcDbLight::LampColorType ObjectARX class. |
| `LayerEvaluation` | 0 | This .NET enum wraps the ObjectARX AcDb::LayerEvaluation enumeration. |
| `LayerStateManager` | 30 | This .NET class wraps the AcDbLayerStateManager ObjectARX class. |
| `LayerStateMasks` | 0 | This .NET class wraps the AcDbLayerStateManager::LayerStateMask ObjectARX class. |
| `LayerTable` | 6 | This .NET class wraps the AcDbLayerTable ObjectARX class. |
| `LayerTableRecord` | 22 | This .NET class wraps the AcDbLayerTableRecord ObjectARX class. |
| `LayerViewportProperties` | 12 | Defines further properties of the layer viewports in LayerTableRecord. |
| `Layout` | 12 | This .NET class wraps the AcDbLayout ObjectARX class. |
| `LayoutCopiedEventArgs` | 4 | This class provides data for LayoutCopied event of the LayoutManager class. |
| `LayoutEventArgs` | 2 | This class provides data for various events of the LayoutManager class. |
| `LayoutManager` | 26 | This .NET class wraps the AcDbLayoutManager ObjectARX class. |
| `LayoutRenamedEventArgs` | 3 | This class provides data for LayoutRenamed event of the LayoutManager class. |
| `Leader` | 32 | This .NET class wraps the AcDbLeader ObjectARX class. |
| `LeaderDirectionType` | 0 | This .NET class wraps the AcDbMLeaderStyle::LeaderDirectionType ObjectARX enum. |
| `LeaderType` | 0 | This .NET class wraps the AcDbMLeaderStyle::LeaderType ObjectARX enum. |
| `Light` | 33 | This .NET class wraps the AcDbLight ObjectARX class. |
| `LightingUnits` | 0 | This .NET enum wraps the ObjectARX AcDb.LightingUnits enum. |
| `Line` | 9 | This .NET class wraps the AcDbLine ObjectARX class. |
| `LineAngularDimension2` | 6 | This .NET class wraps the AcDb2LineAngularDimension ObjectARX class. |
| `LineSpacingStyle` | 0 | This .NET class wraps the AcDb::LineSpacingStyle ObjectARX enum. |
| `LinetypeTable` | 0 | This .NET class wraps the AcDbLinetypeTable ObjectARX class. |
| `LinetypeTableRecord` | 24 | This .NET class wraps the AcDbLinetypeTableRecord ObjectARX class. |
| `LineWeight` | 0 | This .NET class wraps the AcDb::LineWeight ObjectARX enumerated type. |
| `LineWeightConverter` | 3 | This class is used to convert lineweights. |
| `LinkedData` | 3 | This .NET class wraps the AcDbLinkedData ObjectARX class. |
| `LinkedTableData` | 45 | This .NET class wraps the AcDbLinkedTableData ObjectARX class. |
| `LoftedSurface` | 22 | This .NET class wraps the AcDbLoftedSurface ObjectARX class. |
| `LoftOptions` | 19 | This .NET class wraps the AcDbLoftOptions ObjectARX class. |
| `LoftOptionsBuilder` | 16 | This is a helper class that is used to populate a DatabaseServices.LoftOption... |
| `LoftOptionsCheckCurvesOut` | 4 | This class is a container for the Boolean values output by the LoftOptions.ch... |
| `LoftOptionsNormalOption` | 0 | This .NET class wraps the AcDbLoftOptions::NormalOption ObjectARX enum. |
| `LoftProfile` | 9 | This wraps the ObjectARX AcDbLoftProfile class. |
| `LongTransaction` | 13 | This wraps the ObjectARX AcDbLongTransaction class. |
| `LongTransactionType` | 0 | This wraps the ObjectARX AcDb::LongTransactionType class. |
| `MaintenanceReleaseVersion` | 0 | This .NET class wraps the AcDb::MaintenanceReleaseVersion ObjectARX enumerate... |
| `MatchProperties` | 1 | This .NET class wraps the AcDbMatchProperties ObjectARX class. |
| `Material` | 27 | This .NET class wraps the AcDbMaterial ObjectARX class. |
| `MeasurementValue` | 0 | This .NET class wraps the AcDb::MeasurementValue ObjectARX class. |
| `MergeCellStyleOption` | 0 | This .NET class wraps the MergeCellStyleOption ObjectARX enum. |
| `MeshDataCollection` | 5 | MeshDataCollection is the output of the SubDMesh.GetObjectMesh() method. |
| `MeshFaceterData` | 9 | Faceter settings to be used with the SubDMesh.GetObjectMesh Method. |
| `MeshPointMaps` | 3 | This class acts as a wrapper for a GeoMesh. |
| `MidPointConstraint` | 1 | This class represents a MidPoint constraint node in the owning Assoc2dConstra... |
| `MInsertBlock` | 5 | This .NET class wraps the AcDbMInsertBlock ObjectARX class. |
| `MLeader` | 84 | This .NET class wraps the AcDbMLeader ObjectARX class. |
| `MLeaderStyle` | 42 | This .NET class wraps the AcDbMLeaderStyle ObjectARX class. |
| `Mline` | 16 | This .NET class wraps the Mline ObjectARX class. |
| `MlineJustification` | 0 | This .NET class wraps the Mline::Justification ObjectARX enum. |
| `MlineStyle` | 17 | This .NET class wraps the AcDbMlineStyle ObjectARX class. |
| `MlineStyleElement` | 5 | This class encapsulates the color, offset, and linetype ID values that define... |
| `MlineStyleElementCollection` | 5 | This collection class provides a container for MlineStyleElement objects. |
| `MlineStyleElementCollectionEnumerator` | 4 | This class enumerates the contents of MlineStyleElementCollection objects. |
| `ModelDocViewLabelAlignmentType` | 0 | The type of alignment for the section view label text. |
| `ModelDocViewLabelAttachmentPoint` | 0 | The type of attachment for the model documentation view label text. |
| `ModelerFlavor` | 0 | This .NET class wraps the AcDbHostApplicationServices::ModelerFlavor ObjectAR... |
| `MoveType` | 0 | This .NET class wraps the AcDbMLeader::MoveType ObjectARX enum. |
| `MText` | 66 | This .NET class wraps the AcDbMText ObjectARX class. |
| `MTextFragment` | 23 | This .NET class wraps the AcDbMTextFragment ObjectARX struct. |
| `MTextFragmentCallbackStatus` | 0 | This enumeration is used to return the result of an MTextFragmentCallback cal... |
| `MultiModesGripPE` | 7 | When implemented and registered as a protocol extension to an Autodesk.AutoCA... |
| `NewLayerNotification` | 0 | This .NET enum wraps the AcDb::NewLayerNotification ObjectARX enumeration. |
| `NormalConstraint` | 1 | This class represents a Normal constraint node in the owning Assoc2dConstrain... |
| `Notifier` | 1 | This is class Autodesk.AutoCAD.DatabaseServices.Notifier. |
| `NurbsData` | 15 | Replaces any existing spline data with the data passed in via NurbsData param... |
| `NurbSurface` | 46 | This wraps the ObjectARX AcDbNurbSurface class. |
| `ObjectClosedEventArgs` | 1 | This is class Autodesk.AutoCAD.DatabaseServices.ObjectClosedEventArgs. |
| `ObjectClosedEventHandler` | 0 | This is type Autodesk.AutoCAD.DatabaseServices.ObjectClosedEventHandler. |
| `ObjectContext` | 3 | This .NET class wraps the AcDbObjectContext ObjectARX class. |
| `ObjectContextCollection` | 7 | This .NET class wraps the AcDbObjectContextCollection ObjectARX class. |
| `ObjectContextCollectionEnumerator` | 3 | This .NET class wraps the AcDbObjectContextCollectionIterator ObjectARX class. |
| `ObjectContextManager` | 4 | This .NET class wraps the AcDbObjectContextManager ObjectARX class. |
| `ObjectErasedEventArgs` | 2 | This class provides data for the ObjectErased event of the Database class. |
| `ObjectErasedEventHandler` | 0 | This is type Autodesk.AutoCAD.DatabaseServices.ObjectErasedEventHandler. |
| `ObjectEventArgs` | 1 | This class provides data for various object-related events of the database. |
| `ObjectEventHandler` | 0 | This is type Autodesk.AutoCAD.DatabaseServices.ObjectEventHandler. |
| `ObjectId` | 26 | This .NET struct wraps the AcDbObjectId ObjectARX class. |
| `ObjectIdCollection` | 11 | This class contains a collection of Object IDs. |
| `ObjectIdGraph` | 5 | This .NET class wraps the AcDbObjectIdGraph ObjectARX class. |
| `ObjectIdGraphNode` | 3 | Wraps the ObjectARX AcDbObjectIdGraphNode class. |
| `ObjectOverrule` | 11 | This .NET class wraps the ObjectARX class AcDbObjectOverrule. |
| `ObjectSnapContext` | 5 | This class represents the input parameters of the CustomOsnapInfo.getOsnapInf... |
| `ObjectSnapInfo` | 2 | This class represents the output parameters of CustomOsnapInfo.getOsnapInfo()... |
| `ObjectSnapModes` | 0 | This .NET class wraps the AcDb::OsnapMode ObjectARX enum. |
| `ObjectTypeAttribute` | 2 | This class reports the type of an object. |
| `Ole2Frame` | 18 | This .NET class wraps the AcDbOle2Frame ObjectARX class. |
| `OpenCloseTransaction` | 7 | This class may be used instead of the transaction class in certain scenarios. |
| `OpenMode` | 0 | This .NET class wraps the AcDb::OpenMode ObjectARX enum. |
| `OpenModeAttribute` | 2 | Reports the open mode. |
| `OrdinateDimension` | 7 | This is class Autodesk.AutoCAD.DatabaseServices.OrdinateDimension. |
| `OrthographicView` | 0 | This .NET class wraps the AcDb::OrthographicView ObjectARX enum. |
| `OsnapOverrule` | 7 | This .NET class wraps the ObjectARX class AcDbOsnapOverrule. |
| `PaperOrientationStates` | 0 | An enum which retrieves the current value of the paper orientation property o... |
| `ParallelConstraint` | 1 | This class represents a Parallel constraint node in the owning Assoc2dConstra... |
| `ParseOption` | 0 | This .NET class wraps the AcValue::ParseOption ObjectARX enum. |
| `PasswordOptions` | 0 | This .NET class wraps the AcDbHostApplicationServices::PasswordOptions Object... |
| `PathOption` | 0 | This .NET class wraps the AcDb::PathOption ObjectARX class. |
| `PathRef` | 7 | This wraps the ObjectARX AcDbPathRef class. |
| `PatternDefinition` | 7 | This class encapsulates the data returned by the Hatch.getPatternDefinitionAt... |
| `PCAdsName` | 0 | This is record Autodesk.AutoCAD.DatabaseServices.PCAdsName. |
| `PdfDefinition` | 1 | This .NET class wraps the ObjectARX class AcDbPdfDefinition. |
| `PdfReference` | 1 | This .NET class wraps the ObjectARX class AcDbPdfReference. |
| `PerpendicularConstraint` | 1 | This class represents a Perpendicular constraint node in the owning Assoc2dCo... |
| `PhysicalIntensityMethod` | 0 | This .NET class wraps the AcDbLight::PhysicalIntensityMethod ObjectARX enum. |
| `PlaceHolder` | 1 | This .NET class wraps the AcDbPlaceHolder ObjectARX class. |
| `Planarity` | 0 | This .NET class wraps the AcDb::Planarity ObjectARX enum. |
| `PlaneSurface` | 2 | This .NET class wraps the AcDbPlaneSurface ObjectARX class. |
| `PlotPaperUnit` | 0 | This .NET class wraps the AcDbPlotSettings::PlotPaperUnits ObjectARX enum. |
| `PlotRotation` | 0 | This .NET class wraps the AcDb::PlotRotation ObjectARX class. |
| `PlotSettings` | 35 | This .NET class wraps the AcDbPlotSettings ObjectARX class. |
| `PlotSettingsShadePlotType` | 0 | This .NET class wraps the AcDbPlotSettings::ShadePlotType ObjectARX enum. |
| `PlotSettingsValidator` | 24 | This .NET class wraps the AcDbPlotSettingsValidator ObjectARX class. |
| `PlotStyleDescriptor` | 9 | This class encapsulates a PlotStyleNameType ObjectARX enum value, and the obj... |
| `PlotStyleNameType` | 0 | This .NET class wraps the AcDb::PlotStyleNameType ObjectARX enum. |
| `PlotStyleTableChangedEventArgs` | 2 | This class provides data for PlotStyleTableChanged event of the LayoutManager... |
| `PlotType` | 0 | This .NET class wraps the PlotType ObjectARX class. |
| `Point3AngularDimension` | 5 | This .NET class wraps the AcDb3PointAngularDimension ObjectARX class. |
| `PointCloud` | 2 | This is class Autodesk.AutoCAD.DatabaseServices.PointCloud. |
| `PointCloudClassificationColorRamp` | 8 | This is class Autodesk.AutoCAD.DatabaseServices.PointCloudClassificationColor... |
| `PointCloudColorMap` | 17 | This is class Autodesk.AutoCAD.DatabaseServices.PointCloudColorMap. |
| `PointCloudColorRamp` | 8 | This is class Autodesk.AutoCAD.DatabaseServices.PointCloudColorRamp. |
| `PointCloudCrop` | 9 | This class defines a cropping boundary for the PointCloudEx entity. |
| `PointCloudCropType` | 0 | Defines the crop type. |
| `PointCloudDefEx` | 17 | The PointCloudDefEx object (or "point cloud extension definition object") con... |
| `PointCloudDispOptionOutOfRange` | 0 | Defines the display options for the points which are out of intensity/elevati... |
| `PointCloudEx` | 37 | The PointCloudEx entity (or "point cloud extension entity") works with the Ac... |
| `PointCloudItem` | 11 | Class point cloud item, which presents different type of point cloud elements... |
| `PointCloudItemType` | 0 | Describes the type of point cloud item. |
| `PointCloudProperty` | 0 | Defines the properties of point cloud data. |
| `PointCloudPropertyState` | 0 | Defines the current state of supported properties in the point cloud data. |
| `PointCloudStylizationType` | 0 | Defines colorization mode of the point cloud. |
| `PointCoincidenceConstraint` | 1 | This class represents a PointCoincidence (coincident) constraint node in the ... |
| `PointCurveConstraint` | 1 | This class represents a PointCurve (coincident) constraint node in the owning... |
| `Poly2dType` | 0 | This .NET class wraps the AcDb::Poly2dType ObjectARX enum. |
| `Poly3dType` | 0 | This .NET class wraps the AcDb::Poly3dType ObjectARX enum. |
| `PolyFaceMesh` | 6 | This .NET class wraps the AcDbPolyFaceMesh ObjectARX class. |
| `PolyFaceMeshVertex` | 3 | This .NET class wraps the AcDbPolyFaceMeshVertex ObjectARX class. |
| `PolygonMesh` | 16 | This .NET class wraps the AcDbPolygonMesh ObjectARX class. |
| `PolygonMeshVertex` | 4 | This .NET class wraps the AcDbPolygonMeshVertex ObjectARX class. |
| `Polyline` | 35 | This .NET class wraps the AcDbPolyline ObjectARX class. |
| `Polyline2d` | 21 | This .NET class wraps the AcDb2dPolyline ObjectARX class. |
| `Polyline3d` | 11 | This .NET class wraps the AcDb3dPolyline ObjectARX class. |
| `PolylineVertex3d` | 4 | This .NET class wraps the AcDb3dPolylineVertex ObjectARX class. |
| `PolyMeshType` | 0 | This .NET class wraps the AcDb::PolyMeshType ObjectARX enum. |
| `Profile3d` | 18 | This wraps the ObjectARX AcDb3dProfile class. |
| `PropertiesOverrule` | 7 | This .NET class wraps the ObjectARX class AcDbPropertiesOverrule. |
| `ProxyEntity` | 6 | This .NET class wraps the AcDbProxyEntity ObjectARX class. |
| `ProxyObject` | 6 | This .NET class wraps the AcDbProxyObject ObjectARX class. |
| `ProxyResurrectionCompletedEventArgs` | 2 | This class provides data for the ProxyResurrectionCompleted event of the data... |
| `RadialDimension` | 4 | This .NET class wraps the AcDbRadialDimension ObjectARX class. |
| `RadialDimensionLarge` | 6 | This .NET class wraps the AcDbRadialDimensionLarge ObjectARX class. |
| `RadiusDiameterConstraint` | 2 | This class represents a radius or diameter constraint node in the owning Asso... |
| `RapidRTRenderSettings` | 9 | Container for all properties relating to the rapid RT renderer. |
| `RapidRTRenderTarget` | 0 | This is record RapidRTRenderSettings::RenderTarget. |
| `RasterImage` | 29 | This .NET class wraps the AcDbRasterImage ObjectARX class. |
| `RasterImageDef` | 28 | This .NET class wraps the AcDbRasterImageDef ObjectARX class. |
| `RasterVariables` | 4 | This .NET class wraps the AcDbRasterVariables ObjectARX class. |
| `Ray` | 4 | This .NET class wraps the AcDbRay ObjectARX class. |
| `Rectangle3d` | 7 | This .NET class loosely wraps the CRectangle3d ObjectARX class. |
| `RegAppTable` | 0 | This .NET class wraps the AcDbRegAppTable ObjectARX class. |
| `RegAppTableRecord` | 1 | This .NET class wraps the AcDbRegAppTableRecord ObjectARX class. |
| `Region` | 11 | This .NET class wraps the AcDbRegion ObjectARX class. |
| `RegionAreaProperties` | 8 | This class encapsulates the data returned by the AcDbRegion::getAreaProp()Obj... |
| `RenderEnvironment` | 8 | This .NET class wraps the AcDbRenderEnvironment ObjectARX class. |
| `RenderGlobal` | 7 | This .NET class wraps the AcDbRenderGlobal ObjectARX class. |
| `RenderSettings` | 11 | This .NET class wraps the AcDbRenderSettings ObjectARX class. |
| `ResultBuffer` | 13 | This .NET class wraps the resbuf ObjectARX struct. |
| `ResultBufferEnumerator` | 3 | This enumerator walks the linked list of an underlying resbuf ObjectARX struc... |
| `RevolvedSurface` | 8 | This .NET class wraps the AcDbRevolvedSurface ObjectARX class. |
| `RevolveOptions` | 7 | This .NET class wraps the AcDbRevolveOptions ObjectARX class. |
| `RevolveOptionsBuilder` | 6 | This class is used to edit the properties of the RevolveOptions class, which ... |
| `RevolveOptionsCheckRevolveCurveOut` | 4 | This class encapsulates the values output by the RevolveOptions.CheckRevolveC... |
| `RigidSetTypeInfo` | 0 | Rigid set type. |
| `RotatedDimension` | 6 | This class wraps the AcDbRotatedDimension ObjectARX class. |
| `RotationAngle` | 0 | This .NET class wraps the AcDb::RotationAngle ObjectARX enum. |
| `RowType` | 0 | This .NET enum wraps the AcDb::RowType ObjectARX enum. |
| `SaveType` | 0 | This .NET enum wraps the AcDb::SaveType ObjectARX enum. |
| `Section` | 32 | This .NET class wraps the AcDbSection ObjectARX class. |
| `SectionGeneration` | 0 | This .NET class wraps the AcDbSectionSettings::Generation ObjectARX enum. |
| `SectionGeometry` | 0 | This .NET enum wraps the AcDbSectionSettings::Geometry ObjectARX enum. |
| `SectionHeight` | 0 | This .NET class wraps the AcDbSection::Height ObjectARX enum. |
| `SectionHitTestInfo` | 4 | This class is a container for the hit test information returned by DatabaseSe... |
| `SectionManager` | 6 | This .NET class wraps the AcDbSectionManager ObjectARX class. |
| `SectionSettings` | 44 | This .NET class wraps the AcDbSectionSettings ObjectARX class. |
| `SectionState` | 0 | This .NET class wraps the AcDbSection::State ObjectARX class. |
| `SectionSubItem` | 0 | This .NET class wraps the AcDbSection::SubItem ObjectARX class. |
| `SectionSymbol` | 19 | The SectionSymbol class represents the section view symbol entity used by mod... |
| `SectionType` | 0 | This .NET enum wraps the AcDbSectionSettings::SectionType ObjectARX enum. |
| `SectionViewArrowDirection` | 0 | The type defining section view symbol arrowhead direction. |
| `SectionViewIdentifierPosition` | 0 | The type of identifier positioning. |
| `SectionViewStyle` | 52 | The style object for a section view. |
| `SecurityActions` | 0 | This enumeration encapsulates a corresponding ObjectARX enum that is used by ... |
| `SecurityAlgorithm` | 0 | This enumeration lists the available security algorithms for use in AutoCAD d... |
| `SecurityParameters` | 16 | This .NET class wraps the SecurityParams ObjectARX struct. |
| `SegmentType` | 0 | This .NET class wraps the AcDbPolyline::SegType ObjectARX class. |
| `SelectType` | 0 | This .NET class wraps the AcDb::SelectType ObjectARX class. |
| `SequenceEnd` | 1 | This .NET class wraps the AcDbSequenceEnd ObjectARX class. |
| `ShadePlotResLevel` | 0 | This .NET class wraps the AcDbPlotSettings::ShadePlotResLevel ObjectARX class. |
| `ShadePlotType` | 0 | This .NET class wraps the AcDbViewport::ShadePlotType ObjectARX class. |
| `Shape` | 13 | This .NET class wraps the AcDbShape ObjectARX class. |
| `SkyBackground` | 3 | This is class Autodesk.AutoCAD.DatabaseServices.SkyBackground. |
| `Solid` | 7 | This .Net class wraps AcDbSolid ObjectARX class. |
| `Solid3d` | 60 | This .Net class wraps the ObjectARX class AcDbSolid3d. |
| `Solid3dMassProperties` | 8 | This class encapsulates the data returned by the 3dSolid.getMassProp()ObjectA... |
| `SolidBackground` | 2 | This .NET class wraps the AcDbSolidBackground ObjectARX class. |
| `SourceType` | 0 | The type of the source of the data for the model documentation view. |
| `Spline` | 42 | This class implements the AutoCAD SPLINE entity. |
| `SplineType` | 0 | This wraps AcDbSpline::SplineType enumeration. |
| `StandardScaleType` | 0 | This .NET class wraps the AcDbPlotSettings::stdScaleType ObjectARX class. |
| `StdScaleType` | 0 | This .NET enum wraps AcDbPlotSettings::stdScaleType> ObjectARX enum. |
| `SubDMesh` | 66 | This .NET class wraps the ObjectARX AcDbSubDMesh Class. |
| `SubentityGeometry` | 6 | A simple class that just keeps geometry of a vertex or edge subentity. |
| `SubentityOverrule` | 17 | This .NET class wraps the ObjectARX class AcDbSubentityOverrule. |
| `SubentityType` | 0 | This .NET enum wraps the AcDb::SubentType ObjectARX enum. |
| `SubentRef` | 4 | This wraps the ObjectARX AcDbSubentRef class. |
| `Sun` | 11 | This .NET class wraps the AcDbSun ObjectARX class. |
| `Surface` | 56 | This .Net class wraps the ObjectARX class AcDbSurface. |
| `SurfaceTrimInfo` | 5 | This wraps the ObjectARX AcDbSurfaceTrimInfo class. |
| `SweepOptionsAlignOption` | 0 | This .NET class wraps the AcDbSweepOptions::AlignOption ObjectARX enum. |
| `SweptSurface` | 11 | This .NET class wraps the AcDbSweptSurface ObjectARX class. |
| `SymbolTable` | 4 | This .NET class wraps the AcDbSymbolTable ObjectARX class. |
| `SymbolTableEnumerator` | 3 | This .NET class wraps the AcDbSymbolTableIterator ObjectARX class. |
| `SymbolTableRecord` | 3 | This .NET class wraps the AcDbSymbolTableRecord ObjectARX class. |
| `SymbolUtilityServices` | 43 | This .NET class wraps the Services ObjectARX class within the AcDbSymbolUtili... |
| `SymmetricConstraint` | 1 | This class represents a Symmetric constraint node in the owning Assoc2dConstr... |
| `Table` | 224 | This .NET class wraps the AcDbTable ObjectARX class. |
| `TableBreakFlowDirection` | 0 | This .NET class wraps the AcDb::TableBreakFlowDirection ObjectARX class. |
| `TableBreakOptions` | 0 | This .NET class wraps the AcDb::TableBreakOptions ObjectARX class. |
| `TableCellType` | 0 | This enumeration defines the types of cells in a table. |
| `TableContent` | 8 | This .NET class wraps the AcDbTableContent ObjectARX class. |
| `TableCopyOptions` | 0 | This .NET enum wraps AcDb::TableCopyOption ObjectARX enum. |
| `TableEnumerator` | 3 | This .NET class wraps the AcDbTableIterator ObjectARX class. |
| `TableEnumeratorOption` | 0 | This .NET class wraps the AcDb::TableIteratorOption ObjectARX class. |
| `TableFillOptions` | 0 | This .NET enum wraps AcDb::TableFillOption ObjectARX enum. |
| `TableHitTestInfo` | 5 | This class encapsulates the data returned in the output parameters of the Tab... |
| `TableHitTestType` | 0 | This enumeration lists the possible results of a Table hit test. |
| `TableStyle` | 43 | This .NET class wraps the AcDbTableStyle ObjectARX class. |
| `TableStyleFlags` | 0 | This .NET class wraps the AcDb::TableStyleFlags ObjectARX class. |
| `TableStyleOverride` | 0 | This .NET class wraps the AcDbTable::TableStyleOverrides ObjectARX class. |
| `TableTemplate` | 3 | This .NET class wraps the AcDbTableTemplate ObjectARX class. |
| `TangentConstraint` | 1 | This class represents a Tangent constraint node in the owning Assoc2dConstrai... |
| `TextAlignment` | 0 | This is record Autodesk.AutoCAD.DatabaseServices.TextAlignment. |
| `TextAlignmentType` | 0 | This .NET enum wraps the AcDbMLeaderStyle::TextAlignmentType ObjectARX enum. |
| `TextAngleType` | 0 | This .NET class wraps the AcDbMLeaderStyle::TextAngleType ObjectARX class. |
| `TextAttachmentDirection` | 0 | This .NET enum wraps the ObjectARX enum AcDbMLeaderStyle::TextAttachmentDirec... |
| `TextAttachmentType` | 0 | This .NET class wraps the AcDbMLeaderStyle::TextAttachmentType ObjectARX enum. |
| `TextEditor` | 32 | This wraps the ObjectARX AcDbTextEditor class. |
| `TextEditorColumn` | 3 | This wraps the ObjectARX AcDbTextEditorColumn class. |
| `TextEditorColumns` | 8 | This wraps the ObjectARX AcDbTextEditorColumns class. |
| `TextEditorCursor` | 3 | This wraps the ObjectARX AcDbTextEditorCursor class. |
| `TextEditorLocation` | 0 | This wraps the ObjectARX AcDbTextEditorLocation class. |
| `TextEditorParagraph` | 21 | This wraps the ObjectARX AcDbTextEditorParagraph class. |
| `TextEditorParagraphTab` | 3 | This wraps the ObjectARX AcDbTextEditorParagraphTab class. |
| `TextEditorSelection` | 21 | This wraps the ObjectARX AcDbTextEditorSelection class. |
| `TextEditorSelectionbase` | 36 | This wraps the ObjectARX AcDbTextEditorSelectionBase class. |
| `TextEditorStack` | 8 | This wraps the ObjectARX AcDbTextEditorStack class. |
| `TextEditorWipeout` | 6 | This wraps the ObjectARX AcDbTextEditorWipeout class. |
| `TextHorizontalMode` | 0 | This .NET enum wraps the AcDb::TextHorzMode ObjectARX enum. |
| `TextStyleTable` | 0 | This .NET class wraps the AcDbTextStyleTable ObjectARX class. |
| `TextStyleTableRecord` | 11 | This .NET class wraps the AcDbTextStyleTableRecord ObjectARX class. |
| `TextVerticalMode` | 0 | This .NET class wraps the AcDb::TextVertMode ObjectARX class. |
| `ThreePointAngleConstraint` | 2 | This class represents an angle constraint node in the owning Assoc2dConstrain... |
| `Transaction` | 9 | This .NET class wraps the AcTransaction ObjectARX class. |
| `TransactionManager` | 11 | This .NET class wraps the AcDbTransactionManager ObjectARX class. |
| `TransformOverrule` | 10 | This .NET class wraps the ObjectARX class AcDbTransformOverrule. |
| `TypedValue` | 11 | This value type may contain objects of various types. |
| `UcsTable` | 0 | This .NET class wraps the AcDbUCSTable ObjectARX class. |
| `UcsTableRecord` | 6 | This .NET class wraps the AcDbUCSTableRecord ObjectARX class. |
| `UnderlayDefinition` | 8 | This .NET class wraps the AcDbUnderlayDefinition ObjectARX class. |
| `UnderlayFile` | 1 | This .NET class wraps the AcDbUnderlayFile ObjectARX class. |
| `UnderlayHost` | 5 | This .NET class wraps the AcDbUnderlayHost ObjectARX class. |
| `UnderlayItem` | 5 | This .NET class wraps the AcDbUnderlayItem ObjectARX class. |
| `UnderlayItemCollection` | 3 | This class provides a collection for UnderlayItem objects. |
| `UnderlayLayer` | 3 | This .NET class wraps the AcUnderlayLayer ObjectARX class. |
| `UnderlayLayerCollection` | 3 | This class provides a collection for UnderlayLayer objects. |
| `UnderlayLayerState` | 0 | State of underlay layer, whether it's enabled or disabled. |
| `UnderlayReference` | 28 | This .NET class wraps AcDbUnderlayReference ObjectARX class. |
| `Unit` | 0 | This .NET class wraps the AcDbRasterImageDef::Units ObjectARX class. |
| `UnitsConverter` | 4 | This class implements the System.ComponentModel.TypeConverter interface. |
| `UnitsValue` | 0 | This .NET class wraps AcDb::UnitsValue ObjectARX class. |
| `UnitType` | 0 | This .NET class wraps the AcValue::UnitType ObjectARX class. |
| `UnitTypeAttribute` | 2 | This is class Autodesk.AutoCAD.DatabaseServices.UnitTypeAttribute. |
| `UpdateDirection` | 0 | This .NET enum wraps AcDb::UpdateDirection ObjectARX enum. |
| `UpdateOption` | 0 | This .NET enum wraps AcDb::UpdateOption ObjectARX enum. |
| `Vertex` | 0 | This .NET class wraps the AcDbVertex ObjectARX class. |
| `Vertex2d` | 9 | This .NET class wraps the AcDb2dVertex ObjectARX class. |
| `Vertex2dType` | 0 | This .NET enum wraps the AcDb::Vertex2dType ObjectARX enum. |
| `Vertex3dType` | 0 | This .NET class wraps the AcDb::Vertex3dType ObjectARX class. |
| `VertexRef` | 8 | This wraps the ObjectARX AcDbVertexRef class. |
| `VerticalConstraint` | 1 | This class represents a Vertical constraint node in the owning Assoc2dConstra... |
| `ViewBorder` | 12 | The ViewBorder class represents the border entity used by model documentation... |
| `Viewport` | 80 | This .NET class wraps the AcDbViewport ObjectARX class. |
| `ViewportTable` | 0 | This .NET class wraps the AcDbViewportTable ObjectARX class. |
| `ViewportTableRecord` | 26 | This .NET class wraps the AcDbViewportTableRecord ObjectARX class. |
| `ViewRepBlockReference` | 2 | The ViewRepBlockReference class represents the AcDbViewRepBlockReference enti... |
| `ViewStyleType` | 0 | The type of the view style. |
| `ViewTable` | 0 | This .NET class wraps the AcDbViewTable ObjectARX class. |
| `ViewTableRecord` | 11 | This .NET class wraps the AcDbViewTableRecord ObjectARX class. |
| `Visibility` | 0 | This .NET class wraps the AcDb::Visibility ObjectARX class. |
| `VisibilityOverrule` | 1 | Wraps the ObjectARX AcDbVisibilityOverrule class. |
| `WblockNoticeEventArgs` | 2 | This class provides data for the WblockNotice event of the database. |
| `Wipeout` | 3 | This .NET class wraps the AcDbWipeout ObjectARX class. |
| `Xline` | 4 | This .NET class wraps the AcDbXline ObjectARX class. |
| `Xrecord` | 8 | This .NET class wraps the AcDbXrecord ObjectARX class. |
| `XrecordEnumerator` | 7 | This is class Autodesk.AutoCAD.DatabaseServices.XrecordEnumerator. |
| `XrefBeginOperationEventArgs` | 2 | This class provides data for the XrefBeginRestore, XrefBeginAttached and Xref... |
| `XrefComandeeredEventArgs` | 2 | This class provides data for the XrefComandeered event of the database. |
| `XrefGraph` | 6 | This .NET class wraps the AcDbXrefGraph ObjectARX class. |
| `XrefGraphNode` | 6 | This .NET class wraps the AcDbXrefGraphNode ObjectARX class. |
| `XrefNotificationStatus` | 0 | This .NET class wraps the AcDb::XrefNotificationStatus ObjectARX class. |
| `XrefObjectId` | 13 | This .NET class wraps the AcDbXrefObjectId ObjectARX class. |
| `XrefOperation` | 0 | This class enumerates the XREF subcommands. |
| `XrefPreXrefLockFileEventArgs` | 1 | This class provides data for the XrefPreXrefLockFile event. |
| `XrefRedirectedEventArgs` | 2 | This class provides data for the XrefRedirected event of the database. |
| `XrefStatus` | 0 | This .NET enum wraps the AcDb::XrefStatus ObjectARX enum. |
| `XrefSubCommandEventArgs` | 4 | This class provides data for the XrefSubCommand event. |
| `XrefVetoableSubCommandEventArgs` | 1 | This class provides data for the XrefVetoableSubCommand event. |

## DatabaseServices.Filters

| Class | Members | Description |
|-------|---------|-------------|
| `Filter` | 1 | This .NET class wraps the AcDbFilter ObjectARX class. |
| `FilteredBlockIterator` | 8 | This .NET class wraps the AcDbFilteredBlockIterator ObjectARX class. |
| `Index` | 6 | This .NET class wraps the AcDbIndex ObjectARX class. |
| `IndexUpdateData` | 7 | This .NET class wraps the AcDbIndexUpdateData ObjectARX class. |
| `LayerFilter` | 6 | This .NET class wraps the AcDbLayerFilter ObjectARX class. |
| `LayerIndex` | 2 | This .NET class wraps the AcDbLayerIndex ObjectARX class. |
| `SpatialFilter` | 11 | This .NET class wraps the AcDbSpatialFilter ObjectARX class. |
| `SpatialFilterDefinition` | 7 | This class encapsulates the data required to define a spatial filter. |
| `SpatialFilterVolume` | 5 | This class encapsulates the data required to describe a spatial filter's volume. |
| `SpatialIndex` | 1 | This .NET class wraps the AcDbSpatialIndex ObjectARX class. |

## DataExtraction

| Class | Members | Description |
|-------|---------|-------------|
| `AdoOutput` | 1 | This is a helper class for exporting a System.Data objects to various formats. |
| `DxDrawingDataExtractor` | 7 | This class represents the actual data extraction engine. |
| `DxDrawingDataExtractorSettings` | 7 | This class contains settings that will be used by the data extractor object. |
| `DxExtractionSettings` | 9 | Represents the data extraction settings file (.DXE file). |
| `DxFileList` | 12 | This class represents a collection of files, folders, and possible subfolders. |
| `DxFileReference` | 7 | This class acts as a wrapper to a file reference. |
| `DxFolder` | 11 | This class acts as a wrapper to a folder reference. |

## EditorInput

| Class | Members | Description |
|-------|---------|-------------|
| `AddedKeywords` | 0 | This enumeration is used to add object selection keywords to the prompt messa... |
| `ConstraintUtilities` | 1 | This is class Autodesk.AutoCAD.EditorInput.ConstraintUtilities. |
| `CrossingOrWindowSelectedObject` | 5 | This class describes an object that was selected by a window or window polygo... |
| `CrossingOrWindowSelectedSubObject` | 5 | This class encapsulates a subobject that is selected by the crossing or windo... |
| `CursorBadgeUtilities` | 5 | This is class Autodesk.AutoCAD.EditorInput.CursorBadgeUtilities, which provid... |
| `CursorType` | 0 | This .NET class wraps the AcEdJig::CursorType ObjectARX enum. |
| `DragCursor` | 0 | This enum lists the cursor types that may be used while dragging. |
| `DrawJig` | 0 | This class lets the developer create a Jig-based object that can be used to d... |
| `Editor` | 114 | This .NET class wraps the AcEditor ObjectARX class. |
| `EditorExtension` | 0 | This is class Autodesk.AutoCAD.EditorInput.EditorExtension. |
| `EditorUserInteraction` | 1 | This class allows users to interact with AutoCAD from within an application-d... |
| `EditorVisualStyle` | 3 | Description to come. |
| `EntityJig` | 0 | This .NET class wraps the AcEdJig ObjectARX class. |
| `FenceSelectedObject` | 5 | This class describes an object that is selected by fence selection. |
| `FenceSelectedSubObject` | 5 | This class encapsulates a subobject that is selected by the fence selection m... |
| `InputPointContext` | 18 | This class provides input parameters for the PointFilter and PointMonitor eve... |
| `Jig` | 0 | This .NET class wraps the AcEdJig ObjectARX class. |
| `JigPromptAngleOptions` | 4 | This class provides a container for command line options that can be passed t... |
| `JigPromptDistanceOptions` | 4 | This class provides a container for command line options that can be passed t... |
| `JigPromptGeometryOptions` | 5 | This is a base class for containers of input arguments for Jig sampling promp... |
| `JigPromptOptions` | 2 | This is the base class for containers of input arguments that may be passed t... |
| `JigPromptPointOptions` | 4 | This class provides a container for command line options that can be passed t... |
| `JigPrompts` | 16 | This class provides a collection of sampling functions for Jig data acquisition. |
| `JigPromptStringOptions` | 4 | This class provides a container for command line options that can be passed t... |
| `Keyword` | 6 | This class represents a keyword in a prompt. |
| `KeywordCollection` | 12 | This class holds a collection of Keyword objects. |
| `LivePreview` | 25 | This is class Autodesk.AutoCAD.EditorInput.LivePreview. |
| `LivePreviewAction` | 1 | This is class Autodesk.AutoCAD.EditorInput.LivePreviewAction. |
| `LivePreviewActionBase` | 3 | This is class Autodesk.AutoCAD.EditorInput.LivePreviewActionBase. |
| `LivePreviewCommand` | 2 | This is class Autodesk.AutoCAD.EditorInput.LivePreviewCommand. |
| `LivePreviewContextParameter` | 3 | This is class Autodesk.AutoCAD.EditorInput.LivePreviewContextParameter. |
| `LivePreviewContextProxy` | 1 | This is class Autodesk.AutoCAD.EditorInput.LivePreviewContextProxy. |
| `LivePreviewContextType` | 0 | This is record Autodesk.AutoCAD.EditorInput.LivePreviewContextType. |
| `LivePreviewDelegate` | 4 | This is class Autodesk.AutoCAD.EditorInput.LivePreviewDelegate. |
| `LivePreviewEventArgs` | 5 | This is class Autodesk.AutoCAD.EditorInput.LivePreviewEventArgs. |
| `LivePreviewPropertySetting` | 2 | This is class Autodesk.AutoCAD.EditorInput.LivePreviewPropertySetting. |
| `ObjectSnapMasks` | 0 | This .NET enum wraps the AcDb::OsnapMask ObjectARX enum. |
| `PickPointDescriptor` | 12 | This class describes the shape of a pick point. |
| `PickPointKind` | 0 | This enumeration describes the possible shapes of a pick point. |
| `PickPointSelectedObject` | 5 | This class describes an object that was selected by a single pick. |
| `PickPointSelectedSubObject` | 5 | This class encapsulates a subobject that is selected by the pick point select... |
| `PointFilterEventArgs` | 3 | This class provides data for the PointFilter event. |
| `PointFilterResult` | 4 | This class provides output data for the PointFilter event. |
| `PointHistoryBits` | 0 | This .NET enum wraps the Acad::PointHistory ObjectARX enum. |
| `PointMonitorEventArgs` | 2 | This class provides data for the PointMonitor event. |
| `PromptAngleOptions` | 11 | This class represents optional parameters for a prompt for an angle. |
| `PromptAngleOptionsEventArgs` | 1 | This class provides data for the PromptingForAngle event of the Editor class. |
| `PromptCornerOptions` | 7 | This class represents optional parameters for a corner prompt. |
| `PromptDistanceOptions` | 7 | This class represents optional parameters for a distance prompt. |
| `PromptDistanceOptionsEventArgs` | 1 | This class provides data for the PromptingForDistance event of the Editor class. |
| `PromptDoubleOptions` | 3 | This class represents optional parameters for a prompt for a double. |
| `PromptDoubleOptionsEventArgs` | 1 | This class provides data for the PromptingForDouble event of the Editor class. |
| `PromptDoubleResult` | 3 | This class holds the result of a prompt that returns a double as its primary ... |
| `PromptDoubleResultEventArgs` | 1 | This class provides data for the PromptedForDouble> event of the Editor class. |
| `PromptDragOptions` | 7 | This class lets applications define custom options to be displayed at the com... |
| `PromptEditorOptions` | 0 | This is the base class for command prompt options used in various types of da... |
| `PromptEntityOptions` | 7 | This class represents optional parameters for a prompt for an entity. |
| `PromptEntityOptionsEventArgs` | 1 | This class provides data for the PromptingForEntity> event of the Editor class. |
| `PromptEntityResult` | 4 | This class holds the result of a prompt that returns an entity as its primary... |
| `PromptEntityResultEventArgs` | 1 | This class provides data for the PromptedForEntity event of the Editor class. |
| `PromptFileNameResult` | 3 | This class contains the result returned from prompts that request a file name... |
| `PromptFileOptions` | 9 | This is a base class for the File dialog options. |
| `PromptForEntityEndingEventArgs` | 3 | This class provides data for the PromptForEntityEnding event of the Editor cl... |
| `PromptForSelectionEndingEventArgs` | 6 | This class provides data for the PromptForSelectionEnding event of the Editor... |
| `PromptIntegerOptions` | 6 | This class represents optional parameters for a prompt for an integer. |
| `PromptIntegerOptionsEventArgs` | 1 | This class provides data for the PromptingForInteger event of the Editor class. |
| `PromptIntegerResult` | 3 | This class holds the result of a prompt that returns an integer as its primar... |
| `PromptIntegerResultEventArgs` | 1 | This class provides data for the PromptingForInteger event of the Editor class. |
| `PromptKeywordOptions` | 4 | This class represents optional parameters for a prompt for a keyword. |
| `PromptKeywordOptionsEventArgs` | 1 | This class provides data for the PromptingForKeyword> event of the Editor class. |
| `PromptNestedEntityOptions` | 5 | This class represents optional parameters for a prompt for a nested entity. |
| `PromptNestedEntityOptionsEventArgs` | 1 | This class provides data for the PromptingForNestedEntity> event of the Edito... |
| `PromptNestedEntityResult` | 4 | This class holds the result of a prompt that returns a nested entity as its p... |
| `PromptNestedEntityResultEventArgs` | 1 | This class provides data for the PromptedForNestedEntity event of the Editor ... |
| `PromptNumericalOptions` | 5 | This is the base class for types that represent optional parameters for numer... |
| `PromptOpenFileOptions` | 3 | This class contains file dialog configuration options that are passed to the ... |
| `PromptOptions` | 5 | This is the base class for types that represent optional parameters for prompts. |
| `PromptPointOptions` | 3 | This class represents optional parameters for a prompt for point. |
| `PromptPointOptionsEventArgs` | 1 | This class provides data for the PromptingForPoint event of the Editor class. |
| `PromptPointResult` | 3 | This class holds the result of a prompt that returns a point as its primary r... |
| `PromptPointResultEventArgs` | 1 | This class provides data for the PromptedForPoint event of the Editor class. |
| `PromptResult` | 4 | This is the base class for classes that hold the result of a prompt operation. |
| `PromptSaveFileOptions` | 4 | This class contains file dialog configuration options that are passed to the ... |
| `PromptSelectionOptions` | 19 | This class provides optional parameters to a selection set prompt. |
| `PromptSelectionOptionsEventArgs` | 3 | This class provides data for the PromptingForSelection event of the Editor cl... |
| `PromptSelectionResult` | 4 | This class represents the result of a prompt for a selection of objects. |
| `PromptSelectionResultEventArgs` | 1 | This class provides data for the PromptedForSelection> event of the Editor cl... |
| `PromptStatus` | 0 | This .NET class wraps the Acad::PromptStatus ObjectARX class. |
| `PromptStringOptions` | 4 | This class represents optional parameters for a prompt for a string. |
| `PromptStringOptionsEventArgs` | 1 | This class provides data for the PromptingForString event of the Editor class. |
| `PromptStringResultEventArgs` | 1 | This class provides data for the PromptedForString event of the Editor class. |
| `RolloverEventArgs` | 2 | . |
| `SamplerStatus` | 0 | This enumeration represents the outcome of a sampling prompt. |
| `SelectedObject` | 10 | This is the base class for a selected object. |
| `SelectedSubObject` | 9 | This is the base for classes that describe subobjects selected through variou... |
| `SelectionAddedEventArgs` | 8 | This class provides data for the SelectionAdded event of the Editor class. |
| `SelectionDetails` | 4 | This class represents additional details about the selection. |
| `SelectionFilter` | 2 | This class describes the kind of filtering to be applied to the object during... |
| `SelectionFlags` | 0 | This .NET class wraps the AcEdSSGet::AcEdSSGetFlags ObjectARX enumeration. |
| `SelectionMethod` | 0 | This enumeration denotes various AutoCAD object selection methods. |
| `SelectionMode` | 0 | This .NET class wraps the AcEdSSGetModes ObjectARX enumeration. |
| `SelectionRemovedEventArgs` | 5 | This class provides data for the SelectionRemoved event of the Editor class. |
| `SelectionSet` | 10 | This class is a collection of objects typically selected by the user. |
| `SelectionTextInputEventArgs` | 3 | This class provides data for UnknownInput and KeywordInput events of a Prompt... |
| `SubtractedKeywords` | 0 | This enumeration is used to remove object selection keywords from the prompt ... |
| `UserInputControls` | 0 | This .NET class wraps the AcEdJig::UserInputControls ObjectARX class. |

## Geometry

| Class | Members | Description |
|-------|---------|-------------|
| `AugmentedPolylineCurve3d` | 14 | This .NET class wraps the AcGeAugPolyline3d ObjectARX class. |
| `BoundBlock2d` | 15 | This .NET class wraps the AcGeBoundBlock2d ObjectARX class. |
| `BoundBlock3d` | 15 | This .NET class wraps the AcGeBoundBlock3d ObjectARX class. |
| `BoundedPlane` | 9 | This .NET class wraps the AcGeBoundedPlane ObjectARX class. |
| `CircularArc2d` | 29 | This .NET class wraps the AcGeCircArc2d ObjectARX class. |
| `CircularArc3d` | 34 | This .NET class wraps the AcGeCircArc3d ObjectARX class. |
| `ClipBoundary2d` | 7 | This .NET class wraps the AcGeClipBoundary2d ObjectARX class. |
| `ClipBoundary2dData` | 8 | This class contains data used by various ClipBoundary2d operations. |
| `ClipCondition` | 0 | This .NET enum wraps the AcGe::ClipCondition ObjectARX enum. |
| `ClipError` | 0 | This .NET enum wraps the AcGe::ClipError ObjectARX enum. |
| `CompositeCurve2d` | 5 | This .NET class wraps the AcGeCompositeCurve2d ObjectARX class. |
| `CompositeCurve3d` | 4 | This .NET class wraps the AcGeCompositeCurve3d ObjectARX class. |
| `CompositeParameter` | 9 | This value type encapsulates the data that defines the parameter of a point o... |
| `Cone` | 21 | This .NET class wraps the AcGeCone ObjectARX class. |
| `CoordinateSystem2d` | 12 | This struct encapsulates the origin point and X- and Y-axis vectors that defi... |
| `CoordinateSystem3d` | 13 | This struct encapsulates the origin point, and X-, Y-, and Z-axis vectors tha... |
| `CubicSplineCurve2d` | 11 | This .NET class wraps the AcGeCubicSplineCurve2d ObjectARX class. |
| `CubicSplineCurve3d` | 11 | This .NET class wraps the AcGeCubicSplineCurve3d ObjectARX class. |
| `Curve2d` | 49 | This .NET class wraps the AcGeCurve2d ObjectARX class. |
| `Curve2dCollection` | 13 | This class represents a collection of Curve2d objects. |
| `Curve3d` | 60 | This .NET class wraps the AcGeCurve3d ObjectARX class. |
| `Curve3dCollection` | 13 | This class represents a collection of Curve3d objects. |
| `CurveBoundary` | 10 | This .NET class wraps the AcGeCurveBoundary ObjectARX class. |
| `CurveBoundaryData` | 9 | This class contains data that defines a CurveBoundary object. |
| `CurveCurveIntersector2d` | 23 | This .Net class wraps AcGeCurveCurveInt2d ObjectARX class. |
| `CurveCurveIntersector3d` | 24 | This .NET class wraps AcGeCurveCurveInt3d ObjectARX class. |
| `Cylinder` | 18 | This .NET class wraps the AcGeCylinder ObjectARX class. |
| `EllipticalArc2d` | 25 | This .NET class wraps the AcGeEllipArc2d ObjectARX class. |
| `EllipticalArc3d` | 30 | This .NET class wraps the AcGeEllipArc3d ObjectARX class. |
| `Entity2d` | 10 | This .NET class wraps the AcGeEntity2d ObjectARX class. |
| `Entity3d` | 10 | This .NET class wraps the AcGeEntity3d ObjectARX class. |
| `ErrorCondition` | 0 | This .NET class wraps the AcGe::ErrorCondition ObjectARX class. |
| `ExternalBoundedSurface` | 18 | This .NET class wraps the AcGeExternalBoundedSurface ObjectARX class. |
| `ExternalCurve2d` | 9 | This .NET class wraps the AcGeExternalCurve2d ObjectARX class. |
| `ExternalCurve3d` | 10 | This .NET class wraps the AcGeExternalCurve3d ObjectARX class. |
| `ExternalEntityKind` | 0 | This .NET enum wraps the AcGe::ExternalEntityKind ObjectARX enum. |
| `ExternalSurface` | 15 | This .NET class wraps the AcGeExternalSurface ObjectARX class. |
| `Interval` | 29 | This .NET class wraps the AcGeInterval ObjectARX class. |
| `KnotCollection` | 20 | Represents a collection of Knots. |
| `KnotParameterizationEnum` | 0 | This wraps the ObjectARX KnotParameterization enumeration. |
| `Line2d` | 5 | This .NET class wraps the AcGeLine2d ObjectARX class. |
| `Line2dCollection` | 10 | This class provides a container for Autodesk.AutoCAD.Geometry.Line2d objects. |
| `Line3d` | 5 | This .NET class wraps the AcGeLine3d ObjectARX class. |
| `LinearEntity2d` | 14 | This .NET class wraps the AcGeLinearEnt2d ObjectARX class. |
| `LinearEntity3d` | 24 | This .NET class wraps the AcGeLinearEnt3d ObjectARX class. |
| `LineSegment2d` | 15 | This .NET class wraps the AcGeLineSeg2d ObjectARX class. |
| `LineSegment3d` | 13 | This .NET class wraps the AcGeLineSeg3d ObjectARX class. |
| `Matrix2d` | 34 | This .NET class wraps the AcGeMatrix2d ObjectARX class. |
| `Matrix2dBuilder` | 3 | This class is required to build instances of Autodesk.AutoCAD.Geometry.Matrix... |
| `Matrix2dInfo` | 12 | This value type encapsulates the data returned by the Matrix2d.IsConformal() ... |
| `Matrix3d` | 42 | This .Net class wraps AcGeMatrix3d ObjectARX class. |
| `Matrix3dBuilder` | 3 | This class is required to build instances of Autodesk.AutoCAD.Geometry.Matrix... |
| `NurbCurve2d` | 49 | This .NET class wraps AcGeNurbCurve2d ObjectARX class. |
| `NurbCurve2dData` | 11 | This class contains data that defines a NurbCurve2d object. |
| `NurbCurve2dFitData` | 11 | This class contains the data returned by the NurbCurve2d.FitData property. |
| `NurbCurve3d` | 49 | This class represents non-uniform rational B-spline in 3D space. |
| `NurbCurve3dData` | 11 | This class contains data that defines a NurbCurve3d object. |
| `NurbCurve3dFitData` | 11 | This class contains the data returned by the NurbCurve3.FitData property. |
| `NurbSurface` | 24 | This .NET class wraps the AcGeNurbSurface ObjectARX class. |
| `NurbSurfaceDefinition` | 15 | This class contains the data returned by the NurbSurface.GetDefinition method. |
| `OffsetCurve2d` | 5 | This .NET class wraps the AcGeOffsetCurve2d ObjectARX class. |
| `OffsetCurve3d` | 6 | This .NET class wraps the AcGeOffsetCurve3d ObjectARX class. |
| `OffsetCurveExtensionType` | 0 | This enum gives the type of extension used in offset curve. |
| `OffsetSurface` | 12 | This .NET class wraps the AcGeOffsetSurface ObjectARX class. |
| `PlanarEntity` | 20 | This .NET class wraps the AcGePlanarEnt ObjectARX class. |
| `PlanarEquationCoefficients` | 5 | This class encapsulates the data returned by the PlanarEnt.getCoefficients() ... |
| `Plane` | 15 | This .NET class wraps the AcGePlane ObjectARX class. |
| `Point2d` | 29 | This class wraps AcGePoint2d ObjectARX class. |
| `Point3d` | 34 | This class wraps AcGePoint3d ObjectARX class. |
| `Point3dCollection` | 12 | This .NET class wraps the AcGePoint3dArray ObjectARX class. |
| `PointEntity2d` | 1 | This .NET class wraps the AcGePointEnt2d ObjectARX class. |
| `PointEntity3d` | 1 | This .NET class wraps the AcGePointEnt3d ObjectARX class. |
| `PointOnCurve2d` | 11 | This .NET class wraps the AcGePointOnCurve2d ObjectARX class. |
| `PointOnCurve3d` | 14 | This .NET class wraps the AcGePointOnCurve3d ObjectARX class. |
| `PointOnSurface` | 16 | This .NET class wraps the AcGePointOnSurface ObjectARX class. |
| `PolylineCurve2d` | 7 | This .NET class wraps the AcGePolyline2d ObjectARX class. |
| `PolylineCurve3d` | 7 | This .NET class wraps the AcGePolyline3d ObjectARX class. |
| `Position2d` | 5 | This .NET class wraps the AcGePosition2d ObjectARX class. |
| `Position3d` | 5 | This .NET class wraps the AcGePosition3d ObjectARX class. |
| `Ray2d` | 5 | This .NET class wraps the AcGeRay2d ObjectARX class. |
| `Ray3d` | 5 | This .NET class wraps the AcGeRay3d ObjectARX class. |
| `Scale2d` | 27 | This .NET class wraps AcGeScale2d ObjectARX class. |
| `Scale3d` | 28 | This .NET class wraps the AcGeScale3d ObjectARX class. |
| `Sphere` | 20 | This .NET class wraps the AcGeSphere ObjectARX class. |
| `SplineEntity2d` | 17 | This .NET class wraps the AcGeSplineEnt2d ObjectARX class. |
| `SplineEntity3d` | 17 | This .NET class wraps AcGeSplineEnt3d ObjectARX class. |
| `Surface` | 18 | This .NET class wraps the AcGeSurface ObjectARX class. |
| `SurfaceSurfaceIntersector` | 14 | This .NET class wraps the AcGeSurfSurfInt ObjectARX class. |
| `SurfaceSurfaceIntersectorConfiguration` | 0 | This .NET enum wraps the AcGe::ssiConfig ObjectARX enum. |
| `SurfaceSurfaceIntersectorConfigurations` | 11 | This class contains SurfaceSurfaceIntersectorConfiguration objects that descr... |
| `SurfaceSurfaceIntersectorType` | 0 | This .NET enum wraps the AcGe::ssiType ObjectARX enum. |
| `Tolerance` | 4 | This .NET class wraps AcGeTol ObjectARX class. |
| `Torus` | 23 | This .NET class wraps the AcGeTorus ObjectARX class. |
| `Vector2d` | 45 | This .NET class wraps the AcGeVector2d ObjectARX class. |
| `Vector3d` | 54 | This .NET class wraps the AcGeVector3d ObjectARX class. |

## GraphicsInterface

| Class | Members | Description |
|-------|---------|-------------|
| `ArcType` | 0 | This .NET class wraps the AcGiArcType ObjectARX class. |
| `AttenuationType` | 0 | This .NET class wraps the AttenuationType ObjectARX class. |
| `AutoTransform` | 0 | This .NET class wraps the AcGiMapper.AutoTransform ObjectARX class. |
| `ChannelFlags` | 0 | This .NET class wraps the ChannelFlags ObjectARX class. |
| `ClipBoundary` | 12 | This .NET class wraps the AcGiClipBoundary ObjectARX struct. |
| `ColorRGB` | 5 | This .NET class wraps the AcGiColorRGB ObjectARX class. |
| `ColorRGBA` | 7 | This .NET class wraps the AcGiColorRGBA ObjectARX class. |
| `CommonDraw` | 8 | This .NET class wraps the AcGiCommonDraw ObjectARX class. |
| `Context` | 11 | This .NET class wraps the AcGiContext ObjectARX class. |
| `ContextualColors` | 7 | This .NET class wraps the AcGiContextualColors ObjectARX class. |
| `DefaultLightingType` | 0 | This .NET enum wraps the AcGiViewportTraits::DefaultLightingType ObjectARX enum. |
| `DeviationType` | 0 | This .NET class wraps the AcGiDeviationType ObjectARX class. |
| `DistantLightTraits` | 6 | This .NET class wraps the AcGiDistantLightTraits ObjectARX class. |
| `Drawable` | 6 | This .NET class wraps the AcGiDrawable ObjectARX class. |
| `DrawableAttributes` | 0 | This .NET class wraps the AcGiDrawable::SetAttributesFlags ObjectARX enum. |
| `DrawableOverrule` | 6 | This .NET class wraps the ObjectARX class AcGiDrawableOverrule. |
| `DrawableTraits` | 4 | This .NET class wraps the AcGiDrawableTraits ObjectARX class. |
| `DrawableType` | 0 | This .NET class wraps the AcGiDrawable::DrawableType ObjectARX class. |
| `DrawFlags` | 0 | This .NET class wraps the AcGiSubEntityTraits::DrawFlags ObjectARX class. |
| `EdgeData` | 12 | This .NET class wraps the AcGiEdgeData ObjectARX class. |
| `ExtendedLightShape` | 0 | This .NET class wraps the AcGiShadowParameters2::ExtendedLightShape ObjectARX... |
| `ExteriorDaylightMode` | 0 | This .NET enum wraps the AcGiToneOperatorParameters::ExteriorDaylightMode Obj... |
| `FaceData` | 18 | This .NET class wraps the AcGiFaceData ObjectARX class. |
| `Fill` | 1 | This is class Autodesk.AutoCAD.GraphicsInterface.Fill. |
| `FillType` | 0 | This .NET enum wraps the AcGiFillType ObjectARX enum. |
| `FinalGatherMode` | 0 | This .NET enum wraps the AcGiMaterialTraits2::FinalGatherMode ObjectARX enum. |
| `FontDescriptor` | 12 | This .NET class wraps certain elements within the AcGiTextStyle ObjectARX class. |
| `FrontAndBackClipping` | 11 | This class encapsulates the data returned by the Viewport.getFrontAndBackClip... |
| `GdiDrawObject` | 3 | This .Net class wraps the ObjectARX class AcGiGdiDrawObject. |
| `GenericTexture` | 9 | This .NET class wraps the AcGiGenericTexture ObjectARX class. |
| `Geometry` | 35 | This .NET class wraps the AcGiGeometry ObjectARX class. |
| `GlobalIlluminationMode` | 0 | This .NET enum wraps the AcGiMaterialTraits2::GlobalIlluminationMode ObjectAR... |
| `Glyph` | 3 | This .NET class wraps the AcGiGlyph ObjectARX class. |
| `GradientBackgroundTraits` | 6 | This .NET class wraps the AcGiGradientBackgroundTraits ObjectARX class. |
| `GradientFill` | 6 | This is class Autodesk.AutoCAD.GraphicsInterface.GradientFill. |
| `GradientType` | 0 | This is record Autodesk.AutoCAD.GraphicsInterface.GradientType. |
| `GroundPlaneBackgroundTraits` | 6 | This .NET class wraps the AcGiGroundPlaneBackgroundTraits ObjectARX class. |
| `HatchPattern` | 2 | This is class Autodesk.AutoCAD.GraphicsInterface.HatchPattern. |
| `HatchPatternDefinition` | 7 | This is class Autodesk.AutoCAD.GraphicsInterface.HatchPatternDefinition. |
| `HighlightStyle` | 0 | This .NET enum is a wrapper for AcGiHighlightStyle. |
| `IBLBackgroundTraits` | 5 | This class enables IBL background definitions to be elaborated to AcGi implem... |
| `IlluminationModel` | 0 | This .NET class wraps the IlluminationModel ObjectARX class. |
| `ImageBackgroundTraits` | 8 | This .NET class wraps the AcGiImageBackgroundTraits ObjectARX class. |
| `ImageBGRA32` | 5 | This .NET class wraps the AcGiImageBGRA32 ObjectARX class. |
| `ImageFileTexture` | 7 | This .NET class wraps the AcGiImageFileTexture ObjectARX class. |
| `ImageOrg` | 0 | This .NET enum wraps the AcGiImageOrg ObjectARX enum. |
| `ImageSource` | 0 | This .NET enum wraps the AcGiViewportGeometry::ImageSource ObjectARX enum. |
| `ImageTexture` | 1 | This .NET class wraps the AcGiImageTexture ObjectARX class. |
| `LightAttenuation` | 8 | This .NET class wraps the AcGiLightAttenuation ObjectARX class. |
| `LightTraits` | 2 | This .NET class wraps the AcGiLightTraits ObjectARX class. |
| `Linetype` | 0 | This .NET class wraps the AcGiEdgeStyle::Linetype ObjectARX class. |
| `LuminanceMode` | 0 | This .NET class wraps the AcGiMaterialTraits2::luminanceMode ObjectARX class. |
| `MapChannel` | 0 | This .NET class wraps the AcGiVertexData::MapChannel ObjectARX class. |
| `MapFilter` | 0 | Represents the map filter types. |
| `Mapper` | 8 | This .NET class wraps the AcGiMapper ObjectARX class. |
| `MarbleTexture` | 11 | This .NET class wraps the AcGiMarbleTexture ObjectARX class. |
| `MaterialColor` | 6 | This .NET class wraps the AcGiMaterialColor ObjectARX class. |
| `MaterialDiffuseComponent` | 9 | This class gives the diffuse component of the material. |
| `MaterialMap` | 11 | This .NET class wraps the AcGiMaterialMap ObjectARX class. |
| `MaterialNormalMapComponent` | 10 | This class stores to a pointer the material map for the normal map channel of... |
| `MaterialOpacityComponent` | 9 | This class gives the opacity component of the material. |
| `MaterialRefractionComponent` | 9 | This class gives the refraction component of the material. |
| `MaterialSpecularComponent` | 10 | This class gives the specular component of the material. |
| `MaterialTexture` | 1 | This .NET class wraps the AcGiMaterialTexture ObjectARX class. |
| `MaterialTraits` | 23 | This .NET class wraps the AcGiMaterialTraits ObjectARX class. |
| `Method` | 0 | This .NET enum wraps the AcGiMaterialColor::Method ObjectARX enum. |
| `Mode` | 0 | This .NET enum wraps the AcGiMaterialTraits::Mode ObjectARX enum. |
| `NonEntityTraits` | 24 | This .NET class wraps the AcGiNonEntityTraits ObjectARX class. |
| `NormalMapMethod` | 0 | This .NET enum wraps the AcGiMaterialTraits2::NormalMapMethod enum. |
| `OrientationBehavior` | 0 | This enum defines the orientation transform behavior of transient graphics. |
| `OrientationType` | 0 | This .NET enum wraps the AcGiOrientationType ObjectARX enum. |
| `PhotographicExposureParameters` | 9 | Container class for all photographic exposure parameters. |
| `PixelBGRA32` | 8 | This .NET struct wraps the AcGiPixelBGRA32 ObjectARX class. |
| `PointLightTraits` | 7 | This .NET class wraps the AcGiPointLightTraits ObjectARX class. |
| `Polyline` | 5 | This .NET class wraps the ObjectARX AcGiPolyline Class. |
| `PolylineCollection` | 5 | This .NET class wraps the ObjectARX AcGiPolyline Class. |
| `PositionBehavior` | 0 | This enum defines the position transform behavior of transient graphics. |
| `ProceduralTexture` | 1 | This .NET class wraps the AcGiProceduralTexture ObjectARX class. |
| `ProceduralTextureType` | 0 | This .NET enum wraps the AcGiProceduralTexture::Type ObjectARX enum. |
| `Projection` | 0 | This .NET enum wraps the AcGiMapper::Projection ObjectARX enum. |
| `RapidRTFilterType` | 0 | Filter Type. |
| `RapidRTLightingMode` | 0 | Lighting Mode. |
| `RapidRTQuitCondition` | 0 | The enumeration to specify the quit condition. |
| `RapidRTRenderSettingsTraits` | 7 | Abstract interface class that controls all the rendering settings. |
| `RegenType` | 0 | This .NET enum wraps the AcGiRegenType ObjectARX enum. |
| `RenderEnvironmentTraits` | 8 | This .NET class wraps the AcGiRenderEnvironmentTraits ObjectARX class. |
| `RenderSettingsTraits` | 6 | This .NET class wraps the AcGiRenderSettingsTraits ObjectARX class. |
| `ScaleBehavior` | 0 | This enum defines the scale transform behavior of transient graphics. |
| `SelectionFlags` | 0 | This .NET enum is a wrapper for AcGiSubEntityTraits::SelectionFlags. |
| `ShadowFlags` | 0 | This .NET class wraps the ShadowFlags ObjectARX class. |
| `ShadowParameters` | 13 | This .NET class wraps the AcGiShadowParameters ObjectARX class. |
| `ShadowType` | 0 | This .NET enum wraps the AcGiShadowParameters::ShadowType ObjectARX enum. |
| `SkyBackgroundTraits` | 1 | This .NET class wraps the AcGiSkyBackgroundTraits ObjectARX class. |
| `SkyParameters` | 21 | This .NET class wraps the AcGiSkyParameters ObjectARX class. |
| `SolidBackgroundTraits` | 1 | This .NET class wraps the AcGiSolidBackgroundTraits ObjectARX class. |
| `Source` | 0 | This .NET class wraps the AcGiMaterialMap::Source ObjectARX class. |
| `SpotLightTraits` | 9 | This .NET class wraps the AcGiSpotLightTraits ObjectARX class. |
| `StandardLightTraits` | 4 | This .NET class wraps the AcGiStandardLightTraits ObjectARX class. |
| `SubEntityTraits` | 19 | This .NET class wraps the AcGiSubEntityTraits ObjectARX class. |
| `TextStyle` | 24 | This .NET class wraps the AcGiTextStyle ObjectARX class. |
| `Tiling` | 0 | This .NET enum wraps the AcGiMapper::Tiling ObjectARX enum. |
| `ToneOperatorParameters` | 15 | This .NET class wraps the AcGiToneOperatorParameters ObjectARX class. |
| `TransientDrawingMode` | 0 | This .NET enum wraps the AcGiTransientDrawingMode ObjectARX enum. |
| `TransientManager` | 8 | This .NET class wraps the AcGiTransientManager ObjectARX class. |
| `TransparencyMode` | 0 | This enum defines the transparency mode to display the image with. |
| `VariantType` | 0 | This .NET class wraps the AcGiVariant::VariantType ObjectARX class. |
| `VertexData` | 5 | This .NET class wraps the AcGiVertexData ObjectARX class. |
| `Viewport` | 19 | This .NET class wraps the AcGiViewport ObjectARX class. |
| `ViewportDraw` | 5 | This .NET class wraps the AcGiViewportDraw ObjectARX class. |
| `ViewportGeometry` | 4 | This .NET class wraps the AcGiViewportGeometry ObjectARX class. |
| `ViewportTraits` | 10 | This .NET class wraps the AcGiViewportTraits ObjectARX class. |
| `VisualStyle` | 12 | This .NET class wraps the AcGiVisualStyle ObjectARX class. |
| `VisualStyleOperation` | 0 | This .NET enum wraps the ObjectARX enum AcGiVisualStyleOperations::Operation. |
| `VisualStyleProperty` | 0 | This .NET class wraps the ObjectARX enum AcGiVisualStyleProperties::Property. |
| `VisualStyleTraits` | 1 | This .NET class wraps the AcGiVisualStyleTraits ObjectARX class. |
| `VisualStyleType` | 0 | This .NET class wraps the AcGiVisualStyle::Type ObjectARX class. |
| `VSDisplayShadowType` | 0 | This .NET class wraps the ObjectARX enum AcGiVisualStyleProperties.DisplaySha... |
| `VSDisplayStyles` | 0 | This .NET class wraps the ObjectARX bitfield enum AcGiVisualStyleProperties::... |
| `VSEdgeJitterAmount` | 0 | This .NET class wraps the ObjectARX enum AcGiVisualStyleProperties::EdgeJitte... |
| `VSEdgeLinePattern` | 0 | This .NET class wraps the ObjectARX enum AcGiVisualStyleProperties::EdgeLineP... |
| `VSEdgeModel` | 0 | This .NET class wraps the ObjectARX enum AcGiVisualStyleProperties::EdgeModel. |
| `VSEdgeModifiers` | 0 | This .NET class wraps the ObjectARX bitfield enum AcGiVisualStyleProperties::... |
| `VSEdgeStyles` | 0 | This .NET class wraps the ObjectARX bitfield enum AcGiVisualStyleProperties::... |
| `VSFaceColorMode` | 0 | This .NET class wraps the ObjectARX enum AcGiVisualStyleProperties::FaceColor... |
| `VSFaceLightingModel` | 0 | This .NET class wraps the ObjectARX enum AcGiVisualStyleProperties::FaceLight... |
| `VSFaceLightingQuality` | 0 | This .NET class wraps the ObjectARX enum AcGiVisualStyleProperties::FaceLight... |
| `VSFaceModifiers` | 0 | This .NET class wraps the ObjectARX bitfield enum AcGiVisualStyleProperties::... |
| `WebFileType` | 0 | This .NET class wraps the AcGiWebLightTraits::WebFileType ObjectARX class. |
| `WebLightTraits` | 7 | This .NET class wraps the AcGiWebLightTraits ObjectARX class. |
| `WebSymmetry` | 0 | This .NET class wraps the AcGiWebLightTraits::WebSymmetry ObjectARX class. |
| `WoodTexture` | 12 | This .NET class wraps the AcGiWoodTexture ObjectARX class. |
| `WorldDraw` | 1 | This .NET class wraps the AcGiWorldDraw ObjectARX class. |
| `WorldGeometry` | 2 | This .NET class wraps the AcGiWorldGeometry ObjectARX class. |

## GraphicsSystem

| Class | Members | Description |
|-------|---------|-------------|
| `CertificationData` | 0 | This is class Autodesk.AutoCAD.GraphicsSystem.CertificationData. |
| `ClientViewInfo` | 4 | This .NET class wraps the AcGsClientViewInfo ObjectARX class. |
| `Configuration` | 41 | This .NET class wraps the AcGsConfig ObjectARX class. |
| `DefaultLightingType` | 0 | Describes the number lights by default. |
| `DegradationChannel` | 0 | This .NET class wraps the AcGsConfig::DegradationChannel ObjectARX class. |
| `Device` | 14 | This .NET class wraps the AcGsDevice ObjectARX class. |
| `DriverInfo` | 5 | This class contains the Graphics system driver information. |
| `EffectListType` | 0 | This is record Autodesk.AutoCAD.GraphicsSystem.EffectListType. |
| `EffectStatus` | 6 | This .NET class wraps the EffectStatus ObjectARX structure. |
| `ErrorStatus` | 0 | This .NET enum wraps the GS::ErrorStatus ObjectARX enum. |
| `FeatureModeType` | 0 | This enumeration describes hardware feature configuration mode types. |
| `GraphicsKernel` | 2 | This .NET class wraps the AcGsGraphicsKernel ObjectARX class. |
| `Handedness` | 0 | This .NET enum wraps the AcGsConfig::Handedness ObjectARX enum. |
| `HighlightStyle` | 0 | This .NET enum wraps the GS::HighlightStyle ObjectARX enum. |
| `InvalidationHint` | 0 | This .NET enum wraps the AcGsModel::InvalidationHint ObjectARX enum. |
| `KernelDescriptor` | 0 | This wraps the AcGsKernelDescriptor class. |
| `LinePattern` | 0 | This .NET enum wraps the AcGs.LinePattern ObjectARX enum. |
| `LineWeight` | 0 | This is record Autodesk.AutoCAD.GraphicsSystem.LineWeight. |
| `Manager` | 27 | This .NET class wraps the AcGsManager ObjectARX class. |
| `Model` | 22 | This .NET class wraps the AcGsModel ObjectARX class. |
| `Node` | 1 | This .NET class wraps the AcGsNode ObjectARX class. |
| `Projection` | 0 | This .NET enum wraps the AcGiMapper::Projection ObjectARX enum. |
| `Quality` | 0 | This .NET class wraps the AcGsConfig::Quality ObjectARX class. |
| `RendererType` | 0 | This .NET enum wraps the AcGsDevice.RendererType ObjectARX enum. |
| `RenderType` | 0 | This .NET enum wraps the AcGsModel::RenderType ObjectARX enum. |
| `StereoParameters` | 3 | This class is a container for the GraphicsSystem.View.StereoParameters proper... |
| `View` | 73 | This .NET class wraps the View ObjectARX class. |
| `ViewEventArgs` | 2 | This is a container for the Autodesk.AutoCAD.GraphicsSystem.View object. |
| `ViewportBorderProperties` | 3 | This class is a container for the GraphicsSystem.View.ViewportBorderPropertie... |
| `ViewUpdateEventArgs` | 3 | Event args class to support Manager.ViewToBeUpdated and Manager.ViewWasUpdate... |
| `ViewUpdateFlags` | 0 | This enum defines view update flags, providing context to the view update rea... |

## LayerManager

| Class | Members | Description |
|-------|---------|-------------|
| `AndExpression` | 1 | This .NET class wraps the AcLyAndExpr ObjectARX class. |
| `LayerCollection` | 7 | This .NET class wraps the AcArray ObjectARX class. |
| `LayerFilter` | 17 | This .NET class wraps the AcLyLayerFilter ObjectARX class. |
| `LayerFilterCollection` | 7 | This .NET class wraps the AcArray ObjectARX class. |
| `LayerFilterDisplayImages` | 4 | This class encapsulates the information returned by the AcLyLayerFilter.getIm... |
| `LayerFilterTree` | 3 | This class encapsulates the root and current LayerFilter objects. |
| `LayerGroup` | 2 | This .NET class wraps the AcLyLayerGroup ObjectARX class. |
| `RelationalExpression` | 2 | This .NET class wraps the AcLyRelExpr ObjectARX class. |

## PlottingServices

| Class | Members | Description |
|-------|---------|-------------|
| `AppPlotStatus` | 0 | This enumeration wraps the AcPlHostAppServices::PlotStatus ObjectARX enum. |
| `BeginDocumentEventArgs` | 4 | This class encapsulates the plot-specific information required by the BeginDo... |
| `BeginPageEventArgs` | 3 | This class encapsulates the plot-specific information required by the BeginPa... |
| `BeginPlotEventArgs` | 2 | This class encapsulates the plot-specific information required by the BeginPl... |
| `CustomSizeResults` | 0 | This enumeration wraps the AcPlPlotInfoValidator::eCustomSizeResult ObjectARX... |
| `DeviceType` | 0 | This enumeration wraps the GS::DeviceType ObjectARX enumeration. |
| `DsdData` | 25 | This .NET class wraps the AcPlDSDData ObjectARX class. |
| `DsdEntry` | 9 | This .NET class wraps the AcPlDSDEntry ObjectARX class. |
| `DsdEntryCollection` | 8 | This .NET class wraps the AcPlDSDEntries ObjectARX class. |
| `Dwf3dOptions` | 2 | This .NET class wraps the AcPl3DDwfOptions ObjectARX struct. |
| `EndDocumentEventArgs` | 2 | This class encapsulates the plot-specific information required by the EndDocu... |
| `EndPageEventArgs` | 2 | This class encapsulates the plot-specific information required by the EndPage... |
| `EndPlotEventArgs` | 2 | This class encapsulates the plot-specific information required by the EndPlot... |
| `HostAppServices` | 2 | This .NET class wraps the AcPlHostAppServices ObjectARX class. |
| `MatchingPolicy` | 0 | This .NET class wraps the MatchingPolicy ObjectARX class. |
| `MediaBounds` | 12 | This class provides properties that describe the boundaries of the media in t... |
| `MergeStatus` | 0 | This .NET class wraps the AcPlPlotInfo::MergeStatus ObjectARX enum. |
| `PlotCancelStatus` | 0 | This .NET class wraps the PlotCancelStatus ObjectARX class. |
| `PlotConfig` | 16 | This .NET class wraps the AcPlPlotConfig ObjectARX class. |
| `PlotConfigInfo` | 5 | This .NET class wraps the AcPlPlotConfigInfo ObjectARX class. |
| `PlotConfigInfoCollection` | 3 | This .NET class wraps the AcArray > ObjectARX class. |
| `PlotConfigManager` | 5 | This .NET class wraps the AcPlPlotConfigManager ObjectARX class. |
| `PlotEngine` | 9 | This .NET class wraps the AcPlPlotEngine ObjectARX class. |
| `PlotFactory` | 2 | This .NET class wraps the AcPlPlotFactory ObjectARX class. |
| `PlotInfo` | 8 | This .NET class wraps the AcPlPlotInfo ObjectARX class. |
| `PlotInfoValidator` | 10 | This .NET class wraps the AcPlPlotInfoValidator ObjectARX class. |
| `PlotLogger` | 15 | This .NET class wraps the AcPlPlotLogger ObjectARX class. |
| `PlotMessageIndex` | 0 | This enumeration wraps the AcPlPlotProgressDialog::PlotMSGIndex ObjectARX enum. |
| `PlotPageInfo` | 1 | This .NET class wraps the AcPlPlotPageInfo ObjectARX class. |
| `PlotProgress` | 13 | This .NET class wraps the AcPlPlotProgress ObjectARX class. |
| `PlotProgressDialog` | 7 | This .NET class wraps the AcPlPlotProgressDialog ObjectARX class. |
| `PlotReactorManager` | 8 | This .NET class wraps the AcPlPlotReactorMgr ObjectARX class. |
| `PlotToFileCapability` | 0 | This .NET enum wraps the PlotToFileCapability ObjectARX enum. |
| `PreviewEndPlotInfo` | 2 | This .NET class wraps the ACPL_PREVIEWENDPLOT ObjectARX class. |
| `PreviewEndPlotStatus` | 0 | This enumeration wraps the PreviewStatus ObjectARX enum. |
| `PreviewEngineFlags` | 0 | This .NET class wraps the AcPlPlotFactory::PreviewEngineFlags ObjectARX class. |
| `ProcessPlotState` | 0 | This .NET class wraps the AcPlPlotFactory::ProcessPlotState ObjectARX class. |
| `RefreshCode` | 0 | This .NET enum wraps the AcPlPlotConfigManager.RefreshCode ObjectARX enum. |
| `SheetCancelStatus` | 0 | This .NET enum wraps the PlotProgress::SheetCancelStatus ObjectARX enum. |
| `SheetType` | 0 | This .NET enum wraps the AcPlDSDEntry::SheetType ObjectARX enum. |
| `StdConfiguration` | 0 | This enumeration wraps the AcPlPlotConfigManager::StdConfigs ObjectARX enum. |

## Publishing

| Class | Members | Description |
|-------|---------|-------------|
| `AboutToBeginBackgroundPublishingEventArgs` | 3 | This class provides data for the AboutToBeginBackgroundPublishing event. |
| `AboutToBeginPublishingEventArgs` | 4 | This class provides data for the AboutToBeginPublishing event. |
| `BeginAggregationEventArgs` | 5 | This class provides data for the BeginAggregation event. |
| `BeginPublishingSheetEventArgs` | 3 | This class provides data for the BeginPublishingSheet event. |
| `Dwf3dNavigationTreeNode` | 7 | This .NET class wraps the Ac3dDwfNavTreeNode ObjectARX class. |
| `Dwf3dNavigationTreeNodeCollection` | 3 | This class contains a collection of Dwf3dNavigationTreeNode objects. |
| `DwfNode` | 3 | This class is similar to the AcDMMNode ObjectARX class. |
| `EPlotAttribute` | 5 | This class is a container for EPlot attributes. |
| `EPlotAttributeCollection` | 7 | This class contains a collection of Publishing.EPlotAttribute objects. |
| `EPlotProperty` | 9 | This .NET class corresponds to the AcDMMEPlotProperty ObjectARX class. |
| `EPlotPropertyBag` | 6 | This .NET class corresponds to the AcDMMEPlotProperties ObjectARX class. |
| `EPlotPropertyCollection` | 7 | This class contains a collection of EPlotPropertyobjects. |
| `EPlotResource` | 4 | This .NET class corresponds to the AcDMMResourceInfo ObjectARX class. |
| `OptionsDialogResult` | 3 | This class represents the return value of the Publisher.ShowDwfOptionsDialog ... |
| `PublishEntityEventArgs` | 18 | This class provides data for the PublishEntity event. |
| `Publisher` | 31 | This .NET class implements events defined by the AcDMMReactor, AcPublishReact... |
| `PublishEventArgs` | 4 | This class provides data for the Publish event. |
| `PublishSheetEventArgs` | 55 | This class provides data for the PublishSheet event. |
| `PublishUIEventArgs` | 4 | This class provides data for the PublishUI event. |

## Ribbon

| Class | Members | Description |
|-------|---------|-------------|
| `ArrayDataSource` | 3 | This is class Autodesk.AutoCAD.Ribbon.ArrayDataSource. |
| `BlockImageCache` | 0 | This is class Autodesk.AutoCAD.Ribbon.BlockImageCache. |
| `BothTrueSystemVariablesToIsEnableConverter` | 2 | This is class Autodesk.AutoCAD.Ribbon.BothTrueSystemVariablesToIsEnableConver... |
| `CachedImageConverter` | 3 | This is class Autodesk.AutoCAD.Ribbon.CachedImageConverter. |
| `CachedImageMultiToSingleConverter` | 3 | This is class Autodesk.AutoCAD.Ribbon.CachedImageMultiToSingleConverter. |
| `ColorThemeConverter` | 2 | This is class Autodesk.AutoCAD.Ribbon.ColorThemeConverter. |
| `DimStyleImageProvider` | 0 | This is class Autodesk.AutoCAD.Ribbon.DimStyleImageProvider. |
| `DynamicLargeIconConverter` | 4 | This is class Autodesk.AutoCAD.Ribbon.DynamicLargeIconConverter. |
| `EnableCenterLayerProperty` | 2 | This class is used to determine whether the Center Layer control is available... |
| `ExtensionMethod` | 0 | This is class Autodesk.AutoCAD.Ribbon.ExtensionMethod. |
| `FocusableDoubleToStringConverter` | 2 | This is class Autodesk.AutoCAD.Ribbon.FocusableDoubleToStringConverter. |
| `GalleryImageCache` | 6 | This is class Autodesk.AutoCAD.Ribbon.GalleryImageCache. |
| `GalleryNamedImage` | 6 | This is class Autodesk.AutoCAD.Ribbon.GalleryNamedImage. |
| `GalleryNonCacheableImage` | 6 | This is class Autodesk.AutoCAD.Ribbon.GalleryNonCacheableImage. |
| `GeomapRibbonDataBoundDropDown` | 1 | This is class Autodesk.AutoCAD.Ribbon.GeomapRibbonDataBoundDropDown. |
| `GetFileName` | 2 | This is class Autodesk.AutoCAD.Ribbon.GetFileName. |
| `GetFileNameWithExt` | 2 | This is class Autodesk.AutoCAD.Ribbon.GetFileNameWithExt. |
| `GetFolderPath` | 2 | This is class Autodesk.AutoCAD.Ribbon.GetFolderPath. |
| `HighlightVisibility` | 3 | This is class Autodesk.AutoCAD.Ribbon.HighlightVisibility. |
| `IImageCache` | 1 | This is class Autodesk.AutoCAD.Ribbon.IImageCache. |
| `InactiveTextColorConverter` | 2 | This is class Autodesk.AutoCAD.Ribbon.InactiveTextColorConverter. |
| `KeepSelectionConverter` | 2 | This is class Autodesk.AutoCAD.Ribbon.KeepSelectionConverter. |
| `MLeaderStyleImageProvider` | 0 | This is class Autodesk.AutoCAD.Ribbon.MLeaderStyleImageProvider. |
| `NegateIsDependentConverter` | 2 | This is class Autodesk.AutoCAD.Ribbon.NegateIsDependentConverter. |
| `NullToVariesConverter` | 2 | This is class Autodesk.AutoCAD.Ribbon.NullToVariesConverter. |
| `NullToVisibilityConverter` | 2 | This is class Autodesk.AutoCAD.Ribbon.NullToVisibilityConverter. |
| `ReadOnlyPropertyBridge` | 5 | This is class Autodesk.AutoCAD.Ribbon.ReadOnlyPropertyBridge. |
| `RGBColorToColorStringConverter` | 2 | This class is used to convert a color (RGB, AutoCAD, or OS) value to a named ... |
| `Ribbon2DViewStyleCombo` | 1 | This is class Autodesk.AutoCAD.Ribbon.Ribbon2DViewStyleCombo. |
| `RibbonCommandButton` | 5 | This class represents command buttons within the ribbon. |
| `RibbonPaletteSet` | 20 | This class represents a ribbon palette set. |
| `RibbonServices` | 3 | This class creates an object which assists the ribbon palette class by provid... |
| `RibbonUtilContent` | 19 | This class creates a utility object which assists with the ribbon palette class. |
| `ShowNewHighlights` | 2 | Used to determine whether ribbon controls, associated with a command that was... |
| `TableCellStyleImageProvider` | 0 | This is class Autodesk.AutoCAD.Ribbon.TableCellStyleImageProvider. |
| `TableStyleImageProvider` | 0 | This is class Autodesk.AutoCAD.Ribbon.TableStyleImageProvider. |
| `UpdateArrayConverter` | 2 | This is class Autodesk.AutoCAD.Ribbon.UpdateArrayConverter. |
| `VetoDetViewSelectionConverter` | 2 | This is class Autodesk.AutoCAD.Ribbon.VetoDetViewSelectionConverter. |
| `VetoSecViewSelectionConverter` | 2 | This is class Autodesk.AutoCAD.Ribbon.VetoSecViewSelectionConverter. |
| `ViewImageCache` | 0 | This class is used to return the image of one or more named views. |

## Runtime

| Class | Members | Description |
|-------|---------|-------------|
| `AngularUnitFormat` | 0 | This enum indexes the available formats for expressing angular units. |
| `CommandClassAttribute` | 1 | This custom attribute class is used to mark a type as the application's comma... |
| `CommandFlags` | 0 | Members of this enumeration represent values that can be passed as the comman... |
| `CommandMethodAttribute` | 14 | This class marks an instance or static function as a command. |
| `Converter` | 12 | This class converts angular and distance numerical values to string values, a... |
| `DeferredAssemblyLoadEventArgs` | 3 | This is class Autodesk.AutoCAD.Runtime.DeferredAssemblyLoadEventArgs. |
| `DeferredAssemblyLoadEventHandler` | 0 | This is type Autodesk.AutoCAD.Runtime.DeferredAssemblyLoadEventHandler. |
| `Dictionary` | 19 | This .NET class wraps the AcRxDictionary ObjectARX class. |
| `DisposableWrapper` | 7 | This class implements the IDisposable interface and is the common base class ... |
| `DistanceUnitFormat` | 0 | This enum indexes the available formats for expressing distance units. |
| `DynamicLinker` | 17 | This .NET class wraps the AcRxDynamicLinker ObjectARX class. |
| `DynamicLinkerEventArgs` | 2 | . |
| `EnvVarExistsConditionAttribute` | 2 | This is class Autodesk.AutoCAD.Runtime.EnvVarExistsConditionAttribute. |
| `ErrorStatus` | 0 | Defines Acad error statuses. |
| `Exception` | 2 | This class provides a container for an ObjectARX Acad.ErrorStatus enumerator ... |
| `ExtensionApplicationAttribute` | 1 | This class defines a custom attribute that marks an assembly as an ObjectDBX/... |
| `ExtensionLoader` | 3 | Class used to load an extension, the caller can supply an alternative Extensi... |
| `ExtractionType` | 0 | Specifies the extraction type: outline or floorplan. |
| `ExtractOption` | 0 | Specifies the extraction types. |
| `FileExistsConditionAttribute` | 2 | This class defines a custom attribute that marks an assembly if the file exists. |
| `FileHasClosedEventHandler` | 0 | A delegate implemented by observers that are interested in file closing events. |
| `FileOpenAbortedEventHandler` | 0 | A delegate implemented by observers that are interested in aborted file openi... |
| `FileOperations` | 3 | This .NET class wraps the AcDbFileOperationReactor ObjectARX class which is u... |
| `FileOperationsEventArgs` | 7 | Contains file operations event data. |
| `FileWillOpenEventHandler` | 0 | A delegate implemented by observers that are interested in file opening events. |
| `IExtensionApplication` | 2 | This is class Autodesk.AutoCAD.Runtime.IExtensionApplication. |
| `IJavaScriptCallable` | 1 | This is class Autodesk.AutoCAD.Runtime.IJavaScriptCallable. |
| `IMenuItem` | 8 | This is class Autodesk.AutoCAD.Runtime.IMenuItem. |
| `Interop` | 10 | This class provides interoperability capabilities for managed classes. |
| `IPointCloudExtractionProgressCallback` | 6 | Specifies the call for the point cloud line extraction process. |
| `JavaScriptCallbackAttribute` | 2 | This is class Autodesk.AutoCAD.Runtime.JavaScriptCallbackAttribute. |
| `JavaScriptClassAttribute` | 1 | This is class Autodesk.AutoCAD.Runtime.JavaScriptClassAttribute. |
| `LispDataType` | 0 | This class enumerates the valid Lisp data types. |
| `LispFunctionAttribute` | 8 | This class extends the Attribute and ICommandLine interfaces. |
| `Marshaler` | 7 | This class provides utility methods for converting bitmaps and subentity path... |
| `ModuleLoadAbortedEventHandler` | 0 | This is type Autodesk.AutoCAD.Runtime.ModuleLoadAbortedEventHandler. |
| `ModuleLoadedEventHandler` | 0 | This is type Autodesk.AutoCAD.Runtime.ModuleLoadedEventHandler. |
| `ModuleLoadingEventHandler` | 0 | This is type Autodesk.AutoCAD.Runtime.ModuleLoadingEventHandler. |
| `ModuleUnloadAbortedEventHandler` | 0 | This is type Autodesk.AutoCAD.Runtime.ModuleUnloadAbortedEventHandler. |
| `ModuleUnloadedEventHandler` | 0 | This is type Autodesk.AutoCAD.Runtime.ModuleUnloadedEventHandler. |
| `ModuleUnloadingEventHandler` | 0 | This is type Autodesk.AutoCAD.Runtime.ModuleUnloadingEventHandler. |
| `Overrule` | 10 | This .NET class wraps the ObjectARX class AcRxOverrule. |
| `PerDocumentClassAttribute` | 1 | This custom attribute class is used to mark a type so that an instance of tha... |
| `PointCloudExtractor` | 3 | This wraps the AcPointCloudExtractor, which can extract point cloud in a plan... |
| `PointCloudExtractResult` | 0 | Provides the point cloud line extraction result. |
| `ProfileCurve2d` | 7 | This wraps the profile curve2d, which is the output of basic elements of poin... |
| `ProfileCurveType` | 0 | Specifies the extraction curve type. |
| `ProgressMeter` | 5 | This .NET class wraps the AcDbHostApplicationProgressMeter ObjectARX class. |
| `Registry` | 4 | This is class Autodesk.AutoCAD.Runtime.Registry. |
| `RegistryKey` | 24 | This is class Autodesk.AutoCAD.Runtime.RegistryKey. |
| `RuntimeSystem` | 3 | This class initializes the application host services and the runtime factorie... |
| `RXClass` | 14 | This .NET class wraps the AcRxClass ObjectARX class. |
| `RXObject` | 7 | This .NET class wraps the AcRxObject ObjectARX class. |
| `SecuredApplicationAttribute` | 5 | This attribute is used to grant access to ObjectDBX. |
| `SynchronizationContext` | 4 | This is class Autodesk.AutoCAD.Runtime.SynchronizationContext. |
| `SystemObjects` | 3 | This class provides access to the Class Dictionary, Service Dictionary, and D... |
| `SystemVariableEnumerator` | 4 | This class provides a way to iterator over all of the public system variables... |
| `Variable` | 13 | Represents a variable in the system. |
| `VariableChangedEventArgs` | 2 | Provides more information in conjunction with AcRxVariableReactor::changed ev... |
| `VariableChangedEventHandler` | 0 | A delegate implemented by observers that are interested in variable changed e... |
| `VariableChangingEventArgs` | 4 | Contains variable changing event data. |
| `VariableChangingEventHandler` | 0 | A delegate implemented by observers that are interested in variable changing ... |
| `Variables` | 5 | A singleton instance of this collection represents all variables in the system. |
| `WrapperAttribute` | 2 | This class defines an attribute that identifies the corresponding wrapped Obj... |

## Windows

| Class | Members | Description |
|-------|---------|-------------|
| `Activity` | 20 | This is class Autodesk.AutoCAD.Windows.Activity. |
| `Activity_Generic` | 9 | This is class Autodesk.AutoCAD.Windows.Activity_Generic. |
| `ActivityArgument` | 5 | This is class Autodesk.AutoCAD.Windows.ActivityArgument. |
| `ActivityStatus` | 0 | This is record Autodesk.AutoCAD.Windows.ActivityStatus. |
| `AnalyticInfo` | 2 | This class is used to access information related to analytics. |
| `AutomationDataGridView` | 0 | This is class Autodesk.AutoCAD.Windows.AutomationDataGridView. |
| `ChildItemVisibilityUpdateCompletedEvent` | 0 | A delegate implemented by observers that are interested in child item visibil... |
| `ChildItemVisiblityChangedEvent` | 0 | A delegate implemented by observers that are interested in child item visibil... |
| `ChildItemVisiblityChangedEventArgs` | 2 | This class provides data for the ChildItemVisiblityChangedEvent event. |
| `ColorComboBox` | 18 | This is class Autodesk.AutoCAD.Windows.ColorComboBox. |
| `ColorDialog` | 3 | This class represents a dialog box that allows the user to choose a color. |
| `ColorItem` | 19 | This is class Autodesk.AutoCAD.Windows.ColorItem. |
| `ColorItemCollection` | 0 | This is class Autodesk.AutoCAD.Windows.ColorItemCollection. |
| `ColorItemConverter` | 4 | This is class Autodesk.AutoCAD.Windows.ColorItemConverter. |
| `ColorListBox` | 0 | This is class Autodesk.AutoCAD.Windows.ColorListBox. |
| `ColorListBoxItem` | 0 | This is class Autodesk.AutoCAD.Windows.ColorListBoxItem. |
| `ContextMenuExtension` | 2 | This type allows users to extend various context (shortcut) menus in AutoCAD. |
| `DefaultPane` | 0 | This .NET enum wraps the AcDefaultPane ObjectARX enum. |
| `DockSides` | 0 | This class represents values that indicate the current docked site or the pot... |
| `DocumentWindow` | 8 | Wrapper (wraps AcApDocWindow). |
| `DrawingDocumentWindow` | 1 | Wrapper (wraps AcApDwgDocWindow). |
| `DropTarget` | 1 | Applications derive from this class to implement custom drag-and-drop behavio... |
| `IconType` | 0 | This .NET enum wraps the possible values returned by the AcTrayItemBubbleWind... |
| `InfoCenter` | 7 | This class manages the InfoCenter Manager and connects it with the InfoCenter... |
| `IsChildValidHandler` | 0 | A delegate implemented by observers that are interested in validating child i... |
| `LinetypeDialog` | 3 | This class represents a dialog box that allows the user to choose a linetype. |
| `LineWeightDialog` | 3 | This class represents a dialog box that allows the user to choose a lineweight. |
| `LocationChangingEventArgs` | 2 | This is class Autodesk.AutoCAD.Windows.LocationChangingEventArgs. |
| `Menu` | 1 | This is the base class for various menu-like types. |
| `MenuItem` | 8 | This class holds information related to a menu item. |
| `MenuItemCollection` | 13 | This collection contains MenuItem objects. |
| `OpenFileDialog` | 3 | This class represents a dialog box that allows the user to choose a file. |
| `OpenFileOrFolderDialog` | 3 | This is class Autodesk.AutoCAD.Windows.OpenFileOrFolderDialog. |
| `Palette` | 2 | This .NET class wraps the CAdUiPalette ObjectARX class. |
| `PaletteActivatedEventArgs` | 3 | This class provides data for the PaletteActivated event. |
| `PaletteAddContextMenuEventArgs` | 4 | This class provides data for the PaletteAddContextMenu event. |
| `PaletteEnterSizeMoveEventArgs` | 2 | This is class Autodesk.AutoCAD.Windows.PaletteEnterSizeMoveEventArgs. |
| `PalettePersistEventArgs` | 2 | This class provides data for the PalettePersist event. |
| `PaletteSet` | 48 | This .NET class wraps the AduiPaletteSet ObjectARX class. |
| `PaletteSetDockSite` | 2 | This is class Autodesk.AutoCAD.Windows.PaletteSetDockSite. |
| `PaletteSetFocusedEventArgs` | 0 | This is class Autodesk.AutoCAD.Windows.PaletteSetFocusedEventArgs. |
| `PaletteSetSizeEventArgs` | 5 | This class provides event parameters related to the size-setting events in th... |
| `PaletteSetStateEventArgs` | 2 | This class provides data for the PaletteSetState event. |
| `PaletteSetStyles` | 0 | This class represents palette set styles. |
| `PaletteSetTitleBarLocation` | 0 | This enum represents values indicating the title bar location for a palette set. |
| `Pane` | 5 | This .NET class wraps the AcPane ObjectARX class. |
| `PaneCollection` | 12 | This class represents a collection of panes. |
| `PaneStyles` | 0 | This .NET enum wraps the possible values returned by the AcPane.GetStyle() Ob... |
| `PlotStyleDialog` | 3 | This class represents a dialog box that allows the user to choose a plot style. |
| `QATItemCollection` | 1 | This collection represents the items on the Quick Access toolbar (QAT). |
| `SaveFileDialog` | 2 | This class represents a dialog box that allows the user to choose a file. |
| `SizeChangingEventArgs` | 2 | This is class Autodesk.AutoCAD.Windows.SizeChangingEventArgs. |
| `StateEventIndex` | 0 | This enum indexes various palette set states. |
| `StatusBar` | 7 | This .NET class wraps the AcApStatusBar ObjectARX class. |
| `StatusBarItem` | 9 | This .NET class wraps the AcStatusBarItem ObjectARX class. |
| `StatusBarMouseDownEventArgs` | 4 | This class provides event parameters related to the mouse-down events in the ... |
| `ToggleAblePopup` | 1 | This is class Autodesk.AutoCAD.Windows.ToggleAblePopup. |
| `TrayItem` | 3 | This .NET class wraps the AcTrayItem ObjectARX class. |
| `TrayItemBubbleWindow` | 7 | This .NET class wraps the AcTrayItemBubbleWindowControl ObjectARX class. |
| `TrayItemBubbleWindowClosedEventArgs` | 1 | This class provides data for the TrayItemBubbleWindow.Closed event. |
| `TrayItemBubbleWindowCloseReason` | 0 | This .NET enum wraps an AcTrayItemBubbleWindowControl ObjectARX enum. |
| `TrayItemCollection` | 12 | This class represents a collection of TrayItem objects. |
| `VirtualizingWrapPanel` | 30 | This is class Autodesk.AutoCAD.Windows.VirtualizingWrapPanel. |
| `Visuals` | 3 | This class represents various reusable visuals of the AutoCAD editor. |
| `Window` | 10 | This class represents an operating system window. |
| `WindowExtension` | 0 | This is class Autodesk.AutoCAD.Windows.WindowExtension. |
| `WindowPositionChangedEventArgs` | 3 | This is class Autodesk.AutoCAD.Windows.WindowPositionChangedEventArgs. |
| `WPFDocumentWindow` | 1 | Class used for creating WPF based document window. |

## Windows.BGPublish

| Class | Members | Description |
|-------|---------|-------------|
| `BgPublish` | 2 | This class is related to the Multi-AcCoreConsole background publishing process. |

## Windows.ToolPalette

| Class | Members | Description |
|-------|---------|-------------|
| `AccessRight` | 0 | This .NET class wraps the AccessRight ObjectARX class. |
| `Catalog` | 1 | This .NET class wraps the AcTcCatalog ObjectARX class. |
| `CatalogItem` | 150 | This .NET class wraps the AcTcCatalogItem ObjectARX class. |
| `CatalogItemCollection` | 5 | This collection provides a container for catalog items. |
| `CatalogItemType` | 0 | This .NET class wraps the CatalogItemType ObjectARX class. |
| `CatalogSet` | 8 | This .NET class wraps the AcTcCatalogSet ObjectARX class. |
| `CatalogTypeFlags` | 0 | This .NET enum wraps the AcTc::CatalogType ObjectARX enum. |
| `Category` | 1 | This .NET class wraps the AcTcCategory ObjectARX class. |
| `ContextMenuMode` | 0 | This enum defines contexts from which a tool palette context menu might be la... |
| `CustomToolBase` | 19 | This abstract class defines a general custom tool that can be used to impleme... |
| `DownloadFlags` | 0 | This .NET enum wraps the AcTc.DownloadOption ObjectARX enum. |
| `DrawImageOption` | 0 | This enum defines possible styles that can be used to render an image in a to... |
| `ExecutionContext` | 0 | This .NET class wraps the ExecutionContext ObjectARX class. |
| `FlyoutEntryAttribute` | 1 | This attribute identifies flyout entries. |
| `IAcadStockTool` | 1 | This .NET class wraps the IAcadStockTool ObjectARX class. |
| `IAcadTool` | 7 | This .NET class wraps the IAcadTool ObjectARX class. |
| `IAcadToolContextMenu` | 0 | This .NET class wraps the IAcadToolContextMenu ObjectARX class. |
| `IAcadToolDragSource` | 1 | This .NET class wraps the IAcadToolDragSource ObjectARX class. |
| `IAcadToolDropTarget` | 1 | This .NET class wraps the IAcadToolDropTarget ObjectARX class. |
| `IAcadToolFlyoutShape` | 0 | This .NET class wraps the IAcadToolFlyoutShape ObjectARX class. |
| `IAcadToolProperties` | 15 | This .NET class wraps the IAcadToolProperties ObjectARX class. |
| `IAcPiCategorizeProperties` | 0 | This .NET class wraps the IAcPiCategorizeProperties ObjectARX class. |
| `IAcPiPropertyDisplay` | 0 | This .NET class wraps the IAcPiPropertyDisplay ObjectARX class. |
| `IAcPiPropertyUnspecified` | 0 | This .NET class wraps the IAcPiPropertyUnspecified ObjectARX class. |
| `IDropTarget` | 1 | This class provides .NET access to the IDropTarget COM interface. |
| `Image` | 14 | This .NET class wraps the AcTcImage ObjectARX class. |
| `ImageInfo` | 4 | This .NET class wraps the ACTC_IMAGE_INFO ObjectARX struct. |
| `ImageList` | 8 | This .NET class wraps the AcTcImageList ObjectARX class. |
| `ImageOptionFlags` | 0 | Image option flags. |
| `ImageType` | 0 | This .NET enum wraps the ImageType ObjectARX enum. |
| `IOPMPropertyDialog` | 0 | This .NET class wraps the IOPMPropertyDialog ObjectARX class. |
| `IOPMPropertyExtension` | 0 | This .NET class wraps the IOPMPropertyExtension ObjectARX class. |
| `IPerPropertyBrowsing` | 0 | IPerPropertyBrowsing is a standard Microsoft interface. |
| `ItemOptionFlags` | 0 | This .NET enum wraps the AcTc.ItemOption ObjectARX enum. |
| `LoadFlags` | 0 | This .NET enum wraps the AcTc.LoadOption ObjectARX enum. |
| `Package` | 1 | This .NET class wraps the AcTcPackage ObjectARX class. |
| `Palette` | 1 | This .NET class wraps the AcTcPalette ObjectARX class. |
| `PerPropertyBrowsingEntryAttribute` | 6 | This class encapsulates properties of IPerPropertyBrowsing objects implemente... |
| `POINTL` | 0 | This .NET struct wraps the POINTL struct of the Windows API. |
| `RefreshFlags` | 0 | This .NET enum wraps the AcTc.RefreshOption ObjectARX enum. |
| `ReturnStatus` | 0 | This enum lists possible return status values for tool palette context menus. |
| `SaveFlags` | 0 | This .NET enum wraps the AcTc.SaveOption ObjectARX enum. |
| `Scheme` | 9 | This .NET class wraps the AcTcScheme ObjectARX class. |
| `SchemeCollection` | 7 | This collection encapsulates the schemes currently owned by the ToolPaletteMa... |
| `StockTool` | 9 | This .NET class wraps the AcTcStockTool ObjectARX class. |
| `TargetProductInfo` | 5 | This .NET class wraps the ACTC_TARGET_PRODUCT_INFO ObjectARX struct. |
| `Tool` | 13 | This .NET class wraps the AcTcTool ObjectARX class. |
| `ToolAttribute` | 3 | This class contains a tool's name and the name of its image. |
| `ToolEditFlags` | 0 | This enum lists types of tool edit operations. |
| `ToolPaletteManager` | 15 | This .NET class wraps the AcTcManager ObjectARX class. |
| `ToolType` | 0 | This .NET enum wraps the ToolType ObjectARX enum. |

## Windows

| Class | Members | Description |
|-------|---------|-------------|
| `ActiveTaskDialog` | 22 | This class is used to modify the displayed task dialog from a callback handler. |
| `ApplicationMenu` | 6 | The ApplicationMenu class is used to manage the main menu of the application. |
| `ApplicationMenuItem` | 10 | The ApplicationMenuItem class is used to manage a single menu item and its su... |
| `ApplicationMenuItemCollection` | 0 | Collection class for ApplicationMenuItem objects. |
| `ComponentManager` | 13 | The class ComponentManager is used to access and manage the global objects an... |
| `DisplayDeviceInfo` | 0 | Provides information about a display device on current system. |
| `DocumentGroupByItems` | 0 | This is record Autodesk.Windows.DocumentGroupByItems. |
| `DocumentItem` | 3 | The DocumentItem class is used to encapsulate open and recent documents in th... |
| `DocumentItemCollection` | 0 | Collection class for ApplicationMenuItem objects. |
| `DocumentItemToolTipAttributes` | 0 | This is record Autodesk.Windows.DocumentItemToolTipAttributes. |
| `DoubleFuzzyComparer`1` | 0 | Provides a base class for implementations of the interface with a tolerance r... |
| `DpiValueComparer` | 0 | Compares two objects. |
| `GalleryDisplayMode` | 0 | This enum is used by the RibbonGallery to control the display mode. |
| `MenuContent` | 1 | The class MenuContent is used to manage the content of the application menu. |
| `PreviewToolTip` | 2 | This class implements the standard preview tooltip, which can be used for sho... |
| `ProgressBarSource` | 1 | The data source of the Progress Bar widget control. |
| `ProgressBarState` | 0 | Notification flags used in a task dialog callback. |
| `PropertyValuePair` | 3 | This class is used to store property-value pairs to be used by PreviewToolTip. |
| `PropertyValuePairCollection` | 0 | Collection class for PropertyValuePair objects. |
| `RibbonButton` | 4 | This class is used to create a button in the ribbon. |
| `RibbonChecklistButton` | 0 | This class is used to support the Checklist button in a ribbon. |
| `RibbonCombo` | 9 | This class is used to create a combo box in a ribbon. |
| `RibbonCommandItem` | 3 | This class implements command support for ribbon items. |
| `RibbonCommandItemCollection` | 0 | Collection class for RibbonCommandItem objects. |
| `RibbonControl` | 21 | This class controls the visual aspects of a ribbon. |
| `RibbonForm` | 0 | This class is used to create forms in the ribbon. |
| `RibbonGallery` | 2 | This class is used to create a gallery in a ribbon. |
| `RibbonHwnd` | 0 | This class is used to host a Win32 control in ribbon panel. |
| `RibbonImageSize` | 0 | This enumeration specifies the size of the image in the drop-down list box in... |
| `RibbonItem` | 25 | This class is used to represent all the items in a ribbon. |
| `RibbonItemCollection` | 2 | This is a collection class for the RibbonItem objects. |
| `RibbonItemControl` | 0 | This class implements the standard support necessary for custom ribbon items. |
| `RibbonItemControlBase` | 0 | Base class for RibbonItemControl class. |
| `RibbonItemEnumerator` | 3 | The class RibbonItemEnumerator is used to recursively enumerate all the ribbo... |
| `RibbonItemEventArgs` | 1 | Event arguments class for the RibbonItem.Initialized event. |
| `RibbonItemResizeStyles` | 0 | This enum is used to specify how the ribbon item should be resized to recover... |
| `RibbonItemSize` | 0 | This enum specifies the item size for ribbon items like button and label. |
| `RibbonItemToolTipEventArgs` | 2 | Event arguments class for the event ComponentManager.ToolTipOpened and ToolTi... |
| `RibbonLabel` | 1 | This class is used to add a label type item to the ribbon. |
| `RibbonList` | 10 | . |
| `RibbonListButton` | 11 | This is an abstract base class for list type buttons. |
| `RibbonMenuButton` | 0 | This class is used to support the menu button in a ribbon. |
| `RibbonMenuItem` | 1 | This class is used to support hierarchical items. |
| `RibbonPanel` | 11 | The class RibbonPanel is used to store and manage the panel in a ribbon. |
| `RibbonPanelBreak` | 1 | This class is used to organize a ribbon panel into main and slide-out panels. |
| `RibbonPanelCollection` | 0 | This is a collection class for RibbonPanel. |
| `RibbonPanelSource` | 12 | The RibbonPanelSource class is used to store and manage the content of a pane... |
| `RibbonPanelSourceCollection` | 3 | Collection class for RibbonPanelSource objects. |
| `RibbonPropertyChangedEventArgs` | 0 | Provides data for the PropertyChanged event of all the ribbon items which sup... |
| `RibbonPropertyChangingEventArgs` | 0 | Provides data for the PropertyChanging event of all the ribbon items which su... |
| `RibbonRadioButtonGroup` | 0 | This class is used to support radio button groups in a ribbon. |
| `RibbonRowBreak` | 1 | This class is used to organize the ribbon items in a panel into multiple rows. |
| `RibbonRowPanel` | 2 | The RibbonRowPanel class is used to create a sub-panel within a panel. |
| `RibbonSeparator` | 2 | This class is used to support separators in a ribbon. |
| `RibbonSeparatorStyle` | 0 | This enum is used to specify the separator style for RibbonSeparator. |
| `RibbonSpinner` | 7 | This class is used to create a spinner in a ribbon. |
| `RibbonSplitButton` | 3 | This class is used to support split buttons in a ribbon. |
| `RibbonSplitButtonListStyle` | 0 | This enum specifies the list style for a split-button drop-down list. |
| `RibbonTab` | 21 | The class RibbonTab is used to store and manage the contents of a ribbon tab. |
| `RibbonTabCollection` | 0 | Collection class for RibbonTab objects. |
| `RibbonTextBox` | 10 | This class is used to create text box in ribbon. |
| `RibbonTextBoxImageLocation` | 0 | Values of the Autodesk.Windows.RibbonTextBoxImageLocation enumeration. |
| `RibbonToggleButton` | 1 | Toggle button This widget has two APIs for the toggle state: bool IsChecked, ... |
| `RibbonToolTip` | 6 | This class implements the standard tooltip, which can be used for a ribbon, a... |
| `RibbonToolTipBase` | 16 | This class is the base class for all the standard tooltips supported by the c... |
| `ScaleFactor` | 34 | Represents a scale factor. |
| `ScaleFactor2D` | 20 | Represents an x and y pair of scale factors in two-dimensional space. |
| `ScaleFactorAction` | 2 | Specifies the action to take when applying a scale factor to a value. |
| `ScaleFactorReduction` | 5 | Specifies the action to take when converting a scale factor to a lower-dimens... |
| `ScaleFactorRounding` | 6 | Specifies mathematical rounding performed when applying a scale factor to a v... |
| `TaskDialog` | 36 | This class for creating a task dialog. |
| `TaskDialogButton` | 2 | Struct to specify a custom button in task dialog. |
| `TaskDialogButtonCollection` | 0 | This is a collection class for TaskDialogButton. |
| `TaskDialogCallback` | 0 | This delegate acts as a call back for the TaskDialog class. |
| `TaskDialogCallbackArgs` | 6 | Arguments class for TaskDialogCallback delegate. |
| `TaskDialogCommonButtons` | 0 | This enum specifies the common buttons to be displayed in the task dialog. |
| `TaskDialogIcon` | 0 | This enum is a representation of standard icons to be used in main and footer... |
| `TaskDialogNotification` | 0 | Notification flags used in a task dialog callback. |
| `TaskDialogResult` | 0 | This enum specifies the task dialog result. |

## Windows.Forms

| Class | Members | Description |
|-------|---------|-------------|
| `AdaptiveImage` | 8 | Provides static methods that load bitmap images adaptively depending on dpi s... |
| `ButtonBaseExtensions` | 1 | Provides a set of static methods that extend Windows Forms button control cla... |
| `ContainerExtensions` | 5 | Provides a set of static methods that extend Windows Forms containers like and . |
| `ControlExtensions` | 1 | Provides a set of static methods that extend Windows Forms control classes de... |
| `DataGridViewExtensions` | 3 | Provides a set of static methods that extend Windows Forms control class . |
| `FormExtensions` | 2 | Provides a set of static methods that extend . |
| `ImageListExtensions` | 3 | Provides a set of static methods that extend Windows Forms component class . |
| `LabelExtensions` | 1 | Provides a set of static methods that extend Windows Forms control class . |
| `ListViewExtensions` | 1 | Provides a set of static methods that extend Windows Forms control class . |
| `PictureBoxExtensions` | 1 | Provides a set of static methods that extend Windows Forms control class . |
| `ScaleFactorExtensions` | 22 | Provides a set of static methods that extend the scale factor structures for ... |
| `SplitContainerExtensions` | 2 | Provides a set of static methods that extend Windows Forms control class . |
| `SplitterExtensions` | 2 | Provides a set of static methods that extend Windows Forms control class . |
| `TreeViewExtensions` | 1 | Provides a set of static methods that extend Windows Forms control class . |

## Windows.Interop

| Class | Members | Description |
|-------|---------|-------------|
| `InteropAdaptiveBitmap` | 15 | Provides a specialized that loads bitmap images adaptively depending on dpi s... |

## Windows.Media

| Class | Members | Description |
|-------|---------|-------------|
| `AdaptiveBitmap` | 15 | Provides a specialized that loads bitmap images adaptively depending on dpi s... |

## Windows.Palettes

| Class | Members | Description |
|-------|---------|-------------|
| `HighlightItemInfo` | 1 | This is class Autodesk.Windows.Palettes.HighlightItemInfo. |
| `IAcSeamlessHost` | 3 | This is class Autodesk.Windows.Palettes.IAcSeamlessHost. |
| `LocationChangingEventArgs` | 2 | This is class Autodesk.Windows.Palettes.LocationChangingEventArgs. |
| `Palette` | 12 | This is class Autodesk.Windows.Palettes.Palette. |
| `PaletteActivatedEventArgs` | 3 | This is class Autodesk.Windows.Palettes.PaletteActivatedEventArgs. |
| `PaletteActivatingEventArgs` | 3 | This is class Autodesk.Windows.Palettes.PaletteActivatingEventArgs. |
| `PaletteDockManager` | 4 | This is class Autodesk.Windows.Palettes.PaletteDockManager. |
| `PaletteService` | 2 | This is class Autodesk.Windows.Palettes.PaletteService. |
| `PaletteSet` | 29 | This is class Autodesk.Windows.Palettes.PaletteSet. |
| `PaletteSetSelectorType` | 0 | This is record Autodesk.Windows.Palettes.PaletteSetSelectorType. |
| `PaletteSettings` | 4 | The PaletteSettings object is a collection of properties that apply to the pa... |
| `PaletteTheme` | 861 | This class provides themed colors, fonts and brushes information. |
| `PaletteThemeDefaults` | 4 | This is class Autodesk.Windows.Palettes.PaletteThemeDefaults. |
| `SizeChangingEventArgs` | 2 | This is class Autodesk.Windows.Palettes.SizeChangingEventArgs. |
| `Win32Palette` | 1 | This is class Autodesk.Windows.Palettes.Win32Palette. |
| `Win32PaletteSet` | 2 | This is class Autodesk.Windows.Palettes.Win32PaletteSet. |
| `WindowPositionChangedEventArgs` | 3 | This is class Autodesk.Windows.Palettes.WindowPositionChangedEventArgs. |

## Windows.Palettes.Controls

| Class | Members | Description |
|-------|---------|-------------|
| `ThemedImage` | 3 | The ThemedImage object represents a control that displays an themed image in ... |

## Windows.Themes

| Class | Members | Description |
|-------|---------|-------------|
| `ColorDictionary` | 0 | This is class Autodesk.Windows.Themes.ColorDictionary. |
| `FontInfo` | 6 | This is class Autodesk.Windows.Themes.FontInfo. |
| `HSBColor` | 15 | This class represents HSB format color in managed code. |
| `HSBColorDictionary` | 0 | This is class Autodesk.Windows.Themes.HSBColorDictionary. |
| `HSBColors` | 1 | This is class Autodesk.Windows.Themes.HSBColors. |
| `HSBColorsDictionary` | 0 | This is class Autodesk.Windows.Themes.HSBColorsDictionary. |
| `HSBColorUtil` | 1 | This is class Autodesk.Windows.Themes.HSBColorUtil. |
| `ImageSources` | 4 | This class is used to access and manage the global image reources in Windows ... |
| `InPlaceEditorTheme` | 15 | This is class Autodesk.Windows.Themes.InPlaceEditorTheme. |
| `InPlaceEditorThemeDefaults` | 4 | This is class Autodesk.Windows.Themes.InPlaceEditorThemeDefaults. |
| `OverridePaletteTheme` | 7 | This is class Autodesk.Windows.Themes.OverridePaletteTheme. |
| `ThemeBase` | 0 | This is class Autodesk.Windows.Themes.ThemeBase. |
| `ThemeColorGenerator` | 7 | This is class Autodesk.Windows.Themes.ThemeColorGenerator. |
| `ThemedImageSource` | 1 | ThemedImageSources is a new .NET class that is used to represent image source. |
| `ThemedImageUri` | 1 | This is class Autodesk.Windows.Themes.ThemedImageUri. |
| `ThemeManager` | 8 | The ThemeManager is a singleton dependency object that holds all settings and... |
| `ThemeResources` | 3 | This .NET class is used to access and manage the cultureless themed resources... |

## Windows.ToolBars

| Class | Members | Description |
|-------|---------|-------------|
| `QuickAccessStandardCommands` | 0 | Specifies the standard commands supplied by the quick access toolbar. |
| `QuickAccessToolBarSource` | 7 | The Quick Access Toolbar (QAT) is a toolbar tray containing a single toolbar ... |
| `QuickAccessToolBarTraySource` | 1 | Status bars are toolbar trays containing a collection with no more than 3 too... |
| `StatusBarSource` | 2 | The StatusBarSource is the data source for a status bar. |
| `StatusBarTraySource` | 0 | Status bars are toolbar trays containing a collection with no more than 3 too... |
| `ToolBarShareButton` | 1 | The Share Drawing button next to the Quick Access toolbar (QAT) is a button t... |
| `ToolBarSource` | 3 | The toolbar data source. |

