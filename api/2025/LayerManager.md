# LayerManager

> Namespace: `Autodesk.AutoCAD.LayerManager`  
> AutoCAD 2025 (net8.0)

---

### `AndExpression`
> This .NET class wraps the AcLyAndExpr ObjectARX class.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetRelationalExpressions` | Returns relational expressions that are joined by AND. |

---

### `LayerCollection`
> This .NET class wraps the AcArray ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | Returns the number of objects in this collection. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(ObjectId)` | Adds the object represented by value to this collection. |
| `Clear` | Removes all objects from the collection. |
| `Contains(ObjectId)` | Returns a value indicating whether the collection contains an object that matches value. |
| `CopyTo(ObjectId[], Int32)` | Copies objects in array to this collection. |
| `GetEnumerator` | Returns an enumerator object for this collection. |
| `Remove(ObjectId)` | Removes the object represented by value from this collection. |

---

### `LayerFilter`
> This .NET class wraps the AcLyLayerFilter ObjectARX class.

**Constructors:**

- `LayerFilter()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `AllowDelete` | Returns true if this filter can be removed. |
| `AllowNested` | Returns true if this filter allows nested filters. |
| `AllowRename` | Returns a Boolean value indicating whether or not renaming this filter is allowed. |
| `DisplayImages` | Accesses the DisplayImages property value. |
| `DynamicallyGenerated` | When implemented in a derived class, this function should return true if the filter is dynamicall... |
| `FilterExpression` | Returns a filter expression of this form: /* BNF for the valid boolean expression we evaluate .= ... |
| `IsIdFilter` | Returns true if this filter only filters for the object ID property of a layer. |
| `IsProxy` | Returns true if this is a proxy filter. |
| `Name` | Returns the name of the filter. |
| `NestedFilters` | Returns an array containing the nested filters of this filter. |
| `Parent` | Returns the parent filter for this filter. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CompareTo(LayerFilter)` | Returns true if the two objects are equivalent. |
| `Filter(LayerTableRecord)` | Returns true if the given LayerTableRecord is visible with this filter. |
| `GenerateNested` | Called by the ObjectDBX framework after a filter is loaded from persistent storage. |
| `GetFilterExpressionTree` | Returns a read-only expression tree that represents this filter. |
| `ShowEditor` | Called by the host application to show an editor window for the filter. |

---

### `LayerFilterCollection`
> This .NET class wraps the AcArray ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Count` | Returns the number of objects in this collection. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Add(LayerFilter)` | Adds the object represented by value to this collection. |
| `Clear` | Removes all objects from the collection. |
| `Contains(LayerFilter)` | Returns a value indicating whether the collection contains an object that matches value. |
| `CopyTo(LayerFilter[], Int32)` | Copies objects in array to this collection. |
| `GetEnumerator` | Returns an enumerator object for this collection. |
| `Remove(LayerFilter)` | Removes the object represented by value from this collection. |

---

### `LayerFilterDisplayImages`
> This class encapsulates the information returned by the AcLyLayerFilter.getImages() ObjectARX function.

**Constructors:**

- `LayerFilterDisplayImages(IntPtr, Int32, Int32)` — This constructor initializes default values.

**Properties:**

| Property | Description |
|----------|-------------|
| `ImageIndex` | Zero-based index of the normal image in the image list. |
| `ImageListHandle` | Upon successful return this is set to the handle of the image list that contains the normal and s... |
| `SelectedImageIndex` | Zero-based index of the selected image in the image list. |

---

### `LayerFilterTree`
> This class encapsulates the root and current LayerFilter objects.

**Constructors:**

- `LayerFilterTree(LayerFilter, LayerFilter)` — Constructs the root and current nodes of the true.

**Properties:**

| Property | Description |
|----------|-------------|
| `Current` | Returns the number of objects in this tree. |
| `Root` | . |

---

### `LayerGroup`
> This .NET class wraps the AcLyLayerGroup ObjectARX class.

**Constructors:**

- `LayerGroup()` — Default constructor.

**Properties:**

| Property | Description |
|----------|-------------|
| `LayerIds` | . |

---

### `RelationalExpression`
> This .NET class wraps the AcLyRelExpr ObjectARX class.

**Properties:**

| Property | Description |
|----------|-------------|
| `Constant` | Returns a constant. |
| `Variable` | Returns the name of the variable. |

---

