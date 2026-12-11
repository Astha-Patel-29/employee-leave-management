# Employee Leave Management System

A full-stack web application to manage employees, departments, leave requests and attendance, with role-based access for Admin and Employee.

## Features
- JWT-based authentication with role-based access (Admin and Employee)
- Employee and department management
- Leave application with approval/rejection workflow
- Leave history for employees
- Attendance marking and attendance history

## Tech Stack
- **Backend:** ASP.NET Core Web API
- **Frontend:** Angular
- **Database:** PostgreSQL
- **Authentication:** JWT

## Project Structure
```
Backend/EmployeeLeaveManagementAPI     -> ASP.NET Core Web API
Frontend/EmployeeLeaveManagementAngular -> Angular application
```

## How to Run

### Prerequisites
- .NET SDK
- Node.js and Angular CLI
- PostgreSQL

### Backend
1. Open `Backend/EmployeeLeaveManagementAPI/appsettings.json`
2. Update the PostgreSQL connection string and the JWT key with your own values
3. Run:
```
cd Backend/EmployeeLeaveManagementAPI
dotnet run
```

### Frontend
```
cd Frontend/EmployeeLeaveManagementAngular
npm install
ng serve
```
Open `http://localhost:4200` in your browser.


## Author
Astha Patel
