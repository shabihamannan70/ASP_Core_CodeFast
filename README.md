# Trainee Management System (ASP.NET Core MVC)

A robust and modern ASP.NET Core MVC web application designed to manage trainees, instructors, courses, and branches. It features comprehensive Role-Based Access Control (RBAC), a secure profile update workflow, and a premium, responsive UI.

## 🚀 Features

*   **Role-Based Access Control (RBAC)**
    *   **Admin**: Full access to the system. Can manage roles, permissions, branches, courses, and approve profile updates.
    *   **Instructor**: Can view assigned courses and manage their own profile.
    *   **User/Trainee**: Automatically assigned upon registration. Can view their enrolled courses and manage their profile.
*   **Dynamic Role Management**
    *   Create custom roles and dynamically assign module-level permissions (View, Create, Edit, Delete) to roles.
*   **Profile Approval Workflow**
    *   Instructors and Trainees can request updates to their profiles (Name, Phone, DOB, Photo).
    *   Changes are held in a pending state until an Admin reviews and approves/rejects them via the **Admin Approvals** dashboard.
*   **Master-Details Data Entry**
    *   Trainees can be enrolled in multiple courses simultaneously using dynamic AJAX-powered cascading dropdowns (Branch -> Course -> Instructor).
*   **Premium User Interface**
    *   Built with a custom, sleek card-based design system using Bootstrap 5 and vanilla CSS.
    *   Responsive layouts, custom tables, and micro-animations for an excellent user experience.

## 🛠️ Technology Stack

*   **Framework:** ASP.NET Core MVC (.NET)
*   **Database:** SQL Server
*   **ORM:** Entity Framework Core (Code-First Approach)
*   **Security:** ASP.NET Core Identity
*   **Frontend:** HTML5, Bootstrap 5, Custom Vanilla CSS, jQuery, AJAX
*   **Icons:** Bootstrap Icons

## 📋 Prerequisites

*   [.NET SDK](https://dotnet.microsoft.com/download) (Version 8.0 or later recommended)
*   [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express or Developer Edition)
*   [Visual Studio](https://visualstudio.microsoft.com/) 2022 or VS Code

## ⚙️ How to Run Locally

1.  **Clone the repository**
    ```bash
    git clone https://github.com/yourusername/TraineeManagementSystem.git
    cd TraineeManagementSystem/Era_1291250
    ```

2.  **Configure the Database Connection**
    *   Open `appsettings.json`.
    *   Update the `DefaultConnection` string to point to your local SQL Server instance.

3.  **Apply Migrations**
    *   Open the Package Manager Console (PMC) in Visual Studio and run:
        ```powershell
       Update-Database -Context ApplicationDbContext
	    Update-Database -Context TraineeDbContext
        ```
    *   *Alternatively, using the .NET CLI:*
        ```bash
        dotnet ef database update
        ```

4.  **Run the Application**
    *   Press `F5` in Visual Studio or run `dotnet run` in the terminal.
    *   The application will automatically launch in your default browser.

## 🔐 Default Accounts (If Seeded)

*(Note: Update this section with your actual seeded admin credentials if you have a database seeder configured in `Program.cs` or `DbContext`)*
*   **Admin Email:** `admin@example.com`
*   **Admin Password:** `Admin@123`

## 📸 Screenshots

*(You can add screenshots of your premium dashboard, profile edit pages, and admin approval workflow here to make the README look even better!)*

---
Developed with ❤️ using ASP.NET Core MVC.
