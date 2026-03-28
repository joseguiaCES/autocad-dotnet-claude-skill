# ComponentModel

> Namespace: `Autodesk.AutoCAD.ComponentModel`  
> AutoCAD 2026 (net8.0)

---

### `IPropertyProvider`
> Provides access to optional or "per-instance" properties.

**Methods:**

| Method | Description |
|--------|-------------|
| `GetProperties(Object)` | Returns a collection of PropertyDescriptor objects based on a given object instance. |

---

### `ITypeDescriptor`
> This interface is implemented by TypeDescriptor and provides facilities for adding/removing PropertyDescriptors and IPropertyProviders.

**Properties:**

| Property | Description |
|----------|-------------|
| `HasPerInstancePropertyProviders` | Assesses of per-instance property providers exists or not. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddPerInstancePropertyProvider(IPropertyProvider)` | Adds the per instance property. |
| `AddProperty(PropertyDescriptor)` | Adds the property with the prop description. |
| `GetPerInstancePropertyProviders` | Returns the per-instance property providers as a read-only collection. |
| `ModifyPropertyCollection(PropertyDescriptorCollection, Object)` | Returns the final collection of all property descriptors including per-instance props. |
| `RemovePerInstancePropertyProvider(IPropertyProvider)` | Removes the specified PerInstancePropertyProvider object. |
| `RemoveProperty(PropertyDescriptor)` | Removes the Property. |

---

### `PropertyProviderAttribute`
> This attribute can be applied to a class and is used to associate IPropertyProvider objects with the target class.

**Constructors:**

- `PropertyProviderAttribute(Type)` — A constructor which creates a PropertyProviderAttribute of type type.

**Properties:**

| Property | Description |
|----------|-------------|
| `PropertyProviderType` | Accesses the type of the PropertProviderAttribute. |

---

### `TypeDescriptor`
> This class implements Autodesk.AutoCAD.ComponentModel Classes.ITypeDescriptor, which provides methods for adding/removing properties as well as adding and removing per-instance PropertyProviders.

**Constructors:**

- `TypeDescriptor(Type)` — Creates a new TypeDescriptor of type type.

**Properties:**

| Property | Description |
|----------|-------------|
| `HasPerInstancePropertyProviders` | Assesses of per-instance property providers exists or not. |

**Methods:**

| Method | Description |
|--------|-------------|
| `AddPerInstancePropertyProvider(IPropertyProvider)` | Adds a new per-instance property provider. |
| `AddProperty(PropertyDescriptor)` | Adds a new property. |
| `GetPerInstancePropertyProviders` | Returns a collection of the per instance property providers. |
| `ModifyPropertyCollection(PropertyDescriptorCollection, Object)` | Returns the final collection of all property descriptors including per-instance props. |
| `RemovePerInstancePropertyProvider(IPropertyProvider)` | Removes the PerInstancePropertyProvider. |
| `RemoveProperty(PropertyDescriptor)` | Removes the property. |

---

### `TypeManager`
> Manages a collection of TypeDescriptor objects.

**Properties:**

| Property | Description |
|----------|-------------|
| `Instance` | Accesses an instance of the TypeManager object. |

---

