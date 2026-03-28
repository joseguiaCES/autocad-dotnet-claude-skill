# Palettes
> PaletteSet creation with WPF and WinForms hosting, docking, events, and state persistence.

## When To Use
Use PaletteSet when your plugin needs a persistent, dockable tool window inside AutoCAD -- for property inspectors, layer managers, drawing dashboards, or any interactive panel that should remain visible while the user works in the drawing.

## Core Patterns

### Basic PaletteSet with WinForms UserControl

A PaletteSet is the dockable container. You add one or more tabs, each backed by a WinForms `UserControl`.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.Windows;
using System;
using System.Windows.Forms;

[assembly: CommandClass(typeof(MyPlugin.PaletteCommands))]

namespace MyPlugin
{
    public class PaletteCommands
    {
        private static PaletteSet _paletteSet;

        [CommandMethod("SHOWMYPANEL")]
        public void ShowMyPanel()
        {
            if (_paletteSet == null)
            {
                _paletteSet = new PaletteSet(
                    "My Tools",
                    new Guid("A1B2C3D4-E5F6-7890-ABCD-EF1234567890"));

                _paletteSet.MinimumSize = new System.Drawing.Size(250, 200);
                _paletteSet.DockEnabled = (DockSides)
                    ((int)DockSides.Left | (int)DockSides.Right);
                _paletteSet.Style = PaletteSetStyles.ShowAutoHideButton
                    | PaletteSetStyles.ShowCloseButton
                    | PaletteSetStyles.Snappable;

                var panel = new MyToolsPanel();
                _paletteSet.Add("Tools", panel);
            }

            _paletteSet.Visible = true;
        }
    }

    public class MyToolsPanel : UserControl
    {
        private Button _btnRun;
        private ListBox _lstResults;

        public MyToolsPanel()
        {
            _btnRun = new Button
            {
                Text = "Run Analysis",
                Dock = DockStyle.Top,
                Height = 32
            };
            _btnRun.Click += OnRunClick;

            _lstResults = new ListBox { Dock = DockStyle.Fill };

            Controls.Add(_lstResults);
            Controls.Add(_btnRun);
        }

        private void OnRunClick(object sender, EventArgs e)
        {
            _lstResults.Items.Clear();
            _lstResults.Items.Add("Analysis started...");
        }
    }
}
```

### WPF Control Hosted in PaletteSet via ElementHost

PaletteSet only accepts WinForms controls. To host WPF, wrap your WPF UserControl in a `System.Windows.Forms.Integration.ElementHost`.

```csharp
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.Windows;
using System;
using System.Windows.Forms.Integration;

[assembly: CommandClass(typeof(MyPlugin.WpfPaletteCommands))]

namespace MyPlugin
{
    public class WpfPaletteCommands
    {
        private static PaletteSet _paletteSet;

        [CommandMethod("SHOWWPFPANEL")]
        public void ShowWpfPanel()
        {
            if (_paletteSet == null)
            {
                _paletteSet = new PaletteSet(
                    "WPF Tools",
                    new Guid("B2C3D4E5-F678-9012-ABCD-EF1234567890"));

                _paletteSet.MinimumSize = new System.Drawing.Size(300, 400);
                _paletteSet.DockEnabled = (DockSides)
                    ((int)DockSides.Left | (int)DockSides.Right);
                _paletteSet.Style = PaletteSetStyles.ShowAutoHideButton
                    | PaletteSetStyles.ShowCloseButton
                    | PaletteSetStyles.Snappable;

                var elementHost = new ElementHost
                {
                    Dock = System.Windows.Forms.DockStyle.Fill,
                    Child = new WpfToolsControl()
                };

                _paletteSet.Add("WPF Tools", elementHost);

                _paletteSet.StateChanged += OnPaletteStateChanged;
                _paletteSet.SizeChanged += OnPaletteSizeChanged;
            }

            _paletteSet.Visible = true;
        }

        private static void OnPaletteStateChanged(
            object sender, PaletteSetStateEventArgs e)
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            doc?.Editor.WriteMessage(
                $"\nPalette state: {e.NewState}\n");
        }

        private static void OnPaletteSizeChanged(
            object sender, EventArgs e)
        {
            // React to resize -- update layout if needed
        }
    }
}
```

The WPF UserControl itself is a standard `.xaml` / `.xaml.cs` pair:

```csharp
// WpfToolsControl.xaml.cs
using System.Windows;
using System.Windows.Controls;

namespace MyPlugin
{
    public partial class WpfToolsControl : UserControl
    {
        public WpfToolsControl()
        {
            InitializeComponent();
        }

        private void OnAnalyzeClick(object sender, RoutedEventArgs e)
        {
            StatusText.Text = "Running analysis...";
        }
    }
}
```

```xml
<!-- WpfToolsControl.xaml -->
<UserControl x:Class="MyPlugin.WpfToolsControl"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             Background="#F5F5F5">
    <StackPanel Margin="8">
        <TextBlock Text="Analysis Tools"
                   FontWeight="Bold" FontSize="14" Margin="0,0,0,8"/>
        <Button Content="Analyze Drawing"
                Click="OnAnalyzeClick"
                Padding="8,4" Margin="0,0,0,4"/>
        <TextBlock x:Name="StatusText"
                   Foreground="Gray" Margin="0,4,0,0"/>
    </StackPanel>
</UserControl>
```

### Visibility Toggle and Persistence

AutoCAD persists PaletteSet position and dock state automatically when you provide a GUID. Toggle visibility cleanly:

```csharp
[CommandMethod("TOGGLEMYPANEL")]
public void ToggleMyPanel()
{
    if (_paletteSet == null)
    {
        ShowWpfPanel();
        return;
    }
    _paletteSet.Visible = !_paletteSet.Visible;
}
```

### Multi-Tab PaletteSet

```csharp
_paletteSet.Add("Properties", new PropertiesPanel());
_paletteSet.Add("Layers", new LayerManagerPanel());
_paletteSet.Add("Settings", new SettingsPanel());

// Activate a specific tab by index
_paletteSet.Activate(0);
```

## Common Mistakes

1. **Missing GUID** -- Without a stable GUID, AutoCAD cannot persist the palette's dock position, size, or visibility across sessions. Always pass a unique GUID to the PaletteSet constructor.

2. **Calling WPF from the wrong thread** -- AutoCAD commands run on the document thread. If your WPF control starts background work, marshal results back via `Dispatcher.Invoke` before touching UI elements.

3. **Disposing the PaletteSet** -- Do not call `Dispose()` on a PaletteSet you plan to reuse. Set `Visible = false` instead. Disposing destroys the native window permanently.

4. **DockSides cast** -- `DockEnabled` expects a `DockSides` enum but combining flags requires casting through `int` as shown above. Forgetting the cast causes a compiler error.

5. **ElementHost sizing** -- Always set `Dock = DockStyle.Fill` on the ElementHost, otherwise the WPF content renders at a tiny default size in the corner.

## Version Notes

- **AutoCAD 2025 (.NET 8.0)**: All patterns above work as shown. PaletteSet is in `Autodesk.AutoCAD.Windows`.
- **AutoCAD 2026**: No breaking changes to PaletteSet API. Same namespace and behavior. WPF hosting via ElementHost remains the supported approach -- there is no native WPF palette container.
