# BatchTrace

Bread Production Batch Traceability System

## Prepared By

- Nour Jankeez – 240229103
- İmen Elinat – 240229015
- Zulfia Nazar Gul – 230229014

**University:** Kocaeli University  
**Department:** Software Engineering  
**Course:** Software Design Patterns  
**Instructor:** Mustafa Mohammed Saeed Ghaleb

## Project Overview

BatchTrace is a web-based system that tracks bread production
from raw material receiving to customer delivery. It aims to
improve batch traceability, data integrity, and production management.

## Main Features

- User authentication and role-based access control
- Supplier management
- Raw material and stock management
- Production order management
- Finished product batch management
- Quality inspections
- Customer and shipment management
- Forward and backward traceability
- QR code generation and lookup
- Customer complaint management
- Automatic quality-related notifications
- Supplier and customer correction history
- Data validation

## User Roles

- Administrator
- Production Staff
- Quality Control Staff
- Shipment Staff

## Technologies Used

| Component | Technology |
|---|---|
| Backend | C#, ASP.NET Core Web API (.NET 8) |
| Frontend | React, Vite |
| Database | SQLite |
| ORM | Entity Framework Core |
| Authentication | JWT |
| API Testing | Swagger UI |
| Automated Testing | xUnit |
| Development Environment | Visual Studio Code |

## System Architecture

BatchTrace uses a three-tier architecture:

- Presentation Layer: React
- Application Layer: ASP.NET Core Web API
- Data Layer: SQLite and Entity Framework Core

The frontend communicates with the backend through a REST API.

## Design Patterns

### Strategy Pattern

The Strategy Pattern separates forward and backward
traceability operations into different strategy classes.

### Observer Pattern

The Observer Pattern automatically notifies relevant staff
when a quality inspection fails.

## Project Structure

```text
BatchTrace/
├── backend/
│   └── BatchTrace.API/
├── frontend/
├── tests/
│   └── BatchTrace.Tests/
└── README.md
```

## Installation Requirements

Install the following software before running the project:

| Software | Version | Required |
|---|---|---|
| .NET SDK | 8.0 | Yes |
| Node.js | 24.x | Yes |
| npm | Included with Node.js | Yes |
| Visual Studio Code | Recent version | Optional |

Download links:

- .NET SDK: https://dotnet.microsoft.com/download/dotnet/8.0
- Node.js: https://nodejs.org/
- Visual Studio Code: https://code.visualstudio.com/

SQLite does not require a separate database server installation.

## Dependency Management

All project dependencies are defined in the existing project files.

| Component | Dependency File | Installation Command |
|---|---|---|
| Backend | BatchTrace.API.csproj | dotnet restore |
| Frontend | package.json / package-lock.json | npm ci |
| Tests | BatchTrace.Tests.csproj | dotnet restore |

Dependencies are downloaded automatically using these commands.
An internet connection is required during the initial installation.

A separate requirements.txt file is not required.

## Getting Started

1. Extract the project folder if it is provided as a ZIP file.
2. Open the BatchTrace folder in Visual Studio Code.
3. Follow the instructions for your operating system.
4. Keep the backend and frontend running in separate terminals.

The project includes an existing SQLite database containing
demonstration accounts and sample production records.

Keep the database file in its original location.

## Windows Setup

### Step 1 - Verify Software Installation

Open PowerShell or the Visual Studio Code terminal.

Run the following commands:

```powershell
dotnet --version
node --version
npm --version
```

If a command is not recognized, install the corresponding
software and restart the terminal.

### Step 2 - Install Backend Dependencies

From the BatchTrace root directory:

```powershell
cd backend/BatchTrace.API
dotnet restore
```

### Step 3 - Configure JWT

Generate and store a local JWT secret key:

```powershell
dotnet user-secrets set "Jwt:Key" ([guid]::NewGuid().ToString("N") + [guid]::NewGuid().ToString("N"))
```

This configuration is required on each new computer because
local user secrets are not included in the project folder.

### Step 4 - Configure Administrator Password

Configure the administrator setup password:

```powershell
dotnet user-secrets set "Admin:Password" "BatchTrace2026!"
```

This configuration is intended for administrator initialization.
It does not necessarily change an existing administrator password.

### Step 5 - Start the Backend

```powershell
dotnet run --launch-profile http
```

The backend should be available at:

http://localhost:5214

Swagger UI:

http://localhost:5214/swagger

Keep this terminal running.

### Step 6 - Start the Frontend

Open a new terminal in the BatchTrace root directory.

```powershell
cd frontend
npm ci
npm run dev
```

Open the following address in your web browser:

http://localhost:5173

## macOS Setup

### Step 1 - Verify Software Installation

Open Terminal or the Visual Studio Code terminal.

Run the following commands:

