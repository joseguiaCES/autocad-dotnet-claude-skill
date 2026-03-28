# Autodesk.Windows.Forms

> Namespace: `Autodesk.Windows.Forms`
> AutoCAD 2025 (net8.0)

---

### `AdaptiveImage`
> Provides static methods that load bitmap images adaptively depending on dpi settings.

**Methods:**

| Method | Description |
|--------|-------------|
| `Bitmap(Byte[])` | Creates a new from the provided buffer. |
| `Bitmap(Stream)` | Creates a new from the provided stream. |
| `Bitmap(ResourceManager, String)` | Creates a new from the provided and resource name. |
| `Bitmap(Uri)` | Creates a new from the provided URI. |
| `Icon(Byte[])` | Creates a new from the provided buffer. |
| `Icon(Stream)` | Creates a new from the provided stream. |
| `Icon(ResourceManager, String)` | Creates a new from the provided and resource name. |
| `Icon(Uri)` | Creates a new from the provided URI. |

---

### `ButtonBaseExtensions`
> Provides a set of static methods that extend Windows Forms button control classes derived from .

**Methods:**

| Method | Description |
|--------|-------------|
| `EnableAutoScaleImage(ButtonBase, ContainerControl)` | Enables automatic scaling on the image that is displayed on , when its container is scaled. |

---

### `ContainerExtensions`
> Provides a set of static methods that extend Windows Forms containers like and .

**Methods:**

| Method | Description |
|--------|-------------|
| `AutoScaleCompletedRegister(ContainerControl, EventHandler)` | Registers the specified event handler which is called when the specified container has completed ... |
| `AutoScaleCompletedUnregister(ContainerControl, EventHandler)` | Unregisters the specified event handler which was previously registered using . |
| `EnableDefaultAutoScale(ContainerControl, AutoScaleMode)` | Enables automatic scaling supported by Windows Forms. |
| `GetAbsoluteScaleFactor(ContainerControl)` | Gets the current scale factor of the . |
| `OnScaleControl(ContainerControl, SizeF)` | Notifies the framework that the specified container is being scaled. |

---

### `ControlExtensions`
> Provides a set of static methods that extend Windows Forms control classes derived from .

**Methods:**

| Method | Description |
|--------|-------------|
| `FindContainerAbsoluteScaleFactor(Control)` | Gets the current scale factor of the container that contains the . |

---

### `DataGridViewExtensions`
> Provides a set of static methods that extend Windows Forms control class .

**Methods:**

| Method | Description |
|--------|-------------|
| `EnableAutoScaleColumnWidth(DataGridView, ContainerControl)` | Enables automatic scaling on the column widths of , when its container is scaled. |
| `ScaleColumnWidth(DataGridView, ContainerControl)` | Scales the column widths of for once, using the current scale factor retrieved from its container. |
| `ScaleColumnWidth(DataGridViewColumn, ContainerControl)` | Scales the width of for once, using the current scale factor retrieved from its container. |

---

### `FormExtensions`
> Provides a set of static methods that extend .

**Methods:**

| Method | Description |
|--------|-------------|
| `EnableDefaultAutoScale(Form, AutoScaleMode, Boolean)` | Enables automatic scaling supported by Windows Forms. |
| `WorkaroundInitialSize(Form)` | Notifies the framework to apply a workaround for the initial size issue of a form in high DPI dis... |

---

### `ImageListExtensions`
> Provides a set of static methods that extend Windows Forms component class .

**Methods:**

| Method | Description |
|--------|-------------|
| `AddStripScaled(ImageList, Image, Int32)` | Adds an image strip to , with automatic scaling. |
| `EnableAutoScale(ImageList, ContainerControl)` | Enables automatic scaling on , when its container is scaled. |
| `Scale(ImageList, ScaleFactor2D)` | Scales for once, using the specified scale factor. |

---

### `LabelExtensions`
> Provides a set of static methods that extend Windows Forms control class .

**Methods:**

| Method | Description |
|--------|-------------|
| `EnableAutoScaleImage(Label, ContainerControl)` | Enables automatic scaling on the image that is displayed on , when its container is scaled. |

---

### `ListViewExtensions`
> Provides a set of static methods that extend Windows Forms control class .

**Methods:**

| Method | Description |
|--------|-------------|
| `EnableAutoScaleColumnHeader(ListView, ContainerControl)` | Enables automatic scaling on the column widths of , when its container is scaled. |

---

