# GraphicsInterface

> Namespace: `Autodesk.AutoCAD.GraphicsInterface`  
> AutoCAD 2026 (net8.0)

---

### `ArcType`
> This .NET class wraps the AcGiArcType ObjectARX class.

---

### `AttenuationType`
> This .NET class wraps the AttenuationType ObjectARX class.

---

### `AutoTransform`
> This .NET class wraps the AcGiMapper.AutoTransform ObjectARX class.

---

### `ChannelFlags`
> This .NET class wraps the ChannelFlags ObjectARX class.

---

### `ClipBoundary`
> This .NET class wraps the AcGiClipBoundary ObjectARX struct.

**Constructors:**

- `ClipBoundary()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `BackClipZ` | Accesses the Z depth for the back clipping plane, if active. |
| `ClippingBack` | If true, then a front clipping plane is active and BackClipZ should contain a valid Z depth. |
| `ClippingFront` | If true, then a front clipping plane is active and FrontClipZ should contain a valid Z depth. |
| `DrawBoundary` | If true, then the clipping boundary will be drawn to the display. |
| `FrontClipZ` | Specifies the Z depth for the front clipping plane, if active. |
| `NormalVector` | This is Z-Axis of the clip space expressed in the compound object's coordinate system. |
| `Point` | This is the origin of the clip space expressed in the compound object's coordinate system. |
| `TransformInverseBlockRefXForm` | This is the inverse of the transform that the compound object uses to transform its contents. |
| `TransformToClipSpace` | Sets the TransformToClipSpace property to value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetAptPoints` | Returns the m_aptPoints member of the underlying ClipBoundary struct. |
| `SetAptPoints(Point2dCollection)` | Sets the m_aptPoints member of the underlying ClipBoundary struct. |

---

### `ColorRGB`
> This .NET class wraps the AcGiColorRGB ObjectARX class.

**Constructors:**

- `ColorRGB(Double, Double, Double)` — Creates an RGB color with color components red, green, and blue correspondingly.
- `ColorRGB()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Blue` | Accesses the blue value from 0 to 255. |
| `Green` | Accesses the green value from 0 to 255. |
| `Red` | Accesses the red value from 0 to 255. |

---

### `ColorRGBA`
> This .NET class wraps the AcGiColorRGBA ObjectARX class.

**Constructors:**

- `ColorRGBA(Double, Double, Double, Double)` — Creates an RGB color with color components red, green, blue, and alpha-shading component alpha correspondingly.
- `ColorRGBA(Double, Double, Double)` — Creates an RGB color with color components red, green, and blue components correspondingly.
- `ColorRGBA()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Alpha` | Accesses the alpha-shading value. |
| `Blue` | Accesses the blue value. |
| `Green` | Accesses the green value. |
| `Red` | Accesses the red value. |

---

### `CommonDraw`
> This .NET class wraps the AcGiCommonDraw ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Context` | Returns the controlling context. |
| `IsDragging` | Returns true if the entity is currently being dragged; otherwise, returns false. |
| `NumberOfIsolines` | Returns the suggested number of isolines to use to represent the entity. |
| `RawGeometry` | Returns the current geometry class as an Geometry. |
| `RegenAbort` | Provides a means to find out if an immediate termination of the graphics regeneration is requeste... |
| `RegenType` | Gets the regeneration type. |
| `SubEntityTraits` | Returns the SubEntityTraits object. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Deviation(DeviationType, Point3d)` | Returns the recommended maximum tessellation deviation of the type specified by deviationType. |

---

### `Context`
> This .NET class wraps the AcGiContext ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `ByBlockLineWeight` | Returns the lineweight that will be used if byblock lineweight is specified. |
| `ByBlockPlotStyleNameId` | Returns the plotstyle that will be used if byblock is specified. |
| `Database` | Every regeneration relates to a specific database, and if your object needs to query the database... |
| `EffectiveColor` | Returns the color that would be used to draw a primitive at this point, any bylayer and byblock r... |
| `IsBoundaryClipping` | Returns true if boundary clipping is currently active. |
| `IsNesting` | Returns true if the system is regenerating a nested object. |
| `IsPlotGeneration` | Returns true if the regen is for hard copy output; otherwise, returns false. |
| `IsPostScriptOut` | Returns true if the regen is for the purposes of PostScript out; otherwise, returns false. |
| `SupportsCurveTrait` | Returns true if the current implementation of the Graphics Interface supports Curve Trait. |
| `SupportsTrueTypeText` | Returns true if the current implementation of supports True type font elaboration. |

**Methods:**

| Method | Description |
|--------|-------------|
| `DisableFastMoveDrag` | For plane transformations it is possible for a graphics system to maintain a cache of the graphic... |

---

### `ContextualColors`
> This .NET class wraps the AcGiContextualColors ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `GridAxisLineTintXYZ` | Accesses the tint color for grid axis lines in the current display context. |
| `GridMajorLineTintXYZ` | Accesses the tint color for major grid lines in the current display context. |
| `GridMinorLineTintXYZ` | Accesses the tint color for minor grid lines in the current display context. |
| `LightDistanceColor` | Accesses the color of light distance in the current display context. |
| `LightShapeColor` | Accesses the color of light shapes in the current display context. |
| `WebMeshColor` | Accesses the color of the web mesh in the current display context. |
| `WebMeshMissingColor` | Accesses the color of the missing web meshes in the current display context. |

---

### `DefaultLightingType`
> This .NET enum wraps the AcGiViewportTraits::DefaultLightingType ObjectARX enum.

---

### `DeviationType`
> This .NET class wraps the AcGiDeviationType ObjectARX class.

---

### `DistantLightTraits`
> This .NET class wraps the AcGiDistantLightTraits ObjectARX class.

**Constructors:**

- `DistantLightTraits()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsSunlight` | Returns true if this light represents sunlight. |
| `LampColor` | Accesses the RGB value for the light's lamp color. |
| `LightDirection` | Returns the direction of the light as a vector. |
| `PhysicalIntensity` | Accesses the physical intensity of the light in candela. |
| `SkyParameters` | Provides access to sky. |

---

### `Drawable`
> This .NET class wraps the AcGiDrawable ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Bounds` | Accesses the bounds of the drawable, if available. |
| `DrawableType` | Accesses the type of the current drawable. |
| `DrawStream` | This is DrawStream, a member of class Drawable. |
| `Id` | Returns the database ID that corresponds to this drawable (if the drawable is persistent). |
| `IsPersistent` | Returns true if the Drawable object is database resident (belongs to an Model that requires the u... |

**Methods:**

| Method | Description |
|--------|-------------|
| `SetAttributes(DrawableTraits)` | This function will take the input DrawableTraits object and set the values for the current object... |

---

### `DrawableAttributes`
> This .NET class wraps the AcGiDrawable::SetAttributesFlags ObjectARX enum.

---

### `DrawableOverrule`
> This .NET class wraps the ObjectARX class AcGiDrawableOverrule.

**Methods:**

| Method | Description |
|--------|-------------|
| `SetAttributes(Drawable, DrawableTraits)` | This .NET method wraps the ObjectARX method AcGiDrawableOverrule::setAttributes(). |
| `SetCustomFilter` | Enables the use of the IsApplicable method in determining whether an overrule applies. |
| `SetExtensionDictionaryEntryFilter(String)` | Enables the use of extension dictionary lookups to determine whether overrules apply. |
| `SetIdFilter(ObjectId[])` | Enables the use of id lookups to determine whether overrules apply. |
| `SetNoFilter` | Disables all of the filter methods (SetCustomFilter, SetExtensionDictionaryEntryFilter, SetIdFilt... |
| `SetXDataFilter(String)` | Enables the use of xdata in determining whether overrules apply. |

---

### `DrawableTraits`
> This .NET class wraps the AcGiDrawableTraits ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `LinePattern` | This is LinePattern, a member of class DrawableTraits. |
| `SelectionFlags` | This is SelectionFlags, a member of class DrawableTraits. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddLight(ObjectId)` | Drawables that emit light can add one (or more) "lights" to the model. |
| `SetupForEntity(Entity)` | This call initializes the entire SubEntityTraits and DrawableTraits from the entity. |

