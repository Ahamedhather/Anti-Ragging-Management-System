# Anti-Ragging Management System

A desktop-based **Anti-Ragging Management System** developed using C# Windows Forms and MySQL. This application aims to provide a simple and organized platform for students to report ragging incidents and for administrators to manage and monitor complaints.

## 🎥 Project Demonstration

Watch the project demonstration video:

[▶ Watch Anti-Ragging Management System on YouTube](https://youtu.be/L97nmfpo3w0?si=d6KVEJ7nwIZ_JX8y)

## 📌 About the Project

Ragging is a serious issue that affects students in educational institutions. This project provides a computerized solution to help students submit complaints and monitor their complaint status.

The system allows students to register, log in, manage their profiles, submit complaints, and view complaint progress. Administrators can manage student information and review submitted complaints.

## ✨ Main Features

### 👨‍🎓 Student Module
- Student Registration
- Student Login
- View Student Profile
- Submit Ragging Complaints
- View Submitted Complaints
- Track Complaint Status
- Logout

### 👨‍💼 Admin Module
- Admin Login
- View Registered Student Information
- View Student Complaints
- Monitor Complaint Details
- Manage Complaint Status

## 🛠️ Technologies Used

| Technology | Purpose |
|---|---|
| C# | Programming Language |
| Windows Forms | Desktop User Interface |
| MySQL | Database Management |
| Visual Studio | Development Environment |
| MySQL Connector/NET | Database Connectivity |
| XAMPP | Local MySQL Server |
 
## 🗄️ Database

Database Name: `anti_ragging_system`

The application uses MySQL to store student information and complaint records.

Main database tables:
- `students`
- `admins`
- `complaints`

## ⚙️ Installation and Setup

Follow these steps to run the project on your computer.

**Step 1: Clone the Repository**

```bash
git clone https://github.com/Ahamedhather/Anti-Ragging-Management-System.git
```

**Step 2: Open the Project**

- Open Visual Studio.
- Open `Anti-Ragging Management System.sln`.
- Restore the required NuGet packages.

**Step 3: Configure MySQL Database**

- Start MySQL using XAMPP.
- Open phpMyAdmin.
- Import the `anti_ragging_system.sql` file from the project folder.

**Step 4: Configure Database Connection**

Update the MySQL connection string in the application according to your local database configuration.

```csharp
string connectionString =
    "Server=localhost;Database=anti_ragging_system;Uid=root;Pwd=;";
```

**Step 5: Run the Application**

- Build the solution.
- Start the application using Visual Studio.
- Register a student account or log in as an administrator.

## 📂 Project Structure

```text
Anti-Ragging-Management-System/
│
├── Anti-Ragging Management System/
│   └── C# Windows Forms source files
│
├── Anti-Ragging Management System.sln
├── anti_ragging_system.sql
├── README.md
└── Project Images
```

## 🎯 Project Objectives

- Provide a computerized ragging complaint management solution.
- Allow students to report ragging incidents.
- Maintain student and complaint information in a centralized database.
- Help administrators monitor and manage complaints.
- Improve the organization and accessibility of complaint records.

## 🚀 Future Enhancements

- Email notifications for complaint updates.
- Complaint evidence image uploads.
- Advanced complaint search and filtering.
- Complaint report generation.
- Improved security and access control.

## 👨‍💻 Developer

**Ahamed Hather**

GitHub: [@Ahamedhather](https://github.com/Ahamedhather)

Project: [Anti-Ragging Management System](https://github.com/Ahamedhather/Anti-Ragging-Management-System)

---

⭐ If you find this project useful, please consider giving the repository a star!
