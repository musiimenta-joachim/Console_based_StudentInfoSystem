# Student Information Management System (SIMS)

## Overview
A comprehensive C# console application for managing students, lecturers, courses, departments, and enrollments at the University of Saint Joseph Mbarara. This system demonstrates advanced object-oriented programming principles including inheritance, polymorphism, interfaces, encapsulation, and composition.

## Project Structure
```
SIMS/
├── Interfaces/
│   └── IReportable.cs         # Interface for report generation
├── Models/
│   ├── Person.cs              # Abstract base class
│   ├── Student.cs             # Inherits Person, implements IReportable
│   ├── Lecturer.cs            # Inherits Person
│   ├── Course.cs              # Implements IReportable
│   ├── Department.cs          # Department management
│   ├── Enrollment.cs          # Links students and courses
│   ├── Grade.cs               # Enum for student grades (A, B, C, D, F)
│   └── Term.cs                # Struct for academic terms
├── Services/
│   └── StudentManagementService.cs  # Business logic and data management
└── Program.cs                 # Main entry point with menu interface
```

## Key OOP Principles Demonstrated

### 1. Inheritance
- `Person` abstract class serves as base for `Student` and `Lecturer`
- Both classes inherit common properties (Id, Name, Email) and methods

### 2. Polymorphism
- `GetDetails()` and `GetRole()` methods are overridden in derived classes
- Demonstrates runtime polymorphism through virtual/override methods

### 3. Encapsulation
- All classes use private fields with public properties
- Controlled access to internal data through getters/setters

### 4. Interfaces
- `IReportable` interface implemented by `Student` and `Course`
- Provides consistent report generation across different entities

### 5. Composition & Aggregation
- `Enrollment` class composes `Student`, `Course`, and `Term`
- `Department` aggregates `Course` and `Lecturer` objects

### 6. Custom Types
- `Grade` enum: A, B, C, D, F
- `Term` struct: Year and Semester

## Features
- Add and manage students, lecturers, and courses
- Enroll students in courses with term information
- Assign grades and calculate GPA
- Generate comprehensive reports for students and courses
- Menu-driven console interface with input validation
- In-memory data storage
- Pre-seeded sample data for testing

## Assignment Requirements Coverage
- ✅ (a) Abstract Person class with Id, Name, Email
- ✅ (b) Core classes with private fields and methods
- ✅ (c) Encapsulation with properties
- ✅ (d) Default and parameterized constructors
- ✅ (e) Inheritance and polymorphism demonstration
- ✅ (f) IReportable interface implementation
- ✅ (g) Grade enum and Term struct integration
- ✅ (h) Menu-driven interface with input validation
- ✅ (i) XML documentation and best practices

## Technology Stack
- .NET 8.0
- C# console application
- In-memory data storage

## Recent Changes
- [2025-10-29] Initial project creation with all required components
- [2025-10-29] Implemented complete OOP hierarchy and relationships
- [2025-10-29] Added menu-driven console interface with sample data
