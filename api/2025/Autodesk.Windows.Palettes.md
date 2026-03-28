# Autodesk.Windows.Palettes

> Namespace: `Autodesk.Windows.Palettes`
> AutoCAD 2025 (net8.0)

## Large Classes (separate files)

- **[`PaletteTheme`](Autodesk.Windows.Palettes.PaletteTheme.md)** (861 members) — This class provides themed colors, fonts and brushes info...

---

### `HighlightItemInfo`
> This is class Autodesk.Windows.Palettes.HighlightItemInfo.

**Constructors:**

- `HighlightItemInfo(Int32, Int32)` — This is HighlightItemInfo, a member of class HighlightItemInfo.

---

### `IAcSeamlessHost`
> This is class Autodesk.Windows.Palettes.IAcSeamlessHost.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetMFCDialogHighlightItems(String)` | This is GetMFCDialogHighlightItems, a member of class IAcSeamlessHost. |

**Events:**

| Event | Description |
|-------|-------------|
| `HighlightRefreshed` | This is HighlightRefreshed, a member of class IAcSeamlessHost. |
| `HighlightStateChanged` | This is HighlightStateChanged, a member of class IAcSeamlessHost. |

---

### `LocationChangingEventArgs`
> This is class Autodesk.Windows.Palettes.LocationChangingEventArgs.

**Properties:**

| Property | Description |
|----------|-------------|
| `Location` | This is Location, a member of class LocationChangingEventArgs. |
| `NewLocation` | This is NewLocation, a member of class LocationChangingEventArgs. |

---

### `Palette`
> This is class Autodesk.Windows.Palettes.Palette.

**Constructors:**

- `Palette()` — This is Palette, a member of class Palette.
- `Palette(String)` — This is Palette, a member of class Palette.

**Properties:**

| Property | Description |
|----------|-------------|
| `Id` | This is Id, a member of class Palette. |
| `Image` | This is Image, a member of class Palette. |
| `MaxHeight` | This is MaxHeight, a member of class Palette. |
| `MaxWidth` | This is MaxWidth, a member of class Palette. |
| `MinHeight` | This is MinHeight, a member of class Palette. |
| `MinWidth` | This is MinWidth, a member of class Palette. |
| `PaletteSet` | This is PaletteSet, a member of class Palette. |
| `Title` | This is Title, a member of class Palette. |

**Events:**

| Event | Description |
|-------|-------------|
| `PropertyChanged` | This is PropertyChanged, a member of class Palette. |
| `PropertyChanging` | This is PropertyChanging, a member of class Palette. |

---

### `PaletteActivatedEventArgs`
> This is class Autodesk.Windows.Palettes.PaletteActivatedEventArgs.

**Constructors:**

- `PaletteActivatedEventArgs(Palette, Palette)` — This is PaletteActivatedEventArgs, a member of class PaletteActivatedEventArgs.

**Properties:**

| Property | Description |
|----------|-------------|
| `ActivatedPalette` | This is ActivatedPalette, a member of class PaletteActivatedEventArgs. |
| `DeactivatedPalette` | This is DeactivatedPalette, a member of class PaletteActivatedEventArgs. |

---

### `PaletteActivatingEventArgs`
> This is class Autodesk.Windows.Palettes.PaletteActivatingEventArgs.

**Constructors:**

- `PaletteActivatingEventArgs(Palette, Palette)` — This is PaletteActivatingEventArgs, a member of class PaletteActivatingEventArgs.

**Properties:**

| Property | Description |
|----------|-------------|
| `PaletteToActivate` | This is PaletteToActivate, a member of class PaletteActivatingEventArgs. |
| `PaletteToDeactivate` | This is PaletteToDeactivate, a member of class PaletteActivatingEventArgs. |

---

### `PaletteDockManager`
> This is class Autodesk.Windows.Palettes.PaletteDockManager.

**Constructors:**

- `PaletteDockManager()` — This is paletteDockManager, a member of class PaletteDockManager.

**Methods:**

| Method | Description |
|--------|-------------|
| `mainFrameWindow` | This is mainFrameWindow, a member of class PaletteDockManager. |
| `paletteDockManager` | This is paletteDockManager, a member of class PaletteDockManager. |
| `SetMainFrameWindow(IntPtr)` | This is SetMainFrameWindow, a member of class PaletteDockManager. |

---

### `PaletteService`
> This is class Autodesk.Windows.Palettes.PaletteService.

**Properties:**

| Property | Description |
|----------|-------------|
| `AcSeamlessHost` | This is AcSeamlessHost, a member of class PaletteService. |

**Methods:**

| Method | Description |
|--------|-------------|
| `EnableInput(Boolean)` | This is EnableInput, a member of class PaletteService. |

---

### `PaletteSet`
> This is class Autodesk.Windows.Palettes.PaletteSet.

**Constructors:**

- `PaletteSet()` — This is PaletteSet, a member of class PaletteSet.
- `PaletteSet(String)` — This is PaletteSet, a member of class PaletteSet.

**Properties:**

| Property | Description |
|----------|-------------|
| `ActivePaletteIndex` | This is ActivePaletteIndex, a member of class PaletteSet. |
| `Id` | This is Id, a member of class PaletteSet. |
| `Image` | This is Image, a member of class PaletteSet. |
| `MaxHeight` | This is MaxHeight, a member of class PaletteSet. |
| `MaxWidth` | This is MaxWidth, a member of class PaletteSet. |
| `MinHeight` | This is MinHeight, a member of class PaletteSet. |
| `MinWidth` | This is MinWidth, a member of class PaletteSet. |
| `PaletteCount` | This is PaletteCount, a member of class PaletteSet. |
| `SelectorType` | This is SelectorType, a member of class PaletteSet. |
| `Title` | This is Title, a member of class PaletteSet. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ActivatePalette(Int32)` | This is ActivatePalette, a member of class PaletteSet. |
| `Add(Palette)` | This is Add, a member of class PaletteSet. |
| `addPaletteContent` | This is addPaletteContent, a member of class PaletteSet. |
| `Dispose` | This is Dispose, a member of class PaletteSet. |
| `Hide` | This is Hide, a member of class PaletteSet. |
| `IndexOfPalette(Palette)` | This is IndexOfPalette, a member of class PaletteSet. |
| `PaletteAtIndex(Int32)` | This is PaletteAtIndex, a member of class PaletteSet. |
| `Remove(Palette)` | This is Remove, a member of class PaletteSet. |
| `RemovePaletteAtIndex(Int32)` | This is RemovePaletteAtIndex, a member of class PaletteSet. |
| `Show` | This is Show, a member of class PaletteSet. |
| `UpdateWindowMinMaxSize` | This is UpdateWindowMinMaxSize, a member of class PaletteSet. |

