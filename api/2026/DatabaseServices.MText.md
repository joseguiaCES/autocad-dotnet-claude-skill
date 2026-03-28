# DatabaseServices.MText

> Namespace: `Autodesk.AutoCAD.DatabaseServices`  
> AutoCAD 2026 (net8.0)  
> 66 members

### `MText`
> This .NET class wraps the AcDbMText ObjectARX class.

**Constructors:**

- `MText()` — The constructor creates a default, empty object.

**Properties:**

| Property | Description |
|----------|-------------|
| `ActualHeight` | Accesses the overall height of the bounding rectangle that surrounds the formatted text. |
| `ActualWidth` | Accesses the overall width of the bounding rectangle that surrounds the formatted text. |
| `AlignChange` | Accesses the string "A". |
| `Ascent` | Accesses the height of the maximum ascender for the first line of the text. |
| `Attachment` | Accesses a value describing the attachment point for the MText object. |
| `BackgroundFill` | Assesses whether background fill is on. |
| `BackgroundFillColor` | Accesses the current background fill color. |
| `BackgroundScaleFactor` | Accesses the background scale factor. |
| `BackgroundTransparency` | Accesses the background fill transparency. |
| `BlockBegin` | Accesses the string "{". |
| `BlockEnd` | Accesses the string "}". |
| `ColorChange` | Accesses the string "C". |
| `ColumnAutoHeight` | Accesses the auto height setting, which specifies whether dynamic columns use the MText height or... |
| `ColumnCount` | Accesses the number of columns. |
| `ColumnFlowReversed` | Accesses the flow reversed setting, which determines how columns are added. |
| `ColumnGutterWidth` | Accesses the column gutter width. |
| `ColumnType` | Accesses the column type. |
| `ColumnWidth` | Accesses the width of each column. |
| `Contents` | Accesses the character contents of the MText object. |
| `ContentsRTF` | Returns an RTF encoded string that is a translated version of the contents of the AcDbMText object. |
| `Descent` | Accesses the height of the maximum descender for the last line of the text. |
| `Direction` | Accesses a Vector3d (in WCS) representing the X axis ("horizontal") for the text. |
| `FlowDirection` | Accesses the direction that the text string follows from its start to its finish. |
| `FontChange` | Accesses the string "F". |
| `Height` | Accesses the height value of the font. |
| `HeightChange` | Accesses the string "H". |
| `LineBreak` | Accesses the string "p". |
| `LineSpaceDistance` | Accesses the spacing between lines of text. |
| `LineSpacingFactor` | Accesses the line spacing factor (a value between 0.25 and 4.00). |
| `LineSpacingStyle` | Accesses the line spacing style, either AtLeast (the line spacing is a minimum value) or Exactly ... |
| `Location` | Accesses the insertion point of the MText object. |
| `NonBreakSpace` | Accesses the string "~". |
| `Normal` | Accesses the unit normal vector of the MText object. |
| `ObliqueChange` | Accesses the string "Q". |
| `OverlineOff` | Accesses the string "o". |
| `OverlineOn` | Accesses the string "O". |
| `ParagraphBreak` | Accesses the string "P". |
| `Rotation` | Accesses the angle between the X axis of the OCS for the normal vector of the current AutoCAD edi... |
| `ShowBorders` | Gets the flag controlling mtext border's visibility. |
| `StackStart` | Accesses the string "S". |
| `StrikethroughOff` | Gets the mtext strike-through turning off string. |
| `StrikethroughOn` | Gets the mtext strike-through turning on string. |
| `Text` | Accesses the MText contents with formatting removed. |
| `TextHeight` | Accesses the nominal text height of the MText object. |
| `TextStyleId` | Accesses the objectId of the textStyle currently referenced by the MText object. |
| `TextStyleName` | Accesses the name of the current text style. |
| `TrackChange` | Accesses the string "T". |
| `UnderlineOff` | Accesses the string "l". |
| `UnderlineOn` | Accesses the string "L". |
| `UseBackgroundColor` | Accesses if background color is in use for this object. |
| `Width` | Accesses the maximum width setting used by the MText object for word wrap formatting. |
| `WidthChange` | Accesses the string "W", which indicates a width change. |

**Methods:**

| Method | Description |
|--------|-------------|
| `ConvertFieldToText` | If the contents of MText contains fields, this function converts them to text and removes the fie... |
| `CorrectSpelling` | Intended to be used internally, and requires that additional speller initialization be performed ... |
| `ExplodeFragments(MTextFragmentCallback)` | This .NET method wraps the AcDbMText.explodeFragments() ObjectARX function by calling the Explode... |
| `ExplodeFragments(MTextFragmentCallback, Object)` | This .NET method wraps the AcDbMText.explodeFragments() ObjectARX function by calling the Explode... |
| `ExplodeFragments(MTextFragmentCallback, Object, WorldDraw)` | This function runs through the MText object's text string breaking it up into fragments, calling ... |
| `GetBoundingPoints` | Appends 4 points to the collection as follows: [0] == top left corner of text area [1] == top rig... |
| `GetColumnHeight(Int32)` | Gets the height of the specified column. |
| `getMTextWithFieldCodes` | This is getMTextWithFieldCodes, a member of class MText. |
| `SetAttachmentMovingLocation(AttachmentPoint)` | This member function changes the attachment of the MTEXT object, just as Attachment does, however... |
| `SetColumnHeight(Int32, Double)` | Sets the height of the specified column. |
| `SetContentsRtf(String)` | This method sets the contents of the MText object from the RTF-encoded text string pointed to by ... |
| `SetDynamicColumns(Double, Double, Boolean)` | Sets column type to DynamicColumns with specified width, gutter, and auto height setting. |
| `SetStaticColumns(Double, Double, Int32)` | Sets column type to StaticColumns with specified width, gutter, and number of columns. |

---

