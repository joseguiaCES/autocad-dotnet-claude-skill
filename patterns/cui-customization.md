# CUI Customization
> Ribbon tabs, panels, buttons, toolbars, and command groups created programmatically at plugin load.

## When To Use
Use the Ribbon API when your plugin needs to add tabs, panels, or buttons to the AutoCAD ribbon at load time. This gives users toolbar-level access to your commands without typing at the command line.

## Core Patterns

### Adding a Ribbon Tab with Panels and Buttons at Startup

Use `IExtensionApplication.Initialize()` to wire up ribbon content when AutoCAD loads your assembly. The ribbon may not exist yet at initialize time, so subscribe to the `ComponentManager.ItemInitialized` event.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Runtime;
using Autodesk.Windows;
using System;
using System.Windows.Media.Imaging;

[assembly: ExtensionApplication(typeof(MyPlugin.PluginApp))]
[assembly: CommandClass(typeof(MyPlugin.RibbonCommands))]

namespace MyPlugin
{
    public class PluginApp : IExtensionApplication
    {
        public void Initialize()
        {
            if (ComponentManager.Ribbon != null)
            {
                BuildRibbon();
            }
            else
            {
                ComponentManager.ItemInitialized += OnComponentInitialized;
            }
        }

        public void Terminate() { }

        private void OnComponentInitialized(
            object sender, RibbonItemEventArgs e)
        {
            if (ComponentManager.Ribbon != null)
            {
                BuildRibbon();
                ComponentManager.ItemInitialized -= OnComponentInitialized;
            }
        }

        private static void BuildRibbon()
        {
            var ribbon = ComponentManager.Ribbon;

            // Prevent duplicate tabs on reload
            foreach (var existingTab in ribbon.Tabs)
            {
                if (existingTab.Id == "MY_PLUGIN_TAB")
                    return;
            }

            var tab = new RibbonTab
            {
                Title = "My Plugin",
                Id = "MY_PLUGIN_TAB"
            };

            tab.Panels.Add(CreateDrawingPanel());
            tab.Panels.Add(CreateAnalysisPanel());

            ribbon.Tabs.Add(tab);
            tab.IsActive = false;
        }

        private static RibbonPanel CreateDrawingPanel()
        {
            var panelSource = new RibbonPanelSource { Title = "Drawing" };

            var btnPlace = new RibbonButton
            {
                Text = "Place Block",
                ShowText = true,
                Size = RibbonItemSize.Large,
                Orientation = System.Windows.Controls.Orientation.Vertical,
                CommandParameter = "MYPLACEBLOCK ",
                CommandHandler = new RibbonCommandHandler()
            };

            var btnAlign = new RibbonButton
            {
                Text = "Align",
                ShowText = true,
                Size = RibbonItemSize.Standard,
                CommandParameter = "MYALIGN ",
                CommandHandler = new RibbonCommandHandler()
            };

            panelSource.Items.Add(btnPlace);
            panelSource.Items.Add(btnAlign);

            var panel = new RibbonPanel();
            panel.Source = panelSource;
            return panel;
        }

        private static RibbonPanel CreateAnalysisPanel()
        {
            var panelSource = new RibbonPanelSource { Title = "Analysis" };

            var btnAnalyze = new RibbonButton
            {
                Text = "Run Check",
                ShowText = true,
                Size = RibbonItemSize.Large,
                Orientation = System.Windows.Controls.Orientation.Vertical,
                CommandParameter = "MYRUNCHECK ",
                CommandHandler = new RibbonCommandHandler()
            };

            panelSource.Items.Add(btnAnalyze);

            var panel = new RibbonPanel();
            panel.Source = panelSource;
            return panel;
        }
    }

    public class RibbonCommandHandler : System.Windows.Input.ICommand
    {
        public event EventHandler CanExecuteChanged;

        public bool CanExecute(object parameter) => true;

        public void Execute(object parameter)
        {
            if (parameter is RibbonButton btn)
            {
                var doc = Application.DocumentManager.MdiActiveDocument;
                doc?.SendStringToExecute(
                    btn.CommandParameter as string,
                    true, false, true);
            }
        }
    }

    public class RibbonCommands
    {
        [CommandMethod("MYPLACEBLOCK")]
        public void PlaceBlock()
        {
            var ed = Application.DocumentManager
                .MdiActiveDocument.Editor;
            ed.WriteMessage("\nPlace block command executed.\n");
        }

