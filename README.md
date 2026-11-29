# RPA Tuition Classes - Fees Management System

A complete, modern, responsive, and user-friendly Fees Management System built with ASP.NET Core MVC for RPA Tuition Classes. This system is exclusively designed for teachers to manage students, fees, payments, receipts, and reports from a single dashboard.

## Features

### 1. Teacher Authentication
- Secure login with username and password
- Password hashing using BCrypt
- Session management
- Change password functionality
- Logout functionality

### 2. Dashboard
- Total Students count
- Active Students count
- Total Fees overview
- Total Fees Collected
- Pending Fees
- Today's Collection
- Monthly Collection
- Interactive charts (Chart.js):
  - Monthly Fee Collection
  - Pending vs Paid Fees
  - Class-wise Student Distribution
- Recent Payments
- Recent Admissions
- Upcoming Fee Due Dates

### 3. Student Management
- Add new students
- Edit student details
- Delete students
- Search students
- View student profiles
- View student payment history
- Fields: Student ID, Name, Parent Name, Mobile, Address, School, Standard, Subject, Admission Date, Monthly Fees, Academic Year, Status

### 4. Class Management
- Create classes (1st to 12th)
- Assign subjects to classes
- Set class-wise monthly fees
- View class-wise students
- Manage class status (Active/Inactive)

### 5. Fees Management
- Set monthly tuition fees
- Set admission fees
- Set examination fees
- Set additional charges
- Apply discounts
- Track monthly fees
- Track previous balances
- Manage partial payments
- Calculate remaining fees automatically

### 6. Collect Fees
- Search students
- Select student
- Display student details
- Display total fees
- Display previous payments
- Display pending balance
- Enter payment amount
- Select payment method (Cash, UPI, Google Pay, PhonePe, Bank Transfer)
- Enter transaction reference
- Save payment
- Generate PDF receipt automatically

### 7. Payment History
- View all payment receipts
- Search by student name or receipt number
- Filter by payment method and date range
- Download PDF receipts
- Print receipts
- Export to Excel

### 8. PDF Receipt Generation
- Professional receipt format
- Includes: Receipt Number, Payment Date, Student Details, Fee Details, Payment Details, Teacher Signature
- Download as PDF
- Print functionality
- Unique automatic receipt numbers

### 9. Pending Fees
- View all pending fees
- View overdue fees
- Status indicators (Paid, Partially Paid, Pending, Overdue)
- WhatsApp integration for fee reminders
- Collect fees directly from pending list

### 10. Reports
- Daily Collection Report
- Weekly Collection Report
- Monthly Collection Report
- Yearly Collection Report
- Student-wise Fees Report
- Class-wise Fees Report
- Pending Fees Report
- Payment Method Report
- Export to PDF and Excel

### 11. WhatsApp Integration
- One-click WhatsApp reminder button
- Pre-filled message template
- Uses parent's registered mobile number
- Customizable message template in settings

### 12. Settings
- Update tuition class name
- Update address
- Update contact number
- Update email address
- Set academic year
- Set monthly fee due date
- Configure receipt number prefix
- Set currency symbol
- Customize WhatsApp message template
- Change password

## Technology Stack

### Frontend
- HTML5
- CSS3
- Bootstrap 5
- JavaScript
- Chart.js
- Font Awesome

### Backend
- ASP.NET Core MVC (.NET 8.0)
- C#

### Database
- Microsoft SQL Server
- Entity Framework Core 8.0

### Libraries
- BCrypt.Net-Next (Password hashing)
- iTextSharp (PDF generation)
- ClosedXML (Excel export)

## Prerequisites

- Visual Studio 2022 or later
- .NET 8.0 SDK
- SQL Server (LocalDB or SQL Server Express)
- Git (optional)

## Installation Steps

### 1. Clone or Download the Project

```bash
git clone <repository-url>
cd "Fees Management System"
```

Or download and extract the ZIP file.

### 2. Open in Visual Studio

1. Launch Visual Studio 2022
2. Click "Open a project or solution"
3. Navigate to the project folder
4. Select `FeesManagementSystem.csproj`
5. Click "Open"

### 3. Restore NuGet Packages

Visual Studio will automatically restore packages when you open the project. If not:

1. Right-click on the project in Solution Explorer
2. Select "Restore NuGet Packages"
3. Wait for the restoration to complete

Or using Package Manager Console:

```powershell
Update-Package -reinstall
```

### 4. Configure Database Connection

The default connection string uses LocalDB. If you want to use a different SQL Server instance:

1. Open `appsettings.json`
2. Modify the `DefaultConnection` string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=FeesManagementDB;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