```bash
dotnet --version
node --version
npm --version
```

If a command is not recognized, install the corresponding
software and restart the terminal.

### Step 2 - Install Backend Dependencies

From the BatchTrace root directory:

```bash
cd backend/BatchTrace.API
dotnet restore
```

### Step 3 - Configure JWT

Generate and store a local JWT secret key:

```bash
dotnet user-secrets set "Jwt:Key" "$(openssl rand -hex 32)"
```

This configuration is required on each new computer because
local user secrets are not included in the project folder.

### Step 4 - Configure Administrator Password

Configure the administrator setup password:

```bash
dotnet user-secrets set "Admin:Password" "BatchTrace2026!"
```

This configuration is intended for administrator initialization.
It does not necessarily change an existing administrator password.

### Step 5 - Start the Backend

```bash
dotnet run --launch-profile http
```

The backend should be available at:

http://localhost:5214

Swagger UI:

http://localhost:5214/swagger

Keep this terminal running.

### Step 6 - Start the Frontend

Open a new terminal in the BatchTrace root directory.

```bash
cd frontend
npm ci
npm run dev
```

Open the following address in your web browser:

http://localhost:5173

## Application URLs

| Application | URL |
|---|---|
| Frontend | http://localhost:5173 |
| Backend API | http://localhost:5214 |
| Swagger UI | http://localhost:5214/swagger |

Both the backend and frontend must be running at the same time.

## Demo User Accounts

The existing database contains accounts for all four user roles.

| Role | Email | Password |
|---|---|---|
| Administrator | admin@batchtrace.com | BatchTrace2026! |
| Production Staff | production@batchtrace.com | Production2026! |
| Quality Control Staff | quality@batchtrace.com | QualityControl2026! |
| Shipment Staff | shipment@batchtrace.com | Shipment2026! |

These accounts are provided for local testing and demonstration
purposes only.

Users can log in with different accounts to test role-based
access permissions and system functionality.

## Database

BatchTrace uses SQLite as its relational database.

The database file is located in the backend project directory:

```text
backend/BatchTrace.API/batchtrace.db
```

The existing database contains demonstration users and sample
system records.

Do not delete or replace this file if you want to use the
provided accounts and sample data.

No separate database server is required.

## Using the Application

The main system workflow is:

1. Log in using one of the demonstration accounts.
2. Register suppliers and raw material batches.
3. Create production orders and select raw materials.
4. Complete production and register finished product batches.
5. Perform quality inspections.
6. Register customers and create shipments for approved batches.
7. Perform forward or backward traceability operations.
8. Manage customer complaints and notifications.

Available operations depend on the assigned user role.

## Running Automated Tests

The project includes four unit tests and six integration tests
implemented using xUnit.

From the BatchTrace root directory, run:

```bash
dotnet restore tests/BatchTrace.Tests/BatchTrace.Tests.csproj
dotnet test tests/BatchTrace.Tests/BatchTrace.Tests.csproj
```

These commands can be used on both Windows and macOS.

Integration tests use separate in-memory SQLite databases.
They do not modify the existing application database.

### Test Results

| Test Type | Total | Passed | Failed |
|---|---:|---:|---:|
| Unit Tests | 4 | 4 | 0 |
| Integration Tests | 6 | 6 | 0 |
| Total | 10 | 10 | 0 |

All 10 automated tests passed successfully in the recorded
test run, with no failed or skipped tests.

Manual interface tests and Swagger API tests were also performed.

## Troubleshooting

### Required Commands Are Not Recognized

Make sure .NET 8 SDK and Node.js are installed correctly.
Restart the terminal after installation.

### JWT Key Is Missing

Run the JWT configuration command provided for your operating
system from the backend/BatchTrace.API directory.

### Backend Connection Error

Make sure the backend is running at:

http://localhost:5214

Make sure both the backend and frontend are running.

### Frontend Dependency Error

From the frontend directory, run:

```bash
npm ci
```

### PowerShell npm Execution Error

If PowerShell blocks the npm script, use:

```powershell
npm.cmd ci
npm.cmd run dev
```

Alternatively, use Command Prompt.

### Port Already in Use

Stop any other application using port 5214 or 5173,
then restart the corresponding BatchTrace application.

### Login Error

Check the email address and password.

Make sure the original SQLite database file is included
in the backend project directory.

### Stopping the Application

Press Ctrl+C in both the backend and frontend terminals.

## Project Documentation

- Software Requirements Specification (SRS)
- Software Design Document (SDD)
- Test Report
- AI Usage Report

## Security Notice

The provided user accounts and passwords are intended only
for local demonstration and academic evaluation.

JWT secret keys are stored locally using .NET User Secrets
and should not be shared.

The application should not be exposed publicly using
the demonstration credentials.