---

### `DrawableType`
> This .NET class wraps the AcGiDrawable::DrawableType ObjectARX class.

---

### `DrawFlags`
> This .NET class wraps the AcGiSubEntityTraits::DrawFlags ObjectARX class.

---

### `EdgeData`
> This .NET class wraps the AcGiEdgeData ObjectARX class.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetColors` | Returns an array of AutoCAD color indices, one for each edge in the mesh or shell with which this... |
| `GetLayers` | Returns the array of LayerTableRecord object IDs, one for each edge in the mesh or shell with whi... |
| `GetLineTypes` | Returns the array of LinetypeTableRecord object IDs, one for each edge in the mesh or shell with ... |
| `GetSelectionMarkers` | Returns a pointer to an array of graphic system selection markers (gsmarkers), one for each edge ... |
| `GetTrueColors` | Returns the true colors defined for this entity. |
| `GetVisibility` | Returns a pointer to an array of visibility flags (that is, 0 == invisible, 1 == visible), one fo... |
| `SetColors(Int16[])` | Sets colors to be the array of edge color indices used by this object.The array must have exactly... |
| `SetLayers(ObjectId[])` | Sets layers to be the array of LayerTableRecord object IDs used by this object. |
| `SetLineTypes(ObjectId[])` | Sets lineTypes to be the array of LinetypeTableRecord object IDs used by this object.The array mu... |
| `SetSelectionMarkers(IntPtr[])` | Sets selectionMarkers to be the array of graphics system selection markers (gsmarkers) used by th... |
| `SetTrueColors(EntityColor[])` | Sets the true colors for this entity to colors.The colors array must have the same number of elem... |
| `SetVisibility(Byte[])` | Sets visibility to be the array of edge visibility flags used by this object. |

---

### `ExtendedLightShape`
> This .NET class wraps the AcGiShadowParameters2::ExtendedLightShape ObjectARX class.

---

### `ExteriorDaylightMode`
> This .NET enum wraps the AcGiToneOperatorParameters::ExteriorDaylightMode ObjectARX enum.

---

### `FaceData`
> This .NET class wraps the AcGiFaceData ObjectARX class.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetColors` | Returns an array of AutoCAD color indices, one for each face in the mesh or shell with which this... |
| `GetLayers` | Returns an array of LayerTableRecord object IDs, one for each face in the mesh or shell the FaceD... |
| `GetMappers` | Returns the array of mappers assigned to the FaceData object. |
| `GetMaterials` | Returns the array of materials assigned to the FaceData object. |
| `GetNormalVectors` | Returns the array of normal vectors, one for each face in the mesh or shell with which this objec... |
| `GetSelectionMarkers` | Returns an array of graphic system selection markers (gsmarkers), one for each face in the mesh o... |
| `GetTransparency` | This .NET method wraps the ObjectARX method AcGiFaceData::transparency. |
| `GetTrueColors` | Returns the array of EntityColor objects, one for each face in the mesh or shell with which this ... |
| `GetVisibility` | Returns an array of visibility flags (that is, 0 == invisible, 1 == visible), one for each face i... |
| `SetColors(Int16[])` | Sets colors to be the array of face color indices used by the FaceData object. |
| `SetLayers(ObjectId[])` | Sets layers to be the array of LayerTableRecord object IDs used by the FaceData object. |
| `SetMappers(Mapper[])` | Sets mappers to be the array of face mappers used by the FaceData object. |
| `SetMaterials(ObjectId[])` | Sets materials to the array of face materials used by the FaceData object. |
| `SetNormalVectors(Vector3d[])` | Sets normal to be the array of face normal vectors used by the FaceData object. |
| `SetSelectionMarkers(IntPtr[])` | Sets selectionMarker to be the array of graphics system selection markers (gsmarkers) used by the... |
| `SetTransparency(Transparency[])` | This .NET method wraps the ObjectARX method AcGiFaceData::setTransparency. |
| `SetTrueColors(EntityColor[])` | This function sets the array of face color used by the FaceData object. |
| `SetVisibility(Byte[])` | Sets visibility to be the array of face visibility flags used by the FaceData object. |

---

### `Fill`
> This is class Autodesk.AutoCAD.GraphicsInterface.Fill.

**Constructors:**

- `Fill()` — This is Fill, a member of class Fill.

---

### `FillType`
> This .NET enum wraps the AcGiFillType ObjectARX enum.

---

### `FinalGatherMode`
> This .NET enum wraps the AcGiMaterialTraits2::FinalGatherMode ObjectARX enum.

---

### `FontDescriptor`
> This .NET class wraps certain elements within the AcGiTextStyle ObjectARX class.

**Constructors:**

- `FontDescriptor(String, Boolean, Boolean, Int32, Int32)` — Constructs a new FontDescriptor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Bold` | Returns Boolean indicating bold text. |
| `CharacterSet` | Returns integer indicating the character set being used. |
| `Italic` | Returns Boolean indicating italic text. |
| `PitchAndFamily` | Returns integer indicating the pitch and family being used. |
| `TypeFace` | Returns font name. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `op_Equality(FontDescriptor, FontDescriptor)` | Returns true if a equals b. |
| `op_Inequality(FontDescriptor, FontDescriptor)` | Returns true if a does not equal b. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |

---

### `FrontAndBackClipping`
> This class encapsulates the data returned by the Viewport.getFrontAndBackClipValues() ObjectARX function.

**Constructors:**

- `FrontAndBackClipping(Boolean, Boolean, Double, Double)` — Fills in the parameters with information about the existence and location of front and back display clipping planes.

**Properties:**

| Property | Description |
|----------|-------------|
| `Back` | Returns Back property value. |
| `ClipBack` | Returns the location of the back clipping plane as a world space distance from the camera target ... |
| `ClipFront` | Returns the location of the front clipping plane as a world space distance from the camera target... |
| `Front` | Returns Front property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `IsEqualTo(FrontAndBackClipping)` | This method calls FrontAndBackClipping.IsEqualTo(FrontAndBackClipping a, Tolerance tolerance) wit... |
| `IsEqualTo(FrontAndBackClipping, Tolerance)` | This method tests a for equality to this object by comparing the Front, Back, ClipFront, and Clip... |
| `op_Equality(FrontAndBackClipping, FrontAndBackClipping)` | Returns true if a equals b. |
| `op_Inequality(FrontAndBackClipping, FrontAndBackClipping)` | Returns true if a does not equal b. |

---

### `GdiDrawObject`
> This .Net class wraps the ObjectARX class AcGiGdiDrawObject.

**Properties:**

| Property | Description |
|----------|-------------|
| `Height` | Accesses the original height of the GDI owner draw object in pixel units. |
| `Width` | Accesses the original width of the GDI owner draw object in pixel units. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Draw(IntPtr, Rectangle)` | The method draws the GDI owner draw object into the specified bounding rectangle using the specif... |

---

### `GenericTexture`
> This .NET class wraps the AcGiGenericTexture ObjectARX class.

**Constructors:**

