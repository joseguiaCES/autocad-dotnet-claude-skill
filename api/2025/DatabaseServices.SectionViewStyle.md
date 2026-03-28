# DatabaseServices.SectionViewStyle

> Namespace: `Autodesk.AutoCAD.DatabaseServices`  
> AutoCAD 2025 (net8.0)  
> 52 members

### `SectionViewStyle`
> .

**Constructors:**

- `SectionViewStyle()` — This is SectionViewStyle, a member of class SectionViewStyle.

**Properties:**

| Property | Description |
|----------|-------------|
| `ArrowEndSymbolId` | The objectId of the block table record used to represent the arrow end symbol. |
| `ArrowPosition` | The section view symbol arrow direction setting which can be towards the cutting plane or away fr... |
| `ArrowStartSymbolId` | The objectId of the block table record used to represent the arrow start symbol. |
| `ArrowSymbolColor` | The color for the section symbol arrow. |
| `ArrowSymbolExtensionLength` | The length for the section symbol arrow extension line. |
| `ArrowSymbolSize` | The size for the section symbol arrow. |
| `BendLineColor` | The color for the section bend line. |
| `BendLineLength` | The length for the section symbol bend lines. |
| `BendLineTypeId` | The ObjectId of the linetype for the section symbol bend lines. |
| `BendLineWeight` | The line weight for the section symbol bend lines. |
| `Description` | The description of the section view style. |
| `EndLineLength` | The length for the section symbol end lines. |
| `EndLineOvershoot` | The length of the end line overshoot. |
| `HatchAngles` | The list of angles to be used by the hatching within a section view. |
| `HatchBackgroundColor` | The color for the hatching background to be used by the section view. |
| `HatchColor` | The color for the hatching to be used by the section view. |
| `HatchPattern` | The name of the hatch pattern to be used by the section view hatching. |
| `HatchScale` | The scale for the hatching to be used by the section view. |
| `HatchTransparency` | The transparency for the hatching to be used by the section view. |
| `IdentifierColor` | The color to be used for the identifier of section view symbols. |
| `IdentifierExcludeCharacters` | The characters excluded from use by section symbol identifiers. |
| `IdentifierHeight` | The text height to be used by the identifier of section view symbols. |
| `IdentifierOffset` | The distance the section view symbol identifiers are offset from the section view symbol arrowheads. |
| `IdentifierPosition` | The identifier offset type. |
| `IdentifierStyleId` | The id of the text style table record to be associated to section symbol identifiers. |
| `IsContinuousLabeling` | Indicates whether the section view symbol should be created with continuous labeling at every bend. |
| `IsModifiedForRecompute` | Indicates whether the section view style has been modified and associated section views and secti... |
| `Name` | The name of the section view style. |
| `PlaneLineColor` | The color for the section symbol plane line. |
| `PlaneLineTypeId` | The ObjectId of the linetype for the section symbol plane line. |
| `PlaneLineWeight` | The line weight for the section symbol plane line. |
| `ShowAllBendIndentifiers` | Indicates whether the section symbol should display the all the bend identifiers. |
| `ShowAllPlaneLines` | Indicates whether the section symbol should display all the plane lines. |
| `ShowArrowheads` | Indicates whether the section symbol should display the arrowheads. |
| `ShowEndAndBendLines` | Indicates whether the section symbol should display the end and bend lines. |
| `ShowHatching` | Indicates whether the section view should display hatching. |
| `ShowViewLabel` | Indicates whether the section view should display the view label text. |
| `ViewLabelAlignment` | The type of alignment for the section view label text. |
| `ViewLabelAttachment` | The type of attachment for the section view label text. |
| `ViewLabelOffset` | The offset distance for the section view label text. |
| `ViewLabelPattern` | The pattern for the section view label text. |
| `ViewLabelTextColor` | The color for section view label text. |
| `ViewLabelTextHeight` | The height for the section view label text. |
| `ViewLabelTextStyleId` | The id of the text style table record to be associated to the section view label text. |

**Methods:**

| Method | Description |
|--------|-------------|
| `DefaultViewName(Int32)` | Returns the default section name based on the given index. |
| `GetViewLabelPattern(Field)` | This method gets the pattern for view label. |
| `PostViewStyleToDb(Database, String)` | Add this view style object to the given database using the given name. |
| `SetDatabaseDefaults(Database)` | Sets this object's properties to the default values of given database. |
| `SetViewLabelPattern(String, Field)` | Sets the pattern for view label. |
| `ValidateIdentifierExcludeCharacters(String)` | Checks whether the identifier exclude character string is correctly formatted and contains valid ... |
| `ValidateViewName(String)` | Validates the given name as a section name. |

---

