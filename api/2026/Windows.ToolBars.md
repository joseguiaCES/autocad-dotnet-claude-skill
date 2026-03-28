# Windows.ToolBars

> Namespace: `Autodesk.Windows.ToolBars`  
> AutoCAD 2026 (net8.0)

---

### `QuickAccessStandardCommands`
> Specifies the standard commands supplied by the quick access toolbar.

---

### `QuickAccessToolBarSource`
> The Quick Access Toolbar (QAT) is a toolbar tray containing a single toolbar that resides either in the caption bar of the application frame or in a window directly below the ribbon.

**Properties:**

| Property | Description |
|----------|-------------|
| `DefaultCommands` | Specifies the standard commands that are included in the quick access toolbar. |
| `IsMenuBarVisible` | Gets and sets the flag that indicates whether the menu bar is currently visible. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddStandardItem(RibbonItem)` | Adds the specified item to the standard items collection. |
| `CopyFrom(ToolBarSource)` | Copies the properties of the specified toolbar source to this toolbar source. |
| `FindStandardCommand(QuickAccessStandardCommands)` | Returns the ribbon item for the specified standard command id. |
| `RemoveStandardItem(RibbonItem)` | Removes the specified item from the standard items collection. |
| `StandardCommandId(QuickAccessStandardCommands)` | Returns the string id of the specified standard command id. |

---

### `QuickAccessToolBarTraySource`
> Status bars are toolbar trays containing a collection with no more than 3 toolbars.

**Properties:**

| Property | Description |
|----------|-------------|
| `Source` | Gets the quick access toolbar source for this toolbar tray. |

---

### `StatusBarSource`
> The StatusBarSource is the data source for a status bar.

**Properties:**

| Property | Description |
|----------|-------------|
| `CustomizeMenuPlacement` | Gets the placement of Customize Menu in StatusBar which appear on the screen. |
| `OverflowPopupPlacement` | Gets the placement of Popup controls in StatusBar which appear on the screen. |

---

### `StatusBarTraySource`
> Status bars are toolbar trays containing a collection with no more than 3 toolbars.

---

### `ToolBarShareButton`
> The Share Drawing button next to the Quick Access toolbar (QAT) is a button that allows you to share a link to a copy of the current drawing, and allows the drawing to be viewed or edited in the AutoCAD web app.

**Constructors:**

- `ToolBarShareButton()` — Constructor.

---

### `ToolBarSource`
> The toolbar data source.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsShareButtonVisible` | Gets or sets the visibility of the Share Drawing button that is next to the Quick Access toolbar ... |
| `ShareButton` | Gets or sets the ToolBarShareButton that represents the Share Drawing button next to the Quick Ac... |

**Events:**

| Event | Description |
|-------|-------------|
| `PropertyChanged` | This is PropertyChanged, a member of class ToolBarSource. |

---

