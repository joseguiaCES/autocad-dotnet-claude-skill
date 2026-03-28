# Windows

> Namespace: `Autodesk.Windows`  
> AutoCAD 2025 (net8.0)

---

### `ActiveTaskDialog`
> This class is used to modify the displayed task dialog from a callback handler.

**Properties:**

| Property | Description |
|----------|-------------|
| `Handle` | Accesses the handle to TaskDialog window. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ClickButton(Int32)` | Clicks a regular button. |
| `ClickRadioButton(Int32)` | Clicks a radio button. |
| `ClickVerification(Boolean, Boolean)` | Verifies that a click has occured. |
| `EnableButton(Int32, Boolean)` | Enables or disables a regular button. |
| `EnableRadioButton(Int32, Boolean)` | Enables or disables a radio button. |
| `SetButtonElevationRequiredState(Int32, Boolean)` | Sets if button elevation is required. |
| `SetContentText(String)` | Sets new text for the content. |
| `SetExpandedText(String)` | Sets the expanded text. |
| `SetFooterText(String)` | Sets the footer text. |
| `SetMainInstruction(String)` | Sets the main instruction text. |
| `SetMarqueeProgressBar(Boolean)` | Sets the marquee progress bar to be one of two styles. |
| `SetProgressBarMarquee(Boolean, UInt32)` | Sets the progress bar marquee. |
| `SetProgressBarPosition(Int32)` | Sets the position of the progress bar. |
| `SetProgressBarRange(Int16, Int16)` | Sets the progress bar range. |
| `SetProgressBarState(ProgressBarState)` | Sets the progress bar state. |
| `UpdateContentText(String)` | Updates the content text. |
| `UpdateExpandedText(String)` | Updates the expanded text. |
| `UpdateFooterIcon(TaskDialogIcon)` | Updates the footer icon. |
| `UpdateFooterText(String)` | Updates the footer text. |
| `UpdateMainIcon(TaskDialogIcon)` | Sets a new main icon. |
| `UpdateMainInstruction(String)` | Updates the main instruction text. |

---

### `ApplicationMenu`
> The ApplicationMenu class is used to manage the main menu of the application.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsOpen` | Gets or sets the value indicating whether the application menu is open. |
| `IsPinned` | Gets or sets the value indicating whether the application menu is pinned. |
| `MenuContent` | Gets or sets the MenuContent object that contains the content of the menu. |

**Events:**

| Event | Description |
|-------|-------------|
| `Closing` | Occurs when the menu is about to be closed. |
| `Opening` | Occurs when the application menu is about to be opened. |
| `SubMenuOpening` | Informs when a submenu on the application menu is about to be opened. |

---

### `ApplicationMenuItem`
> The ApplicationMenuItem class is used to manage a single menu item and its sub-menu items in a hierarchical structure in the application menu.

**Constructors:**

- `ApplicationMenuItem()` — This is ApplicationMenuItem, a member of class ApplicationMenuItem.

**Properties:**

| Property | Description |
|----------|-------------|
| `BottomListView` | This is BottomListView, a member of class ApplicationMenuItem. |
| `GroupNameInternal` | This is GroupNameInternal, a member of class ApplicationMenuItem. |
| `IsPinable` | This is IsPinable, a member of class ApplicationMenuItem. |
| `IsPinned` | This is IsPinned, a member of class ApplicationMenuItem. |
| `IsSplit` | Gets or sets the value indicating whether or not the menu item is to be displayed as a split butt... |
| `MaxDescriptionLines` | This is MaxDescriptionLines, a member of class ApplicationMenuItem. |
| `PinOrder` | This is PinOrder, a member of class ApplicationMenuItem. |
| `SplitKeyTip` | Gets or sets the keytip for the right portion of the split button menu item which is used to open... |
| `TopListView` | This is TopListView, a member of class ApplicationMenuItem. |

---

### `ApplicationMenuItemCollection`
> Collection class for ApplicationMenuItem objects.

---

### `ComponentManager`
> The class ComponentManager is used to access and manage the global objects and component-level settings.

**Properties:**

| Property | Description |
|----------|-------------|
| `ApplicationMenu` | Gets the application menu. |
| `AreItemsTopJustifiedInVerticalRibbon` | Gets or sets whether items are top justified when the ribbon is displayed vertically. |
| `CanLargeButtonLoseTextInVerticalRibbon` | Gets or sets whether large buttons can lose their labels when the ribbon is displayed vertically. |
| `FontSettings` | Gets the cont settings used by the ribbon. |
| `IsCIPEnabled` | Gets or sets whether the Customer Involvement Program is enabled. |
| `IsRowPanelPaddingEnabled` | Gets or sets whether panel row padding is enabled. |
| `IsStandardButtonBorderVisible` | Gets or sets whether the border for ribbon buttons is visible. |
| `PropogateCreateInfoCenterExceptions` | Gets or sets whether exceptions from the InfoCenter propagate. |
| `QuickAccessToolBar` | Gets the Quick Access Toolbar of the application. |
| `UseOriginalImageSize` | Gets or sets if use the original size of image resource, this property effects images in RibbonBu... |

**Events:**

