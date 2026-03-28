# EditorInput.Editor

> Namespace: `Autodesk.AutoCAD.EditorInput`  
> AutoCAD 2025 (net8.0)  
> 114 members

### `Editor`
> This .NET class wraps the AcEditor ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `ActiveViewportId` | Accesses the active viewport ID. |
| `CurrentUserCoordinateSystem` | Returns the current user coordinate system points. |
| `CurrentViewportObjectId` | Returns the object id of current viewport. |
| `Document` | The document that this editor belongs to. |
| `IsDragging` | Assesses if the screen is dragging. |
| `IsQuiescent` | Returns the isQuiescent property value. |
| `IsQuiescentForTransparentCommand` | Assesses if the editor is ready for transparent commands. |
| `MouseHasMoved` | This property provides a way for input point monitors and filters to check for mouse movement and... |
| `UseCommandLineInterface` | Returns UseCommandLineInterface property value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ApplyCurDwgLayerTableChanges` | Updates the cached layer data for the current document in the editor. |
| `DoPrompt(PromptOptions)` | Carries out a prompt with the specified options. |
| `Drag(PromptDragOptions)` | Prompts the user to modify a selection set by graphically dragging its entities. |
| `Drag(SelectionSet, String, DragCallback)` | Prompts the user to modify a selection set by graphically dragging its entities. |
| `Drag(Jig)` | Starts a Jig operation. |
| `DrawVector(Point3d, Point3d, Int32, Boolean)` | Draws a vector from a specified beginning and ending points. Its color and highlight values may a... |
| `DrawVectors(ResultBuffer, Matrix3d)` | Draws a set of vectors that are transformed by the given matrix. |
| `GetAngle(PromptAngleOptions)` | Gets user input for an angle, taking into account the current value of the ANGBASE system variable. |
| `GetAngle(String)` | Gets user input for an angle, taking into account the current value of the ANGBASE system variable. |
| `GetCommandVersion` | This function is used to query the requested version of the command in progress in the current do... |
| `GetCorner(PromptCornerOptions)` | Gets user input for the corner of a rectangle. |
| `GetCorner(String, Point3d)` | Returns a PromptPointResult object representing the result of the prompt operation. |
| `GetCurrentView` | Gets the current view from ViewTableRecord. |
| `GetDistance(PromptDistanceOptions)` | Gets user input for a linear distance. |
| `GetDistance(String)` | Returns a PromptDoubleResult object representing the result of the prompt operation. |
| `GetDouble(PromptDoubleOptions)` | Gets user input for a real value. |
| `GetDouble(String)` | Returns a PromptDoubleResult object representing the result of the prompt operation. |
| `GetEntity(PromptEntityOptions)` | Prompts the user to select an entity by specifying a point. |
| `GetEntity(String)` | Prompts the user to select an entity by specifying a point. |
| `GetFileNameForOpen(PromptOpenFileOptions)` | This method emulates the subtleties of AutoCAD file prompting. |
| `GetFileNameForOpen(String)` | This method emulates the subtleties of AutoCAD file prompting. |
| `GetFileNameForSave(PromptSaveFileOptions)` | This method emulates the subtleties of AutoCAD file prompting. |
| `GetFileNameForSave(String)` | This method emulates the subtleties of AutoCAD file prompting. |
| `GetInteger(PromptIntegerOptions)` | Gets user input for an integer. |
| `GetInteger(String)` | Gets user input for an integer. |
| `GetKeywords(PromptKeywordOptions)` | Gets user input for a keyword. |
| `GetNestedEntity(PromptNestedEntityOptions)` | Gets the name of an entity selected by the user and the point used to select the entity. |
| `GetNestedEntity(String)` | Gets the name of an entity selected by the user and the point used to select the entity. |
| `GetPoint(PromptPointOptions)` | Gets user input for a point. |
| `GetPoint(String)` | Gets user input for a point. |
| `GetSelection(PromptSelectionOptions, SelectionFilter)` | This method gets a selection set using the supplied prompt selection options and the supplied fil... |
| `GetSelection(PromptSelectionOptions)` | This method gets a selection set using the supplied prompt selection options and no filter. |
| `GetSelection(SelectionFilter)` | Returns the selection set obtained using the filter. |
| `GetSelection` | Returns the selection set obtained. |
| `GetString(PromptStringOptions)` | Gets user input for a string. |
| `GetString(String)` | Returns the PromptResult object representing the result of the prompt operation. |
| `InitCommandVersion(Int32)` | This function sets a variable in the current document establishing the version requested for the ... |
| `PointToScreen(Point3d, Int32)` | Returns the 3D point pt on the screen with the viewport number. |
| `PostCommandPrompt` | This function causes AutoCAD to repost the last command prompt message. |
| `Regen` | Regenerates the drawing. |
| `SelectAll(SelectionFilter)` | Returns the selection set obtained using the filter. |
| `SelectAll` | Returns the selection set obtained. |
| `SelectCrossingPolygon(Point3dCollection, SelectionFilter)` | Returns the selection set obtained using the filter. |
| `SelectCrossingPolygon(Point3dCollection)` | Returns the selection set obtained. |
| `SelectCrossingWindow(Point3d, Point3d, SelectionFilter, Boolean)` | This is SelectCrossingWindow, a member of class Editor. |
| `SelectCrossingWindow(Point3d, Point3d, SelectionFilter)` | Returns the selection set obtained using the filter. |
| `SelectCrossingWindow(Point3d, Point3d)` | Returns the selection set obtained. |
| `SelectFence(Point3dCollection, SelectionFilter)` | Returns the selection set obtained using the filter. |
| `SelectFence(Point3dCollection)` | Returns the selection set obtained. |
| `SelectImplied` | Selects the firstpick set. |
| `SelectLast` | Selects last result from the prompt. |
| `SelectPrevious` | Selects previous result from the prompt. |
| `SelectWindow(Point3d, Point3d, SelectionFilter)` | Returns the selection set obtained using the filter. |
| `SelectWindow(Point3d, Point3d)` | Returns the selection set obtained. |
| `SelectWindowPolygon(Point3dCollection, SelectionFilter)` | Returns the selection set obtained using the filter. |
| `SelectWindowPolygon(Point3dCollection)` | Returns the selection set obtained. |
| `SetCurrentView(ViewTableRecord)` | Sets the current view of ViewTableRecord. |
| `SetImpliedSelection(SelectionSet)` | This is SetImpliedSelection, a member of class Editor. |
| `SetImpliedSelection(ObjectId[])` | This is SetImpliedSelection, a member of class Editor. |
| `Snap(String, Point3d)` | Changes the snap mode for the point at input. |
| `StartUserInteraction(IntPtr)` | Returns a new EditorUserInteraction object. |
| `SwitchToModelSpace` | Switches the current view to model space. |
| `SwitchToPaperSpace` | Switches the current view to paper space. |
| `TraceBoundary(Point3d, Boolean)` | Returns the resulting boundary set in a DBObjectCollection. |
| `TurnForcedPickOff` | This function decrements the forced pick counter, and if the counter hits 0, disables forced pick... |
| `TurnForcedPickOn` | This function will cause the AutoCAD input event mechanism to do a pick under the prevailing pick... |
| `TurnSubentityWindowSelectionOff` | Using this function decrements a reference counter which, when zero, turns off subentity window s... |
| `TurnSubentityWindowSelectionOn` | Using this function increments a reference counter which, when non-zero, causes any form of a win... |
| `UpdateScreen` | Refreshes the screen. |
| `UpdateTiledViewportsFromDatabase` | Updates the tiled viewports from the database. |
| `UpdateTiledViewportsInDatabase` | Updates the tiled viewports in the database. |
| `ViewportIdFromNumber(Int32)` | Returns the object ID of the viewport from its number. |
| `WriteMessage(String)` | Displays a message on the AutoCAD text screen. |

**Events:**

| Event | Description |
|-------|-------------|
| `Dragging` | Occurs when a dragging operation is performed in a drawing. |
| `DraggingEnded` | Occurs when the user ends the dragging operation. |
| `EnteringQuiescentState` | Occurs when the user enters a quiescent state. |
| `LeavingQuiescentState` | This event provides notification for the end of an AutoCAD quiescent state. |
| `PointFilter` | Occurs when the mouse is moved within the AutoCAD editor window. |
| `PointMonitor` | Occurs when the mouse is moved within the AutoCAD editor window. |
| `PromptedForAngle` | This function provides notification for the end of an AutoCAD angle acquisition operation. |
| `PromptedForCorner` | This function provides notification for the end of an AutoCAD corner acquisition operation. |
| `PromptedForDistance` | This function provides notification for the end of an AutoCAD distance acquisition operation. |
| `PromptedForEntity` | This function provides notification for the end of an AutoCAD entity selection operation. |
| `PromptedForInteger` | This function provides notification for the end of an AutoCAD integer acquisition operation. |
| `PromptedForKeyword` | This function provides notification for the end of an AutoCAD key word acquisition operation. |
| `PromptedForNestedEntity` | This function provides notification for the end of an AutoCAD nentsel acquisition operation. |
| `PromptedForPoint` | This function provides notification for the end of an AutoCAD point acquisition operation. |
| `PromptedForSelection` | This function provides notification for the end of an AutoCAD selection set acquisition operation. |
| `PromptedForString` | This function provides notification for the end of an AutoCAD string acquisition operation. |
| `PromptForEntityEnding` | This function provides notification for the end of an AutoCAD entity selection operation. |
| `PromptForSelectionEnding` | This function provides notification for the end of an AutoCAD selection set acquisition operation. |
| `PromptingForAngle` | This function provides notification for the start of an AutoCAD angle acquisition operation. |
| `PromptingForCorner` | This function provides notification for the start of an AutoCAD corner acquisition operation. |
| `PromptingForDistance` | This function provides notification for the start of an AutoCAD distance acquisition operation. |
| `PromptingForDouble` | This function provides notification for the start of an AutoCAD floating point acquisition operat... |
| `PromptingForEntity` | This function provides notification for the start of an AutoCAD entity selection operation. |
| `PromptingForInteger` | This function provides notification for the start of an AutoCAD integer acquisition operation. |
| `PromptingForKeyword` | This function provides notification for the start of an AutoCAD keyword acquisition. |
| `PromptingForNestedEntity` | This function provides notification for the start of an AutoCAD nentsel acquisition operation. |
| `PromptingForPoint` | This function provides notification for the start of an AutoCAD point acquisition operation. |
| `PromptingForSelection` | This function provides notification for the start of an AutoCAD selection set acquisition operation. |
| `PromptingForString` | This function provides notification for the start of an AutoCAD string acquisition operation. |
| `Rollover` | This function provides notification for rollovers. |
| `SelectionAdded` | This callback provides notification of a subselection. |
| `SelectionRemoved` | This callback provides notification of the removal of some entities from the selection set. |

---

