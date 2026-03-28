# DatabaseServices.Table

> Namespace: `Autodesk.AutoCAD.DatabaseServices`  
> AutoCAD 2026 (net8.0)  
> 224 members

### `Table`
> This .NET class wraps the AcDbTable ObjectARX class.

**Constructors:**

- `Table()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `BreakEnabled` | Returns true if break feature is enabled in the cell. |
| `BreakFlowDirection` | Returns the table break flow direction of the table. |
| `BreakOptions` | Returns the table break option. |
| `Cells` | Returns the cells of the table. |
| `Columns` | Returns a collection of the columns in the table. |
| `Direction` | Returns the unit horizontal direction vector for the table in WCS coordinates. |
| `FlowDirection` | Returns the direction that the table follows from its start to its finish. |
| `HasSubSelection` | Returns true if the table has a subselection set. |
| `Height` | Returns the total height of the table. |
| `HorizontalCellMargin` | Obsolete Returns the horizontal cell margin for the table. |
| `IsHeaderSuppressed` | Obsolete Returns true if the header row of the table is suppressed, or false if it is not. |
| `IsTitleSuppressed` | Obsolete Returns true if the title row of the table is suppressed, or false if it is not. |
| `MinimumTableHeight` | Returns the minimum total height for the table. |
| `MinimumTableWidth` | Returns the minimum total width for the table. |
| `NumColumns` | Obsolete Returns a non-negative integer representing the number of columns in the table. |
| `NumRows` | Obsolete Returns a non-negative integer representing the number of rows in the table. |
| `Rows` | Returns a collection of the rows in the table. |
| `SubSelection` | Returns range of cells in the subselection set. |
| `TableStyle` | Returns the object ID of the TableStyle referenced by the table object. |
| `TableStyleName` | Returns the name of the table style. |
| `VerticalCellMargin` | Obsolete Returns the vertical cell margin for the table. |
| `Width` | Returns the total width for the table. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Alignment(Int32, Int32)` | Obsolete. Returns the alignment of the text or block in the specified cell of the table. |
| `AttachmentPoint(Int32, Int32)` | Obsolete. Returns the attachment point of the specified cell. |
| `BackgroundColor(Int32, Int32)` | Obsolete. Returns the background color of the specified cell in the table. |
| `BlockRotation(Int32, Int32)` | Obsolete. Returns the rotation angle of the block reference at the specified cell in the table. |
| `BlockScale(Int32, Int32)` | Obsolete. Returns the scale factor of the block reference at the specified cell in the table. |
| `BlockTableRecordId(Int32, Int32)` | Obsolete. Returns the object ID of the block table record at the specified cell in the table. |
| `CanDeleteColumns(Int32, Int32)` | Obsolete. Checks whether the column can be deleted from the specified index. |
| `CanDeleteRows(Int32, Int32)` | Obsolete. Checks whether the row can be deleted from the specified index. |
| `CanInsertColumn(Int32)` | Obsolete. Checks whether new columns can be inserted at the specified index. |
| `CanInsertRow(Int32)` | Checks whether new rows can be inserted at the specified index. |
| `CellStyleOverrides(Int32, Int32)` | Obsolete. Returns the cell overrides for the specified cell. |
| `CellType(Int32, Int32)` | Returns the cell type of the cell at the specified location in the table. |
| `ClearSubSelection` | Removes the subselection set of cells from the table. |
| `ClearTableStyleOverrides(Int32)` | Obsolete. Clears the overrides used in a table and its cells. |
| `ColumnWidth(Int32)` | Obsolete. Returns the column width at the specified column index in the table. |
| `ContentColor(Int32, Int32)` | Obsolete. Returns the color of the cell content for the specified cell in the table. |
| `CopyFrom(Table, TableCopyOptions, CellRange, CellRange)` | Copies content and format from source table. |
| `CopyFrom(LinkedTableData, TableCopyOptions, CellRange, CellRange)` | Copies content and format from source table. |
| `CopyFrom(LinkedTableData, TableCopyOptions)` | Copies content and format from source table. |
| `CreateContent(Int32, Int32, Int32)` | Obsolete. This function is called to create additional contents for a cell; one is created by def... |
| `DataType(Int32, Int32)` | Obsolete. Returns the data type and unit type of the first content. |
| `DeleteCellContent(Int32, Int32)` | Obsolete. Deletes the cell content for the specified cell. |
| `DeleteColumns(Int32, Int32)` | Deletes the specified number of columns from the table at the column index col. |
| `DeleteContent(CellRange)` | Obsolete. Deletes all the contents in a range of cells. |
| `DeleteContent(Int32, Int32, Int32)` | Obsolete. Deletes content from a cell from the specified index. |
| `DeleteContent(Int32, Int32)` | Obsolete. Deletes all the contents in a cell. |
| `DeleteRows(Int32, Int32)` | Deletes the specified number of rows from the table at the row index row. |
| `FieldId(Int32, Int32)` | Obsolete. Returns the object ID of the Field in the specified cell. |
| `Fill(CellRange, CellRange, TableFillOptions)` | Fills or clears cells in rows or columns by copying or generating series. |
| `Format(Int32, Int32)` | Obsolete. Returns the cell format based on the zero-based row and column index. |
| `GenerateLayout` | This function will update the table object according to the current table style. |
| `GetBlockAttributeValue(Int32, Int32, Int32, ObjectId)` | Obsolete. Gets the block attribute value if the content at the specified content index is a block... |
| `GetBlockAttributeValue(Int32, Int32, ObjectId)` | Obsolete. Gets the attribute value from the block cell using the specified object ID key. |
| `GetBlockTableRecordId(Int32, Int32, Int32)` | Obsolete. Returns the id of the block table record for the content at the specified content index. |
| `GetBreakHeight(Int32)` | Returns the break height of the specified table when table breaking is enabled. |
| `GetBreakOffset(Int32)` | Returns the table break offset of the table. |
| `GetBreakSpacing` | Returns the table break spacing. |
| `GetCellExtents(Int32, Int32, Boolean, Point3dCollection)` | Obsolete. Gets the cell extents for the specified cell. |
| `GetCellState(Int32, Int32)` | Obsolete. Returns the cell state. |
| `GetCellStyle(Int32, Int32)` | Obsolete. Returns the the cell style of a cell, row, or column. |
| `GetColumnName(Int32)` | Obsolete. Returns the columns name retrieved from the specified index. |
| `GetContentColor(Int32, Int32, Int32)` | Obsolete. Returns the color of the content at the specified content index. |
| `GetContentLayout(Int32, Int32)` | Obsolete. Returns the content layout of the first content. |
| `GetContentTypes(Int32, Int32, Int32)` | Obsolete. Returns the content type of the content at the specified content index. |
| `GetContentTypes(Int32, Int32)` | Obsolete. Returns the content type of the first content. |
| `GetCustomData(Int32, Int32, String)` | Obsolete. Gets the custom data value set in cell, row, or column as key-value pairs. |
| `GetCustomData(Int32, Int32)` | Obsolete. Returns the custom data value set in cell, row, or column. |
| `GetDataFormat(Int32, Int32, Int32)` | Obsolete. Returns the data format of the content at the specified content index. |
| `GetDataFormat(Int32, Int32)` | Obsolete. Returns the data format of the first content. |
| `GetDataLink(CellRange)` | Obsolete. Gets the data links set in the specified range. |
| `GetDataLink` | Gets the data link if the cell is linked to a data source using data link. |
| `GetDataLink(Int32, Int32)` | Obsolete. Returns the id of the data link if the specified cell is linked to a data source using ... |
| `GetDataLinkRange(Int32, Int32)` | Obsolete. Returns the data link range if the specified cell is part of a linked range. |
| `GetDataType(Int32, Int32, Int32)` | Obsolete. Returns the data type and unit type of the content at the specified content index. |
| `GetEnumerator(CellRange, TableEnumeratorOption)` | Obsolete. Returns the enumerator object within the specified range based on the table enumeration... |
| `GetEnumerator` | Obsolete. Returns the enumerator object. |
| `GetFieldId(Int32, Int32, Int32)` | Obsolete. Returns the id of the field at the specified index. |
| `GetFormula(Int32, Int32, Int32)` | Obsolete. Returns the formula if the content at the specified content index has a formula, otherw... |
| `GetGridColor(Int32, Int32, GridLineType)` | Obsolete. Returns the grid color of cell, row, or column. |
| `GetGridDoubleLineSpacing(Int32, Int32, GridLineType)` | Obsolete. Returns the grid double line spacing in a cell, row, or column. |
| `GetGridLineStyle(Int32, Int32, GridLineType)` | Obsolete. Returns the grid line style in a cell, row, or column. |
| `GetGridLinetype(Int32, Int32, GridLineType)` | Obsolete. Returns the grid line type in a cell, row, or column. |
| `GetGridLineWeight(Int32, Int32, GridLineType)` | Returns the grid line weight in a cell, row, or column. |
| `GetGridProperty(Int32, Int32, GridLineType)` | Returns the grid line weight in a cell, row, or column. |
| `GetGridVisibility(Int32, Int32, GridLineType)` | Obsolete. Returns the grid visibility of cell, row, or column. |
| `GetIsAutoScale(Int32, Int32, Int32)` | Obsolete. Returns the status of the mBlockAutoFit flag at the specified cell in the table. |
| `GetMargin(Int32, Int32, CellMargins)` | Obsolete. Returns the margin of cell, row, or column. |
| `GetMergeAllEnabled(Int32, Int32)` | Obsolete. Returns true if the merge-all flag is enabled in a row or column, else false. |
| `GetMergeRange(Int32, Int32)` | Obsolete. Returns merge range. |
| `GetNumberOfContents(Int32, Int32)` | Obsolete. Returns the number of contents in the specified cell. |
| `GetOverrides(Int32, Int32, GridLineType)` | Obsolete. Returns the override in specified grid line type in cell, row, or column. |
| `GetOverrides(Int32, Int32, Int32)` | Obsolete. Returns the override of cell, row, column, or content. |
| `GetRotation(Int32, Int32, Int32)` | Obsolete. Returns the rotation angle of the content at the specified content index. |
| `GetScale(Int32, Int32, Int32)` | Obsolete. Returns the scale of the content at the specified content index. |
| `GetTextHeight(Int32, Int32, Int32)` | Obsolete. Returns the text height of the content at the specified content index. |
| `GetTextString(Int32, Int32, Int32, FormatOption)` | Obsolete. Returns the text for the first content at the specified content index. |
| `GetTextString(Int32, Int32, Int32)` | Obsolete. Returns the text for the first content at the specified content index. |
| `GetTextStyleId(Int32, Int32, Int32)` | Obsolete. Returns the text style of the content at the specified content index. |
| `GetToolTip(Int32, Int32)` | Obsolete. Returns the tooltip string for cell, row, or column. |
| `GetValue(Int32, Int32, Int32, FormatOption)` | Obsolete. Returns the value of the first content based on the specified contentIndex. |
| `GetValue(Int32, Int32, Int32)` | Obsolete. Returns the value of the first content based on the specified contentIndex. |
| `GridColor(Int32, Int32, CellEdgeMasks)` | Obsolete. Returns the grid color of the specified edge of the cell. |
| `GridLineWeight(Int32, Int32, CellEdgeMasks)` | Obsolete. Returns the grid lineweight of the specified edge of the cell. |
| `GridVisibility(Int32, Int32, CellEdgeMasks)` | Obsolete. Returns the grid visibility of the specified edge of the cell. |
| `HasFormula(Int32, Int32, Int32)` | Obsolete. Returns true if the content at the specified index is a formula. |
| `HitTest(Point3d, Vector3d)` | This function performs a hit test for the specified point and viewing direction. |
| `InsertColumns(Int32, Double, Int32)` | Inserts one or more columns at the specified index. |
| `InsertColumnsAndInherit(Int32, Int32, Int32)` | Inserts the specified number of new columns into the table at the column index col. |
| `InsertRows(Int32, Double, Int32)` | Inserts one or more rows at the specified index. |
| `InsertRowsAndInherit(Int32, Int32, Int32)` | Inserts the specified number of new rows into the table at the row index. |
| `IsAutoScale(Int32, Int32)` | Obsolete. Returns the status of the mBlockAutoFit flag at the specified cell in the table. |
| `IsBackgroundColorNone(Int32, Int32)` | Obsolete. Returns true if the background color for the specified cell in the table is set to no c... |
| `IsContentEditable(Int32, Int32)` | Obsolete. This function checks the cell state to determine if a cell content can be modified. |
| `IsEmpty(Int32, Int32)` | Obsolete. Checks whether the content of the specified cell is empty Returns true if the cell is e... |
| `IsFormatEditable(Int32, Int32)` | Obsolete. This function checks the cell state to determine if a cell format can be modified. |
| `IsLinked(Int32, Int32)` | Obsolete. Checks whether a cell is linked to a data source. |
| `IsMergedCell(Int32, Int32, CellRange)` | Obsolete. Returns true if the specified cell is within merged cells. |
| `MergeCells(CellRange)` | This function merges cells within the specified range. |
| `MinimumColumnWidth(Int32)` | Obsolete. Returns the minimum column width at the specified column index in the table. |
| `MinimumRowHeight(Int32)` | Obsolete. Returns the minimum row height for the specified row in the table. |
| `MoveContent(Int32, Int32, Int32, Int32)` | Obsolete. Moves a content in a cell from one position to another position within the cell Note: T... |
| `RecomputeTableBlock(Boolean)` | This function updates the block table record the table object references to match any changes mad... |
| `RemoveAllOverrides(Int32, Int32)` | Obsolete. Removes all the overrides in cell, row, or column. |
| `RemoveDataLink` | Removes all the data links in the table. |
| `RemoveDataLink(Int32, Int32)` | Obsolete. Removes the data link in the specified cell. |
| `ReselectSubRegion(FullSubentityPath[])` | This function provides the subentities of the current subselection cells. |
| `ResetValue(Int32, Int32)` | Obsolete. Resets the value in a particular cell. |
| `RowHeight(Int32)` | Obsolete. Returns the row height of the specified row in the table. |
| `RowType(Int32)` | Obsolete. Returns the row type of the specified row in the table. |
| `Select(Point3d, Vector3d, Vector3d, Boolean, Boolean, FullSubentityPath[])` | Selects a cell in the table using a specified point, viewing direction, and orientation. If Paths... |
| `SelectSubRegion(Point3d, Point3d, Vector3d, Vector3d, SelectType, Boolean, Boolean, FullSubentityPath[])` | Selects a set of cells in the table using a specified window box, viewing direction, and orientat... |
| `SetAlignment(Int32, Int32, CellAlignment)` | Obsolete. Sets the alignment of the text or block in the specified cell of the table. |
| `SetAlignment(CellAlignment, Int32)` | Obsolete. Sets the cell alignment for the specified row types. |
| `SetAutoScale(Int32, Int32, Boolean)` | Obsolete. Sets the auto fit flag, which determines whether to automatically fit the block into th... |
| `SetBackgroundColor(Int32, Int32, Color)` | Obsolete. Sets the background color of the specified cell in the table. |
| `SetBackgroundColor(Color, Int32)` | Obsolete. Sets the background color for the specified row types. |
| `SetBackgroundColorNone(Int32, Int32, Boolean)` | Obsolete. Enables or disables the background color for the specified cell. |
| `SetBackgroundColorNone(Boolean, Int32)` | Obsolete. Enables or disables the background color for the specified row type. |
| `SetBlockAttributeValue(Int32, Int32, Int32, ObjectId, String)` | Obsolete. Sets the block attribute value if the content at the specified content index is a block... |
| `SetBlockAttributeValue(Int32, Int32, ObjectId, String)` | Obsolete. Sets the block attribute value if the content at the specified content index is a block... |
| `SetBlockRotation(Int32, Int32, Double)` | Obsolete. Sets the rotation angle of the block reference at the specified cell in the table. |
| `SetBlockScale(Int32, Int32, Double)` | Obsolete. Sets the scale factor of the block reference at the specified cell in the table. |
| `SetBlockTableRecordId(Int32, Int32, Int32, ObjectId, Boolean)` | Obsolete. Sets the id of the block table record for the content at the specified content index. |
| `SetBlockTableRecordId(Int32, Int32, ObjectId, Boolean)` | Obsolete. Sets the object ID of the block table record at the specified cell in the table. |
| `SetBreakHeight(Int32, Double)` | Sets the break height of the specified table when table breaking is enabled. |
| `SetBreakOffset(Int32, Vector3d)` | Sets the table break offset of the table. |
| `SetBreakSpacing(Double)` | Sets the table break spacing. |
| `SetCellState(Int32, Int32, CellStates)` | Obsolete. Sets the cell state. |
| `SetCellStyle(Int32, Int32, String)` | Obsolete. Sets the the cell style of a cell, row, or column. |
| `SetCellType(Int32, Int32, TableCellType)` | Obsolete. Sets the cell type to be applied to the cell at the specified location in the table. |
| `SetColumnName(Int32, String)` | Obsolete. Sets a column's name; it can be left blank. |
| `SetColumnWidth(Double)` | Sets a uniform column width for all the columns in the table. |
| `SetColumnWidth(Int32, Double)` | Obsolete. Sets the column width at the specified column index in the table. |
| `SetContentColor(Int32, Int32, Int32, Color)` | Obsolete. Sets the color of the content at the specified content index. |
| `SetContentColor(Int32, Int32, Color)` | Obsolete. Sets the color of the cell content for the specified cell in the table. |
| `SetContentColor(Color, Int32)` | Obsolete. Sets the content color for the specified row types. |
| `SetContentLayout(Int32, Int32, CellContentLayout)` | Obsolete. Sets the content layout of the first content. |
| `SetCustomData(Int32, Int32, String, Object)` | Obsolete. Sets the custom data value set in cell, row, or column. |
| `SetCustomData(Int32, Int32, Int32)` | Obsolete. Sets the custom data value set in cell, row, or column. |
| `SetDataFormat(Int32, Int32, Int32, String)` | Obsolete. Sets the data format of the first content. |
| `SetDataFormat(Int32, Int32, String)` | Obsolete. Sets the data format of the first content. |
| `SetDataLink(CellRange, ObjectId, Boolean)` | Obsolete. Sets the specified data link in a cell. |
| `SetDataLink(Int32, Int32, ObjectId, Boolean)` | Obsolete. Sets the specified data link in a cell. |
| `SetDataType(Int32, Int32, Int32, DataTypeParameter)` | Obsolete. Sets the data type of the content at the specified content index. |
| `SetFieldId(Int32, Int32, Int32, ObjectId, CellOption)` | Obsolete. Sets the id of the field at the specified index. |
| `SetFieldId(Int32, Int32, ObjectId)` | Obsolete. Sets the Field object ID for the specified cell. |
| `SetFormat(Int32, Int32, String)` | Obsolete. For internal use. |
| `SetFormat(String, Int32)` | Obsolete. For internal use. |
| `SetFormula(Int32, Int32, Int32, String)` | Obsolete. Sets the formula at the specified content index. |
| `SetGridColor(Int32, Int32, GridLineType, Color)` | Obsolete. Sets the grid color of cell, row, or column. |
| `SetGridColor(Int32, Int32, Int16, Color)` | Obsolete. Sets the grid color of the specified edge of the cell. |
| `SetGridColor(Color, Int32, Int32)` | Obsolete. Sets the grid color for a given grid line type and row type of the table object. |
| `SetGridDoubleLineSpacing(Int32, Int32, GridLineType, Double)` | Obsolete. Sets the grid double line spacing in a cell, row, or column. |
| `SetGridLineStyle(Int32, Int32, GridLineType, GridLineStyle)` | Obsolete. Sets the grid line style in a cell, row, or column. |
| `SetGridLinetype(Int32, Int32, GridLineType, ObjectId)` | Obsolete. Sets the grid line type in a cell, row, or column. |
| `SetGridLineWeight(Int32, Int32, GridLineType, LineWeight)` | Obsolete. Sets the grid line weight in a cell, row, or column. |
| `SetGridLineWeight(Int32, Int32, Int16, LineWeight)` | Obsolete. Sets the grid lineweight of the specified edge of the cell. |
| `SetGridLineWeight(LineWeight, Int32, Int32)` | Obsolete. Sets the lineweight for a given grid line type and row type of the table object. |
| `SetGridProperty(CellRange, GridLineType, GridPropertyParameter)` | Sets the grid line properties of cells, rows, or columns in a range of cells. |
| `SetGridProperty(Int32, Int32, GridLineType, GridPropertyParameter)` | Sets the grid line weight in a cell, row, or column. |
| `SetGridVisibility(Int32, Int32, GridLineType, Visibility)` | Obsolete. Sets the grid visibility of cell, row, or column. |
| `SetGridVisibility(Int32, Int32, Int16, Boolean)` | Obsolete. Sets the grid visibility of the specified edge of the cell. |
| `SetGridVisibility(Boolean, Int32, Int32)` | Obsolete. Sets the grid visibility for a given grid line type and row type of the table object. |
| `SetIsAutoScale(Int32, Int32, Int32, Boolean)` | Obsolete. Sets the status of the autoFit flag at the specified cell in the table. |
| `SetMargin(Int32, Int32, CellMargins, Double)` | Obsolete. Sets the margin of cell, row, or column. |
| `SetMergeAllEnabled(Int32, Int32, Boolean)` | Obsolete. Enables the merge-all flag in a row or column. |
| `SetOverrides(Int32, Int32, GridLineType, CellProperties)` | Obsolete. Sets the override in cell, row, or column. |
| `SetOverrides(Int32, Int32, Int32, CellProperties)` | Obsolete. Sets the override in cell, row, column, or content. |
| `SetRotation(Int32, Int32, Int32, Double)` | Obsolete. Sets the rotation angle of the content at the specified content index. |
| `SetRowHeight(Double)` | Sets a uniform row height for all the rows in the table. |
| `SetRowHeight(Int32, Double)` | Obsolete. Sets the row height for the specified row index in the table. |
| `SetScale(Int32, Int32, Int32, Double)` | Obsolete. Sets the scale of the content at the specified content index. |
| `SetSize(Int32, Int32)` | Resizes the table. |
| `SetTextHeight(Int32, Int32, Int32, Double)` | Obsolete. Sets the text height of the content at the specified content index. |
| `SetTextHeight(Int32, Int32, Double)` | Obsolete. Sets the text height for the specified table cell. |
| `SetTextHeight(Double, Int32)` | Obsolete. Sets the text height for the specified row types. |
| `SetTextRotation(Int32, Int32, RotationAngle)` | Obsolete. Sets the rotation angle of the text in the specified cell. |
| `SetTextString(Int32, Int32, Int32, String)` | Obsolete. Sets the text for the first content at the specified content index. |
| `SetTextString(Int32, Int32, String)` | Obsolete. Sets the text as the value in the specified cell. |
| `SetTextStyle(Int32, Int32, ObjectId)` | Obsolete. Sets the table object to use the TextStyleTableRecord specified by id for the specified... |
| `SetTextStyle(ObjectId, Int32)` | Obsolete. Sets the table object to use the TextStyleTableRecord specified by id for the specified... |
| `SetTextStyleId(Int32, Int32, Int32, ObjectId)` | Obsolete. Sets the text style of the content at the specified content index. |
| `SetToolTip(Int32, Int32, String)` | Obsolete. Sets the tooltip string for cell, row, or column. |
| `SetValue(Int32, Int32, Int32, String, ParseOption)` | Obsolete. Sets the value of the first content. |
| `SetValue(Int32, Int32, Int32, Object, ParseOption)` | Obsolete. Sets the value of the first content. |
| `SetValue(Int32, Int32, Int32, Object)` | Obsolete. Sets the value of the first content. |
| `SetValue(Int32, Int32, String, ParseOption)` | Obsolete. Parses the specified text, converts it to a value of appropriate data type and sets it ... |
| `SetValue(Int32, Int32, Object)` | Obsolete. Sets the value of the first content of a cell. |
| `SuppressRegenerateTable(Boolean)` | This method allows the user to temporarily disable the regeneration of the table object during ch... |
| `TableStyleOverrides` | Obsolete. Returns the table style overrides. |
| `TextHeight(Int32, Int32)` | Obsolete. Returns the text height of the specified table cell. |
| `TextRotation(Int32, Int32)` | Obsolete. Returns the rotation angle of the text in the specified cell. |
| `TextString(Int32, Int32, FormatOption)` | Obsolete. Returns the formatted text string of the content. |
| `TextString(Int32, Int32)` | Obsolete. Returns a copy of the null-terminated text string in the specified cell. |
| `TextStringConst(Int32, Int32)` | Obsolete. Returns a copy of the null-terminated text string in the specified cell. |
| `TextStyle(Int32, Int32)` | Obsolete. Returns the object ID of the text style of the specified cell. |
| `UnitType(Int32, Int32)` | Obsolete. Returns the object ID of the unit type of the specified cell. |
| `UnmergeCells(CellRange)` | This function unmerges a cells within a specified range. |
| `UpdateDataLink(UpdateDirection, UpdateOption)` | Updates all the data links in the table. |
| `UpdateDataLink(Int32, Int32, UpdateDirection, UpdateOption)` | Updates the data link at the specified cell. |
| `Value(Int32, Int32)` | Obsolete. Returns the content type of the content. |

---