| Event | Description |
|-------|-------------|
| `ResourceDictionaryGettingValue` | This is ResourceDictionaryGettingValue, a member of class ComponentManager. |
| `ToolTipClosed` | Occurs when a tooltip is closed. |
| `ToolTipOpened` | Occurs when a tooltip is opened. |

---

### `DisplayDeviceInfo`
> Provides information about a display device on current system.

---

### `DocumentGroupByItems`
> This is record Autodesk.Windows.DocumentGroupByItems.

---

### `DocumentItem`
> The DocumentItem class is used to encapsulate open and recent documents in the application menu.

**Properties:**

| Property | Description |
|----------|-------------|
| `DocumentItemToolTipAttributes` | This is DocumentItemToolTipAttributes, a member of class DocumentItem. |
| `Platform` | Gets or sets the document's platform. |
| `PreviewImage` | The DocumentItem class is used to encapsulate open and recent documents in the application menu. |

---

### `DocumentItemCollection`
> Collection class for ApplicationMenuItem objects.

---

### `DocumentItemToolTipAttributes`
> This is record Autodesk.Windows.DocumentItemToolTipAttributes.

---

### `DoubleFuzzyComparer`1`
> Provides a base class for implementations of the interface with a tolerance represented by a double value.

---

### `DpiValueComparer`
> Compares two objects.

---

### `GalleryDisplayMode`
> This enum is used by the RibbonGallery to control the display mode.

---

### `MenuContent`
> The class MenuContent is used to manage the content of the application menu.

**Properties:**

| Property | Description |
|----------|-------------|
| `Items` | Gets the collection used to generate the first-level menu items. |

---

### `PreviewToolTip`
> This class implements the standard preview tooltip, which can be used for showing preview images and properties as name-value pairs.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsProgressive` | Gets or sets the value indicating whether the tooltip supports the progressive display of contents. |
| `Items` | Gets the collection used to store the PropertyValuePair objects. |

---

### `ProgressBarSource`
> The data source of the Progress Bar widget control.

**Events:**

| Event | Description |
|-------|-------------|
| `CancelButtonPressed` | This is CancelButtonPressed, a member of class ProgressBarSource. |

---

### `ProgressBarState`
> Notification flags used in a task dialog callback.

---

### `PropertyValuePair`
> This class is used to store property-value pairs to be used by PreviewToolTip.

**Properties:**

| Property | Description |
|----------|-------------|
| `Property` | Gets or sets the object that represents the property name. |
| `Value` | Gets or sets the object which represents the property value. |

**Events:**

| Event | Description |
|-------|-------------|
| `PropertyChanged` | This is PropertyChanged, a member of class PropertyValuePair. |

---

### `PropertyValuePairCollection`
> Collection class for PropertyValuePair objects.

---

### `RibbonButton`
> This class is used to create a button in the ribbon.

**Properties:**

| Property | Description |
|----------|-------------|
| `Orientation` | Accesses the orientation of text and image. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(RibbonItem)` | Copies the button data from a source button to this button. |

**Events:**

| Event | Description |
|-------|-------------|
| `MouseEntered` | This is MouseEntered, a member of class RibbonButton. |
| `MouseLeft` | This is MouseLeft, a member of class RibbonButton. |

---

### `RibbonChecklistButton`
> This class is used to support the Checklist button in a ribbon.

---

### `RibbonCombo`
> This class is used to create a combo box in a ribbon.

**Properties:**

