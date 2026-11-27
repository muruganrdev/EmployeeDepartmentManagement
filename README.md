# EmployeeDepartmentManagement

A beginner-friendly C# console application built for **Week 1 – Day 1: C# Fundamentals**, implementing an in-memory **Employee and Department Management System**.

---

## Project Overview

This application lets you view, add, and search employee records in memory while demonstrating core C# fundamentals: variables, types, control flow, methods, collections, string handling, input validation, and exception handling.

---

## Prerequisite

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

---

## Restore, Build, Test, and Run

Run these commands from the repository root:

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project src/EmployeeDepartmentManagement.App
```

---

## Basic Project Structure

```text
EmployeeDepartmentManagement/
├── EmployeeDepartmentManagement.sln
├── README.md
├── src/
│   ├── EmployeeDepartmentManagement.Core/   # Domain models & interfaces
│   └── EmployeeDepartmentManagement.App/    # Console application (Program.cs)
├── tests/
│   └── EmployeeDepartmentManagement.Tests/  # xUnit unit tests
└── docs/
    └── Week-1/Day-1/                        # Day 1 notes & LeetCode 1929
```

---

## 3 Console Input / Output Examples

### 1. View All Employees (Menu Option `1`)
**Input:**
```text
Enter your selection (1-9, 7/10 to Exit): 1
```
**Output:**
Displays the formatted table of all seeded employees in memory (ID, Name, Department, Type, and Salary).

### 2. Add a New Employee (Menu Option `2`)
**Input:**
```text
Enter your selection (1-9, 7/10 to Exit): 2
```
Then follow the prompts to enter the employee's name, department, employment type, and salary.
**Output:**
Validates the inputs and confirms that the new employee has been added to the in-memory list.

### 3. Search Employee by ID (Menu Option `3`)
**Input:**
```text
Enter your selection (1-9, 7/10 to Exit): 3
```
Then enter an employee ID (e.g., `1`, or `999` for a non-existent ID).
**Output:**
Displays the matching employee's details, or a friendly not-found message if the ID does not exist.

---

## Value vs Reference Types

- **Value Types** (e.g., `int`, `decimal`, `bool`, `struct`) store their data directly on the stack (or inline). Copying a value type creates an independent copy.
- **Reference Types** (e.g., `class`, `string`, `List<T>`, `Employee`) store a reference on the stack pointing to the object on the managed heap. Copying a reference points to the same object unless explicitly cloned.

---

## LeetCode 1929: Concatenation of Array

- **Solution file:** [ConcatenationOfArray.cs](docs/Week-1/Day-1/ConcatenationOfArray.cs)
- **Notes:** [LeetCode-Notes.md](docs/Week-1/Day-1/LeetCode-Notes.md)

To run or test it, compile and execute it with `dotnet` or run the unit tests in `tests/EmployeeDepartmentManagement.Tests`.

---

## Known Limitation

- **In-memory storage only:** All employee and department records are stored in memory during execution. Any changes made while running the console app are lost when the application exits.