### `PictureBoxExtensions`
> Provides a set of static methods that extend Windows Forms control class .

**Methods:**

| Method | Description |
|--------|-------------|
| `EnableAutoScaleImage(PictureBox, ContainerControl)` | Enables automatic scaling on the image that is displayed by , when its container is scaled. |

---

### `ScaleFactorExtensions`
> Provides a set of static methods that extend the scale factor structures for working with types in namespace.

**Methods:**

| Method | Description |
|--------|-------------|
| `MakeSafe(Int32, Int32, Int32)` | Converts the specified to be limited within a specified range. |
| `MakeSafe(Point, Int32, Int32)` | Converts x- and y-coordinates of the specified to be limited within a specified range. |
| `MakeSafe(Size, Int32, Int32)` | Converts horizontal and vertical components of the specified to be limited within a specified range. |
| `MakeSafeLocation(Rectangle, Int32, Int32)` | Converts Location property of the specified to be limited within a specified range. |
| `MakeSafeLTRB(Rectangle, Int32, Int32)` | Converts Left, Top, Right and Bottom properties of the specified to be limited within a specified... |
| `MakeSafeSize(Rectangle, Int32, Int32)` | Converts Size property of the specified to be limited within a specified range. |
| `Scale(ScaleFactor, Point, ScaleFactorAction, ScaleFactorRounding)` | Applies the scale factor to . |
| `Scale(ScaleFactor, PointF, ScaleFactorAction, ScaleFactorRounding)` | Applies the scale factor to . |
| `Scale(ScaleFactor, Rectangle, ScaleFactorAction, ScaleFactorRounding)` | Applies the scale factor to . |
| `Scale(ScaleFactor, RectangleF, ScaleFactorAction, ScaleFactorRounding)` | Applies the scale factor to . |
| `Scale(ScaleFactor, Size, ScaleFactorAction, ScaleFactorRounding)` | Applies the scale factor to . |
| `Scale(ScaleFactor, SizeF, ScaleFactorAction, ScaleFactorRounding)` | Applies the scale factor to . |
| `Scale(ScaleFactor2D, Point, ScaleFactorAction, ScaleFactorRounding)` | Applies the scale factor to . |
| `Scale(ScaleFactor2D, PointF, ScaleFactorAction, ScaleFactorRounding)` | Applies the scale factor to . |
| `Scale(ScaleFactor2D, Rectangle, ScaleFactorAction, ScaleFactorRounding)` | Applies the scale factor to . |
| `Scale(ScaleFactor2D, RectangleF, ScaleFactorAction, ScaleFactorRounding)` | Applies the scale factor to . |
| `Scale(ScaleFactor2D, Size, ScaleFactorAction, ScaleFactorRounding)` | Applies the scale factor to . |
| `Scale(ScaleFactor2D, SizeF, ScaleFactorAction, ScaleFactorRounding)` | Applies the scale factor to . |
| `ToScaleFactor2D(Size)` | Converts the to the equivalent . |
| `ToScaleFactor2D(SizeF)` | Converts the to the equivalent . |
| `ToSize(ScaleFactor2D, ScaleFactorRounding)` | Converts the to the equivalent . |
| `ToSizeF(ScaleFactor2D, ScaleFactorRounding)` | Converts the to the equivalent . |

---

### `SplitContainerExtensions`
> Provides a set of static methods that extend Windows Forms control class .

**Methods:**

| Method | Description |
|--------|-------------|
| `EnableAutoScaleMinSize(SplitContainer, ContainerControl)` | Enables automatic scaling on the minimal sizes of panels in , when its container is scaled. |
| `UseSystemSizeCursor(SplitContainer)` | Uses the default two-headed horizontal/vertical sizing cursor from OS to replace the Windows Form... |

---

### `SplitterExtensions`
> Provides a set of static methods that extend Windows Forms control class .

**Methods:**

| Method | Description |
|--------|-------------|
| `EnableAutoScaleMin(Splitter, ContainerControl)` | Enables automatic scaling on the minimal sizes of , when its container is scaled. |
| `UseSystemSizeCursor(Splitter)` | Uses the default two-headed horizontal/vertical sizing cursor from OS to replace the Windows Form... |

---

### `TreeViewExtensions`
> Provides a set of static methods that extend Windows Forms control class .

**Methods:**

| Method | Description |
|--------|-------------|
| `EnableAutoScaleIndent(TreeView, ContainerControl, Int32)` | Enables automatic scaling on the indent of , when its container is scaled. |

---

