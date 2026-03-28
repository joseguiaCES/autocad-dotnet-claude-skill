# Autodesk.Windows.Themes

> Namespace: `Autodesk.Windows.Themes`
> AutoCAD 2025 (net8.0)

---

### `ColorDictionary`
> This is class Autodesk.Windows.Themes.ColorDictionary.

---

### `FontInfo`
> This is class Autodesk.Windows.Themes.FontInfo.

**Constructors:**

- `FontInfo(Double, FontWeight, FontFamily, FontStyle)` — This is FontInfo, a member of class FontInfo.

**Properties:**

| Property | Description |
|----------|-------------|
| `FontFamily` | This is FontFamily, a member of class FontInfo. |
| `FontSize` | This is FontSize, a member of class FontInfo. |
| `FontStyle` | This is FontStyle, a member of class FontInfo. |
| `FontWeight` | This is FontWeight, a member of class FontInfo. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(FontInfo)` | This is Equals, a member of class FontInfo. |

---

### `HSBColor`
> This class represents HSB format color in managed code.

**Constructors:**

- `HSBColor()` — Create a new HSBColor object with default color (0, 0, 0, 100).
- `HSBColor(Double, Double, Double, Double)` — Create a new HSBColor object with provided color.
- `HSBColor(String)` — Create a new HSBColor object with string format.

**Properties:**

| Property | Description |
|----------|-------------|
| `Brightness` | Get and set the Brightness value of HSBColor. |
| `Hue` | Get and set the Hue value of HSBColor. |
| `Opacity` | Get and set the Opacity value of HSBColor. |
| `Operation` | This is Operation, a member of class HSBColor. |
| `Saturation` | Get and set the Saturation value of HSBColor. |

**Methods:**

| Method | Description |
|--------|-------------|
| `op_Addition(HSBColor, HSBColor)` | Multiply operation for 2 HSBColor. |
| `op_Multiply(HSBColor, HSBColor)` | Multiply operation for 2 HSBColor. |
| `op_Subtraction(HSBColor, HSBColor)` | Multiply operation for 2 HSBColor. |
| `SetHSB(Double, Double, Double, Double)` | Set HSB color. |
| `ToColor` | Covert current HSBColor to Color object. |
| `ToString` | Return the string of HSBColor object. |
| `ToString(Int32)` | Return the string of HSBColor object. |

---

### `HSBColorDictionary`
> This is class Autodesk.Windows.Themes.HSBColorDictionary.

---

### `HSBColors`
> This is class Autodesk.Windows.Themes.HSBColors.

**Properties:**

| Property | Description |
|----------|-------------|
| `BaseColorKey` | This is BaseColorKey, a member of class HSBColors. |

---

### `HSBColorsDictionary`
> This is class Autodesk.Windows.Themes.HSBColorsDictionary.

---

### `HSBColorUtil`
> This is class Autodesk.Windows.Themes.HSBColorUtil.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetPaletteThemeHSBColors(HSBColor)` | This is GetPaletteThemeHSBColors, a member of class HSBColorUtil. |

---

### `ImageSources`
> This class is used to access and manage the global image reources in Windows resource DLLs.

**Properties:**

| Property | Description |
|----------|-------------|
| `Images` | Provides access to the theme image sources. |
| `Uris` | Provides access to the theme image URIs. |

**Events:**

| Event | Description |
|-------|-------------|
| `PropertyChanged` | This is PropertyChanged, a member of class ImageSources. |
| `PropertyChanging` | This is PropertyChanging, a member of class ImageSources. |

---

### `InPlaceEditorTheme`
> This is class Autodesk.Windows.Themes.InPlaceEditorTheme.

**Constructors:**

- `InPlaceEditorTheme()` — This is InPlaceEditorTheme, a member of class InPlaceEditorTheme.
- `InPlaceEditorTheme(HSBColor)` — This is InPlaceEditorTheme, a member of class InPlaceEditorTheme.

**Properties:**