| Property | Description |
|----------|-------------|
| `CommandHandler` | Gets or sets the command handler to be called when the RibbonCombo menu items are executed The co... |
| `EditableText` | Gets or sets the editable text in the combo box This property is applicable only if IsEditable is... |
| `IsEditable` | Gets or sets the value that indicates whether the combo box text is editable. |
| `IsVirtualizing` | Gets or sets a value that indicates if virtualization is enabled for the combo box. |
| `MenuItems` | Gets the collection used to generate the menu items in the RibbonCombo. |
| `Orientation` | This is Orientation, a member of class RibbonCombo. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(RibbonItem)` | Copies the members from the source item to this item. |

**Events:**

| Event | Description |
|-------|-------------|
| `EditableTextChanged` | Occurs when the EditableText property has changed. |
| `EditableTextChanging` | Occurs when the EditableText property is about to be changed. |

---

### `RibbonCommandItem`
> This class implements command support for ribbon items.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsCheckable` | Gets or sets the value that indicates if this is a checkable item. |
| `IsChecked` | Gets or sets the value indicating the checkstate of a checkable item. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(RibbonItem)` | Copies the members from the source item to this item. |

---

### `RibbonCommandItemCollection`
> Collection class for RibbonCommandItem objects.

---

### `RibbonControl`
> This class controls the visual aspects of a ribbon.

**Properties:**

| Property | Description |
|----------|-------------|
| `ActiveTab` | Accesses the active tab in the ribbon. |
| `ApplicationMenuButtonBackgroundBrush` | Accesses the background brush color applied to the Application menu button when it is enabled. |
| `ApplicationMenuButtonBackgroundImage` | Accesses the image that is displayed when the Application menu is enabled. |
| `ApplicationMenuButtonDisableBackgroundBrush` | Accesses the background brush color applied to the Application menu button when it is disabled. |
| `ApplicationMenuButtonDisableImage` | Accesses the image that is displayed when the Application menu is disabled. |
| `ApplicationMenuButtonHoverBackgroundBrush` | Accesses the background brush color applied to the Application menu button when the mouse pointer... |
| `ApplicationMenuButtonHoverImage` | Accesses the image that is displayed when the Application menu when the mouse pointer is over the... |
| `ApplicationMenuButtonPressBackgroundBrush` | Accesses the background brush color applied to the Application menu button when it is pressed. |
| `ApplicationMenuButtonPressImage` | Accesses the image that is displayed when the Application menu when it is pressed. |
| `ApplicationMenuButtonText` | Accesses the text displayed on the Application menu button. |
| `ApplicationMenuButtonToolTip` | Accesses the tooltip text displayed on the Application menu button. |
| `AreFloatingPanelsVisible` | Accesses whether floating panels are visible. |
| `AutoHideMode` | Accesses the ribbon auto hide mode. |
| `DisplayAppMenuButtonInRibbonVisible` | This is DisplayAppMenuButtonInRibbonVisible, a member of class RibbonControl. |
| `MinimizeFlyoutKeyTip` | Accesses the Key Tip for the ribbon flyout. |
| `MinimizeToggleKeyTip` | Accesses the Key Tip for the ribbon toggle. |
| `OffsetTabs` | Assesses whether the tabs are to offset to the right by a fixed amount. |
| `OverflowButtonKeyTip` | Accesses the Key Tip for the ribbon overflow button. |
| `Tabs` | Accesses the tab collection in the ribbon. |

**Methods:**

| Method | Description |
|--------|-------------|
| `HideContextualTab(RibbonTab)` | Hides the specified contextual tab. |
| `ShowContextualTab(RibbonTab, Boolean, Boolean)` | Shows or hides the specified contextual tab. |

---

### `RibbonForm`
> This class is used to create forms in the ribbon.

---

### `RibbonGallery`
> This class is used to create a gallery in a ribbon.

**Properties:**

| Property | Description |
|----------|-------------|
| `DisplayMode` | Gets or sets the display mode of the gallery. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(RibbonItem)` | Copies the members from the source item to this item. |

---

### `RibbonHwnd`
> This class is used to host a Win32 control in ribbon panel.

---

### `RibbonImageSize`
> This enumeration specifies the size of the image in the drop-down list box in the RibbonDropDownButton class.

---

### `RibbonItem`
> This class is used to represent all the items in a ribbon.

**Properties:**

| Property | Description |
|----------|-------------|
| `Description` | Gets or sets the description text for the ribbon item. |
| `GroupName` | Gets or sets the group name for the ribbon item. |
| `Highlight` | Gets or sets the highlight state for the ribbon item. |
| `Id` | Gets or sets the item id. |
| `Image` | Gets or sets the image to be used when the item is displayed in standard size. |
| `IsEnabled` | Gets or sets the value indicating whether the item is enabled in the ribbon. |
| `IsInitialized` | Gets the value indicating whether this item is initialized. |
| `IsToolTipEnabled` | Gets or sets the value indicating whether F1 help is enabled in the item's tooltip. |
| `IsVisible` | Gets or sets the value to indicating whether the item is visible in the ribbon. |
| `KeyTip` | Gets or sets the keytip for the item. |
| `LargeImage` | Gets or sets the image to be used when the item is displayed in large size. |
| `MinWidth` | Gets or sets the minimum width of the item. |
| `Name` | Gets or sets the name of a ribbon item. |
| `ShowImage` | Gets or sets the value indicating whether the item image is visible. |
| `ShowText` | Gets or sets the value indicating whether the item text is visible. |
| `Size` | Gets or sets the size with which the item is displayed. |
| `Tag` | Gets or sets the custom data object in the ribbon item. |
| `Text` | Gets or sets the text of a ribbon item. |
| `ToolTip` | Gets or sets an object to be used as the tooltip for the item. |
| `Width` | Gets or sets the width of the item. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Clone` | Creates a copy of the item and returns it. |
| `CopyFrom(RibbonItem)` | Copies the members from the source item to this item. |
| `ResolveToolTip` | Resolves the tooltip. |

**Events:**

| Event | Description |
|-------|-------------|
| `Initialized` | This event is fired when the ribbon item is initialized (i.e. |
| `PropertyChanged` | This is PropertyChanged, a member of class RibbonItem. |

---

### `RibbonItemCollection`
> This is a collection class for the RibbonItem objects.

**Methods:**

| Method | Description |
|--------|-------------|
| `Clone` | Clones each item in the collection and returns a new collection containing the cloned items. |
| `CopyFrom(RibbonItemCollection)` | Clones each item from the source collection to this collection. |

---

### `RibbonItemControl`
> This class implements the standard support necessary for custom ribbon items.

---

### `RibbonItemControlBase`
> Base class for RibbonItemControl class.

---

### `RibbonItemEnumerator`
> The class RibbonItemEnumerator is used to recursively enumerate all the ribbon items in a panel source.

**Properties:**

| Property | Description |
|----------|-------------|
| `Current` | Gets the item at the current position of the enumerator. |

**Methods:**

| Method | Description |
|--------|-------------|
| `MoveNext` | Advances the enumerator position to the next item. |
| `Reset` | Resets the enumerator to the beginning. |

---

### `RibbonItemEventArgs`
> Event arguments class for the RibbonItem.Initialized event.

**Properties:**

| Property | Description |
|----------|-------------|
| `Item` | Gets the ribbon item being initialized. |

---

### `RibbonItemResizeStyles`
> This enum is used to specify how the ribbon item should be resized to recover space when there is insufficient space in a ribbon to fit all the panels.

---

### `RibbonItemSize`
> This enum specifies the item size for ribbon items like button and label.

---

### `RibbonItemToolTipEventArgs`
> Event arguments class for the event ComponentManager.ToolTipOpened and ToolTipClosed events.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsFirstTime` | Gets a value that indicates if the tooltip is being opened for the first time. |
| `Item` | Gets the ribbon item which displays the tooltip. |

