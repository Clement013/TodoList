using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using TodoList.Data;
using TodoList.Repo;
using Xunit;

namespace TodoList.Repo.Tests;

public class TodoRepoTests
{
    private readonly DbContextOptions<TodoDbContext> _options;
    private readonly TodoDbContext _context;
    private readonly TodoRepo _todoRepo;

    public TodoRepoTests()
    {
        _options = new DbContextOptionsBuilder<TodoDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _context = new TodoDbContext(_options);
        _todoRepo = new TodoRepo(_context);
    }

    [Fact]
    public void Insert_WithValidData_ShouldReturnPositiveId()
    {
        // Arrange
        var title = "Test Todo";
        var description = "Test Description";
        var isCompleted = false;

        // Act
        var result = _todoRepo.Insert(title, description, isCompleted);

        // Assert
        result.Should().BeGreaterThan(0);
        
        // Verify the todo was actually saved
        var savedTodo = _context.Todos.FirstOrDefault(t => t.Id == result);
        savedTodo.Should().NotBeNull();
        savedTodo!.Title.Should().Be(title);
        savedTodo.Description.Should().Be(description);
        savedTodo.IsCompleted.Should().Be(isCompleted);
    }

    [Fact]
    public void FindAll_ShouldReturnAllNonDeletedTodos()
    {
        // Add some test data
        var todo1 = new Todo
        {
            Title = "Todo 1",
            Description = "Description 1",
            IsCompleted = false,
            IsDeleted = false,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };
        
        var todo2 = new Todo
        {
            Title = "Todo 2",
            Description = "Description 2",
            IsCompleted = true,
            IsDeleted = false,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };
        
        var deletedTodo = new Todo
        {
            Title = "Deleted Todo",
            Description = "Deleted Description",
            IsCompleted = false,
            IsDeleted = true,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        _context.Todos.AddRange(todo1, todo2, deletedTodo);
        _context.SaveChanges();

        // Act
        var result = _todoRepo.FindAll();

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result.Should().NotContain(t => t.Title == "Deleted Todo");
    }

    [Fact]
    public void FindById_WithValidId_ShouldReturnTodo()
    {
        // Arrange
        var todo = new Todo
        {
            Title = "Test Todo",
            Description = "Test Description",
            IsCompleted = false,
            IsDeleted = false,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };
        
        _context.Todos.Add(todo);
        _context.SaveChanges();

        // Act
        var result = _todoRepo.FindById(todo.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Title.Should().Be("Test Todo");
        result.Description.Should().Be("Test Description");
    }

    [Fact]
    public void FindById_WithInvalidId_ShouldReturnNull()
    {
        // Act
        var result = _todoRepo.FindById(999);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public void Update_WithValidId_ShouldUpdateTodo()
    {
        // Arrange
        var todo = new Todo
        {
            Title = "Original Title",
            Description = "Original Description",
            IsCompleted = false,
            IsDeleted = false,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };
        
        _context.Todos.Add(todo);
        _context.SaveChanges();

        var newTitle = "Updated Title";
        var newDescription = "Updated Description";
        var newIsCompleted = true;

        // Act
        var result = _todoRepo.Update(todo.Id, newTitle, newDescription, newIsCompleted);

        // Assert
        result.Should().BeTrue();
        
        // Verify the todo was actually updated
        var updatedTodo = _context.Todos.FirstOrDefault(t => t.Id == todo.Id);
        updatedTodo.Should().NotBeNull();
        updatedTodo!.Title.Should().Be(newTitle);
        updatedTodo.Description.Should().Be(newDescription);
        updatedTodo.IsCompleted.Should().Be(newIsCompleted);
    }

    [Fact]
    public void Update_WithInvalidId_ShouldReturnFalse()
    {
        // Act
        var result = _todoRepo.Update(999, "New Title", "New Description", true);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void Delete_WithValidId_ShouldSoftDeleteTodo()
    {
        // Arrange
        var todo = new Todo
        {
            Title = "Todo to Delete",
            Description = "Description to Delete",
            IsCompleted = false,
            IsDeleted = false,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };
        
        _context.Todos.Add(todo);
        _context.SaveChanges();

        // Act
        var result = _todoRepo.Delete(todo.Id);

        // Assert
        result.Should().BeTrue();
        
        // Verify the todo was soft deleted
        var deletedTodo = _context.Todos.FirstOrDefault(t => t.Id == todo.Id);
        deletedTodo.Should().NotBeNull();
        deletedTodo!.IsDeleted.Should().BeTrue();
        deletedTodo.DeletedAt.Should().NotBeNull();
    }

    [Fact]
    public void Delete_WithInvalidId_ShouldReturnFalse()
    {
        // Act
        var result = _todoRepo.Delete(999);

        // Assert
        result.Should().BeFalse();
    }
}