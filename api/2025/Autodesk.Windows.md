# Autodesk.Windows

> Namespace: `Autodesk.Windows`
> AutoCAD 2025 (net8.0)

---

### `DisplayDeviceInfo`
> Provides information about a display device on current system.

---

### `DoubleFuzzyComparer`1`
> Provides a base class for implementations of the interface with a tolerance represented by a double value.

---

### `DpiValueComparer`
> Compares two objects.

---

### `ScaleFactor`
> Represents a scale factor.

**Constructors:**

- `ScaleFactor(Double)` — Initializes a new instance of the structure.

**Properties:**

| Property | Description |
|----------|-------------|
| `One` | Gets a scale factor whose value is equal to one. |
| `Zero` | Gets a scale factor whose value is equal to zero. |

**Methods:**

| Method | Description |
|--------|-------------|
| `CompareTo(ScaleFactor)` | Compares this instance to another and returns an indication of their relative values. |
| `Equals(ScaleFactor)` | Returns a value indicating whether this instance and another represent the same value. |
| `Equals(Object)` | Returns a value indicating whether this instance is equal to a specified object. |
| `GetHashCode` | Returns the hash code for this instance. |
| `op_Division(Double, ScaleFactor)` | Restores a scaled value back to its original value. |
| `op_Division(Single, ScaleFactor)` | Restores a scaled value back to its original value. |
| `op_Division(Int32, ScaleFactor)` | Restores a scaled value back to its original value. |
| `op_Division(Int64, ScaleFactor)` | Restores a scaled value back to its original value. |
| `op_Division(Int16, ScaleFactor)` | Restores a scaled value back to its original value. |
| `op_Equality(ScaleFactor, ScaleFactor)` | Returns a value that indicates whether two specified scale factors are equal. |
| `op_Explicit(Double)~ScaleFactor` | Converts the double-precision floating-point number to the equivalent scale factor. |
| `op_Explicit(ScaleFactor)~Double` | Converts the scale factor to the equivalent double-precision floating-point number. |
| `op_GreaterThan(ScaleFactor, ScaleFactor)` | Returns a value that indicates whether a scale factor is greater than another. |
| `op_GreaterThanOrEqual(ScaleFactor, ScaleFactor)` | Returns a value that indicates whether a scale factor is greater than or equal to another. |
| `op_Inequality(ScaleFactor, ScaleFactor)` | Returns a value that indicates whether two specified scale factors are not equal. |
| `op_LessThan(ScaleFactor, ScaleFactor)` | Returns a value that indicates whether a scale factor is less than another. |
| `op_LessThanOrEqual(ScaleFactor, ScaleFactor)` | Returns a value that indicates whether a scale factor is less than or equal to another. |
| `op_Multiply(Double, ScaleFactor)` | Scales . |
| `op_Multiply(Single, ScaleFactor)` | Scales . |
| `op_Multiply(Int32, ScaleFactor)` | Scales . |
| `op_Multiply(Int64, ScaleFactor)` | Scales . |
| `op_Multiply(Int16, ScaleFactor)` | Scales . |
| `Scale(Double, ScaleFactorAction, ScaleFactorRounding)` | Applies the scale factor to . |
| `Scale(Single, ScaleFactorAction, ScaleFactorRounding)` | Applies the scale factor to . |
| `Scale(Int32, ScaleFactorAction, ScaleFactorRounding)` | Applies the scale factor to . |
| `Scale(Int64, ScaleFactorAction, ScaleFactorRounding)` | Applies the scale factor to . |
| `Scale(Int16, ScaleFactorAction, ScaleFactorRounding)` | Applies the scale factor to . |
| `ToDouble` | Converts the scale factor to the equivalent double-precision floating-point number. |
| `ToInt32(ScaleFactorRounding)` | Converts the scale factor to an equivalent 32-bit signed integer. |
| `ToSingle(ScaleFactorRounding)` | Converts the scale factor to an equivalent single-precision floating-point number. |
| `ToString` | Converts the scale factor to its equivalent string representation, using the conventions of the i... |

---

### `ScaleFactor2D`
> Represents an x and y pair of scale factors in two-dimensional space.

**Constructors:**

- `ScaleFactor2D(Double)` — Initializes a new instance of the structure.
- `ScaleFactor2D(ScaleFactor)` — Initializes a new instance of the structure.
- `ScaleFactor2D(Double, Double)` — Initializes a new instance of the structure.
- `ScaleFactor2D(ScaleFactor, ScaleFactor)` — Initializes a new instance of the structure.

**Properties:**

| Property | Description |
|----------|-------------|
| `One` | Gets a scale factor whose two components are equal to one. |
| `X` | Gets the X component of the scale factor. |
| `Y` | Gets the Y component of the scale factor. |
| `Zero` | Gets a scale factor whose two components are equal to zero. |

**Methods:**

| Method | Description |
|--------|-------------|
| `Equals(ScaleFactor2D)` | Returns a value indicating whether this instance and another represent the same value. |
| `Equals(Object)` | Returns a value indicating whether this instance is equal to a specified object. |
| `GetHashCode` | Returns the hash code for this instance. |
| `op_Equality(ScaleFactor2D, ScaleFactor2D)` | Returns a value that indicates whether two specified scale factors are equal. |
| `op_Explicit(Double)~ScaleFactor2D` | Converts the double-precision floating-point number to the equivalent scale factor. |
| `op_Explicit(ScaleFactor)~ScaleFactor2D` | Converts the to the equivalent . |
| `op_Explicit(ScaleFactor2D)~Double` | Converts the scale factor to the equivalent double-precision floating-point number. |
| `op_Explicit(ScaleFactor2D)~ScaleFactor` | Converts the to the equivalent . |
| `op_Inequality(ScaleFactor2D, ScaleFactor2D)` | Returns a value that indicates whether two specified scale factors are not equal. |
| `ToDouble(ScaleFactorReduction)` | Converts the scale factor to the equivalent double-precision floating-point number. |
| `ToScaleFactor(ScaleFactorReduction)` | Converts the scale factor to the equivalent . |
| `ToString` | Converts the scale factor to its equivalent string representation, using the conventions of the i... |

---

### `ScaleFactorAction`
> Specifies the action to take when applying a scale factor to a value.

**Fields:**

| Field | Description |
|-------|-------------|
| `Restore` | Restores a scaled value back to its original value, which is a division operation. |
| `Scale` | Scales the value, which is a multiplication operation. |

---

### `ScaleFactorReduction`
> Specifies the action to take when converting a scale factor to a lower-dimensional one.

**Fields:**

| Field | Description |
|-------|-------------|
| `Average` | The result is the average of components. |
| `Max` | The result is the larger of components. |
| `Min` | The result is the smaller of components. |
| `X` | The result is the X component. |
| `Y` | The result is the Y component. |

---

### `ScaleFactorRounding`
> Specifies mathematical rounding performed when applying a scale factor to a value or when converting a scale factor to another type.

**Fields:**

| Field | Description |
|-------|-------------|
| `Ceiling` | The result is the smallest integer that is greater than or equal to the value. |
| `Floor` | The result is the largest integer that is less than or equal to the value. |
| `None` | No rounding performed. |
| `RoundAwayFromZero` | When the result is halfway between two others, it is rounded toward the nearest value that is awa... |
| `RoundToEven` | When the result is halfway between two others, it is rounded toward the nearest even value. |
| `Truncate` | The result is the integral part of the value. |

---

