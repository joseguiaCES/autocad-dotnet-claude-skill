# Plotting
> PlotEngine workflow, PlotSettings configuration, batch plotting, PDF output, and progress feedback.

## When To Use
Use the Plot API when your plugin needs to generate PDFs, print to plotters, or batch-plot multiple layouts. The PlotEngine drives the full page-by-page output pipeline.

## Core Patterns

### Single Layout Plot to PDF

The PlotEngine requires a strict call sequence: BeginDocument, then for each page: BeginPage, BeginGenerateGraphics, EndGenerateGraphics, EndPage. Finish with EndDocument.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.PlottingServices;
using Autodesk.AutoCAD.Runtime;
using System.IO;

[assembly: CommandClass(typeof(MyPlugin.PlotCommands))]

namespace MyPlugin
{
    public class PlotCommands
    {
        [CommandMethod("PLOTPDF")]
        public void PlotCurrentLayoutToPdf()
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            var db = doc.Database;
            var ed = doc.Editor;

            string outputPath = Path.Combine(
                Path.GetDirectoryName(db.Filename),
                Path.GetFileNameWithoutExtension(db.Filename) + ".pdf");

            using (var tr = db.TransactionManager.StartTransaction())
            {
                var layoutMgr = LayoutManager.Current;
                var layoutId = layoutMgr.GetLayoutId(layoutMgr.CurrentLayout);
                var layout = tr.GetObject(layoutId, OpenMode.ForRead)
                    as Layout;

                var plotSettings = new PlotSettings(layout.ModelType);
                plotSettings.CopyFrom(layout);

                var validator = PlotSettingsValidator.Current;
                validator.SetPlotConfigurationName(
                    plotSettings, "DWG To PDF.pc3", null);
                validator.RefreshLists(plotSettings);

                // Set paper size -- must match an available media name
                var mediaNames = validator.GetCanonicalMediaNameList(
                    plotSettings);
                string targetMedia = null;
                foreach (string name in mediaNames)
                {
                    string localized = validator.GetLocaleMediaName(
                        plotSettings, name);
                    if (localized.Contains("ANSI") &&
                        localized.Contains("full bleed"))
                    {
                        targetMedia = name;
                        break;
                    }
                }
                if (targetMedia != null)
                {
                    validator.SetCanonicalMediaName(
                        plotSettings, targetMedia);
                }

                validator.SetPlotType(
                    plotSettings, Autodesk.AutoCAD.DatabaseServices.PlotType.Extents);
                validator.SetUseStandardScale(plotSettings, true);
                validator.SetStdScaleType(
                    plotSettings, StdScaleType.ScaleToFit);
                validator.SetPlotCentered(plotSettings, true);

                var plotInfo = new PlotInfo
                {
                    Layout = layoutId,
                    OverrideSettings = plotSettings
                };
                plotInfo.ValidatedSettings = new PlotInfoValidator()
                    .Validate(plotInfo);

                using (var engine = PlotFactory.CreatePublishEngine())
                {
                    using (var progress = new PlotProgressDialog(
                        false, 1, true))
                    {
                        progress.set_PlotMsgString(
                            PlotMessageIndex.DialogTitle,
                            "Exporting PDF");
                        progress.set_PlotMsgString(
                            PlotMessageIndex.SheetName,
                            layoutMgr.CurrentLayout);
                        progress.LowerPlotProgressRange = 0;
                        progress.UpperPlotProgressRange = 100;
                        progress.OnBeginPlot();
                        progress.IsVisible = true;

                        engine.BeginPlot(progress, null);
                        engine.BeginDocument(
                            plotInfo,
                            doc.Name,
                            null,
                            1,
                            true,
                            outputPath);

                        engine.BeginPage(
                            plotInfo, plotInfo, true, null);
                        engine.BeginGenerateGraphics(null);
                        engine.EndGenerateGraphics(null);
                        engine.EndPage(null);

                        engine.EndDocument(null);
                        engine.EndPlot(null);

                        progress.OnEndPlot();
                        progress.IsVisible = false;
                    }
                }

                tr.Commit();
            }

