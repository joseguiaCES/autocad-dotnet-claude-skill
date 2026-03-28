# EditorInput

> Namespace: `Autodesk.AutoCAD.EditorInput`  
> AutoCAD 2026 (net8.0)

## Large Classes (separate files)

- **[`Editor`](EditorInput.Editor.md)** (114 members) — This .NET class wraps the AcEditor ObjectARX class.

---

### `AddedKeywords`
> This enumeration is used to add object selection keywords to the prompt message displayed using the PromptSelectionOptions class.

---

### `ConstraintUtilities`
> This is class Autodesk.AutoCAD.EditorInput.ConstraintUtilities.

**Methods:**

| Method | Description |
|--------|-------------|
| `ShowConstraintBar(FullSubentityPath[], Boolean)` | This function is used to show or hide the constraint bars for all or a given set of constrained e... |

---

### `CrossingOrWindowSelectedObject`
> This class describes an object that was selected by a window or window polygon selection.

**Constructors:**

- `CrossingOrWindowSelectedObject(ObjectId, SelectionMethod, IntPtr)` — Constructor.
- `CrossingOrWindowSelectedObject(ObjectId, SelectionMethod, Int64)` — Obsolete - Use the constructor overload taking IntPtr instead.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetPickPoints` | Gets an array of pick points used to select the object. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |

---

### `CrossingOrWindowSelectedSubObject`
> This class encapsulates a subobject that is selected by the crossing or window selection method.

**Constructors:**

- `CrossingOrWindowSelectedSubObject(FullSubentityPath, SelectionMethod, IntPtr)` — Constructor.
- `CrossingOrWindowSelectedSubObject(FullSubentityPath, SelectionMethod, Int64)` — Obsolete - Use the constructor overload taking IntPtr instead.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetPickPoints` | Returns the list of pick points used to select the subobject. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |

---

### `CursorBadgeUtilities`
> This is class Autodesk.AutoCAD.EditorInput.CursorBadgeUtilities, which provides utility functions to manipulate cursor badges.

**Methods:**

| Method | Description |
|--------|-------------|
| `AddSupplementalCursorImage(ImageBGRA32, Int32)` | Adds a supplemental cursor image. |
| `GetSupplementalCursorOffset(Int32, Int32)` | Gets the cursor offset x, y, which is to the top right corner of the pickbox. |
| `HasSupplementalCursorImage` | Checks if the current supplemental cursor badge is set. |
| `RemoveSupplementalCursorImage(ImageBGRA32)` | Removes a previously added supplemental cursor badge. |
| `SetSupplementalCursorOffset(Int32, Int32)` | Sets x, y to be the cursor offset to the top right corner of the pickbox. |

---

### `CursorType`
> This .NET class wraps the AcEdJig::CursorType ObjectARX enum.

---

### `DragCursor`
> This enum lists the cursor types that may be used while dragging.

---

### `DrawJig`
> This class lets the developer create a Jig-based object that can be used to draw graphics and get user input independently of a custom entity.

---

### `EditorExtension`
> This is class Autodesk.AutoCAD.EditorInput.EditorExtension.

---

### `EditorUserInteraction`
> This class allows users to interact with AutoCAD from within an application-defined modal dialog box.

**Methods:**

| Method | Description |
|--------|-------------|
| `End` | Calls Dispose() to end this user interaction. |

---

### `EditorVisualStyle`
> Description to come.

**Properties:**

| Property | Description |
|----------|-------------|
| `IsVS2dType` | Returns true if visual style is a 2D type. |
| `IsVS3dType` | Returns true if visual style is a 3D type. |

**Methods:**

| Method | Description |
|--------|-------------|
| `setCvpVS2d` | Description to come. |

---

### `EntityJig`
> This .NET class wraps the AcEdJig ObjectARX class.

---

### `FenceSelectedObject`
> This class describes an object that is selected by fence selection.

**Constructors:**

- `FenceSelectedObject(ObjectId, SelectionMethod, IntPtr, PickPointDescriptor[])` — Constructor.
- `FenceSelectedObject(ObjectId, SelectionMethod, Int64, PickPointDescriptor[])` — Obsolete - Use the constructor overload taking IntPtr instead.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetIntersectionPoints` | Gets an array of pick points used to select the object. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |

---

### `FenceSelectedSubObject`
> This class encapsulates a subobject that is selected by the fence selection method.

**Constructors:**

- `FenceSelectedSubObject(FullSubentityPath, SelectionMethod, IntPtr, PickPointDescriptor[])` — Constructor.
- `FenceSelectedSubObject(FullSubentityPath, SelectionMethod, Int64, PickPointDescriptor[])` — Obsolete - Use the constructor overload taking IntPtr instead.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetIntersectionPoints` | Returns the point descriptor array. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |

---

### `InputPointContext`
> This class provides input parameters for the PointFilter and PointMonitor events.

**Properties:**

