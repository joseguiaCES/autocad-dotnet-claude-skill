# Autodesk.Windows.Interop

> Namespace: `Autodesk.Windows.Interop`
> AutoCAD 2025 (net8.0)

---

### `InteropAdaptiveBitmap`
> Provides a specialized that loads bitmap images adaptively depending on dpi settings in interoperability scenarios.

**Properties:**

| Property | Description |
|----------|-------------|
| `DpiX` | Gets the horizontal dpi of the bitmap. |
| `DpiY` | Gets the vertical dpi of the bitmap. |
| `Format` | Gets the pixel format of the bitmap data. |
| `Palette` | Gets the color palette of the bitmap, if one is specified. |
| `PixelHeight` | Gets the height of the bitmap in pixels. |
| `PixelWidth` | Gets the width of the bitmap in pixels. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyPixels(Array, Int32, Int32)` | Copies the bitmap pixel data into an array of pixels with the specified stride, starting at the s... |
| `CopyPixels(Int32Rect, Array, Int32, Int32)` | Copies the bitmap pixel data within the specified rectangle into an array of pixels that has the ... |
| `CopyPixels(Int32Rect, IntPtr, Int32, Int32)` | Copies the bitmap pixel data within the specified rectangle. |
| `FromBitmap(Bitmap)` | Creates a new from the provided . |
| `FromHBitmap(IntPtr, Boolean)` | Creates a new managed from the provided pointer to an unmanaged bitmap. |
| `FromHBitmap(IntPtr, Boolean, Color)` | Creates a new managed from the provided pointer to an unmanaged bitmap. |
| `FromIcon(Icon)` | Creates a new from the provided . |
| `FromResourceManager(ResourceManager, String)` | Creates a new from the provided and resource name. |

**Events:**

| Event | Description |
|-------|-------------|
| `DecodeFailed` | Occurs when the image fails to load, due to a corrupt image header. |

---

