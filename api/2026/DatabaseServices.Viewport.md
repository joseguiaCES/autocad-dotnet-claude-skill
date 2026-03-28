# DatabaseServices.Viewport

> Namespace: `Autodesk.AutoCAD.DatabaseServices`  
> AutoCAD 2026 (net8.0)  
> 80 members

### `Viewport`
> This .NET class wraps the AcDbViewport ObjectARX class.

**Constructors:**

- `Viewport()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AmbientLightColor` | Accesses the ambient light color for the viewport. |
| `AnnotationScale` | Accesses the AnnotationScale associated with the viewport. |
| `BackClipDistance` | Accesses the distance (along the camera-target line) from the target to the back clipping plane. |
| `BackClipOn` | Assesses if the back clipping plane is currently turned on in the viewport, otherwise false is re... |
| `Background` | Accesses the object ID for the background of the current viewport. |
| `Brightness` | Accesses the brightness factor for this viewport. |
| `CenterPoint` | Accesses the center point of the viewport entity in WCS coordinates (within Paper Space). |
| `CircleSides` | Accesses the circle zoom percent for the viewport. |
| `Contrast` | Accesses the contrast factor for the viewport. |
| `CustomScale` | Accesses the custom scale for the viewport. |
| `DefaultLightingOn` | Assesses if any kind of default light is on. |
| `DefaultLightingType` | Accesses the type of default lighting being used in the viewport. |
| `EffectivePlotStyleSheet` | Accesses the layout's plot style table name. |
| `Elevation` | Accesses the elevation of the ucs plane for this viewport. |
| `FastZoomOn` | This property always returns true and is obsolete and will be removed in a future release. |
| `FrontClipAtEyeOn` | Assesses if the front clipping plane is currently located at the camera, otherwise false is retur... |
| `FrontClipDistance` | Accesses the distance (along the camera-target line) from the target to the front clipping plane. |
| `FrontClipOn` | Assesses the front clipping plane is currently turned on in the viewport, otherwise false is retu... |
| `GridAdaptive` | Assesses if the grid adapts to display fewer lines in the viewport than the GRIDUNIT setting. |
| `GridBoundToLimits` | Assesses if the grid is drawn beyond limits for the WCS and user-defined UCS in the viewport, oth... |
| `GridFollow` | Assesses if the grid will follow a dynamic UCS change in the viewport. |
| `GridIncrement` | Accesses the Vector2d in which the X value represents the X spacing (in drawing units) of the gri... |
| `GridMajor` | Accesses the number of minor grid lines between each major grid line in the viewport. |
| `GridOn` | Assesses if the grid is currently turned on in the viewport, otherwise false is returned. |
| `GridSubdivisionRestricted` | Assesses if subdivisions are allowed below the minor grid spacing in the viewport. |
| `Height` | Accesses the height of the viewport entity's window in drawing units. |
| `HiddenLinesRemoved` | Accesses the viewport is set to remove hidden lines during plotting, otherwise false is returned. |
| `LensLength` | Accesses the lens length used when perspective mode is on in the viewport. |
| `LinkedToSheetView` | Assesses if the viewport is linked to a sheet view. |
| `Locked` | Assesses if a viewport's scale is locked. |
| `NonRectClipEntityId` | Accesses the single clipping entity for the viewport. |
| `NonRectClipOn` | Assesses if non-rectangular clipping is currently turned on for this viewport. |
| `Number` | Accesses the viewport ID number. |
| `On` | Assesses if the grid is currently turned on in the viewport, otherwise false is returned. |
| `PerspectiveOn` | Assesses if the perspective mode is currently turned on in the viewport, otherwise false is retur... |
| `PlotAsRaster` | Assesses whether or not the viewport will plot as a raster based on the viewport's current shade ... |
| `PlotStyleSheet` | Accesses the style sheet applied to objects in this viewport. |
| `PlotWireframe` | Assesses whether or not the viewport will plot as a vector output based on the viewport's current... |
| `ShadePlot` | Accesses the shade plot mode of the current viewport. |
| `ShadePlotId` | Accesses the shade object associated with this viewport. |
| `SnapAngle` | Accesses the snap angle setting (in radians) for the viewport. |
| `SnapBasePoint` | Accesses the snap basepoint (in UCS coordinates) for the viewport. |
| `SnapIncrement` | Accesses the snap basepoint (in UCS coordinates) for the viewport. |
| `SnapIsometric` | Assesses if snap mode is currently set to isometric in the viewport, otherwise false is returned. |
| `SnapIsoPair` | Accesses the snap IsoPair setting for the viewport. |
| `SnapOn` | Assesses if snap mode is currently turned on in the viewport, otherwise false is returned. |
| `StandardScale` | This function returns the scale of a viewport by using a standard scale defined by the StdScaleTy... |
| `SunId` | Accesses the Sun object associated with this viewport. |
| `Thumbnail` | Accesses the packed BITMAPINFO structure of the thumbnail, with the thumbnail data following it i... |
| `ToneOperatorParameters` | Accesses the tone parameters for this viewport. |
| `Transparent` | Not implemented. |
| `TwistAngle` | Accesses the twist angle (in radians) of the view in the viewport. |
| `Ucs` | Accesses the CoordinateSystem3d value that represents the UCS assigned to the viewport. |
| `UcsFollowModeOn` | Assesses if the viewport is set to generate and display a plan view whenever the UCS changes in t... |
| `UcsIconAtOrigin` | Assesses if the viewport is currently set to have the UCS icon follow the current UCS origin, as ... |
| `UcsIconVisible` | Assesses if the viewport is currently set to have the UCS icon display, otherwise false is returned. |
| `UcsName` | Accesses the object id of an UcsTableRecord if this viewport's ucs is a named ucs, otherwise it r... |
| `UcsOrthographic` | Retrieves the orthographic UCS. |
| `UcsPerViewport` | Assesses the value of UCSVP for the viewport. |
| `ViewCenter` | Accesses the view center (in display coordinate system coordinates) of the view in the viewport. |
| `ViewDirection` | Accesses the vector (in Model Space WCS coordinates) from the view's target to the view's camera. |
| `ViewHeight` | Accesses the height (in display coordinate system coordinates) of the Model Space view within the... |
| `ViewOrthographic` | Accesses the orthographic view. |
| `ViewTarget` | Accesses the location (in Model Space WCS coordinates) of the view's target. |
| `VisualStyleId` | Accesses the object ID of the visual style in effect for this viewport. |
| `Width` | Accesses the width of the viewport entity's window in drawing units. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetFrozenLayers` | Returns a collection of the objectIds of all LayerTableRecords currently frozen in the viewport. |
| `GetPreviousBackground(DrawableType)` | Returns the viewport's previously set background of the specified type. |
| `GetUcs(Point3d, Vector3d, Vector3d)` | Returns the origin, x-axis, and y-axis of the ucs for this viewport. |
| `IsLayerFrozenInViewport(ObjectId)` | Returns true if the LayerTableRecord with objectId layerId is frozen in the viewport. |
| `SetPreviousBackground(ObjectId, DrawableType)` | Sets the the previous background for the viewport. |
| `SetShadePlot(ShadePlotType, ObjectId)` | Sets the shade plot mode and shade plot object associated with this viewport. |
| `SetUcs(ObjectId)` | Sets the UCS for this viewport. |
| `SetUcs(OrthographicView)` | Sets the UCS for this viewport to the orthographic UCS defined by view (relative to UCSBASE). |
| `SetUcs(Point3d, Vector3d, Vector3d)` | Sets the UCS for this viewport as defined by origin, x, and y. |
| `SetUcsToWorld` | Sets the ucs for this viewport to the world ucs. |
| `SetViewDirection(OrthographicView)` | Sets the view direction of this viewport to the specified orthographic view (relative to UCSBASE). |
| `ThawAllLayersInViewport` | Thaws, in this viewport only, all the layers currently frozen in the viewport. |
| `UpdateDisplay` | Updates the onscreen display to reflect any changes made to the viewport's view parameters. |

---

