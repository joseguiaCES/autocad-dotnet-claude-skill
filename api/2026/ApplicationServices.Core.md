# ApplicationServices.Core

> Namespace: `Autodesk.AutoCAD.ApplicationServices.Core`  
> AutoCAD 2026 (net8.0)

---

### `Application`
> This is class Autodesk.AutoCAD.ApplicationServices.Core.Application.

**Properties:**

| Property | Description |
|----------|-------------|
| `DocumentManager` | Accesses the DocumentManager object. |
| `HasPickFirst` | This is HasPickFirst, a member of class Application. |
| `IsAdpDisabled` | Checks whether ADP instrumentation is disabled. |
| `IsInBackgroundMode` | Accesses the IsInBackgroundMode property. |
| `IsInPlaceServer` | Accesses the IsInPlaceServer property. |
| `IsQuiescent` | Assesses if there is a command, LISP script, or ARX command active. |
| `LongTransactionManager` | Accesses the LongTransactionManager object. |
| `MainWindow` | Accesses the main window. |
| `Publisher` | Accesses the publisher. |
| `UserConfigurationManager` | Accesses the user configuration manager. |
| `Version` | Accesses the version of the currently running instance. |

**Methods:**

| Method | Description |
|--------|-------------|
| `EvaluateDiesel(String)` | This is EvaluateDiesel, a member of class Application. |
| `GetSystemVariable(String)` | Returns the system variable. |
| `GetWhoHasInfo(String)` | Obtains information on who has a file open for editing by AutoCAD. |
| `Invoke(ResultBuffer)` | This .NET method wraps the ObjectARX function acedInvoke(). |
| `IsFileLocked(String)` | This is IsFileLocked, a member of class Application. |
| `LoadJSScript(Uri)` | Use this function to load and execute JavaScript without a palette. |
| `Quit` | Quits the application. |
| `SetSystemVariable(String, Object)` | Sets the system variable. |
| `ShowAlertDialog(String)` | Shows the alert dialog with the specified message. |
| `ShowModalWindow(Window)` | This is ShowModalWindow, a member of class Application. |
| `ShowModalWindow(Window, Window)` | This is ShowModalWindow, a member of class Application. |
| `ShowModalWindow(IntPtr, Window)` | This is ShowModalWindow, a member of class Application. |
| `ShowModalWindow(Window, Window, Boolean)` | This is ShowModalWindow, a member of class Application. |
| `ShowModalWindow(IntPtr, Window, Boolean)` | This is ShowModalWindow, a member of class Application. |
| `ShowModelessWindow(Window)` | This is ShowModelessWindow, a member of class Application. |
| `ShowModelessWindow(Window, Window)` | This is ShowModelessWindow, a member of class Application. |
| `ShowModelessWindow(IntPtr, Window)` | This is ShowModelessWindow, a member of class Application. |
| `ShowModelessWindow(Window, Window, Boolean)` | This is ShowModelessWindow, a member of class Application. |
| `ShowModelessWindow(IntPtr, Window, Boolean)` | This is ShowModelessWindow, a member of class Application. |
| `TryGetSystemVariable(String)` | This is TryGetSystemVariable, a member of class Application. |
| `UpdateScreen` | Refreshes the screen. |

**Events:**

| Event | Description |
|-------|-------------|
| `BeginCloseAll` | Wraps the AcEditorReactor::beginCloseAll() ObjectARX function. |
| `BeginDoubleClick` | Wraps the AcEditorReactor::beginDoubleClick() ObjectARX function. |
| `BeginExtraction` | Wraps the AcDwgExtractor::ExtractorReactor::beginExtraction() ObjectARX function. |
| `BeginQuit` | Wraps the AcEditorReactor::beginQuit() ObjectARX function, which is called when AutoCAD starts to... |
| `EndExtraction` | Wraps the AcDwgExtractor::ExtractorReactor::endExtraction() ObjectARX function. |
| `Idle` | This event is fired when the application goes idle. |
| `PreTranslateMessage` | Occurs before a message is translated. |
| `QuitAborted` | Wraps the AcEditorReactor.quitAborted() ObjectARX function. |
| `QuitWillStart` | Wraps the AcEditorReactor.quitWillStart() ObjectARX function. |
| `SystemVariableChanged` | Wraps the AcEditorReactor.sysVarChanged() ObjectARX function. |
| `SystemVariableChanging` | Wraps the AcEditorReactor.sysVarWillChange() ObjectARX function. |

---