---

### `RibbonLabel`
> This class is used to add a label type item to the ribbon.

**Properties:**

| Property | Description |
|----------|-------------|
| `Orientation` | This is Orientation, a member of class RibbonLabel. |

---

### `RibbonList`
> .

**Properties:**

| Property | Description |
|----------|-------------|
| `Current` | Gets or sets the current item. |
| `DropDownWidth` | Gets or sets the width of the drop-down window that is displayed when a drop-down item is opened. |
| `IsGrouping` | Gets or sets the value that indicates whether the drop-down list should support the grouping of i... |
| `Items` | Gets the collection used to generate the drop-down list. |
| `ItemTemplate` | Gets or sets the custom data template for the items in the list. |
| `MaxDropDownHeight` | Gets or sets the maximum height of the drop-down window that is displayed when a drop-down item i... |

**Events:**

| Event | Description |
|-------|-------------|
| `CurrentChanged` | Occurs when the Current property is changed. |
| `CurrentChanging` | Occurs when the Current property is about to be changed. |
| `DropDownClosed` | This is DropDownClosed, a member of class RibbonList. |
| `DropDownOpened` | This is DropDownOpened, a member of class RibbonList. |

---

### `RibbonListButton`
> This is an abstract base class for list type buttons.

**Properties:**

| Property | Description |
|----------|-------------|
| `Current` | Gets or sets the current item. |
| `HighlightDropDown` | This is HighlightDropDown, a member of class RibbonListButton. |
| `IsGrouping` | Gets or sets the value that indicates whether the drop-down list supports the grouping of items. |
| `IsSplit` | Gets or sets the value that indicates whether the list button is to behave like a split button. |
| `IsSynchronizedWithCurrentItem` | Gets or sets the value that indicates whether the list button is synchronized with the current it... |
| `Items` | Gets the collection used to generate the drop-down list. |
| `MenuItemStyle` | Gets and sets the menu item style for the list button. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(RibbonItem)` | Copies the button data from a source button to this button. |

**Events:**

| Event | Description |
|-------|-------------|
| `CurrentChanged` | Occurs when the Current property is changed. |
| `DropDownClosed` | This is DropDownClosed, a member of class RibbonListButton. |
| `DropDownOpened` | This is DropDownOpened, a member of class RibbonListButton. |

---

### `RibbonMenuButton`
> This class is used to support the menu button in a ribbon.

---

### `RibbonMenuItem`
> This class is used to support hierarchical items.

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(RibbonItem)` | Copies the members from the source item to this item. |

---

### `RibbonPanel`
> The class RibbonPanel is used to store and manage the panel in a ribbon.

**Properties:**

| Property | Description |
|----------|-------------|
| `Cookie` | Returns the cookie for the ribbon panel. |
| `FloatingOrientation` | Gets or sets the orientation to be used when the panel is floating. |
| `HighlightPanelTitleBar` | Accesses the highlight state for the ribbon panel's title bar. |
| `HighlightWhenCollapsed` | Accesses the collapse state for the ribbon panel when highlighted. |
| `Id` | Accesses the Id for the ribbon panel. |
| `IsEnabled` | Gets or sets the value that indicates whether this panel is enabled. |
| `IsVisible` | If the value is true, the panel is enabled. |
| `Source` | Gets or sets the source that contains the ribbon items to be displayed by this panel. |

**Methods:**

| Method | Description |
|--------|-------------|
| `FindItem(String)` | Searches all the ribbon items in the panel source and returns the item whose id matches the speci... |
| `FindItem(String, Boolean)` | Searches the ribbon items in the panel source and returns the item whose id matches the specified... |

**Events:**

| Event | Description |
|-------|-------------|
| `HostEvent` | This event is used to fire events from the host application. |

---

### `RibbonPanelBreak`
> This class is used to organize a ribbon panel into main and slide-out panels.

**Properties:**

| Property | Description |
|----------|-------------|
| `SupportedSubPanel` | This is SupportedSubPanel, a member of class RibbonPanelBreak. |

---

### `RibbonPanelCollection`
> This is a collection class for RibbonPanel.

---

### `RibbonPanelSource`
> The RibbonPanelSource class is used to store and manage the content of a panel in a ribbon.

**Properties:**