            ed.WriteMessage($"\nPDF saved to: {outputPath}\n");
        }
    }
}
```

### Batch Plot All Layouts to Multi-Page PDF

Iterate all layouts except Model and plot each as a page in a single PDF document.

```csharp
[CommandMethod("BATCHPDF")]
public void BatchPlotAllLayouts()
{
    var doc = Application.DocumentManager.MdiActiveDocument;
    var db = doc.Database;
    var ed = doc.Editor;

    string outputPath = Path.Combine(
        Path.GetDirectoryName(db.Filename),
        Path.GetFileNameWithoutExtension(db.Filename) + "_all.pdf");

    using (var tr = db.TransactionManager.StartTransaction())
    {
        var bt = tr.GetObject(db.BlockTableId, OpenMode.ForRead)
            as BlockTable;

        // Collect non-Model layouts sorted by tab order
        var layouts = new System.Collections.Generic.SortedList<int, Layout>();
        var layoutDict = tr.GetObject(
            db.LayoutDictionaryId, OpenMode.ForRead) as DBDictionary;

        foreach (var entry in layoutDict)
        {
            var layout = tr.GetObject(entry.Value, OpenMode.ForRead)
                as Layout;
            if (!layout.ModelType)
            {
                layouts.Add(layout.TabOrder, layout);
            }
        }

        if (layouts.Count == 0)
        {
            ed.WriteMessage("\nNo paper space layouts found.\n");
            return;
        }

        int sheetCount = layouts.Count;

        using (var engine = PlotFactory.CreatePublishEngine())
        using (var progress = new PlotProgressDialog(
            false, sheetCount, true))
        {
            progress.set_PlotMsgString(
                PlotMessageIndex.DialogTitle, "Batch PDF Export");
            progress.LowerPlotProgressRange = 0;
            progress.UpperPlotProgressRange = 100;
            progress.OnBeginPlot();
            progress.IsVisible = true;

            bool isFirstPage = true;

            foreach (var kvp in layouts)
            {
                var layout = kvp.Value;
                var plotSettings = new PlotSettings(layout.ModelType);
                plotSettings.CopyFrom(layout);

                var validator = PlotSettingsValidator.Current;
                validator.SetPlotConfigurationName(
                    plotSettings, "DWG To PDF.pc3", null);
                validator.SetPlotType(
                    plotSettings,
                    Autodesk.AutoCAD.DatabaseServices.PlotType.Extents);
                validator.SetUseStandardScale(plotSettings, true);
                validator.SetStdScaleType(
                    plotSettings, StdScaleType.ScaleToFit);
                validator.SetPlotCentered(plotSettings, true);

                var plotInfo = new PlotInfo
                {
                    Layout = layout.ObjectId,
                    OverrideSettings = plotSettings
                };
                plotInfo.ValidatedSettings =
                    new PlotInfoValidator().Validate(plotInfo);

                if (isFirstPage)
                {
                    engine.BeginPlot(progress, null);
                    engine.BeginDocument(
                        plotInfo, doc.Name, null,
                        sheetCount, true, outputPath);
                    isFirstPage = false;
                }

                progress.set_PlotMsgString(
                    PlotMessageIndex.SheetName, layout.LayoutName);

                engine.BeginPage(plotInfo, plotInfo, true, null);
                engine.BeginGenerateGraphics(null);
                engine.EndGenerateGraphics(null);
                engine.EndPage(null);

                progress.SheetProgressPos += (100 / sheetCount);
            }

            engine.EndDocument(null);
            engine.EndPlot(null);
            progress.OnEndPlot();
            progress.IsVisible = false;
        }

        tr.Commit();
    }

    ed.WriteMessage($"\nBatch PDF saved to: {outputPath}\n");
}
```

### PlotSettings Configuration Helper

```csharp
private static void ConfigurePlotSettings(
    PlotSettings settings,
    string deviceName,
    string mediaName,
    Autodesk.AutoCAD.DatabaseServices.PlotType plotType)
{
    var validator = PlotSettingsValidator.Current;
    validator.SetPlotConfigurationName(settings, deviceName, null);
    validator.RefreshLists(settings);

    if (!string.IsNullOrEmpty(mediaName))
    {
        validator.SetCanonicalMediaName(settings, mediaName);
    }

    validator.SetPlotType(settings, plotType);
    validator.SetUseStandardScale(settings, true);
    validator.SetStdScaleType(settings, StdScaleType.ScaleToFit);
    validator.SetPlotCentered(settings, true);
}
```

## Common Mistakes

1. **Not calling ValidateSettings** -- `PlotInfoValidator.Validate()` must be called after setting overrides. Without it, `BeginDocument` throws an exception.

2. **Wrong PlotEngine factory method** -- Use `PlotFactory.CreatePublishEngine()` for background/non-interactive plotting. `CreatePlotEngine()` is for foreground plotting and shows the standard plot dialog.

3. **Calling EndDocument before EndPage** -- The call sequence is strict. Every `BeginPage` must have a matching `EndPage` before `EndDocument`. Violating this corrupts the output file.

4. **Media name mismatch** -- The canonical media name must match the selected device exactly. Always enumerate `GetCanonicalMediaNameList` to find valid names rather than hardcoding strings.

5. **Forgetting to set PlotType** -- The default PlotType may be `Display`, which plots only the current view. For reliable output, explicitly set `PlotType.Extents` or `PlotType.Limits`.

## Version Notes

- **AutoCAD 2025 (.NET 8.0)**: The `PlotProgressDialog` constructor signature and `PlotFactory` static methods are stable. `DWG To PDF.pc3` ships with AutoCAD.
- **AutoCAD 2026**: No changes to the PlotEngine API. The `DWG To PDF.pc3` driver is still bundled. Same call sequence required.
