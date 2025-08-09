using FluentAssertions;
using Moq;
using TodoList.Repo.Interfaces;
using TodoList.Service;
using TodoList.Service.DTOs;
using Xunit;

namespace TodoList.Service.Tests;

public class TodoServiceTests
{
    private readonly Mock<ITodoRepo> _mockTodoRepo;
    private readonly TodoService _todoService;

    public TodoServiceTests()
    {
        _mockTodoRepo = new Mock<ITodoRepo>();
        _todoService = new TodoService(_mockTodoRepo.Object);
    }

    [Fact]
    public void AddTodo_WithValidData_ShouldReturnPositiveId()
    {
        // Arrange
        var todoDto = new TodoStoreDTO
        {
            Title = "Test Todo",
            Description = "Test Description",
            IsCompleted = false
        };
        _mockTodoRepo.Setup(x => x.Insert(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>()))
            .Returns(1);

        // Act
        var result = _todoService.AddTodo(todoDto);

        // Assert
        result.Should().BeGreaterThan(0);
        _mockTodoRepo.Verify(x => x.Insert(todoDto.Title, todoDto.Description, todoDto.IsCompleted), Times.Once);
    }

    [Fact]
    public void AddTodo_WithEmptyTitle_ShouldReturnZero()
    {
        // Arrange
        var todoDto = new TodoStoreDTO
        {
            Title = "",
            Description = "Test Description",
            IsCompleted = false
        };

        // Act
        var result = _todoService.AddTodo(todoDto);

        // Assert
        result.Should().Be(0);
        _todoService.LastErrorMessages.Should().NotBeEmpty();
    }

    [Fact]
    public void GetAllTodoList_ShouldReturnListOfTodos()
    {
        // Arrange
        var expectedTodos = new List<TodoStoreDTO>
        {
            new() { Id = 1, Title = "Todo 1", Description = "Desc 1", IsCompleted = false },
            new() { Id = 2, Title = "Todo 2", Description = "Desc 2", IsCompleted = true }
        };

        _mockTodoRepo.Setup(x => x.FindAll())
            .Returns(expectedTodos.Select(t => new TodoList.Data.Todo
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                IsCompleted = t.IsCompleted,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            }).ToList());

        // Act
        var result = _todoService.GetAllTodoList();

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result[0].Title.Should().Be("Todo 1");
        result[1].Title.Should().Be("Todo 2");
    }

    [Fact]
    public void GetTodoById_WithValidId_ShouldReturnTodo()
    {
        // Arrange
        var expectedTodo = new TodoList.Data.Todo
        {
            Id = 1,
            Title = "Test Todo",
            Description = "Test Description",
            IsCompleted = false,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        _mockTodoRepo.Setup(x => x.FindById(1))
            .Returns(expectedTodo);

        // Act
        var result = _todoService.GetTodoById(1);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
        result.Title.Should().Be("Test Todo");
    }

    [Fact]
    public void GetTodoById_WithInvalidId_ShouldReturnNull()
    {
        // Arrange
        _mockTodoRepo.Setup(x => x.FindById(999))
            .Returns((TodoList.Data.Todo?)null!);

        // Act
        var result = _todoService.GetTodoById(999);

        // Assert
        result.Should().BeNull();
        _todoService.LastErrorMessages.Should().NotBeEmpty();
    }

    [Fact]
    public void UpdateTodo_WithValidData_ShouldReturnTrue()
    {
        // Arrange
        var todoDto = new TodoStoreDTO
        {
            Id = 1,
            Title = "Updated Todo",
            Description = "Updated Description",
            IsCompleted = true
        };

        // Mock the FindById to return a valid todo
        _mockTodoRepo.Setup(x => x.FindById(1))
            .Returns(new TodoList.Data.Todo
            {
                Id = 1,
                Title = "Original Todo",
                Description = "Original Description",
                IsCompleted = false,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            });

        _mockTodoRepo.Setup(x => x.Update(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>()))
            .Returns(true);

        // Act
        var result = _todoService.UpdateTodo(todoDto);

        // Assert
        result.Should().BeTrue();
        _mockTodoRepo.Verify(x => x.Update(todoDto.Id, todoDto.Title, todoDto.Description, todoDto.IsCompleted), Times.Once);
    }

    [Fact]
    public void UpdateTodo_WithInvalidId_ShouldReturnFalse()
    {
        // Arrange
        var todoDto = new TodoStoreDTO
        {
            Id = 999,
            Title = "Updated Todo",
            Description = "Updated Description",
            IsCompleted = true
        };

        // Mock the FindById to return null (todo not found)
        _mockTodoRepo.Setup(x => x.FindById(999))
            .Returns((TodoList.Data.Todo?)null!);

        // Act
        var result = _todoService.UpdateTodo(todoDto);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void DeleteTodo_WithValidId_ShouldReturnTrue()
    {
        // Arrange
        // Mock the FindById to return a valid todo
        _mockTodoRepo.Setup(x => x.FindById(1))
            .Returns(new TodoList.Data.Todo
            {
                Id = 1,
                Title = "Todo to Delete",
                Description = "Description to Delete",
                IsCompleted = false,
                IsDeleted = false,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            });

        _mockTodoRepo.Setup(x => x.Delete(1))
            .Returns(true);

        // Act
        var result = _todoService.DeleteTodo(1);

        // Assert
        result.Should().BeTrue();
        _mockTodoRepo.Verify(x => x.Delete(1), Times.Once);
    }

    [Fact]
    public void DeleteTodo_WithInvalidId_ShouldReturnFalse()
    {
        // Arrange
        // Mock the FindById to return null (todo not found)
        _mockTodoRepo.Setup(x => x.FindById(999))
            .Returns((TodoList.Data.Todo?)null!);

        // Act
        var result = _todoService.DeleteTodo(999);

        // Assert
        result.Should().BeFalse();
    }
}