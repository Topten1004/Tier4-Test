# Patient Test Manager

A desktop application built with WPF (Windows Presentation Foundation) in C# for managing patients and their associated medical tests. The application uses SQLite as the database and provides a user-friendly interface for CRUD operations and reporting.

## Features

- **Patient Management**: Add, edit, and delete patients with their basic information (Name, Date of Birth, Gender)
- **Test Management**: Add, edit, and delete medical tests for selected patients
- **Data Validation**: Input validation for required fields, dates, and numeric values
- **Error Handling**: Graceful error handling with user-friendly messages
- **Reporting**: Generate reports showing patient statistics with date range filtering
- **CSV Export**: Export reports to CSV format

## Requirements

- .NET 8.0 SDK or later
- Windows OS (WPF is Windows-only)
- Visual Studio 2022 or later (or any IDE that supports .NET 8.0)

## Setup Instructions

1. **Clone or download the repository**

2. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

3. **Build the project**
   ```bash
   dotnet build
   ```

4. **Run the application**
   ```bash
   dotnet run --project Tier4/Tier4.csproj
   ```
   
   Or simply run the executable from:
   ```
   Tier4/bin/Debug/net8.0-windows/Tier4.exe
   ```

## Database

The application uses SQLite database. The database file (`PatientTestManager.db`) will be automatically created in the application's directory when you first run the application.

### Database Schema

**Patient Table:**
- `Id` (INTEGER, Primary Key, Auto-increment)
- `Name` (TEXT, Not Null)
- `DateOfBirth` (DATE, Not Null)
- `Gender` (TEXT, Not Null)

**Test Table:**
- `Id` (INTEGER, Primary Key, Auto-increment)
- `PatientId` (INTEGER, Foreign Key to Patient.Id, Not Null)
- `TestName` (TEXT, Not Null)
- `TestDate` (DATE, Not Null)
- `Result` (NUMERIC, Not Null)
- `IsWithinThreshold` (INTEGER, Not Null, 0 or 1)

The relationship between Patient and Test is enforced with a foreign key constraint with CASCADE delete (deleting a patient will delete all associated tests).

## Usage

1. **Adding a Patient:**
   - Click the "Add Patient" button
   - Fill in the patient's name, date of birth, and gender
   - Click "Save"

2. **Editing a Patient:**
   - Select a patient from the list
   - Click "Edit Patient"
   - Modify the information
   - Click "Save"

3. **Deleting a Patient:**
   - Select a patient from the list
   - Click "Delete Patient"
   - Confirm the deletion (this will also delete all associated tests)

4. **Adding a Test:**
   - Select a patient from the list
   - Click "Add Test"
   - Fill in the test name, date, result, and whether it's within threshold
   - Click "Save"

5. **Editing a Test:**
   - Select a patient and then a test
   - Click "Edit Test"
   - Modify the information
   - Click "Save"

6. **Deleting a Test:**
   - Select a patient and then a test
   - Click "Delete Test"
   - Confirm the deletion

7. **Generating a Report:**
   - Click "Generate Report"
   - Select the date range (From Date and To Date)
   - Click "Generate Report"
   - The report will show:
     - Patient ID
     - Patient Name
     - Total number of tests for the patient within the date range
     - Percentage of tests within threshold
   - You can export the report to CSV by clicking "Export to CSV"

## Project Structure

```
Tier4/
├── Models/              # Data models (Patient, Test, ReportRow)
├── Database/            # Database initialization and helper classes
├── DataAccess/          # Repository classes for CRUD operations
├── Dialogs/             # Dialog windows (PatientDialog, TestDialog, ReportDialog)
├── MainWindow.xaml      # Main UI window
└── App.xaml             # Application entry point
```

## Technical Details

- **Framework**: .NET 8.0
- **UI Framework**: WPF (Windows Presentation Foundation)
- **Database**: SQLite
- **Data Access**: Plain SQL with parameterized queries (no ORM)
- **Architecture**: Repository pattern for data access

## Notes

- All SQL queries use parameterized statements to prevent SQL injection
- The database is automatically initialized on first run
- Date formats are handled consistently (yyyy-MM-dd for SQLite)
- Error messages are displayed to the user for all database operations

