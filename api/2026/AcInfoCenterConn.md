# AcInfoCenterConn

> Namespace: `Autodesk.AutoCAD.AcInfoCenterConn`  
> AutoCAD 2026 (net8.0)

---

### `AcInfoCenterConn`
> This class is the connector between the AutoCAD and InfoCenter components.

**Methods:**

| Method | Description |
|--------|-------------|
| `DownloadLanguagePacks` | This is DownloadLanguagePacks, a member of class AcInfoCenterConn. |
| `DownloadOfflineHelp` | This is DownloadOfflineHelp, a member of class AcInfoCenterConn. |
| `Initialize` | AutoCAD calls this method when the defining application is loaded. |
| `OpenAutoCADBlogWithProduct` | This is OpenAutoCADBlogWithProduct, a member of class AcInfoCenterConn. |
| `OpenFacebookWithProduct` | This is OpenFacebookWithProduct, a member of class AcInfoCenterConn. |
| `OpenHWCertification` | This is OpenHWCertification, a member of class AcInfoCenterConn. |
| `OpenSubscription` | This is OpenSubscription, a member of class AcInfoCenterConn. |
| `OpenTwitterWithProduct` | This is OpenTwitterWithProduct, a member of class AcInfoCenterConn. |
| `OpenYouTubeWithProduct` | This is OpenYouTubeWithProduct, a member of class AcInfoCenterConn. |
| `Terminate` | AutoCAD calls this method when the defining application is unloaded. |

---

### `ClicUiHandler`
> This class is the connector between the AutoCAD and ADLM components.

**Properties:**

| Property | Description |
|----------|-------------|
| `Instance` | Retrieves the Licensing UI of the InfoCenter. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CanExecute(Object)` | This method is called to enable or disable the Licensing UI button. |
| `Execute(Object)` | Executes the action of the Licensing UI button. |

**Events:**

| Event | Description |
|-------|-------------|
| `CanExecuteChanged` | Lets the Licensing UI button prepare for execution. |

---

### `InfoCenterBalloonHelper`
> This class is related to feature related balloon notifications.

**Methods:**

| Method | Description |
|--------|-------------|
| `DisplayAwarenessInfoCenterBalloon` | Displays the Web and Mobile Awareness balloon notification. |

---

### `InfoCenterManager`
> This class manages the Palette Manager and is the connection between InfoCenter and the Application.

**Constructors:**

- `InfoCenterManager()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `PaletteManager` | Retrieves the Palette Manager. |
| `Toolbar` | Retrieves the InfoCenter toolbar. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Dispose` | Deletes the user interaction object associated with this object. |

---

### `SignInHandler`
> This is class Autodesk.AutoCAD.AcInfoCenterConn.SignInHandler.

**Methods:**

| Method | Description |
|--------|-------------|
| `CanExecute(Object)` | This is CanExecute, a member of class SignInHandler. |
| `Execute(Object)` | This is Execute, a member of class SignInHandler. |

**Events:**

| Event | Description |
|-------|-------------|
| `CanExecuteChanged` | This is CanExecuteChanged, a member of class SignInHandler. |

---