        [CommandMethod("MYALIGN")]
        public void AlignEntities()
        {
            var ed = Application.DocumentManager
                .MdiActiveDocument.Editor;
            ed.WriteMessage("\nAlign command executed.\n");
        }

        [CommandMethod("MYRUNCHECK")]
        public void RunCheck()
        {
            var ed = Application.DocumentManager
                .MdiActiveDocument.Editor;
            ed.WriteMessage("\nRunning check...\n");
        }
    }
}
```

### Buttons with Icons

Load images from embedded resources or files. Ribbon buttons accept `BitmapImage` for both small (16x16) and large (32x32) icons.

```csharp
private static RibbonButton CreateButtonWithIcon(
    string text, string command, string iconPath)
{
    var btn = new RibbonButton
    {
        Text = text,
        ShowText = true,
        ShowImage = true,
        Size = RibbonItemSize.Large,
        Orientation = System.Windows.Controls.Orientation.Vertical,
        CommandParameter = command + " ",
        CommandHandler = new RibbonCommandHandler()
    };

    if (System.IO.File.Exists(iconPath))
    {
        var uri = new Uri(iconPath, UriKind.Absolute);
        btn.LargeImage = new BitmapImage(uri);

        // Small icon for when ribbon is collapsed
        var smallUri = new Uri(iconPath, UriKind.Absolute);
        btn.Image = new BitmapImage(smallUri);
    }

    return btn;
}
```

### RibbonSplitButton and RibbonRowPanel

Group related commands under a split button, or stack small buttons horizontally in a row panel.

```csharp
private static RibbonPanelSource CreateGroupedPanel()
{
    var panelSource = new RibbonPanelSource { Title = "Tools" };

    // Split button: primary action + dropdown
    var splitBtn = new RibbonSplitButton
    {
        Text = "Export",
        ShowText = true,
        Size = RibbonItemSize.Large
    };

    splitBtn.Items.Add(new RibbonButton
    {
        Text = "Export PDF",
        ShowText = true,
        CommandParameter = "MYEXPORTPDF ",
        CommandHandler = new RibbonCommandHandler()
    });

    splitBtn.Items.Add(new RibbonButton
    {
        Text = "Export DXF",
        ShowText = true,
        CommandParameter = "MYEXPORTDXF ",
        CommandHandler = new RibbonCommandHandler()
    });

    panelSource.Items.Add(splitBtn);

    // Row panel: stack small buttons horizontally
    var row = new RibbonRowPanel();
    row.Items.Add(new RibbonButton
    {
        Text = "Zoom Fit",
        ShowText = true,
        Size = RibbonItemSize.Standard,
        CommandParameter = "ZOOM E ",
        CommandHandler = new RibbonCommandHandler()
    });
    row.Items.Add(new RibbonRowBreak());
    row.Items.Add(new RibbonButton
    {
        Text = "Regen",
        ShowText = true,
        Size = RibbonItemSize.Standard,
        CommandParameter = "REGEN ",
        CommandHandler = new RibbonCommandHandler()
    });

    panelSource.Items.Add(row);

    return panelSource;
}
```

## Common Mistakes

1. **Ribbon is null at Initialize** -- The ribbon does not exist when `Initialize()` fires during NETLOAD. Always check for null and fall back to the `ComponentManager.ItemInitialized` event.

2. **Missing trailing space in CommandParameter** -- `SendStringToExecute` needs a trailing space or newline to simulate pressing Enter. Without it, the command name sits on the command line without executing.

3. **Duplicate tabs on NETLOAD reload** -- If the user runs NETLOAD again, `Initialize` fires again. Check for existing tab IDs before adding.

4. **Wrong namespace** -- Ribbon classes live in `Autodesk.Windows`, not `Autodesk.AutoCAD.Windows`. The latter is for PaletteSet and other dockable windows.

5. **RibbonCommandButton vs RibbonButton** -- `RibbonCommandButton` is an older pattern. Prefer `RibbonButton` with a custom `ICommand` handler for full control over execution.

## Version Notes

- **AutoCAD 2025 (.NET 8.0)**: `Autodesk.Windows` namespace ships with the AutoCAD NuGet package. Ribbon API stable.
- **AutoCAD 2026**: Same Ribbon API. No breaking changes to `RibbonTab`, `RibbonPanel`, or `RibbonButton`. The `ComponentManager.ItemInitialized` pattern remains required.