| Property | Description |
|----------|-------------|
| `Description` | Gets or sets the panel description text. |
| `DialogLauncher` | Gets or sets the command item to be used as the panel's dialog launcher. |
| `Id` | Gets or sets the id for the panel source. |
| `KeyTip` | Gets or sets the keytip for the panel. |
| `Name` | Gets or sets the name of the ribbon panel. |
| `Tag` | Gets or sets the custom data object in the panel source. |
| `Title` | Gets or sets the panel title. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Clone` | Creates and returns a copy of the panel source. |
| `CopyFrom(RibbonPanelSource)` | Copies the content and properties of the panel source from the source object to this object. |
| `FindItem(String)` | Searches all the ribbon items in the panel source and returns the item whose id matches the speci... |
| `FindItem(String, Boolean)` | Searches the ribbon items in the panel source and returns the item whose id matches the specified... |

**Events:**

| Event | Description |
|-------|-------------|
| `HostEvent` | This event is used to fire events from the host application. |

---

### `RibbonPanelSourceCollection`
> Collection class for RibbonPanelSource objects.

**Methods:**

| Method | Description |
|--------|-------------|
| `Clone` | Creates a clone of the panel source collection. |
| `CopyFrom(RibbonPanelSourceCollection)` | Copies the collection from source collection to this collection. |
| `Find(String)` | Searches all the panel sources in this collection and returns the panel source whose id matches t... |

---

### `RibbonPropertyChangedEventArgs`
> Provides data for the PropertyChanged event of all the ribbon items which support this event.

---

### `RibbonPropertyChangingEventArgs`
> Provides data for the PropertyChanging event of all the ribbon items which support this event.

---

### `RibbonRadioButtonGroup`
> This class is used to support radio button groups in a ribbon.

---

### `RibbonRowBreak`
> This class is used to organize the ribbon items in a panel into multiple rows.

**Properties:**

| Property | Description |
|----------|-------------|
| `SupportedSubPanel` | This is SupportedSubPanel, a member of class RibbonRowBreak. |

---

### `RibbonRowPanel`
> The RibbonRowPanel class is used to create a sub-panel within a panel.

**Properties:**

| Property | Description |
|----------|-------------|
| `Items` | Gets the collection used to store the ribbon items in the row panel. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(RibbonItem)` | Copies the content and propertis from the source item to this item. |

---

### `RibbonSeparator`
> This class is used to support separators in a ribbon.

**Properties:**

| Property | Description |
|----------|-------------|
| `SeparatorStyle` | Gets or sets the value specifying the separator style. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(RibbonItem)` | Copies the members from the source item to this item. |

---

### `RibbonSeparatorStyle`
> This enum is used to specify the separator style for RibbonSeparator.

---

### `RibbonSpinner`
> This class is used to create a spinner in a ribbon.

**Properties:**

| Property | Description |
|----------|-------------|
| `Change` | Gets or sets the value specifying the amount of change that occurs when the up or down spin butto... |
| `IsEditable` | Gets or sets the value that indicates whether the value is directly editable. |
| `Maximum` | Gets or sets the maximum value of the spin range. |
| `Minimum` | Gets or sets the minimum value of the spin range. |
| `Value` | Gets or sets the current value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(RibbonItem)` | Copies the members from the source item to this item. |

**Events:**

| Event | Description |
|-------|-------------|
| `ValueChanged` | Gets or sets the current value. |

---

### `RibbonSplitButton`
> This class is used to support split buttons in a ribbon.

**Properties:**

| Property | Description |
|----------|-------------|
| `ListImageSize` | Gets or sets the value that specifies the size of image displayed for items in the drop-down list. |
| `ListStyle` | Gets or sets the value that indicates the style of the drop-down list. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(RibbonItem)` | Copies the button data from a source button to this button. |

---

### `RibbonSplitButtonListStyle`
> This enum specifies the list style for a split-button drop-down list.

---

### `RibbonTab`
> The class RibbonTab is used to store and manage the contents of a ribbon tab.

**Properties:**

| Property | Description |
|----------|-------------|
| `Description` | Gets or sets a description text for the tab. |
| `Highlight` | Sets and gets the current highlight mode that indicates the display status of the New Badge on th... |
| `Id` | Gets or sets the id for the tab. |
| `IsActive` | Gets or sets the value that indicates whether this tab is the active tab. |
| `IsContextualTab` | Assesses whether the tab is regular tab or contextual tab. |
| `IsVisible` | Gets or sets the value that indicates whether the tab is visible in the ribbon. |
| `IsVisited` | Gets or sets whether the panel tab is visited. |
| `KeyTip` | Gets or sets the keytip for the tab. |
| `Name` | Gets or sets the name of the ribbon tab. |
| `Tag` | Gets or sets custom data object in the tab. |
| `Title` | Gets or sets the tab title. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Clone` | Creates a clone of the tab. |
| `CopyFrom(RibbonTab)` | Copies the content and properties of the tab from the source tab to this tab. |
| `FindItem(String)` | Searches all the ribbon items of the panels in this tab and returns the item whose id matches the... |
| `FindItem(String, Boolean)` | Searches the ribbon items in the panels of this tab and returns the item whose id matches the spe... |
| `FindItem(String, RibbonPanel)` | Searches all the ribbon items in the panels of this tab and returns the item whose id matches the... |
| `FindItem(String, RibbonPanel, Boolean)` | Searches the ribbon items in the panels of this tab and returns the item whose id matches the spe... |
| `FindPanel(String)` | Searches the panels in this tab and returns the panel whose id matches the specified id. |

