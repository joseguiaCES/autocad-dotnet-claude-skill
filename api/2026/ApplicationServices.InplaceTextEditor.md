# ApplicationServices.InplaceTextEditor

> Namespace: `Autodesk.AutoCAD.ApplicationServices`  
> AutoCAD 2026 (net8.0)  
> 57 members

### `InplaceTextEditor`
> This .NET class wraps the ObjectARX AcEdInplaceTextEditor class.

**Properties:**

| Property | Description |
|----------|-------------|
| `alginment` | This wraps AcEdInplaceTextEditor::getAlignmentFromAttachment(). |
| `Annotative` | This wraps the ObjectARX AcEdInplaceTextEditor::annotative() and AcEdInplaceTextEditor::setAnnota... |
| `CanCopy` | This wraps AcEdInplaceTextEditor::canCopy(). |
| `CanCut` | This wraps AcEdInplaceTextEditor::canCut(). |
| `CanExitEditor` | This wraps the ObjectARX AcEdInplaceTextEditor::canExitInplaceEditor() and AcEdInplaceTextEditor:... |
| `CanPaste` | This wraps AcEdInplaceTextEditor::canPaste(). |
| `CanRedo` | This wraps AcEdInplaceTextEditor::canRedo(). |
| `CanUndo` | This wraps AcEdInplaceTextEditor::canUndo(). |
| `Current` | This wraps AcEdInplaceTextEditor::current(). |
| `ForcedOpaqueBackground` | This wraps the ObjectARX AcEdInplaceTextEditor::forcedOpaqueBackground() method. |
| `LayerColor` | This wraps AcEdInplaceTextEditor::layerColor(). |
| `MultiAttribute` | This wraps AcEdInplaceTextEditor::isMultiAttribute(). |
| `OpaqueBackground` | This wraps the ObjectARX AcEdInplaceTextEditor::opaqueBackground() and AcEdInplaceTextEditor::set... |
| `ParagraphSupported` | This wraps AcEdInplaceTextEditor::isParagraphSupported(). |
| `RulerHidden` | This wraps the ObjectARX AcEdInplaceTextEditor::rulerHidden() and AcEdInplaceTextEditor::setRuler... |
| `RulerSupported` | This wraps AcEdInplaceTextEditor::rulerSupported(). |
| `SimpleMText` | This wraps AcEdInplaceTextEditor::isSimpleMtext(). |
| `SpellerEnabled` | This wraps the ObjectARX AcEdInplaceTextEditor::spellerEnabled() and AcEdInplaceTextEditor::toggl... |
| `TableCell` | This wraps AcEdInplaceTextEditor::isTableCell(). |
| `Text` | This wraps AcEdInplaceTextEditor::isText(). |
| `ToolbarHidden` | This wraps the ObjectARX AcEdInplaceTextEditor::toolbarHidden() and AcEdInplaceTextEditor::setToo... |
| `ToolbarOptionHidden` | This wraps the ObjectARX AcEdInplaceTextEditor::toolbarOptionHidden() and AcEdInplaceTextEditor::... |
| `UndoRecordingDisabled` | This wraps the ObjectARX AcEdInplaceTextEditor::undoRecordingDisabled() and AcEdInplaceTextEditor... |
| `Wysiwyg` | This wraps the ObjectARX AcEdInplaceTextEditor::wysiwyg() and AcEdInplaceTextEditor::enableWysiwy... |

**Methods:**

| Method | Description |
|--------|-------------|
| `AttachmentMenus(Point, Window)` | This .NET method wraps the ObjectARX AcEdInplaceTextEditor::attachmentMenusInput method. |
| `ColumnMenus(Point, Window)` | This .NET method wraps the ObjectARX AcEdInplaceTextEditor::columnMenusInput method. |
| `ColumnsDialog(Int32)` | This .NET method wraps the ObjectARX AcEdInplaceTextEditor::invokeColumnsDialog method. |
| `ContextMenus(Point, Window)` | This .NET method wraps the ObjectARX AcEdInplaceTextEditor::contextMenusInput method. |
| `Copy` | This wraps AcEdInplaceTextEditor::copy(). |
| `Cut` | This wraps AcEdInplaceTextEditor::cut(). |
| `DrawHightlight` | This wraps AcEdInplaceTextEditor::drawHighlight(). |
| `FieldDialog(Field)` | This wraps AcEdInplaceTextEditor::invokeFieldDialog(). |
| `FindAndReplaceDialog` | This wraps AcEdInplaceTextEditor::invokeFindReplaceDialog(). |
| `FindMatchItem(Int32, String)` | This wraps AcEdInplaceTextEditor::findMatchItem(). |
| `HelpDialog` | This wraps AcEdInplaceTextEditor::invokeHelpDialog(). |
| `HightlightColorDialog` | This wraps AcEdInplaceTextEditor::invokeHightlightColorDialog(). |
| `ImportTextDialog` | This wraps AcEdInplaceTextEditor::invokeImportTextDialog(). |
| `InsertFile(String)` | This wraps AcEdInplaceTextEditor::insertFile(). |
| `Invoke(MText, InplaceTextEditorSettings)` | This wraps AcEdInplaceTextEditor::invoke(AcDbMText* pMtext, const AcEdInplaceTextEditorSettings* ... |
| `LineSpaceMenus(Point, Window)` | This wraps AcEdInplaceTextEditor::lineSpaceMenusInput(). |
| `NewFeatureWorkShop` | This wraps AcEdInplaceTextEditor::invokeNewFeatureWorkshop(). |
| `NumberingMenus(Point, Window)` | This wraps AcEdInplaceTextEditor::numberingMenusInput(). |
| `OtherSymbol` | This wraps AcEdInplaceTextEditor::otherSymbol(). |
| `ParagraphDialog` | This wraps AcEdInplaceTextEditor::invokeParagraphDialog(). |
| `Paste` | This wraps AcEdInplaceTextEditor::paste(). |
| `PasteWithoutFormats` | This wraps AcEdInplaceTextEditor::pasteWithoutFormats(). |
| `Redo` | This wraps AcEdInplaceTextEditor::redo(). |
| `RemoveHightlight` | This wraps AcEdInplaceTextEditor::removeHightlight(). |
| `ReplaceAllMatches(Int32, String, String)` | This wraps AcEdInplaceTextEditor::replaceAllMatchItems(). |
| `ReplaceCurrentMatch(Int32, String, String)` | This wraps AcEdInplaceTextEditor::replaceCurrentMatchItem(). |
| `SetStaticColumnsWithCount(Int32)` | This is SetStaticColumnsWithCount, a member of class InplaceTextEditor. |
| `SpellDictionaryDialog` | This wraps AcEdInplaceTextEditor::invokeSpellerDictionaryDialog(). |
| `SpellSettingDialog` | This wraps AcEdInplaceTextEditor::invokeSpellSettingDialog(). |
| `StackPropertyDialog` | This wraps AcEdInplaceTextEditor::invokeStackPropertyDialog(). |
| `SymbolMenus(Point, Window)` | This wraps AcEdInplaceTextEditor::symbolMenusInput(). |
| `Undo` | This wraps AcEdInplaceTextEditor::undo(). |
| `WipeoutDialog` | This wraps AcEdInplaceTextEditor::invokeWipeoutDialog(). |

---

