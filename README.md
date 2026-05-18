# DVLD Management System

A full-featured desktop application that simulates a real-world Driving & Vehicle License Department (DVLD) management system.

The project was built using C#, WinForms, SQL Server, and a classic 3-Tier Architecture approach to manage driving license workflows, applications, tests, drivers, and licensing services.

This system focuses heavily on business logic implementation, workflow validation, database design, and modular desktop application architecture.

---

# Overview

The DVLD Management System is designed to digitize and automate the operations of a driving license department.

The system handles the complete lifecycle of driving license services including:

- First-time license issuing
- License renewal
- Replacement for lost or damaged licenses
- International license issuing
- Detained license management
- Test scheduling and retakes
- Driver and people management
- User and permissions management

The project follows a workflow-driven architecture where every operation is validated according to real-world business rules and licensing requirements.

---

# Key Features

## People Management

- Add new people
- Update person information
- Delete people
- Search by National Number
- Store personal information and images
- Prevent duplicate national numbers

## Users Management

- Add system users
- Update users
- Change passwords
- Activate / deactivate accounts
- Link users to people records
- Permissions-based system access

## License Applications

- Create local driving license applications
- Manage application types
- Track application status
- Prevent duplicate active applications
- Link applications to applicants

## Test Management

- Schedule vision tests
- Schedule written tests
- Schedule street tests
- Retake failed tests
- Prevent duplicate active appointments
- Store test results and notes

## License Issuing

- Issue licenses after passing all required tests
- Validate age restrictions by license class
- Generate official driver records
- Store license issue reasons and expiration dates

## License Renewal

- Renew expired licenses
- Validate renewal conditions
- Generate renewed licenses with updated expiration dates

## Replacement Services

- Replace lost licenses
- Replace damaged licenses
- Preserve license history records

## Detained Licenses

- Detain licenses
- Store fine fees and detention details
- Release detained licenses
- Track detention history

## International Licenses

- Issue international driving licenses
- Restrict issuing to eligible local licenses only
- Prevent duplicate active international licenses

## Driver History

- View driver license history
- View all issued licenses
- Track previous license records

---

# System Workflow

The project implements a sequential workflow-based licensing process.

```text
Person
   ↓
License Application
   ↓
Vision Test
   ↓
Written Test
   ↓
Street Test
   ↓
License Issuing
   ↓
Renewal / Replacement / Detention
   ↓
International License
```

The workflow enforces strict business validation rules before moving to the next stage.

---

# Business Rules

The system applies multiple real-world business constraints, including:

- Applicants must meet minimum age requirements
- Applicants cannot own two active licenses of the same class
- Applicants must pass all required tests before license issuing
- Tests must be completed sequentially
- Duplicate active applications are not allowed
- Duplicate active test appointments are not allowed
- International licenses require a valid active local license
- Expired licenses only can be renewed
- Detained licenses cannot be replaced or renewed before release

---

# Architecture

The project follows a classic 3-Tier Architecture:

```text
Presentation Layer
        ↓
Business Logic Layer
        ↓
Data Access Layer
        ↓
SQL Server Database
```

## Presentation Layer

Responsible for:

- WinForms UI
- User interactions
- Form validation
- User controls
- Navigation

## Business Logic Layer

Responsible for:

- Business rules
- Workflow validation
- Data processing
- Domain models
- Application logic

## Data Access Layer

Responsible for:

- SQL Server communication
- CRUD operations
- Data retrieval
- Query execution
- Database transactions

---

# Technologies Used

- C#
- .NET Framework
- WinForms
- SQL Server
- ADO.NET
- 3-Tier Architecture
- Object-Oriented Programming (OOP)
- User Controls
- DataTables
- Regex Validation

---

# Database Design

The database was designed using a relational structure that models the complete DVLD workflow.

Main entities include:

- People
- Users
- Drivers
- Applications
- Application Types
- License Classes
- Licenses
- Local Driving License Applications
- International Licenses
- Test Appointments
- Tests
- Detained Licenses

The project also implements:

- Primary Keys
- Foreign Keys
- Relational Integrity
- Workflow-based entity relationships

---

# Project Structure

```text
DVLD/
│
├── DVLD                    # Presentation Layer
├── DVLD_Business           # Business Logic Layer
├── DVLD_DataAccess         # Data Access Layer
│
├── Applications
├── Drivers
├── Licenses
├── People
├── Tests
├── Users
├── Controls
│
└── Database
```

---

# Reusable Components

The project uses reusable WinForms User Controls to improve maintainability and reduce duplicated UI logic.

Examples:

- ctrlApplicationBasicInfo
- ctrlDrivingLicenseApplicationInfo
- ctrlDriverLicenseInfoWithFilter
- ctrlPersonCardWithFilter
- ctrlDriverLicenses

---

# Screenshots

## Login Screen

(Add Screenshot Here)

## Main Dashboard

(Add Screenshot Here)

## People Management

(Add Screenshot Here)

## Local License Applications

(Add Screenshot Here)

## Test Scheduling

(Add Screenshot Here)

## License Issuing

(Add Screenshot Here)

## International Licenses

(Add Screenshot Here)

## Detained Licenses

(Add Screenshot Here)

---

# Security Notes

This project was developed primarily for educational and architectural learning purposes.

Current limitations:

- Passwords are stored without production-grade hashing
- No advanced authentication framework
- No encryption layer
- No dependency injection container

Future versions may improve these aspects.

---

# Future Improvements

- Implement password hashing
- Add role-based authorization system
- Implement Repository Pattern
- Add Dependency Injection
- Add async database operations
- Improve UI/UX
- Add reporting system
- Add export functionality
- Add unit testing
- Migrate to ASP.NET Core APIs
- Implement Clean Architecture

---

# Learning Outcomes

This project helped strengthen practical understanding of:

- Layered architecture
- Desktop application engineering
- SQL Server database design
- Business workflow implementation
- OOP principles
- Separation of concerns
- Relational database modeling
- Enterprise application structure

---

# Author

Hisham Elramy

---

# Disclaimer

This project was developed as an educational software engineering project inspired by real-world DVLD workflows and licensing systems.
