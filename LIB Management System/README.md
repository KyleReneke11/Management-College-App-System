# 📚 LIB Management System

A comprehensive **College Library Management System** built with C# and .NET 8, featuring user authentication, database management, automatic email notifications, and professional UI.

---

## ✨ Features

### **Core Functionality**
- ✅ **User Authentication** - Secure login system with credentials
- ✅ **Centralized Database** - SQL Server database integration
- ✅ **Database Connection Status** - Real-time connection indicator
- ✅ **Professional UI** - Modern, responsive interface

### **Management Modules**
- 📚 **Department Management** - Add, update, delete departments
- 📖 **Course Management** - Manage courses and their details
- 👥 **Student Management** - Student registration and tracking
- 👨‍🏫 **Lecturer Management** - Lecturer information management
- 📝 **Module Management** - Course module management

### **Advanced Features**
- 🔍 **Search & Filter** - Real-time search across all data
- 📊 **Data Export** - Export to CSV format
- 🖨️ **Print Preview** - Print formatted data
- 📧 **Automatic Email Notifications** - Professional email templates
- 📧 **Email History** - Track all sent emails with status

### **User Experience**
- 🎯 **Responsive Design** - Adapts to window resizing
- 🔄 **Real-time Search** - Filter data as you type
- 💾 **Data Persistence** - Reliable database operations
- 📧 **Automated Notifications** - Immediate email alerts

---

## 🛠️ Technology Stack

- **Framework**: .NET 8
- **Language**: C# 12
- **Database**: SQL Server
- **Database Driver**: Microsoft.Data.SqlClient
- **IDE**: Visual Studio 2022+
- **Email Service**: Gmail SMTP
- **UI Framework**: Windows Forms

---

## 📋 System Requirements

- **.NET 8 SDK** or higher
- **SQL Server** (2019 or later)
- **Visual Studio 2022 Community** or higher
- **Gmail Account** (for email notifications)
- **Windows 10/11**

---

## 🚀 Quick Start

### **1. Clone the Repository**
```bash
git clone https://github.com/KyleReneke11/Management-College-App-System.git
cd Management-College-App-System
```

### **2. Database Setup**

#### **Create Database**
```sql
CREATE DATABASE CollegeDB
```

#### **Create EmailHistory Table**
```sql
USE CollegeDB

CREATE TABLE [dbo].[EmailHistory](
    [EmailID] [int] IDENTITY(1,1) PRIMARY KEY,
    [Recipient] [nvarchar](255) NOT NULL,
    [Subject] [nvarchar](255) NOT NULL,
    [DateSent] [datetime] NOT NULL,
    [Status] [nvarchar](50) NOT NULL,
    [ErrorMessage] [nvarchar](max) NULL,
    [CreatedDate] [datetime] DEFAULT GETDATE()
)
```

### **3. Email Configuration**

1. **Create EmailConfig.cs**
   - Copy `EmailConfig.cs.example` to `EmailConfig.cs`
   - Update with your Gmail credentials

2. **Get Gmail App Password**
   - Go to: https://myaccount.google.com/apppasswords
   - Select "Mail" and "Windows Computer"
   - Copy the 16-character password

3. **Update EmailConfig.cs**
   ```csharp
   public static string SenderPassword = "your-16-char-password";
   ```

### **4. Build & Run**
```bash
dotnet build
dotnet run
```

### **5. Login**
- **Username**: admin
- **Password**: admin123

---

## 📦 Project Structure

```
LIB Management System/
├── DatabaseConfig.cs              # Database connection configuration
├── ColorScheme.cs                 # UI color definitions
├── EmailConfig.cs                 # Email settings (gitignored)
├── EmailConfig.cs.example         # Email template (for reference)
├── EmailService.cs                # Email sending service
├── LoginForm.cs                   # Login interface
├── Form1.cs                       # Main dashboard
├── DepartmentsForm.cs             # Department management
├── CoursesForm.cs                 # Course management
├── StudentsForm.cs                # Student management
├── LecturersForm.cs               # Lecturer management
├── ModulesForm.cs                 # Module management
├── Program.cs                     # Application entry point
├── SetupEmailDatabase.sql         # Email database setup script
├── .gitignore                     # Git ignore file
├── README.md                      # This file
└── obj/, bin/                     # Build artifacts
```

---

## 🔧 Configuration

### **Database Connection**
Edit `DatabaseConfig.cs`:
```csharp
private static string connectionString = @"
Data Source=YOUR_SERVER,1433;
Database=CollegeDB;
User Id=sa;
Password=YOUR_PASSWORD;
TrustServerCertificate=True;
";
```

