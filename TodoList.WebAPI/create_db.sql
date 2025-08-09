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

-- Insert sample data (Title + Description both present)
INSERT INTO Todos (Title, Description, IsCompleted, CreatedAt, UpdatedAt, IsDeleted)
VALUES 
('Learn .NET 8', 'Study and understand the latest features introduced in .NET 8.', 0, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 0),
('Create a RESTful API', 'Build a RESTful API using clean architecture principles in ASP.NET Core.', 0, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 0),
('Build a React UI', 'Design and develop a modern user interface using React for the todo application.', 0, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 0),
('Setup SQLite Database', 'Create and initialize the SQLite database for the todo application.', 0, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 0),
('Implement CRUD operations', 'Add create, read, update, and delete functionalities to the todo app.', 0, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 0);
