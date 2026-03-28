# DatabaseServices.Database

> Namespace: `Autodesk.AutoCAD.DatabaseServices`  
> AutoCAD 2026 (net8.0)  
> 449 members

### `Database`
> This .NET class wraps the AcDbDatabase ObjectARX class.

**Constructors:**

- `Database(Boolean, Boolean)` — Constructor with additional options.
- `Database()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AcadDatabase` | Returns the current database. |
| `AllowExtendedNames` | Set to true if extended names are permitted. |
| `Angbase` | Accesses the current ANGBASE value for the database. |
| `Angdir` | Accesses the current ANGDIR value for the database. |
| `AnnoAllVisible` | Accesses the current ANNOALLVISIBLE value for the database See the System Variables section of th... |
| `AnnotativeDwg` | Controls whether the drawing is treated as an annotative block when it is inserted into other dra... |
| `ApproxNumObjects` | Returns a value that is at least as large as the number of objects in the database. |
| `Attmode` | Accesses the current ATTMODE value for the database. |
| `Aunits` | Accesses the current AUNITS value for the database. |
| `Auprec` | Accesses the current AUPREC value for the database. |
| `BlockTableId` | Returns the object ID of the database's BlockTable. |
| `ByBlockLinetype` | Returns the object ID of the BYBLOCK LinetypeTableRecord for the database. |
| `ByLayerLinetype` | Returns the object ID of the BYLAYER LinetypeTableRecord for the database. |
| `CameraDisplay` | Accesses the value of the CAMERADISPLAY sysvar to display or hide cameras. |
| `CameraHeight` | Accesses the value of CAMERAHEIGHT system variable.This value is used as the default when creatin... |
| `Cannoscale` | Accesses a AnnotationScale object which will be the CANNOSCALE value for the database when model ... |
| `Cecolor` | Accesses the current CECOLOR value for the database. |
| `Celtscale` | Accesses the current CELTSCALE value for the database. |
| `Celtype` | Accesses the object ID of the linetype specified by the current CELTYPE value of the database. |
| `Celweight` | Accesses the LineWeight value indicating what the current line weight is for the database. |
| `Cetransparency` | Gets and sets the current CETRANSPARENCY value for the database. |
| `Chamfera` | Accesses the current CHAMFERA value for the database. |
| `Chamferb` | Accesses the current CHAMFERB value for the database. |
| `Chamferc` | Accesses the current CHAMFERC value for the database. |
| `Chamferd` | Accesses the current CHAMFERD value for the database. |
| `Clayer` | Accesses the object ID of the LAYER specified by the current CLAYER value of the database. |
| `Cmaterial` | Accesses the object ID of the layer material. |
| `Cmljust` | Accesses the current CMLJUST value for the database. |
| `Cmlscale` | Accesses the current CMLSCALE value for the database. |
| `CmlstyleID` | Accesses the object ID of the MlineStyle specified by the current CMLSTYLEID value of the database. |
| `ColorDictionaryId` | Accesses the object ID of the database's color dictionary. |
| `ContinuousLinetype` | Accesses the object ID of the continuous linetype LinetypeTableRecord for the database. |
| `Cshadow` | Accesses the value of the CSHADOW system variable. |
| `CurrentSpaceId` | Accesses the object ID of the BlockTableRecord of the current space (e.g., model space or paper s... |
| `CurrentViewportTableRecordId` | This .NET property wraps the acdbGetCurVportTableRecordId() ObjectARX function. |
| `DataLinkDictionaryId` | Accesses the data link's dictionary ID. |
| `DataLinkManager` | Returns the ID of the data link manager. |
| `DetailViewStyle` | The Object ID of the current detail view style. |
| `DetailViewStyleDictionaryId` | The Object ID of the detail view style dictionary. |
| `DgnFrame` | Reserved for future use. |
| `Dimadec` | Accesses the current DIMADEC value for the database. |
| `Dimalt` | Accesses the current DIMALT value for the database. |
| `Dimaltd` | Accesses the current DIMALTD value for the database. |
| `Dimaltf` | Accesses the current DIMALTF value for the database. |
| `Dimaltrnd` | Accesses the current DIMALTRND value for the database. |
| `Dimalttd` | Accesses the current DIMALTTD value for the database. |
| `Dimalttz` | Accesses the current DIMALTTZ value for the database. |
| `Dimaltu` | Accesses the current DIMALTU value for the database. |
| `Dimaltz` | Accesses the current DIMALTZ value for the database. |
| `Dimapost` | Accesses the current DIMAPOST value for the database. |
| `Dimarcsym` | Accesses the arc length placement value. |
| `Dimaso` | Accesses the current DIMASO value for the database. |
| `DimAssoc` | Accesses the current DIMASSOC value for the database. |
| `Dimasz` | Accesses the current DIMASZ value for the database. |
| `Dimatfit` | Accesses the current DIMATFIT value for the database. |
| `Dimaunit` | Accesses the current DIMAUNIT value for the database. |
| `Dimazin` | Accesses the current DIMAZIN value for the database. |
| `Dimblk` | Accesses the current DIMBLK value for the database. |
| `Dimblk1` | Accesses the current DIMBLK1 value for the database. |
| `Dimblk2` | Accesses the current DIMBLK2 value for the database. |
| `Dimcen` | Accesses the current DIMCEN value for the database. |
| `Dimclrd` | Accesses the current DIMCLRD value for the database. |
| `Dimclre` | Accesses the current DIMCLRE value for the database. |
| `Dimclrt` | Accesses the current DIMCLRT value for the database. |
| `Dimdec` | Accesses the current DIMDEC value for the database. |
| `Dimdle` | Accesses the current DIMDLE value for the database. |
| `Dimdli` | Accesses the current DIMDLI value for the database. |
| `Dimdsep` | Accesses the current DIMDSEP value for the database. |
| `Dimexe` | Accesses the current DIMEXE value for the database. |
| `Dimexo` | Accesses the current DIMEXO value for the database. |
| `Dimfrac` | Accesses the current DIMFRAC value for the database. |
| `Dimfxlen` | Accesses the fixed extension lines value. |
| `DimfxlenOn` | Accesses a value that indicates whether the fixed extension lines are on. |
| `Dimgap` | Accesses the current DIMGAP value for the database. |
| `Dimjogang` | Accesses the current large radial angle. |
| `Dimjust` | Accesses the current DIMJUST value for the database. |
| `Dimldrblk` | Accesses the object ID of the block reference specified by the current DIMLDRBLK value of the dat... |
| `Dimlfac` | Accesses the current DIMLFAC value for the database. |
| `Dimlim` | Accesses the current DIMLIM value for the database. |
| `Dimltex1` | Accesses the object ID of the linetype of extension line 1. |
| `Dimltex2` | Accesses the object ID of the linetype of extension line 2. |
| `Dimltype` | Accesses the dimension linetype. |
| `Dimlunit` | Accesses the current DIMLUNIT value for the dimension. |
| `Dimlwd` | Accesses the current DIMLWD value for the dimension. |
| `Dimlwe` | Accesses the current DIMLWE value for the dimension. |
| `Dimpost` | Accesses the character string that is the current DIMPOST value for the datatbase. |
| `Dimrnd` | Accesses the current DIMRND value for the database. |
| `Dimsah` | Accesses current DIMSAH value for the database. |
| `Dimscale` | Accesses the current DIMSCALE value for the database. |
| `Dimsd1` | Accesses the current DIMSD1 value for the database. |
| `Dimsd2` | Accesses the current DIMSD2 value for the database. |
| `Dimse1` | Accesses the current DIMSD1 value for the database. |
| `Dimse2` | Accesses the current DIMSD2 value for the database. |
| `Dimsho` | Accesses the current DIMSHO value for the database. |
| `Dimsoxd` | Accesses the current DIMSOXD value for the database. |
| `Dimstyle` | Accesses the object ID of the dimstyle specified by the current DIMSTYLE value of the database. |
| `DimStyleTableId` | Accesses the object ID of the database's DimStyleTable. |
| `Dimtad` | Accesses the current DIMTAD value for the database. |
| `Dimtdec` | Accesses the current DIMTDEC value for the database. |
| `Dimtfac` | Accesses the current DIMTFAC value for the database. |
| `Dimtfill` | Accesses the dimension background color state, which can be one of the following values: 0 - Back... |
| `Dimtfillclr` | Accesses the current dimension background color (if dimtfill is set to 1). |
| `Dimtih` | Accesses the current DIMTIH value for the database. |
| `Dimtix` | Accesses the current DIMTIX value for the database. |
| `Dimtm` | Accesses the current DIMTM value for the database. |
| `Dimtmove` | Accesses the current DIMTMOVE value for the database. |
| `Dimtofl` | Accesses the current DIMTOFL value for the database. |
| `Dimtoh` | Accesses the current DIMTOH value for the database. |
| `Dimtol` | Accesses the current DIMTOL value for the database. |
| `Dimtolj` | Accesses the current DIMTOLJ value for the database. |
| `Dimtp` | Accesses the current DIMTP value for the database. |
| `Dimtsz` | Accesses the current DIMTSZ value for the database. |
| `Dimtvp` | Accesses the current DIMTVP value for the database. |
| `Dimtxsty` | Accesses the object ID of the TextStyle specified by the current DIMTXSTY value of the database. |
| `Dimtxt` | Accesses the current DIMTXT value for the database. |
| `Dimtxtdirection` | Accesses the current DIMTXTDIRECTION value for the database. |
| `Dimtzin` | Accesses the current DIMTZIN value for the database. |
| `Dimupt` | Accesses the current DIMUPT value for the database. |
| `Dimzin` | Accesses the current DIMZIN value for the database. |
| `DispSilh` | Accesses the current DISPSILH value for the database. |
| `dragvs` | Accesses the visual style set in the DRAGVS system variable. |
| `DrawOrderCtl` | Returns the value of the DRAWORDERCTL system variable, which enables users to revert to legacy dr... |
| `DwfFrame` | Accesses the current DWFFRAME value for the database. |
| `DwgFileWasSavedByAutodeskSoftware` | Returns true if it determines that the database was last saved by Autodesk software (such as Auto... |
| `DxEval` | Accesses the DX Eval value. |
| `Elevation` | Accesses the Model Space ELEVATION value for the database. |
| `EndCaps` | Accesses the database's endCaps header variable value. |
| `Extmax` | Accesses the current Model Space EXTMAX value for the database. |
| `Extmin` | Accesses the current Model Space EXTMIN value for the database. |
| `Facetres` | Accesses the current Model Space FACETRES value for the database. |
| `Filename` | Accesses the filename associated with the database. |
| `Filletrad` | Accesses the current FILLETRAD value for the database. |
| `Fillmode` | Accesses the current FILLMODE value for the database. |
| `FingerprintGuid` | Accesses the database's fingerprintguid header variable. |
| `GeoDataObject` | Accesses the Geo data object ID for this database. |
| `GroupDictionaryId` | Accesses the object ID of the database's Group dictionary. |
| `HaloGap` | Accesses the current HALOGAP value for the database. |
| `Handseed` | Accesses the current HANDSEED value for the database. |
| `HideText` | Accesses the current HIDETEXT value for the database. |
| `HomeView` | Accesses the navigation home view associated with the database. |
| `HpInherit` | Accesses a bool indicating the current HPINHERIT value for the database. |
| `HpOrigin` | Accesses a 2D point that is the current HPORIGIN value for the database. |
| `HyperlinkBase` | Accesses the database to use a copy of path as the new value for the HYPERLINKBASE header variable. |
| `Indexctl` | Accesses the INDEXCTL header variable value. |
| `Insbase` | Accesses the current Model Space INSBASE value for the database. |
| `Insunits` | Accesses the current INSUNITS value for the database. |
| `Interferecolor` | Accesses the color for interference objects as defined by the INTERFERECOLOR system variable. |
| `Interfereobjvs` | Accesses the visual style for interference objects as defined by the INTERFEREOBJVS system variable. |
| `Interferevpvs` | Accesses the visual style for interference objects as defined by the INTERFEREVPVS system variable. |
| `IntersectColor` | Accesses the INTERSECTIONCOLOR header variable value for the database. |
| `IntersectDisplay` | Accesses the INTERSECTIONDISPLAY header variable value for the database. |
| `IsBeingDestroyed` | This is IsBeingDestroyed, a member of class Database. |
| `IsEmr` | Returns the EMR flag for the database. |
| `Isolines` | Accesses the current ISOLINES value for the database. |
| `IsPartiallyOpened` | Returns true if the database is in a partially opened state; false otherwise. |
| `JoinStyle` | Accesses the database's joinstyle header variable value. |
| `LastSavedAsMaintenanceVersion` | Accesses the maintenance version that the current drawing was last saved as in the current session. |
| `LastSavedAsVersion` | Accesses the version that the current drawing was last saved as in the current session. |
| `Latitude` | Accesses the latitude for the location of the model, in decimal degrees. |
| `LayerEval` | Accesses the LAYEREVAL header variable value. |
| `LayerFilters` | Accesses the layer filters. |
| `LayerNotify` | Accesses the value of the LAYEREVAL header variable. |
| `LayerStateManager` | Accesses Class the layer state manager. |
| `LayerTableId` | Accesses the object ID of the database's LayerTable. |
| `LayerZero` | Accesses the object ID of the layer 0 LayerTableRecord for the database. |
| `LayoutDictionaryId` | Accesses the object ID of the ACAD_LAYOUT dictionary, which contains objects of type Layout. |
| `LensLength` | Accesses the value of LENSLENGTH system variable. |
| `LightGlyphDisplay` | Accesses whether light objects are displayed in the viewport. |
| `LightingUnits` | Accesses the lighting units for the drawing, where 0 = Generic, 1 = International, and 2 = American. |
| `LightsInBlocks` | Accesses if blocks are ignored and do not contribute lighting to the scene. |
| `Limcheck` | Accesses the current Model Space LIMCHECK value for the database. |
| `Limmax` | Accesses the current Model Space LIMMAX value for the database. |
| `Limmin` | Accesses the current Model Space LIMMIN value for the database. |
| `LinetypeTableId` | Accesses the object ID of the database's LinetypeTable. |
| `LineWeightDisplay` | Accesses the line weight display status. |
| `LoftAng1` | Accesses the current LOFTANG1 value for the database. |
| `LoftAng2` | Accesses the current LOFTANG2 value for the database. |
| `LoftMag1` | Accesses the current LOFTMAG1 value for the database. |
| `LoftMag2` | Accesses the current LOFTMAG2 value for the database. |
| `LoftNormals` | Accesses the current LOFTNORMALS value for the database. |
| `LoftParam` | Accesses the current LOFTPARAM value for the database. |
| `Longitude` | Accesses the longitude for the location of the model, in decimal degrees. |
| `Ltscale` | Accesses the current LTSCALE value for the database. |
| `Lunits` | Accesses the current LUNITS value for the database. |
| `Luprec` | Accesses the current LUPREC value for the database. |
| `MaintenanceReleaseVersion` | Determines which point release of AutoCAD created this database. |
| `MaterialDictionaryId` | Accesses the object ID of the ACAD_MATERIAL dictionary, which contains objects of type Material. |
| `Maxactvp` | Accesses the current MAXACTVP value for the database. |
| `Measurement` | Accesses the current MEASUREMENT value for the database. |
| `Menu` | Accesses the menu display text. |
| `Mirrtext` | Accesses the current MIRRTEXT value for the database. |
| `MLeaderscale` | Accesses the current value of the MLEADERSCALE system variable for the database. |
| `MLeaderstyle` | Accesses the object ID of the MLeader style specified by the current CMLEADERSTYLE value of the d... |
| `MLeaderStyleDictionaryId` | For the ACAD_MLEADERSTYLE dictionary. |
| `MLStyleDictionaryId` | Accesses the object ID of the database's MLStyle dictionary. |
| `MsLtScale` | Accesses the current MSLTSCALE value for the database. |
| `MsOleScale` | Accesses the value of the LAYERNOTIFY header variable. |
| `NamedObjectsDictionaryId` | Accesses the object ID of the database's NamedObjects dictionary. |
| `NeedsRecovery` | Returns true if the database was read from a drawing file and there were read errors, but the err... |
| `NorthDirection` | Accesses an angle representing a direction towards North, based on the orientation of the drawing... |
| `NumberOfSaves` | Accesses the number of times the database has been saved in the current session, or zero if it ha... |
| `ObjectContextManager` | Accesses the object context manager. |
| `ObscuredColor` | Accesses the current OBSCUREDCOLOR value for the database. |
| `ObscuredLineType` | Accesses the current OBSCUREDLINETYPE value for the database. |
| `OleStartUp` | Accesses the database's OLESTARTUP header variable value. |
| `OriginalFileMaintenanceVersion` | Accesses the maintenance version value that the database file had when it was first opened. |
| `OriginalFileName` | Accesses the file name that the database was originally opened under. |
| `OriginalFileSavedByMaintenanceVersion` | Accesses the maintenance version value of the last AutoCAD product which saved the drawing file, ... |
| `OriginalFileSavedByVersion` | Accesses the version value of the last AutoCAD product which saved the drawing file, not counting... |
| `OriginalFileVersion` | Accesses the version value that the database file had when it was first opened. |
| `Orthomode` | Accesses the current ORTHOMODE value for the database. |
| `PaperSpaceVportId` | Accesses the object ID of the paperspace Viewport for the database. |
| `PdfFrame` | This .NET property wraps the ObjectARX functions AcDbDatabase::pdfframe and AcDbDatabase::setPdff... |
| `Pdmode` | Accesses the current PDMODE value for the database. |
| `Pdsize` | Accesses the current PDSIZE value for the database. |
| `Pelevation` | Accesses the current ELEVATION value for the database. |
| `Pextmax` | Accesses the current EXTMAX value for the database. |
| `Pextmin` | Accesses the current EXTMIN value for the database. |
| `Pinsbase` | Accesses the current INSBASE value for the database. |
| `Plimcheck` | Accesses the current Paper Space LIMCHECK value for the database. |
| `Plimmax` | Accesses the current LIMMAX value for the database. |
| `Plimmin` | Accesses the current LIMMIN value for the database. |
| `PlineEllipse` | Accesses the current PELLIPSE value for the database. |
| `Plinegen` | Accesses the current PLINEGEN value for the database. |
| `Plinewid` | Accesses the current PLINEWID value for the database. |
| `PlotSettingsDictionaryId` | Accesses the object ID of the ACAD_PLOTSETTINGS dictionary. |
| `PlotStyleMode` | Returns true when this database is using color-dependent plot styles, and false for named plot st... |
| `PlotStyleNameDictionaryId` | Accesses the object ID of the database's plot style name dictionary. |
| `PlotStyleNameId` | Accesses the objectId of the entry in the PlotStyleName dictionary for the plotStyleName of the l... |
| `ProjectName` | Accesses the database's PROJECTNAME header variable string. |
| `Psltscale` | Accesses the current PSLTSCALE value for the database. |
| `PsolHeight` | Accesses the current PSOLHEIGHT value for the database. |
| `PsolWidth` | Accesses the current PSOLWIDTH value for the database. |
| `Pucs` | Sets the Paper Space UCS. |
| `PucsBase` | Accesses the object ID of the UcsTableRecord that defines the origin and orientation of orthograp... |
| `Pucsname` | Accesses the object ID of the UCS table entry that is currently in use in the Paper Space of the ... |
| `Pucsorg` | Accesses the current Paper Space UCSORG value for the database. |
| `PucsOrthographic` | Returns false if the database's paper space UCS does not have an orthographic view whose referenc... |
| `Pucsxdir` | Accesses the current Paper Space UCSXDIR value for the database. |
| `Pucsydir` | Accesses the current Paper Space UCSYDIR value for the database. |
| `Qtextmode` | Accesses the current QTEXTMODE value for the database. |
| `RegAppTableId` | Accesses the object ID of the database's RegAppTable. |
| `Regenmode` | Accesses the current REGENMODE value for the database. |
| `RetainOriginalThumbnailBitmap` | Accesses the status of the thumbnail bitmap toggle flag. |
| `Saveproxygraphics` | Accesses the current PROXYGRAPHICS value for the database. |
| `SectionManagerId` | Accesses the section manager associated with this database. |
| `SectionViewStyle` | The Object ID of the current section view style. |
| `SectionViewStyleDictionaryId` | The Object ID of the section view style dictionary. |
| `SecurityParameters` | Accesses the security parameters associated with this database. |
| `Shadedge` | Accesses the current SHADEDGE value for the database. |
| `Shadedif` | Accesses the current SHADEDIF value for the database. |
| `ShadowPlaneLocation` | Accesses the current ground plane z position in world coordinates. |
| `ShowHist` | Accesses the current SHOWHIST value for the database. |
| `Sketchinc` | Accesses the current SKETCHINC value for the database. |
| `Skpoly` | Accesses the current SKPOLY value for the database. |
| `SolidHist` | Accesses the current SOLIDHIST value for the database. |
| `SortEnts` | Accesses the current SORTENTS value for the database. |
| `Splframe` | Accesses the current SPLFRAME value for the database. |
| `Splinesegs` | Accesses the current SPLINESEGS value for the database. |
| `Splinetype` | Accesses the current SPLINETYPE value for the database. |
| `StepSize` | Accesses the current STEPSIZE value for the database. |
| `StepsPerSec` | Accesses the current STEPSPERSEC value for the database. |
| `StyleSheet` | Accesses the database's current plot style sheet. |
| `SummaryInfo` | Accesses the database's summary info. |
| `Surftab1` | Accesses the current SURFTAB1 value for the database. |
| `Surftab2` | Accesses the current SURFTAB2 value for the database. |
| `Surftype` | Accesses the current SURFTYPE value for the database. |
| `Surfu` | Accesses the current SURFU value for the database. |
| `Surfv` | Accesses the current SURFV value for the database. |
| `Tablestyle` | Accesses object ID of the table style specified by the current CTABLESTYLE value for the database. |
| `TableStyleDictionaryId` | Accesses the object ID of the table style dictionary in named object dictionary. |
| `Tdcreate` | Accesses the current TDCREATE value for the database. |
| `Tdindwg` | Accesses the current TDINDWG value for the database. |
| `Tducreate` | Accesses the current TDUCREATE value for the database. |
| `Tdupdate` | Accesses the current TDUPDATE value for the database. |
| `Tdusrtimer` | Accesses the current TDUSRTIMER value for the database. |
| `Tduupdate` | Accesses the current TDUUPDATE value for the database. |
| `Textsize` | Accesses the current TEXTSIZE value for the database. |
| `Textstyle` | Accesses the current TEXTSTYLE value for the database. |
| `TextStyleTableId` | Accesses the object ID of the database's TextStyleTable. |
| `Thickness` | Accesses the current THICKNESS value for the database. |
| `ThumbnailBitmap` | Accesses the thumbnail bitmap image. |
| `TileMode` | Accesses the current TILEMODE value for the database. |
| `TileModeLightSynch` | For internal use only. |
| `TimeZone` | Accesses the current time zone for the drawing, an enumerated value. |
| `Tracewid` | Accesses the current TRACEWID value for the database. |
| `TransactionManager` | Accesses the TransactionManager for the database. |
| `Treedepth` | Accesses the current TREEDEPTH value for the database. |
| `TStackAlign` | Accesses the current TSTACKALIGN value for the database. |
| `TstackSize` | Accesses the current TSTACKSIZE value for the database. |
| `Ucs` | Sets the Model Space UCS. |
| `UcsBase` | Accesses the object ID of the UcsTableRecord that defines the origin and orientation of orthograp... |
| `Ucsname` | Accesses the object ID of the UCS table entry that is currently in use in the Model Space of the ... |
| `Ucsorg` | Accesses the current Model Space UCSORG value for the database. |
| `UcsOrthographic` | Accesses the current orthographic view. |
| `UcsTableId` | Accesses the object ID of the database's UCSTable. |
| `Ucsxdir` | Accesses the current Model Space UCSXDIR value for the database. |
| `Ucsydir` | Accesses the current Model Space UCSYDIR value for the database. |
| `UndoRecording` | Returns true if undo recording is enabled for the database. |
| `Unitmode` | Returns the current UNITMODE value for the database. |
| `UpdateThumbnail` | Accesses the UPDATETHUMBNAIL header variable value. |
| `Useri1` | Returns the current USERI1 value for the database. |
| `Useri2` | Returns the current USERI2 value for the database. |
| `Useri3` | Returns the current USERI3 value for the database. |
| `Useri4` | Returns the current USERI4 value for the database. |
| `Useri5` | Returns the current USERI5 value for the database. |
| `Userr1` | Returns the current USERR1 value for the database. |
| `Userr2` | Returns the current USERR2 value for the database. |
| `Userr3` | Returns the current USERR3 value for the database. |
| `Userr4` | Returns the current USERR4 value for the database. |
| `Userr5` | Returns the current USERR5 value for the database. |
| `Usrtimer` | Returns the current USRTIMER value for the database. |
| `VersionGuid` | Accesses the database's Version GUID string. |
| `ViewportScaleDefault` | Accesses the database's default value for viewport scale. |
| `ViewportTableId` | Accesses the object ID of the database's ViewportTable. |
| `ViewTableId` | Accesses the object ID of the database's ViewTable. |
| `Visretain` | Accesses the current VISRETAIN value for the database. |
| `VisualStyleDictionaryId` | Accesses the object ID of the ACAD_VISUALSTYLE dictionary, which contains objects of type VisualS... |
| `Worldview` | Accesses the current WORLDVIEW value for the database. |
| `XclipFrame` | Accesses the value of the XCLIPFRAME header variable. |
| `XrefBlockId` | Accesses the object ID of the BlockTableRecord which refers to this database as an xref. |
| `XrefEditEnabled` | Accesses the database's XEDIT value. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AbortDeepClone(IdMapping)` | Triggers an Editor notification that the deepClone operation identified by idMap has been aborted. |
| `ApplyPartialOpenFilters(SpatialFilter, LayerFilter)` | This function can be called on a database to filter its model space entities to only bring part o... |
| `AttachXref(String, String)` | Attaches the xref file specified by fileName to the database, thus creating a new xref BlockTable... |
| `AuditXData(AuditInfo)` | Currently not implemented. |
| `BindXrefs(ObjectIdCollection, Boolean)` | This function binds the xrefs whose BlockTableRecord object IDs are in xrefIds. If insertBind is ... |
| `ClassDxfName(RXClass)` | This function returns the DXF name for the class. |
| `CloseInput(Boolean)` | If a drawing file is associated with this Database, then this function forces an immediate read o... |
| `CountEmptyObjects(Int32)` | Counts empty objects (zero length curves and/or empty TEXT/MTEXT) in the database. |
| `CountHardReferences(ObjectIdCollection, Int32[])` | This function traverses the database looking for objects with a hard reference to any of the obje... |
| `DbFromId(Int64)` | Looks up a runtime ID in a map and returns the associated Database object. |
| `DeepCloneObjects(ObjectIdCollection, ObjectId, IdMapping, Boolean)` | Clones all objects in the objectId array and appends them to the container object specified by ow... |
| `DetachXref(ObjectId)` | Detaches the xref in the database whose BlockTableRecord is specified by xrefId. |
| `DisablePartialOpen` | When called during partial open notification, this function vetoes the partial open operation and... |
| `DisableUndoRecording(Boolean)` | This function turns Undo recording on or off for operations performed on the database. If disable... |
| `DxfIn(String, String)` | This function reads the DXF file specified into the database object. |
| `DxfOut(String, Int32, DwgVersion)` | Creates an DXF file. |
| `DxfOut(String, Int32, Boolean)` | Creates an DXF file. Note The precision may also be set to -1 to change the output format from th... |
| `DxfOutEx(String, Int32, DwgVersion, Boolean, Int32)` | Saves this drawing to a DXF file and allows the caller to specify a code page. |
| `EraseEmptyObjects(Int32)` | Erases empty objects (zero length curves and/or empty TEXT/MTEXT) in the database. |
| `EvaluateFields(FieldEvaluationContext, String)` | Evaluates the fields defined in annotation objects. |
| `EvaluateFields(FieldEvaluationContext)` | Evaluates the fields defined in annotation objects. |
| `EvaluateFields` | Evaluates the fields defined in annotation objects. |
| `ForceWblockDatabaseCopy` | This function causes the next (and only the next) Database.wblock() call on this database to resu... |
| `FromAcadDatabase(Object)` | Converts a COM object of the type AcadDatabase to a Database object. |
| `GetAllDatabases` | Returns an array of all currently active databases. |
| `GetDimensionStyleChildData(RXClass)` | Returns the DimStyleTableRecord referenced by the dimension. |
| `GetDimensionStyleChildId(RXClass, ObjectId)` | Given a parent dimension style ID and a dimension class descriptor, this function returns the chi... |
| `GetDimensionStyleParentId(ObjectId)` | Given a child dimension style ID, this function returns the parent dimension style ID. |
| `GetDimRecentStyleList` | This function allows the application to get the object ID entities of the most recently used dims... |
| `GetDimstyleData` | Copies the database dimension variable values into the DimStyleTableRecord. |
| `GetHostDwgXrefGraph(Boolean)` | Returns the node associated with the host drawing. |
| `GetNearestLineWeight(Int32)` | Returns the nearest LineWeight enum value based on the provided lineweight in millimeters. |
| `GetObjectId(Boolean, Handle, Int32)` | Returns the objectId of the object that has the handle value contained in objHandle. If createIfN... |
| `GetSupportedDxfOutVersions` | Returns an array with the major and minor version numbers of outputting DXF. |
| `GetSupportedSaveVersions` | Returns an array with the major and minor version numbers of the saving ability. |
| `GetViewports(Boolean)` | Enumerates the Viewports in a drawing. |
| `GetVisualStyleList` | Returns a list containing the localized names of the visual styles defined in the visual style di... |
| `IdFromDb(Database)` | Looks up a database in a map and returns its runtime ID. |
| `Insert(String, String, Database, Boolean)` | Creates a new block table record in the database executing this function. This new block table re... |
| `Insert(Matrix3d, Database, Boolean)` | Inserts the Model Space of the database pointed to by dataBase into the Model Space of the databa... |
| `Insert(String, Database, Boolean)` | Mimics the AutoCAD INSERT command. First a new block table record is created in the database exec... |
| `IsObjectNonPersistent(ObjectId)` | Returns true if the object denoted by id is non-persistent. |
| `IsValidLineWeight(Int32)` | Returns true for lineweights that match one of the predefined lineweights, and false otherwise. |
| `LoadLineTypeFile(String, String)` | Loads the linetype specified by lineTypeName from the file specified by filename and stores it in... |
| `LoadMlineStyleFile(String, String)` | Loads the MlineStyle specified by mlineStyleName from the file specified by fileName. |
| `MarkObjectNonPersistent(ObjectId, Boolean)` | Marks an object non-persistent or persistent. Objects in the drawing database are persistent by d... |
| `OverlayXref(String, String)` | Overlays the xref file specified by fileName to the database, thus creating a new xref BlockTable... |
| `Purge(ObjectIdGraph)` | This version of the purge() method works in one pass. |
| `Purge(ObjectIdCollection)` | Searches through the database to see if there are any hard references to objects with object ID e... |
| `ReadDwgFile(IntPtr, Boolean, String)` | Reads the drawing file specified by drawingFile into the database object executing this function.... |
| `ReadDwgFile(String, FileOpenMode, Boolean, String)` | Reads the drawing file specified by fileName into the database object executing this function. fi... |
| `ReclaimMemoryFromErasedObjects(ObjectIdCollection)` | Deletes the objects underneath the input object ids and performs some related cleanup. |
| `ReloadXrefs(ObjectIdCollection)` | Reloads the xrefs whose BlockTableRecord ObjectIds are in xrefIds. |
| `ResetTimes` | This function resets the Database TDCREATE, TDUPDATE, TDINDWG, and TDUSRTIMER to the settings for... |
| `ResolveXrefs(Boolean, Boolean)` | Resolves existing xrefs in the working database. If useThreadEngine is true, and other factors ha... |
| `RestoreForwardingXrefSymbols` | This function must be used with RestoreOriginalXrefSymbols(), and should be wrapped around all co... |
| `RestoreOriginalXrefSymbols` | This function must be used with RestoreForwardingXrefSymbols(), and should be wrapped around all ... |
| `RuntimeId` | Get this database instance's runtime ID. |
| `Save` | Currently not implemented. |
| `SaveAs(String, DwgVersion)` | Runs the save process on the database and writes the drawing information out to fileName. |
| `SetDimstyleData(DimStyleTableRecord)` | Copies the dimension variable information in style into the database on which this method is call... |
| `SetTimeZoneAsUtcOffset(Double)` | This .NET function wraps the the AcDbDatabase::setTimeZoneAsUtcOffset() ObjectARX function. |
| `SetWorldPaperspaceUcsBaseOrigin(Point3d, OrthographicView)` | Sets origin to be the new paperspace "default" UCS origin point for the view specified by orthoView. |
| `SetWorldUcsBaseOrigin(Point3d, OrthographicView)` | Sets origin to be the new model space "default" UCS origin point for the view specified by orthoV... |
| `UnloadXrefs(ObjectIdCollection)` | Unloads the xrefs whose BlockTableRecord ObjectIds are in xrefIds. |
| `UpdateExt(Boolean)` | Iterates through all the entities in the database's Model Space and updates the database's Model ... |
| `Wblock` | Creates a new Database object, and then uses the wblockClone mechanism to write the entire conten... |
| `WblockCloneObjects(ObjectIdCollection, ObjectId, IdMapping, DuplicateRecordCloning, Boolean)` | Clones all objects in the identifiers collection and appends them to the container object specifi... |
| `WorldPaperspaceUcsBaseOrigin(OrthographicView)` | Returns the database's model space "default" UCS origin point (in WCS coordinates) for the view s... |
| `WorldUcsBaseOrigin(OrthographicView)` | Returns the database's model space "default" UCS origin point (in WCS coordinates) for the view s... |
| `XBindXrefs(ObjectIdCollection, Boolean)` | Binds the xref symbolTable records whose ObjectIds are in xrefSymbolIds. If insertBind is true, t... |

**Events:**

| Event | Description |
|-------|-------------|
| `AbortDxfIn` | Wraps AcRxEventReactor::abortDxfIn. |
| `AbortDxfOut` | Wraps AcRxEventReactor::abortDxfOut. |
| `AbortSave` | Wraps AcRxEventReactor::abortSave. |
| `BeginDeepClone` | Wraps AcRxEventReactor::beginDeepClone. |
| `BeginDeepCloneTranslation` | Wraps AcRxEventReactor::beginDeepCloneTranslation. |
| `BeginDeepCloning` | This event indicates that a deep clone operation is starting from any drawing database. Note You ... |
| `BeginDxfIn` | Wraps AcRxEventReactor::beginDxfIn. |
| `BeginDxfOut` | Wraps AcRxEventReactor::beginDxfOut. |
| `BeginInsert` | Wraps AcRxEventReactor::beginInsert. |
| `BeginSave` | Wraps AcRxEventReactor::beginSave. |
| `BeginWblockBlock` | Wraps AcRxEventReactor::beginWblock. |
| `BeginWblockEntireDatabase` | Wraps AcRxEventReactor::beginWblock. |
| `BeginWblockObjects` | Wraps AcRxEventReactor::beginWblockObjects. |
| `BeginWblockSelectedObjects` | Wraps AcRxEventReactor::beginWblock. |
| `DatabaseConstructed` | Wraps AcRxEventReactor::databaseConstructed. |
| `DatabaseToBeDestroyed` | Wraps AcRxEventReactor::databaseToBeDestroyed. |
| `DeepCloneAborted` | Wraps AcRxEventReactor::abortDeepClone. |
| `DeepCloneEnded` | Wraps AcRxEventReactor::endDeepClone. |
| `Disposed` | Wraps AcDbDatabaseReactor::goodbye. |
| `DwgFileOpened` | Wraps AcRxEventReactor::dwgFileOpened. |
| `DxfInComplete` | Wraps AcRxEventReactor::dxfInComplete. |
| `DxfOutComplete` | Wraps AcRxEventReactor::dxfOutComplete. |
| `InitialDwgFileOpenComplete` | Wraps AcRxEventReactor::initialDwgFileOpenComplete. |
| `InsertAborted` | Wraps AcRxEventReactor::abortInsert. |
| `InsertEnded` | Wraps AcRxEventReactor::endInsert. |
| `InsertMappingAvailable` | Wraps AcRxEventReactor::otherInsert. |
| `ObjectAppended` | Wraps AcDbDatabaseReactor::objectAppended. |
| `ObjectErased` | Wraps AcDbDatabaseReactor::objectErased. |
| `ObjectModified` | Wraps AcDbDatabaseReactor::objectModified. |
| `ObjectOpenedForModify` | Wraps AcDbDatabaseReactor::objectModified. |
| `ObjectReappended` | Wraps AcDbDatabaseReactor::objectReAppended. |
| `ObjectUnappended` | Wraps AcDbDatabaseReactor::objectUnAppended. |
| `PartialOpenNotice` | Wraps AcRxEventReactor::partialOpenNotice. |
| `ProxyResurrectionCompleted` | Wraps AcDbDatabaseReactor::proxyResurrectionCompleted. |
| `SaveComplete` | Wraps AcRxEventReactor::saveComplete. |
| `SystemVariableChanged` | Wraps AcDbDatabaseReactor::headerSysVarChanged. |
| `SystemVariableWillChange` | Wraps AcDbDatabaseReactor::headerSysVarWillChange. |
| `WblockAborted` | Wraps AcRxEventReactor::abortWblock. |
| `WblockEnded` | Wraps AcRxEventReactor::endWblock. |
| `WblockMappingAvailable` | Wraps AcRxEventReactor::otherWblock. |
| `WblockNotice` | Wraps AcRxEventReactor::wblockNotice. |
| `XrefAttachAborted` | Wraps AcEditorReactor::abortAttach. |
| `XrefAttachEnded` | Wraps AcEditorReactor::endAttach. |
| `XrefBeginAttached` | Wraps AcEditorReactor::beginAttach. |
| `XrefBeginOtherAttached` | Wraps AcEditorReactor::otherAttach. |
| `XrefBeginRestore` | Wraps AcEditorReactor::beginRestore. |
| `XrefComandeered` | Wraps AcEditorReactor::commandeered. |
| `XrefPreXrefLockFile` | Wraps AcEditorReactor::preXrefLockFile. |
| `XrefRedirected` | Wraps AcEditorReactor::redirected. |
| `XrefRestoreAborted` | Wraps AcEditorReactor::abortRestore. |
| `XrefRestoreEnded` | Wraps AcEditorReactor::endRestore. |
| `XrefSubCommandAborted` | Wraps AcRxEventReactor::xrefSubCommandAborted. |
| `XrefSubCommandEnd` | Wraps AcRxEventReactor::xrefSubCommandEnd. |
| `XrefSubCommandStart` | Wraps AcRxEventReactor::xrefSubCommandStart. |

---

