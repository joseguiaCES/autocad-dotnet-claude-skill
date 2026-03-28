# GraphicsSystem

> Namespace: `Autodesk.AutoCAD.GraphicsSystem`  
> AutoCAD 2025 (net8.0)

## Large Classes (separate files)

- **[`View`](GraphicsSystem.View.md)** (71 members) — This .NET class wraps the View ObjectARX class.

---

### `CertificationData`
> This is class Autodesk.AutoCAD.GraphicsSystem.CertificationData.

---

### `ClientViewInfo`
> This .NET class wraps the AcGsClientViewInfo ObjectARX class.

**Constructors:**

- `ClientViewInfo()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AcadWindowId` | Accesses the AutoCAD window ID. |
| `ViewportId` | Accesses the Viewport ID. |
| `ViewportObjectId` | Accesses the Viewport Object ID. |

---

### `Configuration`
> This .NET class wraps the AcGsConfig ObjectARX class.

**Constructors:**

- `Configuration()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AdaptiveDegradation` | Returns true if adaptive degradation is enabled; it false if adaptive generation is disabled. |
| `CurrentDisplayDriver` | Queries the configuration settings for the current display driver. |
| `CurveTessellationTolerance` | Retrieves the amount of detail (tessellation lines or triangles) displayed for curves. |
| `DefaultHardwareAcceleratedDriver` | Retrieves the name and path of the default hardware accelerated driver. |
| `DiscardBackFaces` | Returns true if back faces are discarded; it returns false if they are drawn. |
| `DriverName` | Retrieves the driver name. |
| `DriverRevision` | Returns the revision number of this version of the driver. |
| `DriverSearchPath` | Retrieves the driver search path. |
| `DriverVersion` | Returns the major version number of the driver. |
| `DynamicTessellation` | Returns true if dynamic tessellation is enabled; it returns alse if dynamic tesselation is disabled. |
| `FrameRate` | Returns an integer between 1 and 60, representing the display speed in frames per second that mus... |
| `GenerateVertexNormals` | This is GenerateVertexNormals, a member of class Configuration. |
| `Handedness` | Retrieves the currently configured handedness of the data passed in to the GS. |
| `HardwareAcceleratedDriver` | Retrieves the name and path of the current hardware accelerated driver. |
| `MaxLODs` | Returns an integer between 1 and 10, representing the number of tessellations that the Graphics S... |
| `RedrawOnWindowExpose` | Returns true if geometry is re-rasterized before the screen is updated; it returns false if geome... |
| `SurfaceTessellationTolerance` | Retrieves the amount of detail (tessellation lines or triangles) displayed for surfaces.The retur... |
| `Transparency` | Accesses the transparency quality. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Configure` | Applies and saves configuration changes. |
| `DegradationChannelAt(Int32)` | Returns the degradation channel at the specified position in the degradation chain. |
| `GetCertificationData` | Gets aggregated Hardware Certification information. |
| `GetFeatureAvailableVal(UInt64)` | Get the available value for the hardware feature. |
| `GetFeatureMode` | Returns the current graphics hardware Feature Mode as a FeatureModeType enum value. |
| `GetFeatureModeAvailable` | Returns the available value for the graphics hardware Feature Mode. |
| `GetFeatureRecommendedVal(UInt64)` | Get the recommended value for the hardware feature. |
| `GetFeatureUsedVal(UInt64)` | Get the value of the hardware feature. |
| `GetHardwareAcceleratedDrivers` | Returns the name and path of the current hardware accelerated driver. |
| `GetVirtualDeviceName` | Gets the name of the virtual device. |
| `IsFeatureAvailable(UInt64)` | Returns a Boolean indicating whether a feature is available. |
| `IsFeatureEnabled(UInt64)` | Returns a Boolean indicating whether a hardware feature is enabled. |
| `IsFeatureRecommended(UInt64)` | Returns the hardware feature recommended status. |
| `IsHardwareAccelerationAvailable` | Queries the system on whether hardware acceleration is available or not. |
| `IsHardwareAccelerationEnabled` | Queries the system on whether hardware acceleration is enabled or not. |
| `IsHardwareAccelerationRecommended` | Queries the system on whether hardware acceleration is recommended or not. |
| `IsInConfiguring` | Returns true if the product is currently in the process of configuring the hardware, false otherw... |
| `IsNoHardwareOverrideEnabled` | Check to see if AutoCAD is running in safe mode. |
| `Restore` | Restores the hardware certification result. |
| `SaveToRegistry` | Saves the settings to the registry. |
| `SetFeatureEnabled(UInt64, Boolean)` | Enables or disables a particular hardware feature. |
| `SetFeatureUsedVal(UInt64, Int32)` | Set the value of the hardware feature. |
| `setHardwareAcceleration(Boolean)` | Specifies whether hardware acceleration is enabled. |
| `ShowConfigDialog(String)` | Displays various configuration related dialogs. |

---

### `DefaultLightingType`
> Describes the number lights by default.

---

### `DegradationChannel`
> This .NET class wraps the AcGsConfig::DegradationChannel ObjectARX class.

---

### `Device`
> This .NET class wraps the AcGsDevice ObjectARX class.

**Constructors:**

- `Device()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `BackgroundColor` | Returns the current background color of the device. |
| `DeviceRenderType` | Controls renderer type set by Device. |
| `IsValid` | Returns true when the device has the correct picture (no invalid flags or regions, no rasterizati... |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(View)` | Adds a view to be displayed on the device. |
| `Erase(View)` | Removes the view pointed to by view from the device. |
| `EraseAll` | Removes all views from the device. |
| `GetSnapshot(Rectangle)` | Gets a snapshot of the current graphics state of the device. |
| `Invalidate` | Flags the entire device area as invalid. |
| `OnDisplayChange(Int32, Int32, Int32)` | Tells the device that the Operating System Color Depth and/or Screen Resolution has changed, with... |
| `OnRealizeBackgroundPalette` | Tells the device to realize its palette in the background and is typically called by the client w... |
| `OnRealizeForegroundPalette` | Tells the device to realize its palette in the foreground and is typically called by the client w... |
| `OnSize(Size)` | This function should be called whenever the size of the device changes. |
| `SetLogicalPalette(Color[])` | Used to communicate the logical palette used by the client when it makes use of SubEntityTraits.S... |
| `SetPhysicalPalette(Color[])` | Specifies a physical palette. |
| `Update` | This message is propagated to all owned Views, and it forces the correct picture to be displayed ... |

---

### `DriverInfo`
> This class contains the Graphics system driver information.

**Constructors:**

- `DriverInfo(Boolean, String, String)` — This constructor sets the driver info and its hardware acceleration.
- `DriverInfo(String, String)` — This constructor sets the driver info.

**Properties:**

| Property | Description |
|----------|-------------|
| `Driver` | Accesses the driver file name. |
| `HardwareAccelerated` | Accesses the Hardware Acceleration property. |
| `Path` | Accesses the full path to the driver file. |

---

### `EffectListType`
> This is record Autodesk.AutoCAD.GraphicsSystem.EffectListType.

---

### `EffectStatus`
> This is class Autodesk.AutoCAD.GraphicsSystem.EffectStatus.

**Properties:**

| Property | Description |
|----------|-------------|
| `Available` | Gets and sets whether the hardware effect is available for use. |
| `EffectName` | Gets and sets the name of the hardware effect. |
| `EffectUniqueString` | Gets and sets the unique string identifier for the hardware effect name. |
| `Enabled` | Gets and sets whether the hardware effect is enabled. |
| `FeatureLevel` | Gets and sets the hardware feature level required for effect to be used. |
| `Recommended` | Gets and sets whether hardware effect is recommended for use. |

---

### `ErrorStatus`
> This .NET enum wraps the GS::ErrorStatus ObjectARX enum.

---

### `FeatureModeType`
> This enumeration describes hardware feature configuration mode types.

---

### `GraphicsKernel`
> This .NET class wraps the AcGsGraphicsKernel ObjectARX class.

**Constructors:**

- `GraphicsKernel(IntPtr)` — This is GraphicsKernel, a member of class GraphicsKernel.
- `GraphicsKernel()` — This is GraphicsKernel, a member of class GraphicsKernel.

---

### `Handedness`
> This .NET enum wraps the AcGsConfig::Handedness ObjectARX enum.

---

### `HighlightStyle`
> This .NET enum wraps the GS::HighlightStyle ObjectARX enum.

---

### `InvalidationHint`
> This .NET enum wraps the AcGsModel::InvalidationHint ObjectARX enum.

---

### `KernelDescriptor`
> This wraps the AcGsKernelDescriptor class.

**Methods:**

| Method | Description |
|--------|-------------|
| `addRequirement(ulong)` | Require support for a given capability. Effectively the same as addSupport but used for different... |
| `supports(ulong)` | Query support for a given capability. Effectively the same as requires but used for different doc... |

**Fields:**

| Field | Description |
|-------|-------------|
| `Drawing2D` | This capability indicates that the kernel supports fast 2D drawing (e.g., Whip). |
| `Drawing3D` | This capability indicates that the kernel supports "legacy" 3D drawing. |
| `Drawing3D2` | This capability indicates that the kernel supports 3D drawing. |
| `RapidRTRendering3D` | This capability indicates that the kernel supports Rapid RT rendering. |
| `Selection3D` | This capability indicates that the kernel supports 3D selection of objects. |

---

### `LinePattern`
> This .NET enum wraps the AcGs.LinePattern ObjectARX enum.

---

### `LineWeight`
> This is record Autodesk.AutoCAD.GraphicsSystem.LineWeight.

---

### `Manager`
> This .NET class wraps the AcGsManager ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `ActiveGraphicsKernels` | Gets an array of active graphics kernels. |
| `ActiveModels` | Gets an array of active graphics models. |
| `DeviceIndependentDisplaySize` | This is DeviceIndependentDisplaySize, a member of class Manager. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AcquireGraphicsKernel(KernelDescriptor)` | The Graphics Kernel is a descriptor of the underlying graphics system. |
| `CreateAutoCADDevice(GraphicsKernel, IntPtr)` | Creates an Device object. |
| `CreateAutoCADView(GraphicsKernel, Drawable)` | This function creates an View object. |
| `CreateAutoCADViewport(GraphicsKernel, ViewportTableRecord)` | Similar to CreateAutoCADView() except that the Drawable added to the View corresponds to the spec... |
| `CreateView(Device)` | This is CreateView, a member of class Manager. |
| `CreateViewport(Device, ViewportTableRecord)` | This is CreateViewport, a member of class Manager. |
| `DestroyView(View, ViewportTableRecord)` | Corresponds to CreateAutoCADView() method. |
| `GetActiveModels(Database)` | Gets an array of active "main" graphics models for a database. |
| `GetCurrent3dAcGsView(Int32)` | This is GetCurrent3dAcGsView, a member of class Manager. |
| `GetCurrentAcGsView(Int32)` | This is GetCurrentAcGsView, a member of class Manager. |
| `GetGsModel(TransientDrawingMode, Int32, Int32)` | Gets corresponding Model according to mode, subDrawingMode and viewportNumber. |
| `GetOffScreenDevice(GraphicsKernel)` | Gets an offscreen device for the specified kernel. |
| `GetOffScreenView(GraphicsKernel, ClientViewInfo)` | Gets an offscreen view for the specified kernel. |
| `ObtainAcGsView(Int32, KernelDescriptor)` | Returns the Graphics System view. |
| `ReleaseGraphicsKernel(GraphicsKernel)` | Removes a reference to the specified graphics kernel. |
| `SetViewFromViewport(View, Int32)` | Sets the view parameters for the indicated viewport. |
| `SetViewportFromView(Int32, View, Boolean, Boolean, Boolean)` | Sets the view parameters for the indicated viewport. Pass in true for regenRequired if the new vi... |
| `SetViewportFromView(Int32, View)` | Sets the view parameters for the indicated viewport. |

**Events:**

| Event | Description |
|-------|-------------|
| `ConfigWasModified` | Reserved for future use. |
| `GsToBeUnloaded` | This notification informs the reactor that the GS is about to be unloaded. |
| `ViewToBeDestroyed` | This notification informs the reactor that the specified view is about to be destroyed. |
| `ViewToBeUpdated` | This notification informs the reactor that the View is just about to be updated. |
| `ViewWasCreated` | This notification informs the reactor that the specified view has just been created. |
| `ViewWasUpdated` | This notification informs the reactor that the View has been updated. |

---

### `Model`
> This .NET class wraps the AcGsModel ObjectARX class.

**Constructors:**

- `Model(RenderType)` — Constructs a new model with a render type.

**Properties:**

| Property | Description |
|----------|-------------|
| `BackgroundId` | Returns the object ID of the Background-derived object on the view, if one is set. |
| `EnableSectioning` | Returns Boolean indicating whether or not the currently specified sectioning is active in Views d... |
| `LinetypesEnabled` | Returns true if linetypes are currently enabled. |
| `RenderType` | Accesses the render type of this model. |
| `SectioningVisualStyle` | Returns the visual style to be used for objects on the clipped side of the sectioning. |
| `Selectable` | Accesses the Selectable variable which controls if Model is selectable. |
| `ShadowPlaneLocation` | Returns the models current ground plane z position in world coordinates. |
| `Transform` | Returns whatever base modeling transformation has been set (or identity if none has been set) via... |
| `ViewClippingOverride` | Pass true to this method to enable the geometry in a model to ignore the view’s front and back cl... |
| `VisualStyle` | Returns the non-persistent visual style on the model.By default, the view displays models in the ... |
| `VisualStyleId` | Returns the persistent visual style on the model.By default, the view displays models in the visu... |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddSceneGraphRoot(Drawable)` | Informs this Model that pRoot is a scene graph root. |
| `EraseSceneGraphRoot(Drawable)` | Informs this Model that pRoot is no longer a scene graph root. |
| `OnAdded(Drawable, Drawable)` | This notification informs the Graphic System (GS) that the specified Drawable has been added to t... |
| `OnErased(Drawable, Drawable)` | This notification informs the Graphic System (GS) that the specified Drawable has been removed fr... |
| `OnModified(Drawable, Drawable)` | This notification informs the Graphic System (GS) that the database representation of the specifi... |
| `OnPaletteModified` | This notification informs the GS that the color palette has changed. |
| `SetExtents(Point3d, Point3d)` | Not implemented. |
| `SetSectioning(Point3dCollection, Vector3d, Double, Double)` | Sets the active live sectioning for the Model. |
| `SetSectioning(Point3dCollection, Vector3d)` | Sets the active live sectioning for the Model. |

---

### `Node`
> This .NET class wraps the AcGsNode ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Drawable` | Returns the Drawable associated with this Node. |

---

### `Projection`
> This .NET enum wraps the AcGiMapper::Projection ObjectARX enum.

---

### `Quality`
> This .NET class wraps the AcGsConfig::Quality ObjectARX class.

---

### `RendererType`
> This .NET enum wraps the AcGsDevice.RendererType ObjectARX enum.

---

### `RenderType`
> This .NET enum wraps the AcGsModel::RenderType ObjectARX enum.

---

### `StereoParameters`
> This class is a container for the GraphicsSystem.View.StereoParameters properties.

**Constructors:**

- `StereoParameters(Double, Double)` — Constructs an object with set values.

**Properties:**

| Property | Description |
|----------|-------------|
| `Magnitude` | Returns magnitude of view separation. |
| `Parallax` | Returns the current parallax. |

---

### `ViewEventArgs`
> This is a container for the Autodesk.AutoCAD.GraphicsSystem.View object.

**Constructors:**

- `ViewEventArgs()` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `View` | Returns the GraphicsSystem.View object contained in this class. |

---

### `ViewportBorderProperties`
> This class is a container for the GraphicsSystem.View.ViewportBorderProperties properties.

**Constructors:**

- `ViewportBorderProperties(Color, Int32)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Color` | Returns the color of viewport border. |
| `Weight` | Returns the weight of viewport border. |

---

### `ViewUpdateEventArgs`
> Event args class to support Manager.ViewToBeUpdated and Manager.ViewWasUpdated events.

**Constructors:**

- `ViewUpdateEventArgs()` — This is ViewUpdateEventArgs, a member of class ViewUpdateEventArgs.

**Properties:**

| Property | Description |
|----------|-------------|
| `View` | This is View, a member of class ViewUpdateEventArgs. |
| `viewUpdateFlags` | Flags containing additional information about the view update event. |

---

### `ViewUpdateFlags`
> This enum defines view update flags, providing context to the view update reactor methods.

---