**Events:**

| Event | Description |
|-------|-------------|
| `Closed` | This is Closed, a member of class PaletteSet. |
| `IsSelectedChanged` | This is IsSelectedChanged, a member of class PaletteSet. |
| `PaletteActivated` | This is PaletteActivated, a member of class PaletteSet. |
| `PaletteActivating` | This is PaletteActivating, a member of class PaletteSet. |
| `PropertyChanged` | This is PropertyChanged, a member of class PaletteSet. |
| `PropertyChanging` | This is PropertyChanging, a member of class PaletteSet. |

---

### `PaletteSetSelectorType`
> This is record Autodesk.Windows.Palettes.PaletteSetSelectorType.

---

### `PaletteSettings`
> The PaletteSettings object is a collection of properties that apply to the palette system as a whole.

**Properties:**

| Property | Description |
|----------|-------------|
| `CurrentTheme` | This is CurrentTheme, a member of class PaletteSettings. |

**Methods:**

| Method | Description |
|--------|-------------|
| `EnableInput(Boolean)` | This is EnableInput, a member of class PaletteSettings. |

**Events:**

| Event | Description |
|-------|-------------|
| `PropertyChanged` | This is PropertyChanged, a member of class PaletteSettings. |
| `PropertyChanging` | This is PropertyChanging, a member of class PaletteSettings. |

---

### `PaletteThemeDefaults`
> This is class Autodesk.Windows.Palettes.PaletteThemeDefaults.

**Properties:**

| Property | Description |
|----------|-------------|
| `DarkOverallColor` | This is DarkOverallColor, a member of class PaletteThemeDefaults. |
| `DarkTextColor` | This is DarkTextColor, a member of class PaletteThemeDefaults. |
| `LightOverallColor` | This is LightOverallColor, a member of class PaletteThemeDefaults. |
| `LightTextColor` | This is LightTextColor, a member of class PaletteThemeDefaults. |

---

### `SizeChangingEventArgs`
> This is class Autodesk.Windows.Palettes.SizeChangingEventArgs.

**Properties:**

| Property | Description |
|----------|-------------|
| `NewSize` | This is NewSize, a member of class SizeChangingEventArgs. |
| `Size` | This is Size, a member of class SizeChangingEventArgs. |

---

### `Win32Palette`
> This is class Autodesk.Windows.Palettes.Win32Palette.

**Properties:**

| Property | Description |
|----------|-------------|
| `SourceHWND` | This is SourceHWND, a member of class Win32Palette. |

---

### `Win32PaletteSet`
> This is class Autodesk.Windows.Palettes.Win32PaletteSet.

**Constructors:**

- `Win32PaletteSet()` — This is Win32PaletteSet, a member of class Win32PaletteSet.

**Properties:**

| Property | Description |
|----------|-------------|
| `HWND` | This is HWND, a member of class Win32PaletteSet. |

---

### `WindowPositionChangedEventArgs`
> This is class Autodesk.Windows.Palettes.WindowPositionChangedEventArgs.

**Constructors:**

- `WindowPositionChangedEventArgs(Boolean, Boolean)` — This is WindowPositionChangedEventArgs, a member of class WindowPositionChangedEventArgs.

**Properties:**

| Property | Description |
|----------|-------------|
| `Moved` | This is Moved, a member of class WindowPositionChangedEventArgs. |
| `Sized` | This is Sized, a member of class WindowPositionChangedEventArgs. |

---