- `GenericTexture()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Definition` | Assigns a new Variant value to this generic texture. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Clone` | Creates a clone of the object and returns the clone. |
| `CopyFrom(GenericTexture)` | Implemented for the Object protocol. |
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `op_Equality(GenericTexture, GenericTexture)` | operator. |
| `op_Inequality(GenericTexture, GenericTexture)` | Returns true if a does not equal b. |
| `Set(GenericTexture)` | Sets the generic texture property from GenericTexture's generic collection parameters. |

---

### `Geometry`
> This .NET class wraps the AcGiGeometry ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `ModelToWorldTransform` | This gets the net block insert transform; that is, the model-to-world coordinate transform. |
| `WorldToModelTransform` | Gets the inverse of the net block insert transform. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Circle(Point3d, Point3d, Point3d)` | Displays a circle primitive that is defined by the three points--firstPoint, secondPoint, and thi... |
| `Circle(Point3d, Double, Vector3d)` | Displays a circle primitive with center at center and a radius of radius. |
| `CircularArc(Point3d, Point3d, Point3d, ArcType)` | Displays an arc primitive defined by the three points: start, point, and endingPoint. |
| `CircularArc(Point3d, Double, Vector3d, Vector3d, Double, ArcType)` | Displays an arc primitive defined by the arc's center of curvature center, the radius of curvatur... |
| `Curve(Curve3d)` | Method draws a 3D curve object. |
| `Draw(Drawable)` | Instructs the graphics system to regenerate value as a component of this object. |
| `Edge(Curve2dCollection)` | Define the boundary of the fill. |
| `EllipticalArc(Point3d, Vector3d, Double, Double, Double, Double, Double, ArcType)` | This method draws an elliptical arc or full ellipse, filled or unfilled. |
| `Image(ImageBGRA32, Point3d, Vector3d, Vector3d, TransparencyMode)` | This method uses the basic transparent image parameters provided to determine where and what size... |
| `Image(ImageBGRA32, Point3d, Vector3d, Vector3d)` | This method uses the basic transparent image parameters provided to determine where and what size... |
| `Mesh(Int32, Int32, Point3dCollection, EdgeData, FaceData, VertexData, Boolean)` | edgeData points to an EdgeData object that contains arrays of color, layer, visibility, line type... |
| `OwnerDraw(GdiDrawObject, Point3d, Vector3d, Vector3d)` | Draws a GDI owner draw object. |
| `Polygon(Point3dCollection)` | A return value of false (that is, 0) indicates that the primitive has been successfully stored in... |
| `Polyline(Point3dCollection, Vector3d, IntPtr)` | Allows the caller to specify sequential sub-entity markers for the segments of the polyline. |
| `Polypoint(Point3dCollection, Vector3dCollection, IntPtrCollection)` | This is just like a polyline except it is an array of points. |
| `PolyPolyline(PolylineCollection)` | Draws a list of polylines. |
| `PopClipBoundary` | Removes the top most clip boundary from the stack. |
| `PopModelTransform` | The method must be called to restore the model transform after a call to PushModelTransform(). |
| `PushClipBoundary(ClipBoundary)` | Block references use clip boundaries to clip their contents. |
| `PushModelTransform(Matrix3d)` | This function pushes a new transform onto the transform stack. |
| `PushModelTransform(Vector3d)` | This function pushes a new transform onto the transform stack. |
| `PushOrientationTransform(OrientationBehavior)` | This method places the orientation transform behavior onto the current transform stack. |
| `PushPositionTransform(PositionBehavior, Point2d)` | This method places the position transform behavior onto the current transform stack. |
| `PushPositionTransform(PositionBehavior, Point3d)` | This method places the position transform behavior onto the current transform stack. |
| `PushScaleTransform(ScaleBehavior, Point2d)` | Places scale transform behavior onto the current transform stack. |
| `PushScaleTransform(ScaleBehavior, Point3d)` | Places scale transform behavior onto the current transform stack. |
| `Ray(Point3d, Point3d)` | Displays a ray that starts at point1 and passes through point2. |
| `RowOfDots(Int32, Point3d, Vector3d)` | Draws a row of dots. |
| `Shell(Point3dCollection, IntegerCollection, EdgeData, FaceData, VertexData, Boolean)` | edgeData points to an EdgeData object that contains arrays of color, layer, visibility, line type... |
| `Text(Point3d, Vector3d, Vector3d, String, Boolean, TextStyle)` | This function uses an TextStyle object to determine the font, size, etc. to use for the text. The... |
| `Text(Point3d, Vector3d, Vector3d, Double, Double, Double, String)` | This method uses the current TextStyle when generating the text graphics primitive. |
| `WorldLine(Point3d, Point3d)` | Draws a line between the two points startPoint and endPoint. |
| `Xline(Point3d, Point3d)` | An xline passing point1 and point2 is displayed. |

---

### `GlobalIlluminationMode`
> This .NET enum wraps the AcGiMaterialTraits2::GlobalIlluminationMode ObjectARX enum.

---

### `Glyph`
> This .NET class wraps the AcGiGlyph ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Id` | This method is not used for a Glyph. |
| `IsPersistent` | This method is not used for an Glyph. |

**Methods:**

| Method | Description |
|--------|-------------|
| `SetLocation(Point3d)` | This method is invoked from a host application immediately prior to invoking ViewportDraw() or Wo... |

---

### `GradientBackgroundTraits`
> This .NET class wraps the AcGiGradientBackgroundTraits ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `ColorBottom` | Returns the color of the bottom portion of the background. |
| `ColorMiddle` | Returns the color of the middle portion of the background. |
| `ColorTop` | Returns the color of the top portion of the background. |
| `Height` | Gets a value representing a percentage of the second color in a three-color gradient. |
| `Horizon` | Returns the horizon value indicating the percentage of unrotated height. |
| `Rotation` | Returns the angle by which the gradient background will be rotated. |

---

### `GradientFill`
> This is class Autodesk.AutoCAD.GraphicsInterface.GradientFill.

**Constructors:**

- `GradientFill(Double, Double, Boolean, Color[], GradientType)` — This is GradientFill, a member of class GradientFill.

**Properties:**

| Property | Description |
|----------|-------------|
| `GradientAngle` | This is GradientAngle, a member of class GradientFill. |
| `GradientColors` | This is GradientColors, a member of class GradientFill. |
| `GradientShift` | This is GradientShift, a member of class GradientFill. |
| `IsAdjustAspect` | This is IsAdjustAspect, a member of class GradientFill. |
| `Type` | This is Type, a member of class GradientFill. |

---

### `GradientType`
> This is record Autodesk.AutoCAD.GraphicsInterface.GradientType.

---

### `GroundPlaneBackgroundTraits`
> This .NET class wraps the AcGiGroundPlaneBackgroundTraits ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `ColorGroundPlaneFar` | Returns the color of the near ground plane. |
| `ColorGroundPlaneNear` | Returns the color of the far ground plane. |
| `ColorSkyHorizon` | Returns the color of the sky at the horizon. |
| `ColorSkyZenith` | Returns the sky color at the zenith. |
| `ColorUndergroundAzimuth` | Returns the color of the underground azimuth. |
| `ColorUndergroundHorizon` | Returns the color of the underground horizon. |

---

### `HatchPattern`
> This is class Autodesk.AutoCAD.GraphicsInterface.HatchPattern.

**Constructors:**

- `HatchPattern(HatchPatternDefinition[])` — This is HatchPattern, a member of class HatchPattern.

**Properties:**

| Property | Description |
|----------|-------------|
| `PatternLines` | This is PatternLines, a member of class HatchPattern. |

---

### `HatchPatternDefinition`
> This is class Autodesk.AutoCAD.GraphicsInterface.HatchPatternDefinition.

**Constructors:**

- `HatchPatternDefinition(Double, Double, Double, Double, Double, DoubleCollection)` — This is HatchPatternDefinition, a member of class HatchPatternDefinition.

**Properties:**

| Property | Description |
|----------|-------------|
| `Angle` | This is Angle, a member of class HatchPatternDefinition. |
| `BaseX` | This is BaseX, a member of class HatchPatternDefinition. |
| `BaseY` | This is BaseY, a member of class HatchPatternDefinition. |
| `DashList` | This is DashList, a member of class HatchPatternDefinition. |
| `OffsetX` | This is OffsetX, a member of class HatchPatternDefinition. |
| `OffsetY` | This is OffsetY, a member of class HatchPatternDefinition. |

---

### `HighlightStyle`
> This .NET enum is a wrapper for AcGiHighlightStyle.

---

### `IBLBackgroundTraits`
> This class enables IBL background definitions to be elaborated to AcGi implementations.

**Properties:**

| Property | Description |
|----------|-------------|
| `DisplayImage` | Gets whether to display the IBL image as the background. |
| `Enable` | Gets whether IBL is currently active. |
| `IBLImageName` | Gets the image used for IBL. |
| `Rotation` | Gets the rotation value for the IBL image. |
| `SecondaryBackground` | Gets the background to display when DisplayImage is set to false. |

---

### `IlluminationModel`
> This .NET class wraps the IlluminationModel ObjectARX class.

---

### `ImageBackgroundTraits`
> This .NET class wraps the AcGiImageBackgroundTraits ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `FitToScreen` | Returns the FitToScreen property--a value indicating if the image background needs to be fit to t... |
| `ImageFilename` | Returns the full path to the image file name associated with this background. |
| `MaintainAspectRatio` | Returns true if the image files aspect ratio will be maintained when the background is drawn. |
| `UseTiling` | Returns the value of the image tiling property. |
| `XOffset` | Returns the X axis offset value. |
| `XScale` | Returns the scale of the X axis. |
| `YOffset` | Returns the Y axis offset value. |
| `YScale` | Returns the scale of the Y axis. |

---

### `ImageBGRA32`
> This .NET class wraps the AcGiImageBGRA32 ObjectARX class.

**Constructors:**

- `ImageBGRA32(UInt32, UInt32, IntPtr)` — Constructor which sets all the necessary values.
- `ImageBGRA32()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Height` | Accesses the image's height. |
| `Image` | Accesses the image's buffer data. |
| `Width` | Accesses the image's width. |

---

### `ImageFileTexture`
> This .NET class wraps the AcGiImageFileTexture ObjectARX class.

**Constructors:**

- `ImageFileTexture()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `SourceFileName` | Returns the file name of the image file in which the material texture is stored. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Clone` | Creates a clone of the object and returns a pointer to the clone. |
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `op_Equality(ImageFileTexture, ImageFileTexture)` | operator. |
| `op_Inequality(ImageFileTexture, ImageFileTexture)` | Returns true if a does not equal b. |

---

### `ImageOrg`
> This .NET enum wraps the AcGiImageOrg ObjectARX enum.

---

### `ImageSource`
> This .NET enum wraps the AcGiViewportGeometry::ImageSource ObjectARX enum.

---

### `ImageTexture`
> This .NET class wraps the AcGiImageTexture ObjectARX class.

**Constructors:**

- `ImageTexture()` — Default constructor.

---

### `LightAttenuation`
> This .NET class wraps the AcGiLightAttenuation ObjectARX class.

**Constructors:**

- `LightAttenuation()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AttenuationType` | Returns the attenuation type for the light. |
| `EndLimit` | Returns the distance from the light source beyond which the light has no effect. |
| `StartLimit` | Returns the distance from the light source where light begins to affect the model; objects closer... |
| `UseLimits` | Returns true if start and end limit are being used. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Overloads for the LightAttenuation.GetHashCode method. |
| `SetLimits(Double, Double)` | Sets the distance (a range) from the light source where emitted light affects the model. |

---

### `LightTraits`
> This .NET class wraps the AcGiLightTraits ObjectARX class.

**Constructors:**

- `LightTraits()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `On` | Returns true if the light is on. |