| Property | Description |
|----------|-------------|
| `CartesianSnappedPoint` | Returns the old-style snap if history has the CartSnapped bit set. |
| `ComputedPoint` | Returns the point as it ends up for AutoCAD if pointComputed is true. |
| `Document` | Returns the document object that this callback emanates from; this makes it easier to plant one i... |
| `DrawContext` | Returns view transform, pixel sizes, and other context information; returns whatever visible grap... |
| `GrippedPoint` | Returns the gripped point if history has the Gripped bit set. |
| `History` | Returns the integer with bit fields as defined by the PointHistory enum. |
| `LastPoint` | Returns the last point if history has the LastPoint bit set. |
| `ObjectSnapMask` | Returns the current OSNAP modes in effect, if pointComputed is true, and history has the Osnapped... |
| `ObjectSnapOverrides` | Returns the osnap overrides currently active (even if they didn't participate in the calculation ... |
| `ObjectSnappedPoint` | Returns the current OSNAP point, if pointComputed is true, and history has the Osnapped bit set. |
| `PointComputed` | Returns true if the all the required points are valid, or false if they are not. |
| `RawPoint` | Returns the point as tracked by the cursor position before subsequent filtering, or as entered vi... |
| `ToolTipText` | Returns the final tool tip string, as determined by AutoCAD; can be altered by returning a new st... |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetAlignmentPaths` | Input array that contains geometry of type Line3d (ortho and polar snap lines), LineSeg3d (extens... |
| `GetCustomObjectSnapModes` | Returns the custom OSNAP modes in effect, if pointComputed is true, and history has the Osnaped b... |
| `GetCustomObjectSnapOverrides` | Returns the custom osnap overrides currently active (even if they didn't participate in the calcu... |
| `GetKeyPointEntities` | Returns the entities that were responsible for the calculation of the osnappedPoint. |
| `GetPickedEntities` | Returns the picked entity array. |

---

### `Jig`
> This .NET class wraps the AcEdJig ObjectARX class.

---

### `JigPromptAngleOptions`
> This class provides a container for command line options that can be passed to the JigPrompts.AcquireAngle() method.

**Constructors:**

- `JigPromptAngleOptions(String, String)` — Constructor.
- `JigPromptAngleOptions(String)` — Constructor.
- `JigPromptAngleOptions()` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `DefaultValue` | Returns the default jig prompt angle options value. |

---

### `JigPromptDistanceOptions`
> This class provides a container for command line options that can be passed to the JigPrompts.AcquireDistance() method.

**Constructors:**

- `JigPromptDistanceOptions(String, String)` — Constructor.
- `JigPromptDistanceOptions(String)` — Constructor.
- `JigPromptDistanceOptions()` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `DefaultValue` | Returns the default jig prompt distance options value. |

---

### `JigPromptGeometryOptions`
> This is a base class for containers of input arguments for Jig sampling prompts that acquire geometric input.

**Constructors:**

- `JigPromptGeometryOptions(String, String)` — Constructor.
- `JigPromptGeometryOptions(String)` — Constructor.
- `JigPromptGeometryOptions()` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `BasePoint` | Returns the base point to be used by the prompt. |
| `UseBasePoint` | Returns a Boolean indicating whether the base point is to be used or not. |

---

### `JigPromptOptions`
> This is the base class for containers of input arguments that may be passed to the Jig sampling prompt.

**Properties:**

| Property | Description |
|----------|-------------|
| `Cursor` | Gets or sets the cursor to be associated with the prompt. |
| `UserInputControls` | Returns the bitwise OR'd value of all user input control settings in effect at the present time f... |

---

### `JigPromptPointOptions`
> This class provides a container for command line options that can be passed to the JigPrompts.AcquirePoint() method.

**Constructors:**

- `JigPromptPointOptions(String, String)` — Constructor.
- `JigPromptPointOptions(String)` — Constructor.
- `JigPromptPointOptions()` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `DefaultValue` | Returns the default value to be used for point option prompt. |

---

### `JigPrompts`
> This class provides a collection of sampling functions for Jig data acquisition.

**Methods:**

| Method | Description |
|--------|-------------|
| `AcquireAngle(String, String)` | Returns an angle with the associated strings. |
| `AcquireAngle(String)` | Returns a system message based on the option selected by the user. |
| `AcquireAngle(JigPromptAngleOptions)` | Sets the angle based on the options selected by the user. |
| `AcquireAngle` | Returns the Jig angle. |
| `AcquireDistance(String, String)` | Returns a string based on the keyword entered by the user from DragStatus enumerated type. |
| `AcquireDistance(String)` | Returns the string based on the prompt option selected by the user. |
| `AcquireDistance(JigPromptDistanceOptions)` | Obtains a distance based on the current cursor position and the prompt option selected by the user. |
| `AcquireDistance` | Obtains a distance based on the current cursor position. |
| `AcquirePoint(String, String)` | Returns a string based on the keyword entered by the user from AcEdJig.DragStatus> enumerated type. |
| `AcquirePoint(String)` | Returns a message based on the options selected from the prompt. |
| `AcquirePoint(JigPromptPointOptions)` | Obtains the point based on the options selected. |
| `AcquirePoint` | Obtains a point based on the current cursor position. |
| `AcquireString(String, String)` | Returns a string based on the keyword entered by the user from DragStatus enumerated type. |
| `AcquireString(String)` | Returns the string based on the options selected from the prompt. |
| `AcquireString(JigPromptStringOptions)` | Returns the prompt results based on the options selected by the user. |
| `AcquireString` | Prompts the user to enter a string. |

---

### `JigPromptStringOptions`
> This class provides a container for command line options that can be passed to the JigPrompts.AcquireString()> method.

**Constructors:**

- `JigPromptStringOptions(String, String)` — Constructor.
- `JigPromptStringOptions(String)` — Constructor.
- `JigPromptStringOptions()` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `DefaultValue` | Returns the default value to be used for string option prompt. |

---

### `Keyword`
> This class represents a keyword in a prompt.

**Properties:**

| Property | Description |
|----------|-------------|
| `DisplayName` | Gets or sets the display name of the keyword. |
| `Enabled` | Gets or sets whether the keyword is currently enabled. |
| `GlobalName` | Gets or sets the global name of the keyword. |
| `IsReadOnly` | Gets a value indicating whether the Keyword is read-only. |
| `LocalName` | Gets or sets the global name of the keyword. |
| `Visible` | Gets or sets whether the keyword should be shown to the user. |

---

### `KeywordCollection`
> This class holds a collection of Keyword objects.

**Constructors:**

- `KeywordCollection()` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | Gets the number of elements actually contained in the KeywordCollection. |
| `Default` | The default keyword to be used when the user presses ENTER without any other input. |
| `IsReadOnly` | Gets a value indicating whether the KeywordCollection is read-only. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(String)` | Calls Add(globalName,globalName). |
| `Add(String, String)` | Calls Add(globalName,localName,localName). |
| `Add(String, String, String)` | Calls Add(globalName, localName,displayName, true, true). |
| `Add(String, String, String, Boolean, Boolean)` | Adds a keyword to the KeywordCollection class. visible indicates whether the keyword should be sh... |
| `Clear` | Removes all elements from the KeywordCollection class. |
| `CopyTo(Keyword[], Int32)` | Copies the KeywordCollection class or a portion of it to a one-dimensional array. |
| `GetDisplayString(Boolean)` | Gets a string that represent the keywords in this collection as they should be displayed to the u... |
| `GetEnumerator` | Returns an IEnumerator for the KeywordCollection. |

---

### `LivePreview`
> This is class Autodesk.AutoCAD.EditorInput.LivePreview.

**Constructors:**

- `LivePreview()` — This is LivePreview, a member of class LivePreview.
- `LivePreview(Document)` — This is LivePreview, a member of class LivePreview.
- `LivePreview(Document, Boolean)` — This is LivePreview, a member of class LivePreview.

**Methods:**

| Method | Description |
|--------|-------------|
| `AbortAll` | This is AbortAll, a member of class LivePreview. |
| `EndPreview(Int32, Boolean)` | This is EndPreview, a member of class LivePreview. |
| `EndPreview(Boolean)` | This is EndPreview, a member of class LivePreview. |
| `EndPreview(Int32)` | This is EndPreview, a member of class LivePreview. |
| `EndPreview` | This is EndPreview, a member of class LivePreview. |
| `EndRecording` | This is EndRecording, a member of class LivePreview. |
| `IsPreviewRecording` | This is IsPreviewRecording, a member of class LivePreview. |
| `IsPreviewRecording(Document)` | This is IsPreviewRecording, a member of class LivePreview. |
| `IsPreviewStarted` | This is IsPreviewStarted, a member of class LivePreview. |
| `IsPreviewStarted(Document)` | This is IsPreviewStarted, a member of class LivePreview. |
| `QueueAction(LivePreviewActionBase, Int32)` | This is QueueAction, a member of class LivePreview. |
| `QueueAction(LivePreviewActionBase)` | This is QueueAction, a member of class LivePreview. |
| `StartRecording` | This is StartRecording, a member of class LivePreview. |

**Events:**

| Event | Description |
|-------|-------------|
| `PreviewEnded` | This is PreviewEnded, a member of class LivePreview. |
| `Previewing` | This is Previewing, a member of class LivePreview. |
| `PreviewStarted` | This is PreviewStarted, a member of class LivePreview. |
| `PreviewWillEnd` | This is PreviewWillEnd, a member of class LivePreview. |
| `PreviewWillStart` | This is PreviewWillStart, a member of class LivePreview. |
| `RecordingEnded` | This is RecordingEnded, a member of class LivePreview. |
| `RecordingStarted` | This is RecordingStarted, a member of class LivePreview. |
| `RecordingWillEnd` | This is RecordingWillEnd, a member of class LivePreview. |
| `RecordingWillStart` | This is RecordingWillStart, a member of class LivePreview. |

---

### `LivePreviewAction`
> This is class Autodesk.AutoCAD.EditorInput.LivePreviewAction.

**Methods:**

| Method | Description |
|--------|-------------|
| `Execute` | This is Execute, a member of class LivePreviewAction. |

---

### `LivePreviewActionBase`
> This is class Autodesk.AutoCAD.EditorInput.LivePreviewActionBase.

**Methods:**

| Method | Description |
|--------|-------------|
| `Execute` | This is Execute, a member of class LivePreviewActionBase. |
| `OnAborted` | This is OnAborted, a member of class LivePreviewActionBase. |
| `OnAborted` | This is OnAborted, a member of class LivePreviewActionBase. |

---

### `LivePreviewCommand`
> This is class Autodesk.AutoCAD.EditorInput.LivePreviewCommand.

**Constructors:**

- `LivePreviewCommand(String)` — This is LivePreviewCommand, a member of class LivePreviewCommand.

**Methods:**

| Method | Description |
|--------|-------------|
| `Execute` | This is Execute, a member of class LivePreviewCommand. |

---

### `LivePreviewContextParameter`
> This is class Autodesk.AutoCAD.EditorInput.LivePreviewContextParameter.

**Properties:**

| Property | Description |
|----------|-------------|
| `LivePreview` | This is LivePreview, a member of class LivePreviewContextParameter. |
| `Type` | This is Type, a member of class LivePreviewContextParameter. |
| `Value` | This is Value, a member of class LivePreviewContextParameter. |

---

### `LivePreviewContextProxy`
> This is class Autodesk.AutoCAD.EditorInput.LivePreviewContextProxy.

**Methods:**

| Method | Description |
|--------|-------------|
| `Dispose` | This is Dispose, a member of class LivePreviewContextProxy. |

---

### `LivePreviewContextType`
> This is record Autodesk.AutoCAD.EditorInput.LivePreviewContextType.

---

### `LivePreviewDelegate`
> This is class Autodesk.AutoCAD.EditorInput.LivePreviewDelegate.

**Constructors:**

- `LivePreviewDelegate(LivePreviewCallback, LivePreviewCallback)` — This is LivePreviewDelegate, a member of class LivePreviewDelegate.
- `LivePreviewDelegate(LivePreviewCallback)` — This is LivePreviewDelegate, a member of class LivePreviewDelegate.

**Methods:**

| Method | Description |
|--------|-------------|
| `Execute` | This is Execute, a member of class LivePreviewDelegate. |
| `OnAborted` | This is OnAborted, a member of class LivePreviewDelegate. |

---

### `LivePreviewEventArgs`
> This is class Autodesk.AutoCAD.EditorInput.LivePreviewEventArgs.

**Constructors:**

- `LivePreviewEventArgs()` — This is LivePreviewEventArgs, a member of class LivePreviewEventArgs.

**Properties:**

| Property | Description |
|----------|-------------|
| `CommandParameter` | This is CommandParameter, a member of class LivePreviewEventArgs. |
| `Document` | This is Document, a member of class LivePreviewEventArgs. |
| `Parameters` | This is Parameters, a member of class LivePreviewEventArgs. |

**Methods:**

| Method | Description |
|--------|-------------|
| `LockDocument` | This is LockDocument, a member of class LivePreviewEventArgs. |

---

### `LivePreviewPropertySetting`
> This is class Autodesk.AutoCAD.EditorInput.LivePreviewPropertySetting.

**Constructors:**

- `LivePreviewPropertySetting(PropertyDescriptor, Object, Object)` — This is LivePreviewPropertySetting, a member of class LivePreviewPropertySetting.

**Methods:**

| Method | Description |
|--------|-------------|
| `Execute` | This is Execute, a member of class LivePreviewPropertySetting. |

---

### `ObjectSnapMasks`
> This .NET enum wraps the AcDb::OsnapMask ObjectARX enum.

---

### `PickPointDescriptor`
> This class describes the shape of a pick point.

**Constructors:**

- `PickPointDescriptor(PickPointKind, Point3d, Vector3d)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `Direction` | Gets a vector that describes the direction of the infinite line or the direction and length for r... |
| `Kind` | Gets the general "shape" of the pick point. |
| `PointOnLine` | Gets a point on the line, ray or line segment that represents the pick point. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(Object)` | Returns true if this object is identical to the argument object. |
| `GetHashCode` | Returns the hash code for this object. |
| `IsEqualTo(PickPointDescriptor)` | This method compares the PointOnLine and Direction properties of a to those of this object, using... |
| `IsEqualTo(PickPointDescriptor, Tolerance)` | This method compares the PointOnLine and Direction properties of a to those of this object, using... |
| `op_Equality(PickPointDescriptor, PickPointDescriptor)` | Returns true if a equals b. |
| `op_Inequality(PickPointDescriptor, PickPointDescriptor)` | Returns true if a does not equal b. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |

---

### `PickPointKind`
> This enumeration describes the possible shapes of a pick point.

---

### `PickPointSelectedObject`
> This class describes an object that was selected by a single pick.

**Constructors:**

- `PickPointSelectedObject(ObjectId, SelectionMethod, IntPtr, PickPointDescriptor)` — Constructor.
- `PickPointSelectedObject(ObjectId, SelectionMethod, Int64, PickPointDescriptor)` — Obsolete - Use the constructor overload taking IntPtr instead.

**Properties:**

| Property | Description |
|----------|-------------|
| `PickPoint` | Gets the pick point that was used to select the object. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |

---

### `PickPointSelectedSubObject`
> This class encapsulates a subobject that is selected by the pick point selection method.

**Constructors:**

- `PickPointSelectedSubObject(FullSubentityPath, SelectionMethod, IntPtr, PickPointDescriptor)` — Constructor.
- `PickPointSelectedSubObject(FullSubentityPath, SelectionMethod, Int64, PickPointDescriptor)` — Obsolete - Use the constructor overload taking IntPtr instead.

**Properties:**

| Property | Description |
|----------|-------------|
| `PickPoint` | Gets the pick point that was used to select the subobject. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |

---

### `PointFilterEventArgs`
> This class provides data for the PointFilter event.

**Properties:**

| Property | Description |
|----------|-------------|
| `CallNext` | Gets or sets a value that determines whether the next point filter is called to do further filter... |
| `Context` | Gets an object that provides input data for this event. |
| `Result` | Gets an object whose properties and methods can be used to set the result of this event. |

---

### `PointFilterResult`
> This class provides output data for the PointFilter event.

**Properties:**

| Property | Description |
|----------|-------------|
| `DisplayObjectSnapGlyph` | If true, AutoCAD will display the osnap glyph, even in the case the computed point has been chang... |
| `NewPoint` | Returns the new point if changedPoint is true. |
| `Retry` | Returns a Boolean indicating whether to force the user to try again. |
| `ToolTipText` | Returns the tool tip string. |

---

### `PointHistoryBits`
> This .NET enum wraps the Acad::PointHistory ObjectARX enum.

---

### `PointMonitorEventArgs`
> This class provides data for the PointMonitor event.

**Properties:**

| Property | Description |
|----------|-------------|
| `Context` | Gets an object that provides input data for this event. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AppendToolTipText(String)` | Appends tool tip text value to this event. |

---

### `PromptAngleOptions`
> This class represents optional parameters for a prompt for an angle.

**Constructors:**

- `PromptAngleOptions(String, String)` — Constructor.
- `PromptAngleOptions(String)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AllowArbitraryInput` | Gets or sets whether the prompts accepts arbitrary input. |
| `AllowNone` | Gets or sets whether the prompt accepts ENTER as sole input. |
| `AllowZero` | Gets or sets whether the prompt accepts zero valued input. |
| `BasePoint` | Gets or sets the base point to be used by the prompt. |
| `DefaultValue` | The default value to be used when the user presses ENTER without any other input. |
| `UseAngleBase` | Gets or sets whether the base angle value is used. |
| `UseBasePoint` | Gets or sets whether the base point is to be used. |
| `UseDashedLine` | Gets or sets whether a dashed "rubber band" line is to be drawn between the base point and the cu... |
| `UseDefaultValue` | Gets or sets whether the prompt should use the default value when the user presses ENTER without ... |

---

### `PromptAngleOptionsEventArgs`
> This class provides data for the PromptingForAngle event of the Editor class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Options` | Gets the input parameters of the prompt. |

---

### `PromptCornerOptions`
> This class represents optional parameters for a corner prompt.

**Constructors:**

- `PromptCornerOptions(String, String, Point3d)` — Constructor.
- `PromptCornerOptions(String, Point3d)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AllowArbitraryInput` | Gets or sets whether the prompts accepts arbitrary input. |
| `AllowNone` | Gets or sets whether the prompt accepts ENTER as sole input. |
| `BasePoint` | Gets or sets the base point to be used by the prompt. |
| `LimitsChecked` | Gets or sets whether limits checks are carried out on the input value. |
| `UseDashedLine` | Gets or sets whether a dashed "rubber band" line is to be drawn between the base point and the cu... |

---

### `PromptDistanceOptions`
> This class represents optional parameters for a distance prompt.

**Constructors:**

- `PromptDistanceOptions(String, String)` — Constructor.
- `PromptDistanceOptions(String)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `BasePoint` | Gets or sets the base point to be used by the prompt. |
| `DefaultValue` | The default value to be used when the user presses ENTER without any other input. |
| `Only2d` | Gets or sets whether the distance returned should be measured as a 2D projection to the UCS. |
| `UseBasePoint` | Gets or sets whether tthe base point is to be used. |
| `UseDashedLine` | Gets or sets whether a dashed "rubber band" line is to be drawn between the base point and the cu... |

---

### `PromptDistanceOptionsEventArgs`
> This class provides data for the PromptingForDistance event of the Editor class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Options` | Gets the input parameters of the prompt. |

---

### `PromptDoubleOptions`
> This class represents optional parameters for a prompt for a double.

**Constructors:**

- `PromptDoubleOptions(String, String)` — Constructor.
- `PromptDoubleOptions(String)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `DefaultValue` | The default value to be used when the user presses ENTER without any other input. |

---

### `PromptDoubleOptionsEventArgs`
> This class provides data for the PromptingForDouble event of the Editor class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Options` | Gets the input parameters of the prompt. |

---

### `PromptDoubleResult`
> This class holds the result of a prompt that returns a double as its primary result.

**Properties:**

| Property | Description |
|----------|-------------|
| `Value` | Gets the double that the user entered. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |

---

### `PromptDoubleResultEventArgs`
> This class provides data for the PromptedForDouble> event of the Editor class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Result` | Gets the result of the selection. |

---

### `PromptDragOptions`
> This class lets applications define custom options to be displayed at the command line before a dragging operation.

**Constructors:**

- `PromptDragOptions(SelectionSet, String, String, DragCallback)` — Constructor.
- `PromptDragOptions(SelectionSet, String, DragCallback)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AllowArbitraryInput` | Gets or sets whether the prompts accepts arbitrary input. |
| `AllowNone` | Gets or sets whether the prompt accepts ENTER as sole input. |
| `Callback` | Returns the callback property for the prompt option. |
| `Cursor` | Returns the cursor type used while dragging. |
| `Selection` | Returns the selection from the SelectionSet selected by the user. |

---

### `PromptEditorOptions`
> This is the base class for command prompt options used in various types of data acquisition.

---

### `PromptEntityOptions`
> This class represents optional parameters for a prompt for an entity.

**Constructors:**

- `PromptEntityOptions(String, String)` — Constructor.
- `PromptEntityOptions(String)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AllowNone` | Gets or sets whether the prompt accepts ENTER as sole input. |
| `AllowObjectOnLockedLayer` | Gets or sets whether the prompt allows object on locked layer entities. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddAllowedClass(Type, Boolean)` | This method adds type to the internal list of classes allowed for the selection. If exactMatch is... |
| `RemoveAllowedClass(Type)` | This method removes the class indicated by type from the internal list of classes allowed for thi... |
| `SetRejectMessage(String)` | This method sets message as the prompt that is posted if the type of a picked entity is not allow... |

---

### `PromptEntityOptionsEventArgs`
> This class provides data for the PromptingForEntity> event of the Editor class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Options` | Gets the input parameters of the prompt. |

---

### `PromptEntityResult`
> This class holds the result of a prompt that returns an entity as its primary result.

**Properties:**

| Property | Description |
|----------|-------------|
| `ObjectId` | Gets the entity that the user picked. |
| `PickedPoint` | Gets the point that was used to pick the entity. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |

---

### `PromptEntityResultEventArgs`
> This class provides data for the PromptedForEntity event of the Editor class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Result` | Gets the result of the selection. |

---

### `PromptFileNameResult`
> This class contains the result returned from prompts that request a file name, such as the Editor.GetFileNameForSave() and Editor.GetFileNameForOpen() methods.

**Properties:**

| Property | Description |
|----------|-------------|
| `ReadOnly` | Returns Boolean indicating whether filename result prompt is read-only. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |

---

### `PromptFileOptions`
> This is a base class for the File dialog options.

**Properties:**

| Property | Description |
|----------|-------------|
| `AllowUrls` | Returns true if urls are allowed in the prompt options. |
| `DialogCaption` | Returns the dialog caption string. |
| `DialogName` | Returns the dialog name string. |
| `Filter` | Returns the filter string. |
| `FilterIndex` | Returns the index point of filter. |
| `InitialDirectory` | Return the initial directory string. |
| `InitialFileName` | Returns the initial file name string. |
| `Message` | Returns the message prompt string. |
| `PreferCommandLine` | Returns Boolean indicating whether command line is given the first preference. |

---

### `PromptForEntityEndingEventArgs`
> This class provides data for the PromptForEntityEnding event of the Editor class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Result` | The result of the prompt operation. |

**Methods:**

| Method | Description |
|--------|-------------|
| `RemoveSelectedObject` | Removes the selected object based on prompt selection. |
| `ReplaceSelectedObject(SelectedObject)` | Replaces the selected object with newValue. |

---

### `PromptForSelectionEndingEventArgs`
> This class provides data for the PromptForSelectionEnding event of the Editor class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Flags` | Gets extra information about the selection in progress. |
| `Selection` | Gets the SelectionSet that this prompt has obtained. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(SelectedObject)` | Adds entities to the subSelection array. |
| `AddSubEntity(SelectedSubObject)` | Adds sub entity to the selected subobject. |
| `Remove(Int32)` | Removes the object from the point specified by index. |
| `RemoveSubEntity(Int32, Int32)` | Removes subentity from the point specified by entityIndex and subEntityIndex. |

---

### `PromptIntegerOptions`
> This class represents optional parameters for a prompt for an integer.

**Constructors:**

- `PromptIntegerOptions(String, String, Int32, Int32)` — Constructor.
- `PromptIntegerOptions(String, String)` — Constructor.
- `PromptIntegerOptions(String)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `DefaultValue` | The default value to be used when the user presses ENTER without any other input. |
| `LowerLimit` | Returns the lower limit integer value. |
| `UpperLimit` | Returns the lower limit integer value. |

---

### `PromptIntegerOptionsEventArgs`
> This class provides data for the PromptingForInteger event of the Editor class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Options` | Gets the input parameters of the prompt. |

---

### `PromptIntegerResult`
> This class holds the result of a prompt that returns an integer as its primary result.

**Properties:**

| Property | Description |
|----------|-------------|
| `Value` | Gets the integer that the user entered. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |

---

### `PromptIntegerResultEventArgs`
> This class provides data for the PromptingForInteger event of the Editor class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Result` | Gets the result of the selection. |

---

### `PromptKeywordOptions`
> This class represents optional parameters for a prompt for a keyword.

**Constructors:**

- `PromptKeywordOptions(String, String)` — Constructor.
- `PromptKeywordOptions(String)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AllowArbitraryInput` | Gets or sets whether the prompts accepts arbitrary input. |
| `AllowNone` | Gets or sets whether the prompt accepts ENTER as sole input. |

---

### `PromptKeywordOptionsEventArgs`
> This class provides data for the PromptingForKeyword> event of the Editor class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Options` | Gets the input parameters of the prompt. |

---

### `PromptNestedEntityOptions`
> This class represents optional parameters for a prompt for a nested entity.

**Constructors:**

- `PromptNestedEntityOptions(String, String)` — Constructor.
- `PromptNestedEntityOptions(String)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AllowNone` | Gets or sets whether the prompt accepts ENTER as sole input. |
| `NonInteractivePickPoint` | Gets or sets the value for a non-interactive pick point. |
| `UseNonInteractivePickPoint` | Gets or sets whether the prompt should attempt a non-interactive pick. |

---

### `PromptNestedEntityOptionsEventArgs`
> This class provides data for the PromptingForNestedEntity> event of the Editor class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Options` | Gets the input parameters of the prompt. |

---

### `PromptNestedEntityResult`
> This class holds the result of a prompt that returns a nested entity as its primary result.

**Properties:**

| Property | Description |
|----------|-------------|
| `Transform` | Gets the transformation matrix that is applied to the picked object by its containers. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetContainers` | Gets an array of containers in which this entity is nested. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |

---

### `PromptNestedEntityResultEventArgs`
> This class provides data for the PromptedForNestedEntity event of the Editor class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Result` | Gets the result of the selection. |

---

### `PromptNumericalOptions`
> This is the base class for types that represent optional parameters for numerical prompts.

**Properties:**

| Property | Description |
|----------|-------------|
| `AllowArbitraryInput` | Gets or sets whether the prompts accepts arbitrary input. |
| `AllowNegative` | Gets or sets whether the prompt accepts negative valued input. |
| `AllowNone` | Gets or sets whether the prompt accepts ENTER as sole input. |
| `AllowZero` | Gets or sets whether the prompt accepts zero valued input. |
| `UseDefaultValue` | Gets or sets whether the prompt should use the default value when the user presses ENTER without ... |

---

### `PromptOpenFileOptions`
> This class contains file dialog configuration options that are passed to the Editor.GetFileNameForOpen()> method.

**Constructors:**

- `PromptOpenFileOptions(String)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `SearchPath` | Gets or sets whether the prompt allows search path. |
| `TransferRemoteFiles` | Gets or sets whether the prompt allows transfer of remote files. |

---

### `PromptOptions`
> This is the base class for types that represent optional parameters for prompts.

**Properties:**

| Property | Description |
|----------|-------------|
| `AppendKeywordsToMessage` | Returns the AppendKeywordsToMessage property value. |
| `IsReadOnly` | Gets whether the PromptOptions is read-only. |
| `Keywords` | Gets the collection of keywords that the prompt understands and displays. |
| `Message` | Gets or sets the prompt message to be displayed by the prompt. |

**Methods:**

| Method | Description |
|--------|-------------|
| `SetMessageAndKeywords(String, String)` | This method sets the prompt message to the first part of the messageAndKeywords string and sets t... |

---

### `PromptPointOptions`
> This class represents optional parameters for a prompt for point.

**Constructors:**

- `PromptPointOptions(String, String)` — Constructor.
- `PromptPointOptions(String)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `UseBasePoint` | Gets or sets whether the base point is to be used. |

---

### `PromptPointOptionsEventArgs`
> This class provides data for the PromptingForPoint event of the Editor class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Options` | Gets the input parameters of the prompt. |

---

### `PromptPointResult`
> This class holds the result of a prompt that returns a point as its primary result.

**Properties:**

| Property | Description |
|----------|-------------|
| `Value` | Gets the point that the user entered. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |

---

### `PromptPointResultEventArgs`
> This class provides data for the PromptedForPoint event of the Editor class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Result` | Gets the result of the selection. |

---

### `PromptResult`
> This is the base class for classes that hold the result of a prompt operation.

**Properties:**

| Property | Description |
|----------|-------------|
| `Status` | Gets the status result of the prompt operation. |
| `StringResult` | Gets the optional string result of the prompt operation. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |

---

### `PromptSaveFileOptions`
> This class contains file dialog configuration options that are passed to the Editor.GetFileNameForSave() method.

**Constructors:**

- `PromptSaveFileOptions(String)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `DeriveInitialFilenameFromDrawingName` | Accesses if the derivation of the initial filename is is from the drawing name. |
| `DisplaySaveOptionsMenuItem` | Assesses if the save options ought to be displayed from a menu item. |
| `ForceOverwriteWarningForScriptsAndLisp` | Accesses if the overwrite warning prompt ought to be displayed, even when the command is run from... |

---

### `PromptSelectionOptions`
> This class provides optional parameters to a selection set prompt.

**Constructors:**

- `PromptSelectionOptions()` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AllowDuplicates` | Sets the :D mode of acedSSGet. |
| `AllowSubSelections` | Returns true of subselections are allowed in prompt. |
| `ForceSubSelections` | True if subselection is forced to occur when selecting prompt options. |
| `Keywords` | Sets the :K mode of acedSSGet. |
| `MessageForAdding` | Sets the :$ mode of acedSSGet. |
| `MessageForRemoval` | Sets the :$ mode. |
| `PrepareOptionalDetails` | Sets the :N mode of acedSSGet. |
| `RejectObjectsFromNonCurrentSpace` | Returns the RejectObjectsFromNonCurrentSpace property value. |
| `RejectObjectsOnLockedLayers` | Returns the RejectObjectsOnLockedLayers property value. |
| `RejectPaperspaceViewport` | Returns the RejectPaperspaceViewport property value. |
| `SelectEverythingInAperture` | Sets the :E mode of acedSSGet. |
| `SingleOnly` | Sets the :S mode of acedSSGet. |
| `SinglePickInSpace` | Sets the :A mode of acedSSGet. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddKeywordsToMinimalList(AddedKeywords)` | This function adds the keywords specified by kwds to the base keyword list of "Add/Remove/Undo/Si... |
| `RemoveKeywordsFromFullList(SubtractedKeywords)` | This function removes the keywords specified by kwds from the full keyword list of "Window/Last/C... |
| `SetKeywords(String, String)` | This method sets the display keywords to keywords and the global keywords to globalKeywords. |

**Events:**

| Event | Description |
|-------|-------------|
| `KeywordInput` | Occurs when the user types a keyword in response to a selection prompt. |
| `UnknownInput` | Occurs when the user types arbitrary input in response to a selection prompt. |

---

### `PromptSelectionOptionsEventArgs`
> This class provides data for the PromptingForSelection event of the Editor class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Filter` | Gets the filer that is used with this selection. |
| `Options` | Gets the input parameters of the prompt. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetPoints` | Gets the array of points associated with this selection operation. |

---

### `PromptSelectionResult`
> This class represents the result of a prompt for a selection of objects.

**Properties:**

| Property | Description |
|----------|-------------|
| `Status` | Gets the status result of the prompt operation. |
| `Value` | Gets the SelectionSet that the user selected. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |

---

### `PromptSelectionResultEventArgs`
> This class provides data for the PromptedForSelection> event of the Editor class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Result` | Gets the result of the selection. |

---

### `PromptStatus`
> This .NET class wraps the Acad::PromptStatus ObjectARX class.

---

### `PromptStringOptions`
> This class represents optional parameters for a prompt for a string.

**Constructors:**

- `PromptStringOptions(String)` — Constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AllowSpaces` | Gets or sets whether the prompt should allow spaces. |
| `DefaultValue` | Returns the DefaultValue property value. |
| `UseDefaultValue` | Returns the UseDefaultValue property value. |

---

### `PromptStringOptionsEventArgs`
> This class provides data for the PromptingForString event of the Editor class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Options` | Gets the input parameters of the prompt. |

---

### `PromptStringResultEventArgs`
> This class provides data for the PromptedForString event of the Editor class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Result` | Gets the result of the selection. |

---

### `RolloverEventArgs`
> .

**Properties:**

| Property | Description |
|----------|-------------|
| `Highlighted` | Assesses the highlighted paths. |
| `Picked` | Assesses the picked paths. |

---

### `SamplerStatus`
> This enumeration represents the outcome of a sampling prompt.

---

### `SelectedObject`
> This is the base class for a selected object.

**Constructors:**

- `SelectedObject(ObjectId, SelectionMethod, IntPtr)` — Constructor.
- `SelectedObject(ObjectId, SelectionMethod, Int64)` — Obsolete - Use the constructor overload taking IntPtr instead.

**Properties:**

| Property | Description |
|----------|-------------|
| `GraphicsSystemMarker` | Obsolete - Use the GraphicsSystemMarkerPtr property instead Gets a value that describes what part... |
| `GraphicsSystemMarkerPtr` | Returns the GS Marker of the selected sub object. |
| `ObjectId` | Gets the object ID of this selected object. |
| `OptionalDetails` | Gets an object describing the selection details useful for nested objects. |
| `SelectionMethod` | Gets a value that describes how the object was selected. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetSubentities` | Returns the subentities of the selected object in a SelectedSubObject array. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |

---

### `SelectedSubObject`
> This is the base for classes that describe subobjects selected through various techniques.

**Constructors:**

- `SelectedSubObject(FullSubentityPath, SelectionMethod, IntPtr)` — Constructor.
- `SelectedSubObject(FullSubentityPath, SelectionMethod, Int64)` — Obsolete - Use the constructor overload taking IntPtr instead.

**Properties:**

| Property | Description |
|----------|-------------|
| `FullSubentityPath` | Returns the full subentity path of the selected sub object. |
| `GraphicsSystemMarker` | Obsolete - Use the GraphicsSystemMarkerPtr property instead Gets a value that describes what part... |
| `GraphicsSystemMarkerPtr` | Returns the GS Marker of the selected sub object. |
| `OptionalDetails` | Returns the optional details of the selected sub object. |
| `SelectionMethod` | Returns the selection method to select the sub object. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |

---

### `SelectionAddedEventArgs`
> This class provides data for the SelectionAdded event of the Editor class.

**Properties:**

| Property | Description |
|----------|-------------|
| `AddedObjects` | The objects added to the selection set. |
| `Flags` | Gets the flags that provide further details about the selection in progress. |
| `Selection` | Gets the objects currently selected. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(SelectedObject)` | To add entities to the sub SelectionSet and final SelectionSet array. |
| `AddSubEntity(SelectedSubObject)` | Adds the sub entity to the selected subobject. |
| `Highlight(Int32, FullSubentityPath)` | Highlights the selection based on the subSelectionIndex value and the full sub entity path. |
| `Remove(Int32)` | Removes the object from the index value specified. |
| `RemoveSubEntity(Int32, Int32)` | Removes the sub entity based on the specified entityIndex and subEntityIndex. |

---

### `SelectionDetails`
> This class represents additional details about the selection.

**Properties:**

| Property | Description |
|----------|-------------|
| `Transform` | Gets the transformation matrix that is applied to the picked object by its containers. |

**Methods:**

| Method | Description |
|--------|-------------|
| `GetContainers` | Returns an array of object IDs representing the containers of this nested entity. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |

---

### `SelectionFilter`
> This class describes the kind of filtering to be applied to the object during a selection prompt.

**Constructors:**

- `SelectionFilter(TypedValue[])` — Constructor.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetFilter` | Returns an array of TypeValues that contains the filtering instructions. |

---

### `SelectionFlags`
> This .NET class wraps the AcEdSSGet::AcEdSSGetFlags ObjectARX enumeration.

---

### `SelectionMethod`
> This enumeration denotes various AutoCAD object selection methods.

---

### `SelectionMode`
> This .NET class wraps the AcEdSSGetModes ObjectARX enumeration.

---

### `SelectionRemovedEventArgs`
> This class provides data for the SelectionRemoved event of the Editor class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Flags` | Gets the flags that provide further details about the selection in progress. |
| `RemovedObjects` | The objects removed from the selection set. |
| `Selection` | Gets the objects currently selected. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Remove(Int32)` | Removes the object at the specified index from the selection. |
| `RemoveSubentity(Int32, Int32)` | Removes the subentity at subentityIndex, in the entity at the specified index, from this selection. |

---

### `SelectionSet`
> This class is a collection of objects typically selected by the user.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | Gets the number of elements actually contained in the SelectionSet. |
| `IsSynchronized` | Assesses if the selection set is synchronized. |
| `SyncRoot` | Accesses the synchronized root. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CopyTo(SelectedObject[], Int32)` | Copies the SelectionSet or a portion of it to a one-dimensional array. |
| `FromObjectIds(ObjectId[])` | Creates a new selection set using the object IDs in ids. |
| `GetEnumerator` | Returns an enumerator object for this collection. |
| `GetObjectIds` | Gets an array of object IDs representing the selected objects. |
| `SelectionSet(AdsName)` | Constructor. |
| `ToString(IFormatProvider)` | Returns an equivalent string representation of this object, in the culture-specific format define... |
| `ToString` | Returns an equivalent string representation of this object. |

---

### `SelectionTextInputEventArgs`
> This class provides data for UnknownInput and KeywordInput events of a PromptSelectionOptions object.

**Properties:**

| Property | Description |
|----------|-------------|
| `Input` | Gets the input that the user entered in the form of string. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddObjects(ObjectId[])` | Adds objects to the selection set. |
| `SetErrorMessage(String)` | Sets the error message that the selection prompt should display to the user. |

---

### `SubtractedKeywords`
> This enumeration is used to remove object selection keywords from the prompt message displayed using the PromptSelectionOptions class.

---

### `UserInputControls`
> This .NET class wraps the AcEdJig::UserInputControls ObjectARX class.

---