For SQL Server with username/password:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=FeesManagementDB;User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;MultipleActiveResultSets=true"
  }
}
```

### 5. Build the Project

1. In Visual Studio, press `Ctrl+Shift+B` or click "Build" > "Build Solution"
2. Wait for the build to complete successfully

### 6. Run the Application

1. Press `F5` or click the "IIS Express" play button
2. The application will open in your default browser
3. The database will be automatically created and seeded on first run

## Default Login Credentials

```
Username: admin
Password: admin123
```

**Important:** Change the default password after first login for security.

## Database Schema

The application creates the following tables automatically:

- **Teachers** - Teacher accounts and authentication
- **Students** - Student information and details
- **Classes** - Class information and subjects
- **FeeRecords** - Fee structure and records
- **Payments** - Payment transactions
- **Receipts** - Generated receipts
- **Settings** - Application settings

## Project Structure

```
Fees Management System/
├── Controllers/           # MVC Controllers
│   ├── AccountController.cs
│   ├── DashboardController.cs
│   ├── StudentController.cs
│   ├── ClassController.cs
│   ├── FeeController.cs
│   ├── CollectFeeController.cs
│   ├── PaymentHistoryController.cs
│   ├── PendingFeeController.cs
│   ├── ReportController.cs
│   └── SettingsController.cs
├── Data/                  # Database context and seeding
│   ├── ApplicationDbContext.cs
│   └── ApplicationDbContextSeed.cs
├── Models/                # Data models
│   ├── Teacher.cs
│   ├── Student.cs
│   ├── Class.cs
│   ├── FeeRecord.cs
│   ├── Payment.cs
│   ├── Receipt.cs
│   └── Settings.cs
├── Services/              # Business logic services
│   ├── ITeacherService.cs
│   ├── TeacherService.cs
│   ├── IStudentService.cs
│   ├── StudentService.cs
│   ├── IFeeService.cs
│   ├── FeeService.cs
│   ├── IReceiptService.cs
│   ├── ReceiptService.cs
│   ├── IReportService.cs
│   └── ReportService.cs
├── Views/                 # Razor views
│   ├── Account/
│   ├── Dashboard/
│   ├── Student/
│   ├── Class/
│   ├── Fee/
│   ├── CollectFee/
│   ├── PaymentHistory/
│   ├── PendingFee/
│   ├── Report/
│   ├── Settings/
│   └── Shared/
├── wwwroot/               # Static files
│   ├── css/
│   │   └── site.css
│   └── js/
│       └── site.js
├── Program.cs             # Application entry point
├── appsettings.json       # Configuration
├── FeesManagementSystem.csproj
└── README.md
```

## Usage Guide

### 1. Login
- Navigate to the login page
- Enter username: `admin`
- Enter password: `admin123`
- Click "Login"

### 2. Add Students
- Go to "Students" from the sidebar
- Click "Add Student"
- Fill in the student details
- Click "Add Student"

### 3. Create Fee Records
- Go to "Fees Management" from the sidebar
- Click "Create Fee Record"
- Select a student
- Enter fee details
- Click "Create Fee Record"

### 4. Collect Fees
- Go to "Collect Fees" from the sidebar
- Search for a student by name, ID, or mobile
- Click "Select" next to the student
- Click "Pay" for the pending fee
- Enter payment amount and method
- Click "Collect Payment & Generate Receipt"
- Download or print the receipt

### 5. View Reports
- Go to "Reports" from the sidebar
- Select the desired report type
- View the report
- Export to Excel if needed

### 6. Send WhatsApp Reminders
- Go to "Pending Fees"
- Click the WhatsApp icon next to a student
- The WhatsApp app/web will open with a pre-filled message

### 7. Update Settings
- Go to "Settings" from the sidebar
- Update the desired settings
- Click "Save Settings"

## Security Features

- Password hashing with BCrypt
- Session-based authentication
- CSRF protection on all forms
- SQL injection prevention (Entity Framework parameterized queries)
- Server-side validation
- Secure logout

## Troubleshooting

### Database Connection Issues
- Ensure SQL Server is running
- Check the connection string in `appsettings.json`
- Verify SQL Server credentials

### Build Errors
- Ensure all NuGet packages are restored
- Check for .NET 8.0 SDK installation
- Clean and rebuild the solution

### Runtime Errors
- Check the browser console for JavaScript errors
- Review Visual Studio Output window for server errors
- Ensure the database is created and seeded

## Customization

### Change Default Password
1. Login with default credentials
2. Go to Settings > Change Password
3. Enter old password and new password
4. Click "Change Password"

### Modify WhatsApp Message Template
1. Go to Settings
2. Update the "WhatsApp Message Template"
3. Click "Save Settings"

### Update Institution Details
1. Go to Settings
2. Update tuition class name, address, contact details
3. Click "Save Settings"

## Deployment

### For Production:

1. Update `appsettings.json` with production database connection string
2. Set environment to Production:
   ```powershell
   $env:ASPNETCORE_ENVIRONMENT="Production"
   ```
3. Build the project in Release mode
4. Publish the application:
   ```powershell
   dotnet publish -c Release -o ./publish
   ```
5. Deploy the contents of the `publish` folder to your server
6. Configure IIS or use a reverse proxy

## Support

For issues or questions, please contact the development team.

## License

This project is proprietary software for RPA Tuition Classes.

## Credits

Developed for RPA Tuition Classes
Technology: ASP.NET Core MVC, Entity Framework Core, Bootstrap 5, Chart.js
