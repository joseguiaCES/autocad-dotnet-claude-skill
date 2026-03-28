# GraphicsSystem.View

> Namespace: `Autodesk.AutoCAD.GraphicsSystem`  
> AutoCAD 2026 (net8.0)  
> 73 members

### `View`
> This .NET class wraps the View ObjectARX class.

**Constructors:**

- `View()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AcadWindowId` | The viewport ID as a System.IntPtr. |
| `BackClip` | Returns the location of the back clipping plane as a world space distance from the camera target ... |
| `BackgroundId` | Returns the object ID of the Background-derived object on the view, if one is set. |
| `Device` | Returns the Device to which this view is attached. |
| `EnableBackClip` | Enables back clipping plane. |
| `EnableFrontClip` | Enables front clipping plane. |
| `EnableStereo` | Enables/disables stereo viewing in the current view. |
| `ExceededBounds` | Indicates whether any viewing parameters (camera position, camera target, camera field, front/bac... |
| `FieldHeight` | Returns the camera field height.Make sure that fieldWidth() is not used when the view is in the i... |
| `FieldWidth` | Returns the camera field width. |
| `FrontClip` | Returns the location of the front clipping plane as a world space distance from the camera target... |
| `IsInteractive` | Accesses isInteractive variable, which indicates whether View is interactive. |
| `IsPerspective` | Returns true if the projection is perspective and false otherwise. |
| `IsValid` | Returns true if the view is displaying the correct picture and false otherwise. |
| `IsVisible` | Returns true if the view is visible and false if it is hidden. |
| `ObjectToDeviceMatrix` | Returns the transformation from model space to screen space. |
| `Position` | Returns the camera position. |
| `ProjectionMatrix` | Returns the projection matrix used to transform from view space to normalized device space. |
| `ScreenMatrix` | Returns the screen matrix used to transform from normalized device space to screen space. |
| `StereoParameters` | Retrieves the currently configured values for magnitude and parallax. |
| `Target` | Returns the camera target. |
| `UpVector` | Returns the camera up vector. |
| `ViewingMatrix` | Returns the viewing matrix used to transform from world space to view space. |
| `ViewportBorderProperties` | Accesses the properties of the viewport border. |
| `ViewportBorderVisibility` | Determines whether the viewport border is currently visible or not. |
| `ViewportExtents` | Retrieves the extents of the viewport in normalized device coordinates or in pixels. |
| `ViewportId` | The viewport ID as a System.IntPtr. |
| `ViewportObjectId` | Object ID of the viewport associated with the GS view. |
| `VisualStyle` | Returns a Boolean indicating whether a visual style has been set in this view. |
| `VisualStyleId` | Returns the object ID of the visual style set for this view. |
| `WorldToDeviceMatrix` | Returns the transformation from world space to screen space. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(Drawable, Model)` | Specifies which portions of which models are viewed by this view. |
| `BeginInteractivity(Double)` | Puts the view into the interactive state. |
| `ClearFrozenLayers` | Clears all previously frozen layers in the view. |
| `Clone` | Returns a new copy of this object. |
| `Dolly(Double, Double, Double)` | Translates the camera target and position by the specified camera space dolly amounts. |
| `Dolly(Vector3d)` | Translates the camera target and position by the specified camera space dolly vector. |
| `EnableDefaultLighting(Boolean)` | Lets you enable or disable default lighting as well as set the type. |
| `EnableDefaultLighting(Boolean, DefaultLightingType)` | Lets you enable or disable default lighting as well as set the type. |
| `EndInteractivity` | Terminates the interactive state. |
| `Erase(Drawable)` | Removes the specified drawable from the list of viewed drawables. |
| `EraseAll` | Removes all drawables from a view. |
| `ExtentsInView(Point3d, Point3d)` | Returns true if the bounding box defined by minPoint and maxPoint is fully visible in the view fr... |
| `Flush` | Use this method to stimulate an interactive View to flush its message queue, upgrade (if degradat... |
| `FreezeLayer(IntPtr)` | Informs the view that the specified layer is frozen in this view. |
| `FreezeLayer(Int64)` | Obsolete - Use the FreezeLayer method that accepts an IntPtr value. Informs the view that the spe... |
| `GetModel(Drawable)` | This .NET method wraps the ObjectARX method. |
| `GetModelList` | This .NET method wraps the ObjectARX method. |
| `GetNumPixelsInUnitSquare(Point3d)` | Sets pixelArea's X coordinate to the number of pixels in the vertical axis of a WCS unit square a... |
| `GetNumPixelsInUnitSquare(Point3d, Boolean)` | Sets pixelArea's X coordinate to the number of pixels in the vertical axis of a WCS unit square a... |
| `GetSnapshot(Rectangle)` | Gets a snapshot of the current graphics state of the view. |
| `Hide` | Makes the view invisible. |
| `Invalidate` | Use this method to indicate that the view needs to be redrawn. |
| `InvalidateCachedViewportGeometry` | Informs the Graphic System that all view-independent viewportDraw geometry is invalid and needs t... |
| `Orbit(Double, Double)` | Orbits the camera. |
| `Pan(Double, Double)` | Pans the camera. |
| `PointInView(Point3d)` | Returns true if point is visible in the view frustum of this object. |
| `RemoveViewportClipRegion` | Removes the effect of any previous SetViewportClipRegion() call, restoring the viewport to a rect... |
| `RenderToImage` | Returns a rendered image of the graphics state of this view. |
| `RenderToImage(Drawable, Rectangle)` | Returns a rendered image of the graphics state of this view. |
| `RenderToImage(Drawable, Rectangle, Boolean)` | Returns a rendered image of the graphics state of this view. |
| `Roll(Double)` | Rotates the cameraï¿½s up vector about the eye vector by the specified amount in radians. |
| `SetView(Point3d, Point3d, Vector3d, Double, Double)` | Sets the camera parameters needed to define the transformation from world space to normalized dev... |
| `SetView(Point3d, Point3d, Vector3d, Double, Double, Projection)` | Sets the camera parameters needed to define the transformation from world space to normalized dev... |
| `SetViewportClipRegion(Int32, Int32[], Point[])` | This method is used to specify a clip region distinct from the rectangular region supplied via Se... |
| `Show` | Restores a hidden view to a visible state. |
| `ThawLayer(IntPtr)` | Informs the view that the specified layer should be thawed in this view. |
| `ThawLayer(Int64)` | Obsolete - Use the ThawLayer method that accepts an IntPtr value. Informs the view that the speci... |
| `Update` | When called non-interactively, this method flushes any queued graphics to the device. |
| `Zoom(Double)` | Changes the viewing field (the focal length) of the camera to give the effect of dynamically movi... |
| `ZoomExtents(Point3d, Point3d)` | Modifies the current view such that the input bounding box defined by the two extents points is c... |
| `ZoomWindow(Point2d, Point2d)` | Modifies the current view such that the new window displays the region defined by the input scree... |

---