---

### `Linetype`
> This .NET class wraps the AcGiEdgeStyle::Linetype ObjectARX class.

---

### `LuminanceMode`
> This .NET class wraps the AcGiMaterialTraits2::luminanceMode ObjectARX class.

---

### `MapChannel`
> This .NET class wraps the AcGiVertexData::MapChannel ObjectARX class.

---

### `MapFilter`
> Represents the map filter types.

---

### `Mapper`
> This .NET class wraps the AcGiMapper ObjectARX class.

**Constructors:**

- `Mapper()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AutoTransform` | Returns the automatic transform mode of the mapper; one of the AutoTransform enumerators. |
| `Projection` | Returns the mapping projection; one of the values from the Projection enumeration. |
| `Transform` | Returns the transform of the mapper. |
| `UTiling` | Deprecated. |
| `VTiling` | Deprecated. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |

---

### `MarbleTexture`
> This .NET class wraps the AcGiMarbleTexture ObjectARX class.

**Constructors:**

- `MarbleTexture()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `StoneColor` | Returns the stone color value of the marble. |
| `VeinColor` | Returns the vein color of the marble. |
| `VeinSpacing` | Returns the spacing between veins of the marble. |
| `VeinWidth` | Returns the width of veins of the marble. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Clone` | Clones the marble texture. |
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `op_Equality(MarbleTexture, MarbleTexture)` | Returns true if a is equal to b. |
| `op_Inequality(MarbleTexture, MarbleTexture)` | Returns true if a does not equal b. |
| `Set(MarbleTexture)` | Sets the MarbleTexture object. |

---

### `MaterialColor`
> This .NET class wraps the AcGiMaterialColor ObjectARX class.

**Constructors:**

- `MaterialColor()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Color` | Returns the current color value. |
| `Factor` | Returns the current scale factor. |
| `Method` | Returns the current color method Inherit or Override. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |

---

### `MaterialDiffuseComponent`
> This class gives the diffuse component of the material.

**Constructors:**

- `MaterialDiffuseComponent(MaterialColor, MaterialMap)` — This constructor initializes the component's values.

**Properties:**

| Property | Description |
|----------|-------------|
| `Color` | Returns the current diffuse color value. |
| `Map` | Returns the diffuse component map. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `op_Equality(MaterialDiffuseComponent, MaterialDiffuseComponent)` | Returns true if a equals b. |
| `op_Inequality(MaterialDiffuseComponent, MaterialDiffuseComponent)` | Returns true if a does not equal b. |
| `ToString` | Returns an equivalent string representation of this object. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |

---

### `MaterialMap`
> This .NET class wraps the AcGiMaterialMap ObjectARX class.

**Constructors:**

