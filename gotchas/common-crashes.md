# Common Crashes
> Things that crash AutoCAD with zero error message — no exception, no log, just gone.

## The Silent Killers

### 1. Accessing an Erased Object
```csharp
// CRASH: entity was erased in another transaction or by undo
var ent = (Entity)tr.GetObject(id, OpenMode.ForRead);
// If id points to an erased object, AutoCAD fatally crashes
```
**Fix:** Check `id.IsErased` or `id.IsEffectivelyErased` before `GetObject()`:
```csharp
if (!id.IsErased && !id.IsEffectivelyErased)
{
    var ent = (Entity)tr.GetObject(id, OpenMode.ForRead);
}
```

### 2. Writing Outside a Transaction
```csharp
// CRASH: modifying an entity with no active transaction
entity.ColorIndex = 1;  // Fatal if no transaction owns this object
```
**Fix:** Always open entities within a transaction using `GetObject(id, OpenMode.ForWrite)`.

### 3. Disposing a Database You Don't Own
```csharp
// CRASH: disposing the active document's database
using (var db = HostApplicationServices.WorkingDatabase) // DO NOT
{
    // When this disposes, AutoCAD crashes
}
```
**Fix:** Only dispose databases YOU created with `new Database()`. Never dispose `HostApplicationServices.WorkingDatabase` or `Document.Database`.

### 4. UI Operations from Background Thread
```csharp
// CRASH: showing a dialog from a worker thread
Task.Run(() => {
    System.Windows.Forms.MessageBox.Show("Done!");  // Fatal
});
```
**Fix:** Marshal to the UI thread:
```csharp
Autodesk.AutoCAD.ApplicationServices.Application.Idle += (s, e) =>
{
    Autodesk.AutoCAD.ApplicationServices.Application.Idle -= /* this handler */;
    System.Windows.Forms.MessageBox.Show("Done!");
};
```

### 5. Recursive Event Handlers
```csharp
// CRASH (stack overflow): ObjectModified handler modifies another object
db.ObjectModified += (s, e) =>
{
    var obj = tr.GetObject(someOtherId, OpenMode.ForWrite);
    obj.SomeProperty = newValue;  // Triggers ObjectModified again → infinite loop
};
```
**Fix:** Use a guard flag:
```csharp
private bool _inHandler = false;
void OnObjectModified(object sender, ObjectEventArgs e)
{
    if (_inHandler) return;
    _inHandler = true;
    try { /* your logic */ }
    finally { _inHandler = false; }
}
```

### 6. Double-Opening for Write
```csharp
// CRASH: opening same object ForWrite in nested call when already open ForWrite
var ent = (Entity)tr.GetObject(id, OpenMode.ForWrite);
ModifyEntity(id, tr);  // This method also calls GetObject(id, ForWrite) → crash

```
**Fix:** Pass the already-opened object, or use `OpenMode.ForRead` and call `UpgradeOpen()` only once.

### 7. Invalid ObjectId
```csharp
// CRASH: using ObjectId.Null or an id from a different database
var ent = tr.GetObject(ObjectId.Null, OpenMode.ForRead);  // Fatal
```
**Fix:** Always check `id.IsNull` and `id.Database == currentDatabase` before use.

### 8. Modifying Entities During Iteration
```csharp
// CRASH or corruption: erasing entities while iterating a BlockTableRecord
foreach (ObjectId id in btr)
{
    var ent = (Entity)tr.GetObject(id, OpenMode.ForWrite);
    ent.Erase();  // Modifies the collection you're iterating
}
```
**Fix:** Collect IDs first, then modify:
```csharp
var ids = new List<ObjectId>();
foreach (ObjectId id in btr) ids.Add(id);
foreach (var id in ids)
{
    var ent = (Entity)tr.GetObject(id, OpenMode.ForWrite);
    ent.Erase();
}
```

## Prevention Checklist
- [ ] All `GetObject()` calls check `IsErased` first
- [ ] All entity modifications happen inside a transaction
- [ ] No `using` on databases you didn't create
- [ ] No UI calls from background threads
- [ ] Event handlers have recursion guards
- [ ] ObjectIds validated before use (`!IsNull`, correct database)
- [ ] No collection modification during iteration