### **Email Settings**
Edit `EmailConfig.cs`:
```csharp
public static string SenderEmail = "your-email@gmail.com";
public static string SenderPassword = "your-app-password";
```

---

## 📧 Email Notifications

### **Automatic Emails Sent On:**
- ✉️ **Student Added** → Welcome email to admin
- ✉️ **Lecturer Added** → Welcome email to admin
- ✉️ **Course Created** → Notification email to admin
- ✉️ **Module Added** → Notification email to admin
- ✉️ **Department Created** → Notification email to admin

### **Email Features:**
- Professional HTML templates
- Automatic error logging
- Email history tracking
- Resend failed emails option

---

## 🔐 Security Features

- ✅ **User Authentication** - Login required to access system
- ✅ **Password Protection** - Credentials validated against database
- ✅ **App Passwords** - Gmail app-specific passwords for security
- ✅ **SSL/TLS** - Encrypted email transmission
- ✅ **Error Handling** - Sensitive errors logged, not displayed
- ✅ **Database Logging** - All email operations logged with timestamps

### **Important Security Notes**
⚠️ **Never commit EmailConfig.cs to version control**
- Rename `EmailConfig.cs.example` to `EmailConfig.cs` locally
- Add your credentials only in the local copy
- `.gitignore` ensures it's not uploaded

---

## 📖 Usage Guide

### **Dashboard**
- View all available modules
- Access each module via buttons or cards
- Check database connection status at bottom

### **Adding Records**
1. Navigate to desired module
2. Fill in the form fields
3. Click "Add" button
4. Automatic email sent (if configured)
5. Data appears in grid view

### **Searching**
- Use search bar above data grid
- Search is real-time across all columns
- Case-insensitive matching

### **Exporting Data**
1. Click "Export CSV" button
2. Choose file location
3. Data exported in CSV format

### **Printing**
1. Click "Print" button
2. Preview opens
3. Send to printer or PDF

---

## 🐛 Troubleshooting

### **Database Connection Failed**
- Verify SQL Server is running
- Check connection string in `DatabaseConfig.cs`
- Ensure database exists: `CollegeDB`

### **Email Not Sending**
- Verify `EmailConfig.cs` exists (copy from example)
- Check Gmail app password is 16 characters
- Verify `EmailHistory` table exists
- Check internet connection

### **Login Failed**
- Verify username is: `admin`
- Verify password is: `admin123`
- Check database connection

### **Forms Not Opening**
- Rebuild solution
- Check for compilation errors
- Verify all project files present

---

## 📊 Database Schema

### **Key Tables**
- `Student` - Student information
- `Lecturer` - Lecturer information
- `Course` - Course details
- `Module` - Module information
- `Department` - Department data
- `EmailHistory` - Email tracking and audit trail

---

## 🤝 Contributing

Contributions are welcome! To contribute:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

---

## 📝 License

This project is licensed under the MIT License - see LICENSE file for details.

---

## 👨‍💻 Author

**Kyle Reneke**
- GitHub: [@KyleReneke11](https://github.com/KyleReneke11)

---

## 📧 Support

For support, issues, or questions:
- Open an issue on GitHub
- Check existing issues for solutions
- Review documentation files in project

---

## 🎯 Roadmap

### **Planned Features**
- [ ] Dashboard with statistics
- [ ] Student enrollment system
- [ ] Grade management
- [ ] Attendance tracking
- [ ] Advanced reporting
- [ ] Mobile app integration
- [ ] Dark mode theme
- [ ] Multi-language support

---

## 📚 Documentation

- `EMAIL_SETUP_GUIDE.md` - Email configuration guide
- `EMAIL_IMPLEMENTATION_SUMMARY.md` - Email feature summary
- `EMAIL_VERIFICATION_CHECKLIST.md` - Email system verification
- `STYLING_GUIDE.md` - UI styling reference

---

## ✅ Testing Checklist

- [ ] Login works with admin/admin123
- [ ] Can add students successfully
- [ ] Can add lecturers successfully
- [ ] Can add courses successfully
- [ ] Can add modules successfully
- [ ] Can add departments successfully
- [ ] Search functionality works
- [ ] Export CSV works
- [ ] Print preview works
- [ ] Emails send automatically
- [ ] Email history is logged
- [ ] Database connection indicator works

---

## 🎉 Acknowledgments

- Microsoft .NET Team for .NET 8
- SQL Server community
- Windows Forms documentation
- Gmail SMTP service

---

**Last Updated**: April 2024
**Version**: 1.0.0
**Status**: Stable ✅

---

Made with ❤️ by Kyle Reneke