- `MaterialMap()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `BlendFactor` | Gets the blend factor for the image map, a value between 0.0 and 1.0. |
| `Filter` | Accesses the map filter value. |
| `Mapper` | Gets the mapper (mapping function) associated with this map. |
| `Source` | Gets the data source of the material map; one of the MaterialMap.Source> enumerators. |
| `SourceFileName` | This property has been marked with the System.Obsolete attribute, which should alert developers w... |
| `Texture` | Returns the address of the MaterialTexture object contained in this map. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `op_Equality(MaterialMap, MaterialMap)` | Returns true if lhs equals rhs. |
| `op_Inequality(MaterialMap, MaterialMap)` | Returns true if lhs does not equal rhs. |

---

### `MaterialNormalMapComponent`
> This class stores to a pointer the material map for the normal map channel of the material, the method used to compute the normal map, and the channel strength.

**Constructors:**

- `MaterialNormalMapComponent(MaterialMap, NormalMapMethod, Double)` — This constructor initializes the material normal map component.

**Properties:**

| Property | Description |
|----------|-------------|
| `Map` | Returns the normal component map. |
| `Method` | Stores to a pointer the material map for the normal map channel of the material, the method used ... |
| `Strength` | Returns the strength of the normal map channel. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `op_Equality(MaterialNormalMapComponent, MaterialNormalMapComponent)` | Returns true if a equals b. |
| `op_Inequality(MaterialNormalMapComponent, MaterialNormalMapComponent)` | Returns true if a does not equal b. |
| `ToString` | Returns an equivalent string representation of this object. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |

---

### `MaterialOpacityComponent`
> This class gives the opacity component of the material.

**Constructors:**

- `MaterialOpacityComponent(Double, MaterialMap)` — This constructor initializes the material opacity component.

**Properties:**

| Property | Description |
|----------|-------------|
| `Map` | Returns material component maps. |
| `Percentage` | Returns the opacity percentage. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `op_Equality(MaterialOpacityComponent, MaterialOpacityComponent)` | Returns true if a equals b. |
| `op_Inequality(MaterialOpacityComponent, MaterialOpacityComponent)` | Returns true if a does not equal b. |
| `ToString` | Returns an equivalent string representation of this object. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |

---

### `MaterialRefractionComponent`
> This class gives the refraction component of the material.

**Constructors:**

- `MaterialRefractionComponent(Double, MaterialMap)` — This constructor initializes the material refraction component.

**Properties:**

| Property | Description |
|----------|-------------|
| `Index` | Returns the index of refraction. |
| `Map` | Returns the refraction map. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `op_Equality(MaterialRefractionComponent, MaterialRefractionComponent)` | Returns true if a equals b. |
| `op_Inequality(MaterialRefractionComponent, MaterialRefractionComponent)` | Returns true if a does not equal b. |
| `ToString` | Returns an equivalent string representation of this object. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |

---

### `MaterialSpecularComponent`
> This class gives the specular component of the material.

**Constructors:**

- `MaterialSpecularComponent(MaterialColor, MaterialMap, Double)` — This constructor initializes the material specular component.

**Properties:**

| Property | Description |
|----------|-------------|
| `Color` | Returns the specular color. |
| `Gloss` | Returns the Gloss factor. |
| `Map` | Returns the specular map. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `op_Equality(MaterialSpecularComponent, MaterialSpecularComponent)` | Returns true if a equals b. |
| `op_Inequality(MaterialSpecularComponent, MaterialSpecularComponent)` | Returns true if a does not equal b. |
| `ToString` | Returns an equivalent string representation of this object. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |

---

### `MaterialTexture`
> This .NET class wraps the AcGiMaterialTexture ObjectARX class.

**Constructors:**

- `MaterialTexture()` — Constructor.

---

### `MaterialTraits`
> This .NET class wraps the AcGiMaterialTraits ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Ambient` | Returns the ambient component of the material. |
| `Bump` | Returns the bump component of the material. |
| `ChannelFlags` | Returns the material channels in use by this material. |
| `ColorBleedScale` | Obtains the Advanced Material parameter Color Bleed Scale. |
| `Diffuse` | Returns the diffuse component of the material. |
| `FinalGather` | Returns the final gathering mode. |
| `GlobalIllumination` | Returns the global illumination mode. |
| `IlluminationModel` | Returns the illumination model set on this material. |
| `IndirectBumpScale` | Obtains the Advanced Material parameter Indirect Bump Scale. |
| `Luminance` | Obtains the luminance value. |
| `LuminanceMode` | Obtains the Luminance Mode. |
| `Mode` | Returns the mode of this material. |
| `NormalMap` | Stores to a pointer the material map for the normal map channel of the material, the method used ... |
| `Opacity` | Returns the opacity component of the material. |
| `ReflectanceScale` | Obtains the Advanced Material parameter Reflectance Scale. |
| `Reflection` | Returns the reflection component of the material. |
| `Reflectivity` | Returns the reflectivity of this material. |
| `Refraction` | Returns the refraction component of the material. |
| `SelfIllumination` | Returns the self-illumination value of this material. |
| `Specular` | Returns the specular component of the material. |
| `Translucence` | Returns the translucence value of this object. |
| `TransmittanceScale` | Obtains the Advanced Material parameter Transmittance Scale. |
| `TwoSided` | Obtains whether the material traits represent a two sided material. |

---

### `Method`
> This .NET enum wraps the AcGiMaterialColor::Method ObjectARX enum.

---

### `Mode`
> This .NET enum wraps the AcGiMaterialTraits::Mode ObjectARX enum.

---

### `NonEntityTraits`
> This .NET class wraps the AcGiNonEntityTraits ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Color` | Returns the AutoCAD color index value currently set within the SubEntityTraits object. |
| `DrawFlags` | Returns the current draw flags value. |
| `Fill` | This is Fill, a member of class NonEntityTraits. |
| `FillType` | Returns the FillType currently set in the SubEntityTraits object. |
| `Layer` | Returns the objectId of the layerTableRecord that is currently set in the SubEntityTraits object ... |
| `LinePattern` | This is LinePattern, a member of class NonEntityTraits. |
| `LineType` | Returns the objectId of the linetypeTableRecord that is currently set in the SubEntityTraits obje... |
| `LineTypeScale` | The scaling factor of linetype can be varied by this trait. |
| `LineWeight` | Returns the lineweight as defined by the enum LineWeight. |
| `Mapper` | Returns a pointer to the active mapper definition. |
| `Material` | Returns the database ID of the current material assignment. |
| `PlotStyleDescriptor` | Returns PlotStyleDescriptor property value. |
| `Sectionable` | Returns true if the graphics primitives drawn with this object will participate in sectioning. |
| `SelectionFlags` | This is SelectionFlags, a member of class NonEntityTraits. |
| `SelectionOnlyGeometry` | Returns if the following geometry is only intended for selection. |
| `ShadowFlags` | Returns the current shadow flags value, as specified by the last valid call to SetShadowFlags().T... |
| `Thickness` | Thickness is an extrusion in WCS units along the positive Z axis. |
| `TrueColor` | Returns color through EntityColor class. |
| `VisualStyle` | Returns the object ID of the visual style in the subentity traits. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddLight(ObjectId)` | Drawables that emit light can add one (or more) "lights" to the model. |
| `GetHighlightProperty(HighlightProperty)` | This is GetHighlightProperty, a member of class NonEntityTraits. |
| `SetHighlightProperty(HighlightProperty, Object)` | This is SetHighlightProperty, a member of class NonEntityTraits. |
| `SetSelectionMarker(IntPtr)` | Sets the SubEntityTraits object to use markerId as the graphics marker for all graphics primitive... |
| `SetupForEntity(Entity)` | This call initializes the entire SubEntityTraits and DrawableTraits from the entity. |

---

### `NormalMapMethod`
> This .NET enum wraps the AcGiMaterialTraits2::NormalMapMethod enum.

---

### `OrientationBehavior`
> This enum defines the orientation transform behavior of transient graphics.

---

### `OrientationType`
> This .NET enum wraps the AcGiOrientationType ObjectARX enum.

---

### `PhotographicExposureParameters`
> Container class for all photographic exposure parameters.

**Constructors:**

- `PhotographicExposureParameters()` — This is PhotographicExposureParameters, a member of class PhotographicExposureParameters.

**Properties:**

| Property | Description |
|----------|-------------|
| `Exposure` | Gets Exposure for photographic exposure parameters. |
| `WhiteColor` | Calculates and returns a RGB approximation of the White Point (using CIE 1964 10 degree). |
| `WhitePoint` | Gets White Point for photographic exposure parameters. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(RXObject)` | This .NET method wraps the ObjectARX method. |
| `Equals(Object)` | This .NET method wraps the ObjectARX method. |
| `GetHashCode` | Returns the hash code for this object. |
| `op_Equality(PhotographicExposureParameters, PhotographicExposureParameters)` | This .NET method wraps the ObjectARX method. |
| `op_Inequality(PhotographicExposureParameters, PhotographicExposureParameters)` | This .NET method wraps the ObjectARX method. |

---

### `PixelBGRA32`
> This .NET struct wraps the AcGiPixelBGRA32 ObjectARX class.

**Constructors:**

- `PixelBGRA32(Byte, Byte, Byte, Byte)` — Constructor.
- `PixelBGRA32(UInt32)` — Constructor.
- `PixelBGRA32()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Alpha` | Accesses the color value's alpha-shading component. |
| `Blue` | Accesses the color value's blue component. |
| `Green` | Accesses the color value's green component. |
| `Red` | Accesses the color value's red component. |

**Methods:**

| Method | Description |
|--------|-------------|
| `init` | Initializes the object by resetting all values to 0. |

---

### `PointLightTraits`
> This .NET class wraps the AcGiPointLightTraits ObjectARX class.

**Constructors:**

- `PointLightTraits()` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Attenuation` | Returns the attenuation parameters for this light. |
| `HasTarget` | Returns True if the light displays a target grip, else False. |
| `LampColor` | Returns the RGB value for the light's lamp color. |
| `PhysicalIntensity` | Returns the physical intensity of the light in candela. |
| `Position` | Returns the position of the light source, in the coordinate space of the current context. |
| `TargetLocation` | The location (position) towards which the light is "pointing," in the coordinate space of the cur... |

---

### `Polyline`
> This .NET class wraps the ObjectARX AcGiPolyline Class.

**Constructors:**

- `Polyline(Point3dCollection, Vector3d, IntPtr)` — Constructor.
- `Polyline()` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `BaseSubEntMarker` | Accesses the subentity marker. |
| `Normal` | Accesses the Normal. |
| `Points` | Accesses the list of points. |