**Events:**

| Event | Description |
|-------|-------------|
| `Activated` | This event is fired when a tab becomes active tab. |
| `Deactivated` | This event is fired when an active tab is deactivated and another tab is activated. |
| `HostEvent` | This event is used to fire events from the host application. |

---

### `RibbonTabCollection`
> Collection class for RibbonTab objects.

---

### `RibbonTextBox`
> This class is used to create text box in ribbon.

**Properties:**

| Property | Description |
|----------|-------------|
| `AcceptTextOnLostFocus` | Gets or sets the value that indicates whether edited text should be accepted when the text box lo... |
| `CommandHandler` | Gets or sets the command handler to be called when the text is changed. |
| `ImageLocation` | Gets or sets the location for the image that is displayed in the text box ShowImage must be set t... |
| `InvokesCommand` | Gets or sets the value that indicates whether the command handler needs to be invoked whenever te... |
| `IsEmptyTextValid` | Gets or sets the value that indicates whether empty text should be considered a valid value. |
| `Prompt` | Gets or sets the prompt text for the text box. |
| `SelectTextOnFocus` | Gets or sets the value that indicates whether the text is selected when the text box gains focus. |
| `ShowImageAsButton` | Gets or sets the value that indicates whether the Image set in the text box should be displayed a... |
| `Value` | Gets or sets the Value property. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(RibbonItem)` | Copies the members from the source item to this item. |

---

### `RibbonTextBoxImageLocation`
> Values of the Autodesk.Windows.RibbonTextBoxImageLocation enumeration.

---

### `RibbonToggleButton`
> Toggle button This widget has two APIs for the toggle state: bool IsChecked, used for true/false state.

**Events:**

| Event | Description |
|-------|-------------|
| `CheckStateChanged` | Occurs when the IsChecked property is changed. |

---

### `RibbonToolTip`
> This class implements the standard tooltip, which can be used for a ribbon, a menu, the Quick Access Toolbar, and a status bar.

**Properties:**

| Property | Description |
|----------|-------------|
| `Command` | Gets or sets the command string displayed in the tooltip. |
| `ExpandedContent` | Gets or sets the second-level content for the tooltip. |
| `ExpandedImage` | Gets or sets the image to be displayed below the second-level content. |
| `IsProgressive` | Gets or sets the value that indicates whether the tooltip supports progressive contents display. |
| `Mouse` | Gets or sets the mouse string displayed in the tooltip. |
| `Shortcut` | Gets or sets the command shortcut displayed in the tooltip. |

---

### `RibbonToolTipBase`
> This class is the base class for all the standard tooltips supported by the component.

**Properties:**

| Property | Description |
|----------|-------------|
| `Content` | Gets or sets the main content for the tooltip. |
| `Content` | Gets or sets the main content for the tooltip. |
| `CustomContent` | Gets or sets the custom content. |
| `CustomContent` | Gets or sets the custom content. |
| `HelpSource` | Gets or sets the help source. |
| `HelpSource` | Gets or sets the help source. |
| `HelpTopic` | Gets or sets the help topic. |
| `HelpTopic` | Gets or sets the help topic. |
| `Image` | Gets or sets the image to be displayed below the main content. |
| `Image` | Gets or sets the image to be displayed below the main content. |
| `IsHelpEnabled` | Gets or sets the value that indicates whether F1 help is enabled in the tooltip. |
| `IsHelpEnabled` | Gets or sets the value that indicates whether F1 help is enabled in the tooltip. |
| `Title` | Gets or sets the title text for the tooltip. |
| `Title` | Gets or sets the title text for the tooltip. |

**Events:**

| Event | Description |
|-------|-------------|
| `PropertyChanged` | This is PropertyChanged, a member of class RibbonToolTipBase. |
| `PropertyChanged` | This is PropertyChanged, a member of class RibbonToolTipBase. |

---

### `ScaleFactor`
> Represents a scale factor.

**Constructors:**

- `ScaleFactor(Double)` — Initializes a new instance of the structure.

**Properties:**

| Property | Description |
|----------|-------------|
| `One` | Gets a scale factor whose value is equal to one. |
| `Zero` | Gets a scale factor whose value is equal to zero. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CompareTo(ScaleFactor)` | Compares this instance to another and returns an indication of their relative values. |
| `Equals(ScaleFactor)` | Returns a value indicating whether this instance and another represent the same value. |
| `Equals(Object)` | Returns a value indicating whether this instance is equal to a specified object. |
| `GetHashCode` | Returns the hash code for this instance. |
| `op_Division(Double, ScaleFactor)` | Restores a scaled value back to its original value. |
| `op_Division(Single, ScaleFactor)` | Restores a scaled value back to its original value. |
| `op_Division(Int32, ScaleFactor)` | Restores a scaled value back to its original value. |
| `op_Division(Int64, ScaleFactor)` | Restores a scaled value back to its original value. |
| `op_Division(Int16, ScaleFactor)` | Restores a scaled value back to its original value. |
| `op_Equality(ScaleFactor, ScaleFactor)` | Returns a value that indicates whether two specified scale factors are equal. |
| `op_Explicit(Double)~ScaleFactor` | Converts the double-precision floating-point number to the equivalent scale factor. |
| `op_Explicit(ScaleFactor)~Double` | Converts the scale factor to the equivalent double-precision floating-point number. |
| `op_GreaterThan(ScaleFactor, ScaleFactor)` | Returns a value that indicates whether a scale factor is greater than another. |
| `op_GreaterThanOrEqual(ScaleFactor, ScaleFactor)` | Returns a value that indicates whether a scale factor is greater than or equal to another. |
| `op_Inequality(ScaleFactor, ScaleFactor)` | Returns a value that indicates whether two specified scale factors are not equal. |
| `op_LessThan(ScaleFactor, ScaleFactor)` | Returns a value that indicates whether a scale factor is less than another. |
| `op_LessThanOrEqual(ScaleFactor, ScaleFactor)` | Returns a value that indicates whether a scale factor is less than or equal to another. |
| `op_Multiply(Double, ScaleFactor)` | Scales . |
| `op_Multiply(Single, ScaleFactor)` | Scales . |
| `op_Multiply(Int32, ScaleFactor)` | Scales . |
| `op_Multiply(Int64, ScaleFactor)` | Scales . |
| `op_Multiply(Int16, ScaleFactor)` | Scales . |
| `Scale(Double, ScaleFactorAction, ScaleFactorRounding)` | Applies the scale factor to . |
| `Scale(Single, ScaleFactorAction, ScaleFactorRounding)` | Applies the scale factor to . |
| `Scale(Int32, ScaleFactorAction, ScaleFactorRounding)` | Applies the scale factor to . |
| `Scale(Int64, ScaleFactorAction, ScaleFactorRounding)` | Applies the scale factor to . |
| `Scale(Int16, ScaleFactorAction, ScaleFactorRounding)` | Applies the scale factor to . |
| `ToDouble` | Converts the scale factor to the equivalent double-precision floating-point number. |
| `ToInt32(ScaleFactorRounding)` | Converts the scale factor to an equivalent 32-bit signed integer. |
| `ToSingle(ScaleFactorRounding)` | Converts the scale factor to an equivalent single-precision floating-point number. |
| `ToString` | Converts the scale factor to its equivalent string representation, using the conventions of the i... |

