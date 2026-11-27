# Value Types vs Reference Types in C#

## 1. Introduction

C# has two main categories of types:

- Value Types
- Reference Types

They differ in how data is copied when one variable is assigned to another.

## 2. Value Types

Value types store their data directly.

Examples:
- `int` – Employee ID
- `decimal` – Employee salary
- `bool` – True or false
- `char` – Single character
- `DateTime` – Employee joining date
- `struct` – Custom value type

### Example

```csharp
int originalSalary = 50000;
int copiedSalary = originalSalary;

copiedSalary = 90000;

Console.WriteLine(originalSalary); // 50000
Console.WriteLine(copiedSalary);  // 90000
```

**Explanation:**

When we copy a value type, the value is copied independently. Changing the copied variable does not affect the original variable.

## 3. Reference Types

Reference types store a reference to an object.

Examples:
- `Employee` – Employee class
- `string` – Employee name
- `List<Employee>` – Employee collection
- `class` – Custom reference type
- `array` – Collection of elements

### Example

```csharp
Employee emp1 = new Employee();
Employee emp2 = emp1;

emp2.BaseSalary = 120000m;

Console.WriteLine(emp1.BaseSalary); // 120000
Console.WriteLine(emp2.BaseSalary); // 120000
```

**Explanation:**

Both `emp1` and `emp2` refer to the same Employee object.

When we modify the employee through `emp2`, the change is visible through `emp1` as well.

## 4. Creating an Independent Copy

To create a separate employee object, we can use the `ShallowCopy()` method available in our application.

```csharp
Employee emp3 = emp1.ShallowCopy();

emp3.BaseSalary = 75000m;

Console.WriteLine(emp1.BaseSalary); // 120000
Console.WriteLine(emp3.BaseSalary); // 75000
```

Here, `emp3` refers to a different Employee object.


## 5. Difference Between Copying Value Types and Reference Types

### Value Types

When we assign one value-type variable to another, the value is copied.

```csharp
int number1 = 10;
int number2 = number1;

number2 = 20;

Console.WriteLine(number1); // 10
Console.WriteLine(number2); // 20
```

**Explanation:**

`number1` and `number2` have separate values. Changing one variable does not affect the other.

### Reference Types

When we assign one reference-type variable to another, both variables refer to the same object.

```csharp
Employee emp1 = new Employee();
emp1.BaseSalary = 50000m;

Employee emp2 = emp1;

emp2.BaseSalary = 90000m;

Console.WriteLine(emp1.BaseSalary); // 90000
Console.WriteLine(emp2.BaseSalary); // 90000
```

**Explanation:**

`emp1` and `emp2` refer to the same Employee object. Changing the object's property through either variable affects the same object.

### Key Difference

- **Value types:** Copying creates an independent value.
- **Reference types:** Copying a reference can make both variables refer to the same object.