---

### `PolylineCollection`
> This .NET class wraps the ObjectARX AcGiPolyline Class.

**Constructors:**

- `PolylineCollection()` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | Accesses the count of polylines. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(Polyline)` | Adds a polyline. |
| `Clear` | Clears the ployline collection object. |
| `RemoveAt(Int32)` | Removes the polyline at the specified index. |

---

### `PositionBehavior`
> This enum defines the position transform behavior of transient graphics.

---

### `ProceduralTexture`
> This .NET class wraps the AcGiProceduralTexture ObjectARX class.

**Constructors:**

- `ProceduralTexture()` — Default constructor.

---

### `ProceduralTextureType`
> This .NET enum wraps the AcGiProceduralTexture::Type ObjectARX enum.

---

### `Projection`
> This .NET enum wraps the AcGiMapper::Projection ObjectARX enum.

---

### `RapidRTFilterType`
> Filter Type.

---

### `RapidRTLightingMode`
> Lighting Mode.

---

### `RapidRTQuitCondition`
> The enumeration to specify the quit condition.

---

### `RapidRTRenderSettingsTraits`
> Abstract interface class that controls all the rendering settings.

**Properties:**

| Property | Description |
|----------|-------------|
| `FilterHeight` | Gets the current filter height. |
| `FilterType` | Gets the current filter type. |
| `FilterWidth` | Gets the current filter width. |
| `LightingMode` | Gets the lighting mode being set. |
| `QuitCondition` | Gets the quit condition. |
| `RenderLevel` | Gets the desired render level. |
| `RenderTime` | Gets the desired render time. |

---

### `RegenType`
> This .NET enum wraps the AcGiRegenType ObjectARX enum.

---

### `RenderEnvironmentTraits`
> This .NET class wraps the AcGiRenderEnvironmentTraits ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Enable` | Returns true if the fog is enabled, false otherwise. |
| `EnvironmentMap` | Returns the environment texture map. |
| `FarDistance` | Returns the far distance of the fog. |
| `FarPercentage` | Returns the far percentage of the fog. |
| `FogColor` | Returns the color of the fog. |
| `IsBackground` | Returns true if the fog is set as background, false otherwise. |
| `NearDistance` | Returns the near distance of the fog. |
| `NearPercentage` | Returns the near percentage of the fog. |

---

### `RenderSettingsTraits`
> This .NET class wraps the AcGiRenderSettingsTraits ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `BackFacesEnabled` | Returns a Boolean indicating whether back-facing faces are rendered. |
| `DiagnosticBackgroundEnabled` | Returns a Boolean indicating whether the diagnostic (checkered) background will be rendered. |
| `MaterialEnabled` | Returns a Boolean indicating whether per-object materials are used. |
| `ModelScaleFactor` | Returns the model scale factor relative to meters. |
| `ShadowsEnabled` | Returns Boolean indicating whether shadows are cast. |
| `TextureSampling` | Returns a value indicating whether sampling (filtering) for image textures is enabled. |

---

### `ScaleBehavior`
> This enum defines the scale transform behavior of transient graphics.

---

### `SelectionFlags`
> This .NET enum is a wrapper for AcGiSubEntityTraits::SelectionFlags.

---

### `ShadowFlags`
> This .NET class wraps the ShadowFlags ObjectARX class.

---

### `ShadowParameters`
> This .NET class wraps the AcGiShadowParameters ObjectARX class.

**Constructors:**

- `ShadowParameters()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `ExtendedLightLength` | Returns the length of the extended light source. |
| `ExtendedLightRadius` | Returns the radius of the extended light source. |
| `ExtendedLightShape` | Returns the shape of the extended light source. |
| `ExtendedLightWidth` | Returns the width of the extended light source. |
| `ShadowMapSize` | Returns the shadow map size. |
| `ShadowMapSoftness` | Returns the softness (or fuzziness) of the edge of the shadow. |
| `ShadowSamples` | Returns the number of shadow rays to shoot for the light. |
| `ShadowsOn` | Returns Boolean indicating whether or not this light casts shadows. |
| `ShadowType` | Returns the method used to calculate shadows cast by this light. |
| `ShapeVisibility` | True if the light shape is visible in the rendering. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |

---

### `ShadowType`
> This .NET enum wraps the AcGiShadowParameters::ShadowType ObjectARX enum.

---

### `SkyBackgroundTraits`
> This .NET class wraps the AcGiSkyBackgroundTraits ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `SkyParameters` | Accesses the sky parameters for this background. |

---

### `SkyParameters`
> This .NET class wraps the AcGiSkyParameters ObjectARX class.

**Constructors:**

- `SkyParameters()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AerialPerspective` | Returns true if aerial perspective is applied. |
| `DiskIntensity` | Returns the intensity of the sun disk. |
| `DiskScale` | Returns the scale of the sun disk (1.0 = correct size). |
| `GlowIntensity` | Returns the intensity of the sun glow. |
| `GroundColor` | Returns the color of the ground plane. |
| `Haze` | Returns the turbidity or atmosphere value. |
| `HorizonBlur` | Returns the amount of blurring between ground plane and sky. |
| `HorizonHeight` | Returns the world-space height of the horizon plane. |
| `Illumination` | Returns true if skylight illumination is computed. |
| `IntensityFactor` | Returns the intensity factor which determines the level of non-physical modulation of skylight. |
| `NightColor` | Returns the color of the night sky. |
| `RedBlueShift` | Returns the red-blue shift on the sky. |
| `Saturation` | The the sky's saturation level. |
| `SolarDiskSamples` | Returns the number of samples to take on the solar disk. |
| `SunDirection` | Returns the directional vector of the sun's light rays. |
| `VisibilityDistance` | Returns the distance at which 10% haze occlusion results. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `op_Equality(SkyParameters, SkyParameters)` | Returns true if a equals b. |
| `op_Inequality(SkyParameters, SkyParameters)` | Returns true if a does not equal b. |

---

### `SolidBackgroundTraits`
> This .NET class wraps the AcGiSolidBackgroundTraits ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `ColorSolid` | Accesses the solid color of the background. |

---

### `Source`
> This .NET class wraps the AcGiMaterialMap::Source ObjectARX class.

---

### `SpotLightTraits`
> This .NET class wraps the AcGiSpotLightTraits ObjectARX class.

**Constructors:**

- `SpotLightTraits()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Attenuation` | Returns the attenuation parameters for this light. |
| `Falloff` | Returns the falloff angle of this spotlight. |
| `Hotspot` | Returns the hotspot angle of this spotlight. |
| `LampColor` | Returns the RGB value for the light's lamp color. |
| `PhysicalIntensity` | Returns the physical intensity of the light in candela. |
| `Position` | Returns the position of this light in the coordinate space of the current context.. |
| `TargetLocation` | Returns the location (position) towards which the spot light is "pointing," in the coordinate spa... |

**Methods:**

| Method | Description |
|--------|-------------|
| `SetHotspotAndFalloff(Double, Double)` | Sets the hotspot and falloff angles for this light, in radians. |

---

### `StandardLightTraits`
> This .NET class wraps the AcGiStandardLightTraits ObjectARX class.

**Constructors:**

- `StandardLightTraits()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Intensity` | Accesses the physical intensity of the light in candela. |
| `LightColor` | Accesses the color of emitted light. |
| `Shadow` | Assesses the shadow parameters for this light. |

---

### `SubEntityTraits`
> This .NET class wraps the AcGiSubEntityTraits ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Color` | Returns the AutoCAD color index value currently set within the SubEntityTraits object. |
| `DrawFlags` | Returns the current draw flags value. |
| `Fill` | This is Fill, a member of class SubEntityTraits. |
| `FillType` | Returns the FillType currently set in the SubEntityTraits object. |
| `Layer` | Returns the objectId of the layerTableRecord that is currently set in the SubEntityTraits object ... |
| `LineType` | Returns the objectId of the linetypeTableRecord that is currently set in the SubEntityTraits obje... |
| `LineTypeScale` | The scaling factor of linetype can be varied by this trait. |
| `LineWeight` | Returns the lineweight as defined by the enum LineWeight. |
| `Mapper` | Returns a pointer to the active mapper definition. |
| `Material` | Returns the database ID of the current material assignment. |
| `PlotStyleDescriptor` | Returns PlotStyleDescriptor property value. |
| `Sectionable` | Returns true if the graphics primitives drawn with this object will participate in sectioning. |
| `SelectionOnlyGeometry` | Returns if the following geometry is only intended for selection. |
| `ShadowFlags` | Returns the current shadow flags value, as specified by the last valid call to SetShadowFlags().T... |
| `Thickness` | Thickness is an extrusion in WCS units along the positive Z axis. |
| `Transparency` | This .NET property wraps the ObjectARX methods AcGiSubEntityTraits.setTransparency and AcGiSubEnt... |
| `TrueColor` | Returns color through EntityColor class. |
| `VisualStyle` | Returns the object ID of the visual style in the subentity traits. |