---

### `ScaleFactor2D`
> Represents an x and y pair of scale factors in two-dimensional space.

**Constructors:**

- `ScaleFactor2D(Double)` — Initializes a new instance of the structure.
- `ScaleFactor2D(ScaleFactor)` — Initializes a new instance of the structure.
- `ScaleFactor2D(Double, Double)` — Initializes a new instance of the structure.
- `ScaleFactor2D(ScaleFactor, ScaleFactor)` — Initializes a new instance of the structure.

**Properties:**

| Property | Description |
|----------|-------------|
| `One` | Gets a scale factor whose two components are equal to one. |
| `X` | Gets the X component of the scale factor. |
| `Y` | Gets the Y component of the scale factor. |
| `Zero` | Gets a scale factor whose two components are equal to zero. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(ScaleFactor2D)` | Returns a value indicating whether this instance and another represent the same value. |
| `Equals(Object)` | Returns a value indicating whether this instance is equal to a specified object. |
| `GetHashCode` | Returns the hash code for this instance. |
| `op_Equality(ScaleFactor2D, ScaleFactor2D)` | Returns a value that indicates whether two specified scale factors are equal. |
| `op_Explicit(Double)~ScaleFactor2D` | Converts the double-precision floating-point number to the equivalent scale factor. |
| `op_Explicit(ScaleFactor)~ScaleFactor2D` | Converts the to the equivalent . |
| `op_Explicit(ScaleFactor2D)~Double` | Converts the scale factor to the equivalent double-precision floating-point number. |
| `op_Explicit(ScaleFactor2D)~ScaleFactor` | Converts the to the equivalent . |
| `op_Inequality(ScaleFactor2D, ScaleFactor2D)` | Returns a value that indicates whether two specified scale factors are not equal. |
| `ToDouble(ScaleFactorReduction)` | Converts the scale factor to the equivalent double-precision floating-point number. |
| `ToScaleFactor(ScaleFactorReduction)` | Converts the scale factor to the equivalent . |
| `ToString` | Converts the scale factor to its equivalent string representation, using the conventions of the i... |

---

### `ScaleFactorAction`
> Specifies the action to take when applying a scale factor to a value.

**Fields:**

| Field | Description |
|-------|-------------|
| `Restore` | Restores a scaled value back to its original value, which is a division operation. |
| `Scale` | Scales the value, which is a multiplication operation. |

---

### `ScaleFactorReduction`
> Specifies the action to take when converting a scale factor to a lower-dimensional one.

**Fields:**

| Field | Description |
|-------|-------------|
| `Average` | The result is the average of components. |
| `Max` | The result is the larger of components. |
| `Min` | The result is the smaller of components. |
| `X` | The result is the X component. |
| `Y` | The result is the Y component. |

---

### `ScaleFactorRounding`
> Specifies mathematical rounding performed when applying a scale factor to a value or when converting a scale factor to another type.

**Fields:**

| Field | Description |
|-------|-------------|
| `Ceiling` | The result is the smallest integer that is greater than or equal to the value. |
| `Floor` | The result is the largest integer that is less than or equal to the value. |
| `None` | No rounding performed. |
| `RoundAwayFromZero` | When the result is halfway between two others, it is rounded toward the nearest value that is awa... |
| `RoundToEven` | When the result is halfway between two others, it is rounded toward the nearest even value. |
| `Truncate` | The result is the integral part of the value. |

---

### `TaskDialog`
> This class for creating a task dialog.

**Properties:**

| Property | Description |
|----------|-------------|
| `AllowDialogCancellation` | Gets or sets the flag indicating whether ESC can cancel a dialog when there is no cancel button i... |
| `Callback` | Gets or sets the callback for interacting with the task dialog. |
| `CallbackData` | Gets or sets the custom data to be passed to the callback functions. |
| `CanBeMinimized` | Gets or sets the value that determines whether the task dialog can be minimized. |
| `CollapsedControlText` | Gets or sets the text to be displayed in a collapsed expander control. |
| `CommonButtons` | Gets or sets the common buttons displayed in the task dialog. |
| `ContentText` | Gets or sets the content text. |
| `CustomFooterIcon` | Gets or sets the custom footer icon. |
| `CustomMainIcon` | Gets or sets the custom main icon. |
| `DefaultButton` | Gets or sets the id for the default button. |
| `DefaultRadioButton` | Gets or sets the id for the default radio button. |
| `EnableHyperlinks` | Gets or sets the value that determines whether hyperlinks in the text should be enabled. |
| `EnableVerificationHandler` | Gets or sets the value that determines whether the verification handler should be called to check... |
| `ExpandedByDefault` | Gets or sets the value that determines whether text is displayed in an expanded state when the di... |
| `ExpandedControlText` | Gets or sets the text to be displayed in the control when it is expanded. |
| `ExpandedText` | Gets or sets the expanded text. |
| `ExpandFooterArea` | Gets or sets the value indicating whether the footer should be expanded when the dialog is displa... |
| `ExtraCheckBoxText` | This is ExtraCheckBoxText, a member of class TaskDialog. |
| `FooterIcon` | Gets or sets the footer icon. |
| `FooterText` | Gets or sets the footer text. |
| `MainIcon` | Gets or sets the main icon. |
| `MainInstruction` | Gets or sets the main instruction text. |
| `NoDefaultRadioButton` | Gets or sets the value indicating whether a radio button should be selected by default. |
| `PositionRelativeToWindow` | Gets or sets the value indicating whether the task dialog should be positioned relative to the pa... |
| `RightToLeftLayout` | Gets or sets the value that determines whether the dialog should be laid out right-to-left. |
| `UseCommandLinks` | Gets or sets the value that determines whether the custom buttons specified in the Buttons proper... |
| `UseCommandLinksNoIcon` | Gets or sets the value indicating whether the custom buttons specified in the Buttons property sh... |
| `UseWPF` | This is UseWPF, a member of class TaskDialog. |
| `VerificationText` | Gets or sets the verification check-box text. |
| `Width` | Gets or sets the width of the task dialog. |
| `WidthInXP` | Gets or sets the width of the task dialog on Windows operating systems utilizing Windows XP style... |
| `WindowIcon` | Gets or sets the window icon to be displayed in the task dialog frame. |
| `WindowTitle` | Gets or sets the title of the dialog. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Show` | Shows itself. |
| `Show(IntPtr)` | Shows itself in the owner window. |
| `Show(IntPtr, Boolean, Int32)` | Shows itself in the owner window with the settings for verification mark checking and the default... |

