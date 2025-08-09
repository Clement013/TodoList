# TodoList App

![App Screenshot](docs/app_screenshot.png)

A full-stack Todo List application built with:

- **.NET 8 (ASP.NET Core Web API)** for backend
- **React + TypeScript** for frontend
- **SQLite** as the database
- **Clean architecture** principles for project structure
---

## 🛠️ Getting Started

### 1. Clone the Repository

### 2. Create the SQLite Database

You need to manually create a SQLite database file:

1. Go to this directory:  
   `/TodoList.Data/database/`

2. Create a new file named:  
   `TodoList.db`

3. Open the file with a SQLite editor (e.g. DB Browser for SQLite) or run the following SQL to initialize the database:

```sql
CREATE TABLE IF NOT EXISTS Todos (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Title TEXT NOT NULL,
    Description TEXT,
    IsCompleted BOOLEAN NOT NULL DEFAULT 0,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    IsDeleted BOOLEAN NOT NULL DEFAULT 0,
    DeletedAt DATETIME
);

-- Insert sample data
INSERT INTO Todos (Title, Description, IsCompleted, CreatedAt, UpdatedAt, IsDeleted)
VALUES 
('Learn .NET 8', 'Study and understand the latest features introduced in .NET 8.', 0, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 0),
('Create a RESTful API', 'Build a RESTful API using clean architecture principles in ASP.NET Core.', 0, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 0),
('Build a React UI', 'Design and develop a modern user interface using React for the todo application.', 0, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 0),
('Setup SQLite Database', 'Create and initialize the SQLite database for the todo application.', 0, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 0),
('Implement CRUD operations', 'Add create, read, update, and delete functionalities to the todo app.', 0, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 0);
```

---

### 3. Scaffold the Database (DB-First Approach)

Open **Visual Studio 2022**, then:

- Go to: **Tools > NuGet Package Manager > Package Manager Console**
- Run the following command:

```powershell
Scaffold-DbContext "Data Source=./database/TodoList.db" Microsoft.EntityFrameworkCore.Sqlite -Context TodoDbContext -Project TodoList.Data -StartupProject TodoList.Data -UseDatabaseNames -DataAnnotations -OutputDir ./ -Force
```

This will generate the models and `DbContext` for your SQLite database using Entity Framework Core.

---
### 4. Install Dependencies

The frontend (`TodoList.UI`) is built with React and TypeScript, so you will need to install its dependencies before running the application.

1. Open a terminal in the `TodoList.UI` folder:
   ```bash
   cd TodoList.UI
   ```
2. Install all required Node.js packages:
   ```bash
   npm install
   ```
This will download and set up all the necessary packages listed in `package.json` for the React frontend.

## 🧱 Architecture Overview

This project follows a modular and clean architecture approach:

| Project                  | Purpose                                           |
|--------------------------|---------------------------------------------------|
| `TodoList.WebAPI`        | ASP.NET Core Web API (Startup project)            |
| `TodoList.UI`            | Frontend built with React and TypeScript          |
| `TodoList.Service`       | Business logic layer                              |
| `TodoList.Repo`          | Data access layer (repositories)                  |
| `TodoList.Data`          | EF Core models and DbContext                      |
| `TodoList.Common`        | Shared utilities or constants                     |
| `*.Tests`                | Unit test projects for each corresponding layer   |

---

## ▶️ Running the Application

### Set Startup Project

In Visual Studio:

1. Set `TodoList.WebAPI` as the **Startup Project**.

2. From `TodoList.WebAPI/Properties/launchSettings.json`, there's a profile named **Local Development**.

In the top center of Visual Studio, select **Local Development** from the dropdown and click the green play button to start.

This will:

- Start the **ASP.NET Core Web API**
- Automatically serve the **React + TypeScript frontend** from `TodoList.UI`
- Auto-open **Swagger** in your browser to explore all available Web API endpoints