**Methods:**

| Method | Description |
|--------|-------------|
| `SetSelectionMarker(IntPtr)` | Sets the SubEntityTraits object to use markerId as the graphics marker for all graphics primitive... |

---

### `TextStyle`
> This .NET class wraps the AcGiTextStyle ObjectARX class.

**Constructors:**

- `TextStyle()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Backward` | Returns Boolean indicating if text should be displayed backwards. |
| `BigFontFileName` | Returns the big font file name in use by the TextStyle object. |
| `FileName` | Returns the font file name in use by the TextStyle object. |
| `Font` | Returns the font definition from the TextStyle object. |
| `LoadStyleRec` | This function loads a font (not a style) and is run after TextStyle.FileName or TextStyle.BigFont... |
| `ObliquingAngle` | Returns the text obliquing angle (in radians) currently in use by the TextStyle object. |
| `Overlined` | Returns true if the TextStyle object is set to display text with a line over it (that is, similar... |
| `PreLoaded` | For internal use. |
| `Strikethrough` | This wraps the AcGiTextStyle::setStrikethrough() and AcGiTextStyle::strikethrough(). |
| `StyleName` | Returns a pointer to the styleName of the TextStyle object. |
| `TextSize` | Returns the text height currently in use by the TextStyle object. |
| `TrackingPercent` | Returns the tracking percent in use by the TextStyle object. |
| `Underlined` | Returns true if the TextStyle object is set to display underlined text. |
| `UpsideDown` | Returns True if the TextStyle object is set to display text upside down. |
| `Vertical` | Returns True if the TextStyle object is set to display text vertically rather than horizontally. |
| `XScale` | Returns the X scale factor currently in use by the TextStyle object. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ExtentsBox(String, Boolean, Boolean, WorldDraw)` | This function provides the means to find out the extents of the text string value1 when using the... |
| `FromTextStyleTableRecord(String)` | Copies the style properties from the TextStyleTableRecord whose name is AcDbStyleName. |
| `FromTextStyleTableRecord(ObjectId)` | Copies the style properties from the TextStyleTableRecord whose ObjectId is AcDbStyleId. |
| `SetTrackKerning(Double)` | For internal use. |
| `ToTextStyleTableRecord(String)` | Copies the style properties to the TextStyleTableRecord whose name is AcDbStyleName. |
| `ToTextStyleTableRecord(ObjectId)` | Copies the style properties to the TextStyleTableRecord whose ObjectId is AcDbStyleId. |
| `ToTextStyleTableRecord` | Copies the style properties to a TextStyleTableRecord whose name is same as this TextStyle's name. |

---

### `Tiling`
> This .NET enum wraps the AcGiMapper::Tiling ObjectARX enum.

---

### `ToneOperatorParameters`
> This .NET class wraps the AcGiToneOperatorParameters ObjectARX class.

**Constructors:**

- `ToneOperatorParameters()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Brightness` | Accesses the brightness for the tone operator. |
| `ChromaticAdaptation` | Returns ChromaticAdaptation property value. |
| `ColorDifferentiation` | Returns ColorDifferentiation property value. |
| `Contrast` | Accesses the contrast for the tone operator. |
| `ExteriorDaylight` | Accesses the exterior daylight mode for the tone operator. |
| `IsActive` | Returns true if the tone operator is active. |
| `MidTones` | Accesses the midtones for the tone operator. |
| `ProcessBackground` | Returns ProcessBackground property value. |
| `WhiteColor` | Accesses the WhiteColor property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyFrom(RXObject)` | This .NET method wraps the ObjectARX method. |
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `op_Equality(ToneOperatorParameters, ToneOperatorParameters)` | Returns true if a equals b. |
| `op_Inequality(ToneOperatorParameters, ToneOperatorParameters)` | Returns true if a does not equal b. |

---

### `TransientDrawingMode`
> This .NET enum wraps the AcGiTransientDrawingMode ObjectARX enum.

---

### `TransientManager`
> This .NET class wraps the AcGiTransientManager ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `CurrentTransientManager` | Accesses the current transient manager. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddChildTransient(Drawable, Drawable)` | This function adds a child transient to specified parent transient. |
| `AddTransient(Drawable, TransientDrawingMode, Int32, IntegerCollection)` | This function adds a transient to a list of viewports. |
| `EraseChildTransient(Drawable, Drawable)` | This function erases a child transient from specified parent transient. |
| `EraseTransient(Drawable, IntegerCollection)` | This function erases a transient from a list of viewports. |
| `EraseTransients(TransientDrawingMode, Int32, IntegerCollection)` | This function erases all transients in the specified subDrawingMode from a list of viewports. |
| `UpdateChildTransient(Drawable, Drawable)` | This function only updates a child transient of the specified parent transient. |
| `UpdateTransient(Drawable, IntegerCollection)` | Update a transient via the transient manager. |

---

### `TransparencyMode`
> This enum defines the transparency mode to display the image with.

---

### `VariantType`
> This .NET class wraps the AcGiVariant::VariantType ObjectARX class.

---

### `VertexData`
> This .NET class wraps the AcGiVertexData ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `OrientationFlag` | Returns the current orientation type for vertices. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetNormalVectors` | Returns the vertex normal currently in use by the VertexData object. |
| `GetTrueColors` | Returns the true colors defined for this entity. |
| `SetNormalVectors(Vector3d[])` | Sets normal to be the array of face normal vectors used by this object. |
| `SetTrueColors(EntityColor[])` | Overloads for the VertexData.SetTrueColors method. |

---

### `Viewport`
> This .NET class wraps the AcGiViewport ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `AcadWindowId` | Returns the Viewport index number of the viewport being drawn to. |
| `CameraLocation` | Returns camera location to the viewport camera's world coordinate location. |
| `CameraTarget` | Returns the camera target location point to the viewport camera's world coordinate target. |
| `CameraUpVector` | Returns the camera "up" direction vector to the viewport camera's world coordinate "up" vector. |
| `DeviceContextViewportCorners` | It positions the geometry (such as icons) that remain in a fixed position or fixed size in the vi... |
| `EyeToModelTransform` | Returns the transformation matrix to the current eye coordinate to Model Coordinate transformatio... |
| `EyeToWorldTransform` | Returns the transformation matrix to the current eye coordinate to Model Coordinate transformatio... |
| `FrontAndBackClipping` | Fills in the parameters with information about the existence and location of front and back displ... |
| `IsPerspective` | Returns true if perspective mode is in effect. |
| `LinetypeGenerationCriteria` | During linetype elaboration of ever smaller objects, a point is reached where the dashes are so s... |
| `LinetypeScaleMultiplier` | This is a value supplied by the viewport itself. |
| `ModelToEyeTransform` | Transforms matrix to the current Model Coordinate to eye coordinate. |
| `ViewDirection` | Returns the current view direction of the viewport. |
| `ViewportId` | Returns the viewport ID. |
| `WorldToEyeTransform` | Transforms matrix to the current World Coordinate to eye coordinate transformation matrix. |

**Methods:**

| Method | Description |
|--------|-------------|
| `DoInversePerspective(Point3d)` | Transforms value from display coordinates to eye coordinates and returns the object. |
| `DoPerspective(Point3d)` | Transforms value from eye coordinates to display coordinates. |
| `GetNumPixelsInUnitSquare(Point3d)` | In perspective mode, the WCS unit square gets smaller and encompasses fewer pixels as it recedes ... |
| `LayerVisible(ObjectId)` | Returns true if the layer is not frozen in this viewport and not globally frozen. |

---

### `ViewportDraw`
> This .NET class wraps the AcGiViewportDraw ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Geometry` | Accesses the user geometry (polylines, arcs, meshes, etc.). |
| `SequenceNumber` | Accesses the number of viewports deleted so far during the AutoCAD edit session for the current d... |
| `Viewport` | Accesses the Viewport object in use by the ViewportDraw object. |
| `ViewportObjectId` | Accesses the objectId of the Viewport being drawn to. |

**Methods:**

| Method | Description |
|--------|-------------|
| `IsValidId(IntPtr)` | Returns true if the viewport specified by id still exists. |

---

### `ViewportGeometry`
> This .NET class wraps the AcGiViewportGeometry ObjectARX class.

**Methods:**

| Method | Description |
|--------|-------------|
| `DeviceContextPolygon(Point3dCollection)` | This polygon is similar to the standard Geometry.Polygon, but it is described using display coord... |
| `DeviceContextPolyline(Point3dCollection)` | This polyline is similar to the standard Geometry.Polyline, but it is described using display coo... |
| `PolygonEye(Point3dCollection)` | This polygon is similar to the standard Geometry.Polygon, but it is described using eye coordinates. |
| `PolylineEye(Point3dCollection)` | This polyline is similar to the standard Geometry.Polyline, but it is described using eye coordin... |

---

### `ViewportTraits`
> This .NET class wraps the AcGiViewportTraits ObjectARX class.

**Constructors:**

- `ViewportTraits()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AmbientLightColor` | Returns the ambient light color used by this viewport. |
| `Background` | Returns the object ID of the Background object. |
| `Brightness` | Returns the current brightness value for the viewport. |
| `Contrast` | Returns the current contrast value for the viewport. |
| `DefaultLightingOn` | Returns the state of default lighting for this viewport. |
| `DefaultLightingType` | Returns the type of default lighting used by this viewport. |
| `RenderEnvironment` | Returns the object ID of the RenderEnvironment object associated with this viewport. |
| `RenderSettings` | Returns the object ID of the RenderSettings object applied to this viewport. |
| `ToneOperatorParameters` | Provides access to tone operator parameters for this viepwort. |

---

### `VisualStyle`
> This .NET class wraps the AcGiVisualStyle ObjectARX class.

**Constructors:**

- `VisualStyle()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Type` | Accesses the visual style type. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetPropertyType(VisualStyleProperty)` | Gets data type of the specified visual style property. |
| `GetTrait(VisualStyleProperty)` | Gets a property of the visual style. |
| `Operation(VisualStyleProperty)` | Gets the operation associated with a property. |
| `SetTrait(VisualStyleProperty, VisualStyleOperation)` | Sets the operation associated with a property. |
| `SetTrait(VisualStyleProperty, Color, VisualStyleOperation)` | Sets a color property of the visual style. |
| `SetTrait(VisualStyleProperty, Double, Double, Double, VisualStyleOperation)` | Sets a color property of the visual style. |
| `SetTrait(VisualStyleProperty, Double, VisualStyleOperation)` | Sets a double property of the visual style. |
| `SetTrait(VisualStyleProperty, Boolean, VisualStyleOperation)` | Sets a boolean property of the visual style. |
| `SetTrait(VisualStyleProperty, Int32, VisualStyleOperation)` | Sets an integer property of the visual style. |
| `SetTrait(VisualStyleProperty, Object, VisualStyleOperation)` | Sets a property of the visual style. |

---

### `VisualStyleOperation`
> This .NET enum wraps the ObjectARX enum AcGiVisualStyleOperations::Operation.

---

### `VisualStyleProperty`
> This .NET class wraps the ObjectARX enum AcGiVisualStyleProperties::Property.

---

### `VisualStyleTraits`
> This .NET class wraps the AcGiVisualStyleTraits ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `AcGiVisualStyle` | Returns VisualStyle const reference to the visual style that is currently captured in this traits... |

---

### `VisualStyleType`
> This .NET class wraps the AcGiVisualStyle::Type ObjectARX class.

---

### `VSDisplayShadowType`
> This .NET class wraps the ObjectARX enum AcGiVisualStyleProperties.DisplayShadowType.

---

### `VSDisplayStyles`
> This .NET class wraps the ObjectARX bitfield enum AcGiVisualStyleProperties::DisplayStyle.

---

### `VSEdgeJitterAmount`
> This .NET class wraps the ObjectARX enum AcGiVisualStyleProperties::EdgeJitterAmount.

---

### `VSEdgeLinePattern`
> This .NET class wraps the ObjectARX enum AcGiVisualStyleProperties::EdgeLinePattern.

---

### `VSEdgeModel`
> This .NET class wraps the ObjectARX enum AcGiVisualStyleProperties::EdgeModel.

---

### `VSEdgeModifiers`
> This .NET class wraps the ObjectARX bitfield enum AcGiVisualStyleProperties::EdgeModifier.

---

### `VSEdgeStyles`
> This .NET class wraps the ObjectARX bitfield enum AcGiVisualStyleProperties::EdgeStyle.

---

### `VSFaceColorMode`
> This .NET class wraps the ObjectARX enum AcGiVisualStyleProperties::FaceColorMode.

---

### `VSFaceLightingModel`
> This .NET class wraps the ObjectARX enum AcGiVisualStyleProperties::FaceLightingModel.

---

### `VSFaceLightingQuality`
> This .NET class wraps the ObjectARX enum AcGiVisualStyleProperties::FaceLightingQuality.

---

### `VSFaceModifiers`
> This .NET class wraps the ObjectARX bitfield enum AcGiVisualStyleProperties::FaceModifier.

---

### `WebFileType`
> This .NET class wraps the AcGiWebLightTraits::WebFileType ObjectARX class.

---

### `WebLightTraits`
> This .NET class wraps the AcGiWebLightTraits ObjectARX class.

**Constructors:**

- `WebLightTraits()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `WebFile` | . |
| `WebFileType` | Returns the type of web file. |
| `WebFlux` | Returns the flux value set for the web light (in lumens). |
| `WebHorzAng90to270` | Returns whether the horizontal angle 90 to 270 flag is set. |
| `WebRotation` | Returns the rotation offset (specified in XYZ Euler angles) used to orient the goniometric data r... |
| `WebSymmetry` | Returns the type of symmetry in the web file. |

---

### `WebSymmetry`
> This .NET class wraps the AcGiWebLightTraits::WebSymmetry ObjectARX class.

---

### `WoodTexture`
> This .NET class wraps the AcGiWoodTexture ObjectARX class.

**Constructors:**

- `WoodTexture()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AxialNoise` | Returns the axial noise level of the wood grain. |
| `Color1` | Returns the color property of the first wood grain. |
| `Color2` | Returns the color property of the second wood grain. |
| `GrainThickness` | Returns the thickness of the wood grain. |
| `RadialNoise` | Returns the radial noise level of the wood grain. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Clone` | Clones the WoodTexture object. |
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `op_Equality(WoodTexture, WoodTexture)` | Returns true if a equals b. |
| `op_Inequality(WoodTexture, WoodTexture)` | Returns true if a does not equal b. |
| `Set(WoodTexture)` | Sets the realistic wood grain component of a material. |

---

### `WorldDraw`
> This .NET class wraps the AcGiWorldDraw ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Geometry` | Returns a reference to the WorldGeometry object. |

---

### `WorldGeometry`
> This .NET class wraps the AcGiWorldGeometry ObjectARX class.

**Methods:**

| Method | Description |
|--------|-------------|
| `SetExtents(Extents3d)` | Sets the extents of the current entity to extents. |
| `StartAttributesSegment` | If this drawable is a block and has Attributes, it must call this method exactly once before send... |

---