---

### `TaskDialogButton`
> Struct to specify a custom button in task dialog.

**Properties:**

| Property | Description |
|----------|-------------|
| `ButtonId` | Accesses the button id. |
| `ButtonText` | Accesses the button text. |

---

### `TaskDialogButtonCollection`
> This is a collection class for TaskDialogButton.

---

### `TaskDialogCallback`
> This delegate acts as a call back for the TaskDialog class.

---

### `TaskDialogCallbackArgs`
> Arguments class for TaskDialogCallback delegate.

**Properties:**

| Property | Description |
|----------|-------------|
| `ButtonId` | Gets the button id in the event arguments. |
| `Expanded` | true if the event argument is expanded; otherwise, false. |
| `ExtraCheckBoxChecked` | This is ExtraCheckBoxChecked, a member of class TaskDialogCallbackArgs. |
| `Hyperlink` | Gets the hyperlink of the event argument. |
| `Notification` | Gets the notification of the event argument. |
| `TimerTickCount` | Gets the timer tick count in the event argument. |

---

### `TaskDialogCommonButtons`
> This enum specifies the common buttons to be displayed in the task dialog.

---

### `TaskDialogIcon`
> This enum is a representation of standard icons to be used in main and footer areas of the task dialog.

---

### `TaskDialogNotification`
> Notification flags used in a task dialog callback.

---

### `TaskDialogResult`
> This enum specifies the task dialog result.

---

