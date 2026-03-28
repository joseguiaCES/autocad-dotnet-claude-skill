# Autodesk.Windows.Media

> Namespace: `Autodesk.Windows.Media`
> AutoCAD 2025 (net8.0)

---

### `AdaptiveBitmap`
> Provides a specialized that loads bitmap images adaptively depending on dpi settings.

**Constructors:**

- `AdaptiveBitmap()` — Initializes a new instance of the class.
- `AdaptiveBitmap(Uri)` — Initializes a new instance of the class by using the supplied URI.

**Properties:**

| Property | Description |
|----------|-------------|
| `BaseUri` | Gets or sets a value that represents the base URI of the current context. |
| `DpiX` | Gets the horizontal dpi of the bitmap. |
| `DpiY` | Gets the vertical dpi of the bitmap. |
| `Format` | Gets the pixel format of the bitmap data. |
| `Palette` | Gets the color palette of the bitmap, if one is specified. |
| `PixelHeight` | Gets the height of the bitmap in pixels. |
| `PixelWidth` | Gets the width of the bitmap in pixels. |
| `UriSource` | Gets or sets the URI source. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyPixels(Array, Int32, Int32)` | Copies the bitmap pixel data into an array of pixels with the specified stride, starting at the s... |
| `CopyPixels(Int32Rect, Array, Int32, Int32)` | Copies the bitmap pixel data within the specified rectangle into an array of pixels that has the ... |
| `CopyPixels(Int32Rect, IntPtr, Int32, Int32)` | Copies the bitmap pixel data within the specified rectangle. |

**Events:**

| Event | Description |
|-------|-------------|
| `DecodeFailed` | Occurs when the image fails to load, due to a corrupt image header. |

**Fields:**

| Field | Description |
|-------|-------------|
| `UriSourceProperty` | Identifies the dependency property. |

---