| Property | Description |
|----------|-------------|
| `CompositeHardShadowColor` | This is CompositeHardShadowColor, a member of class InPlaceEditorTheme. |
| `CompositeSoftShadowColor` | This is CompositeSoftShadowColor, a member of class InPlaceEditorTheme. |
| `CornerResizeColor` | This is CornerResizeColor, a member of class InPlaceEditorTheme. |
| `CornerResizeShadowColor` | This is CornerResizeShadowColor, a member of class InPlaceEditorTheme. |
| `FillColor` | This is FillColor, a member of class InPlaceEditorTheme. |
| `GlyphColor` | This is GlyphColor, a member of class InPlaceEditorTheme. |
| `GlyphShadowColor` | This is GlyphShadowColor, a member of class InPlaceEditorTheme. |
| `IsDark` | This is IsDark, a member of class InPlaceEditorTheme. |
| `OutlineColor` | This is OutlineColor, a member of class InPlaceEditorTheme. |
| `OverallColor` | This is OverallColor, a member of class InPlaceEditorTheme. |
| `OverallTextColor` | This is OverallTextColor, a member of class InPlaceEditorTheme. |
| `ShadowLineColor` | This is ShadowLineColor, a member of class InPlaceEditorTheme. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(InPlaceEditorTheme)` | This is Equals, a member of class InPlaceEditorTheme. |

---

### `InPlaceEditorThemeDefaults`
> This is class Autodesk.Windows.Themes.InPlaceEditorThemeDefaults.

**Properties:**

| Property | Description |
|----------|-------------|
| `DarkOverallColor` | This is DarkOverallColor, a member of class InPlaceEditorThemeDefaults. |
| `DarkTextColor` | This is DarkTextColor, a member of class InPlaceEditorThemeDefaults. |
| `LightOverallColor` | This is LightOverallColor, a member of class InPlaceEditorThemeDefaults. |
| `LightTextColor` | This is LightTextColor, a member of class InPlaceEditorThemeDefaults. |

---

### `OverridePaletteTheme`
> This is class Autodesk.Windows.Themes.OverridePaletteTheme.

**Properties:**

| Property | Description |
|----------|-------------|
| `Dark` | This is Dark, a member of class OverridePaletteTheme. |
| `Default` | This is Default, a member of class OverridePaletteTheme. |
| `Images` | This is Images, a member of class OverridePaletteTheme. |
| `Light` | This is Light, a member of class OverridePaletteTheme. |
| `Theme` | This is Theme, a member of class OverridePaletteTheme. |
| `Uris` | This is Uris, a member of class OverridePaletteTheme. |

**Events:**

| Event | Description |
|-------|-------------|
| `PropertyChanged` | This is PropertyChanged, a member of class OverridePaletteTheme. |

---

### `ThemeBase`
> This is class Autodesk.Windows.Themes.ThemeBase.

---

### `ThemeColorGenerator`
> This is class Autodesk.Windows.Themes.ThemeColorGenerator.

**Constructors:**

- `ThemeColorGenerator(HSBColor)` — This is ThemeColorGenerator, a member of class ThemeColorGenerator.

**Properties:**

| Property | Description |
|----------|-------------|
| `OverallColor` | This is OverallColor, a member of class ThemeColorGenerator. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GenerateColor(HSBColor)` | This is GenerateColor, a member of class ThemeColorGenerator. |
| `GenerateColor(HSBColor, HSBColor)` | This is GenerateColor, a member of class ThemeColorGenerator. |
| `GenerateHSBColor(HSBColor)` | This is GenerateHSBColor, a member of class ThemeColorGenerator. |
| `GenerateHSBColor(HSBColors, HSBColorDictionary)` | This is GenerateHSBColor, a member of class ThemeColorGenerator. |
| `GenerateHSBColor(HSBColor, HSBColor)` | This is GenerateHSBColor, a member of class ThemeColorGenerator. |

---

### `ThemedImageSource`
> ThemedImageSources is a new .NET class that is used to represent image source.

**Constructors:**

- `ThemedImageSource()` — This is ThemedImageSource, a member of class ThemedImageSource.

---

### `ThemedImageUri`
> This is class Autodesk.Windows.Themes.ThemedImageUri.

**Constructors:**

- `ThemedImageUri()` — This is ThemedImageUri, a member of class ThemedImageUri.

---

### `ThemeManager`
> The ThemeManager is a singleton dependency object that holds all settings and provides access to the global objects within the theme framework.

**Properties:**

| Property | Description |
|----------|-------------|
| `CurrentInPlaceEditorTheme` | This is CurrentInPlaceEditorTheme, a member of class ThemeManager. |
| `CurrentPaletteTheme` | Gets or sets the Current theme. |
| `ImageSources` | This property is useful for binding in xaml to image resources contained in the acadbtn and other... |
| `InPlaceEditorSettings` | This is InPlaceEditorSettings, a member of class ThemeManager. |
| `Instance` | Returns the global instance of the ThemeManager class. |
| `PaletteSettings` | This property is usefule for binding in xaml to PaletteUiManager.Settings.CurrentTheme. |

**Events:**

| Event | Description |
|-------|-------------|
| `PropertyChanged` | This is PropertyChanged, a member of class ThemeManager. |
| `PropertyChanging` | This is PropertyChanging, a member of class ThemeManager. |

---

### `ThemeResources`
> This .NET class is used to access and manage the cultureless themed resources in the satellite assembly of a managed module.

**Constructors:**

- `ThemeResources(Type)` — Creates a new instance of the ThemeResources.object that looks up resources in satellite assemblies based on information from the specified type object.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetObject(String)` | This is GetObject, a member of class ThemeResources. |
| `GetThemedObject(String)` | This is GetThemedObject, a member of class ThemeResources. |

---

