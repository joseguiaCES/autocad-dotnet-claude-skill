# Colors

> Namespace: `Autodesk.AutoCAD.Colors`  
> AutoCAD 2025 (net8.0)

---

### `Color`
> This .NET class wraps the AcCmColor ObjectARX class.

**Constructors:**

- `Color()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Blue` | Accesses the blue component of the color value in the range 0 to 255. |
| `BookName` | Accesses the book name. |
| `ColorIndex` | Accesses the color index. |
| `ColorMethod` | Accesses the color method. |
| `ColorName` | Accesses the color name. |
| `ColorNameForDisplay` | Accesses the color name for the display. |
| `ColorValue` | Accesses the color value. |
| `Description` | Accesses the description. |
| `DictionaryKey` | Accesses the dictionary key. |
| `DictionaryKeyLength` | Accesses the dictionary key length. |
| `EntityColor` | Accesses the entity color. |
| `Explanation` | Accesses the explanation. |
| `Green` | Accesses the green component of the color value in the range 0 to 255. |
| `HasBookName` | Assesses if a book name exists. |
| `HasColorName` | Assesses if a color name exists. |
| `IsByAci` | Assesses if the color is defined by ACI. |
| `IsByBlock` | Assesses if the color is by a block. |
| `IsByColor` | Assesses if the color is by another color. |
| `IsByLayer` | Wrap the ObjectARX function AcCmColor.isByLayer(). |
| `IsByPen` | Assesses if the color is by a pen. |
| `IsForeground` | Assesses if the color is from the foreground. |
| `IsNone` | Assesses if there is no color. |
| `PenIndex` | Assesses the pen index. |
| `Red` | Accesses the red component of the color value in the range 0 to 255. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Audit(AuditInfo)` | This function is called by AutoCAD when the AUDIT command is executed. |
| `Clone` | Clones the object. |
| `CompareTo(Object)` | Returns a value comparison integer. |
| `DwgIn(DwgFiler)` | This function does some internal bookkeeping, calls the object's DwgInFields() function, and then... |
| `DwgOut(DwgFiler)` | This function does some internal bookkeeping, calls the object's function, and then writes out an... |
| `DxfIn(DxfFiler, Int32)` | This function reads the DXF file specified into the database object and returns the ACI color value. |
| `DxfOut(DxfFiler, Int32)` | This function creates an DXF file and writes the ACI color value. |
| `Equals(Object)` | Returns the truthiness of the object comparison. |
| `FromColor(Color)` | This is FromColor, a member of class Color. |
| `FromColor(Color)` | Returns a new color object using value. |
| `FromDictionaryName(String)` | Returns a new color object using a dictionary name. |
| `FromNames(String, String)` | This function sets the color name and book name. |
| `FromRgb(Byte, Byte, Byte)` | Creates a new Color object using the input Red, Green, and Blue channel values. |
| `GetColorValue(Int16, Color)` | Converts an AutoCAD Color Index (ACI) value to System.Drawing.Color taking the current background... |
| `GetHashCode` | Returns the hash code for this object. |
| `ToString` | Returns an equivalent string representation of this object. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |

---

### `ColorConverter`
> This class performs conversions between Autodesk.AutoCAD.Colors.Color objects and ACI, RGB, and AutoCAD Color Book names.

**Methods:**

| Method | Description |
|--------|-------------|
| `CanConvertFrom(ITypeDescriptorContext, Type)` | Returns true if sourceType can be converted to this type. |
| `ConvertFrom(ITypeDescriptorContext, CultureInfo, Object)` | Returns the converted object. |
| `ConvertTo(ITypeDescriptorContext, CultureInfo, Object, Type)` | This method converts value to type destinationType. |

---

### `ColorMethod`
> This .NET class wraps the AcCmEntityColor::ColorMethod ObjectARX enum.

---

### `EntityColor`
> This .NET class wraps the AcCmEntityColor ObjectARX class.

**Constructors:**

- `EntityColor(Byte, Byte, Byte)` — Initializes the color using the supplied RGB values.
- `EntityColor(ColorMethod, Int32)` — Initializes the color method and color index.
- `EntityColor(ColorMethod)` — Initializes the color value to 0 and sets the color method to value.
- `EntityColor(Int32)` — Constructs the object through an integer color index.

**Properties:**

| Property | Description |
|----------|-------------|
| `Blue` | Accesses the color value's blue component. |
| `ColorIndex` | Accesses the AutoCAD color index (ACI) value. |
| `ColorMethod` | Accesses the color method. |
| `Green` | Accesses the color value's green component. |
| `IsByAci` | Assesses if the color is defined by ACI. |
| `IsByBlock` | Assesses if the color is by a block. |
| `IsByColor` | Assesses if the color is by another color. |
| `IsByLayer` | Wrap the ObjectARX function Color.isByLayer(). |
| `IsByPen` | Assesses if the color is by a pen. |
| `IsForeground` | Assesses if the color is from the foreground. |
| `IsLayerFrozen` | Assesses if the layer is frozen. |
| `IsLayerFrozenOrOff` | For internal use only. |
| `IsLayerOff` | Assesses if the layer is off. |
| `IsNone` | Assesses if there is no color. |
| `LayerIndex` | Assesses the layer index. |
| `PenIndex` | Assesses the pen index. |
| `Red` | Accesses the color value's red component. |
| `TrueColor` | Accesses the color through an EntityColor object. |

**Methods:**

| Method | Description |
|--------|-------------|
| `LookUpAci(Byte, Byte, Byte)` | This method maps the RGB values given to an ACI value, and returns the closest match. |
| `LookUpRgb(Byte)` | Looks up the RGB value. |

---

### `Transparency`
> This .NET class wraps the AcCmTransparency ObjectARX class.

**Constructors:**

- `Transparency(Byte)` — Creates a Transparency based on an alpha value.
- `Transparency(TransparencyMethod)` — Copy constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Alpha` | Accesses the alpha value. |
| `IsByAlpha` | Assesses if the transparency method is ByAlpha. |
| `IsByBlock` | Assesses if the transparency method is ByBlock. |
| `IsByLayer` | Assesses if the transparency method is ByLayer. |
| `IsClear` | Assesses if the transparency method is ByAlpha and the alpha value is zero. |
| `IsInvalid` | Indicates whether this object is currently set to an invalid value (the default for a newly creat... |
| `IsSolid` | Assesses if the transparency method is ByAlpha and the alpha value is 255. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `op_Equality(Transparency, Transparency)` | Returns true if a equals b. |
| `op_Inequality(Transparency, Transparency)` | Returns true if a is not equal to b. |
| `ToString` | Returns an equivalent string representation of this object. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |

---

### `TransparencyMethod`
> This .NET class wraps the AcCmTransparency::transparencyMethod ObjectARX enumeration.

---

