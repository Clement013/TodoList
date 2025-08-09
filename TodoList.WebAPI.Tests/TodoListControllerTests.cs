using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Text;
using TodoList.Common.API;
using TodoList.Common.Helpers;
using TodoList.Data;
using TodoList.WebAPI.Models;
using Xunit;

namespace TodoList.WebAPI.Tests;

public class TodoListControllerTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Remove the existing DbContext registration
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<TodoDbContext>));
                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                // Add in-memory database for testing
                services.AddDbContext<TodoDbContext>(options =>
                {
                    options.UseInMemoryDatabase("TestDB");
                });
            });
        });

    #region Create
    [Fact]
    public async Task CreateTodo_WithValidData_ShouldReturnSuccess()
    {
        // Arrange
        var client = _factory.CreateClient();
        var createRequest = new CreateTodoReq
        {
            Title = "Test Todo",
            Description = "Test Description",
            IsCompleted = false
        };
        var json = JsonHelper.Serialize(createRequest);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await client.PostAsync("/api/TodoList/CreateTodo", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var responseContent = await response.Content.ReadAsStringAsync();

        // Deserialize the response
        var apiResponse = JsonHelper.DeserializeApiResponse<CreatedTodoResp>(responseContent);
        apiResponse.Should().NotBeNull("API response should be deserializable and not null");
        apiResponse!.Status.Should().Be(ApiResponseBaseStatus.Success);
    }

    [Fact]
    public async Task CreateTodo_WithEmptyTitle_ShouldReturnSuccessWithError()
    {
        // Arrange
        var client = _factory.CreateClient();
        var createRequest = new CreateTodoReq
        {
            Title = "",
            Description = "Test Description",
            IsCompleted = false
        };
        var json = JsonHelper.Serialize(createRequest);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await client.PostAsync("/api/TodoList/CreateTodo", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var responseContent = await response.Content.ReadAsStringAsync();

        // Deserialize the response
        var apiResponse = JsonHelper.DeserializeApiResponse<CreatedTodoResp>(responseContent);
        apiResponse.Should().NotBeNull("API response should be deserializable and not null");
        apiResponse!.Status.Should().Be(ApiResponseBaseStatus.Failed);
    }
    #endregion

    #region Read
    [Fact]
    public async Task GetAllTodos_ShouldReturnSuccess()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/TodoList/GetAllTodos");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var responseContent = await response.Content.ReadAsStringAsync();

        // Deserialize the response
        var apiResponse = JsonHelper.DeserializeApiResponse<List<TodoListResp>>(responseContent);
        apiResponse.Should().NotBeNull("API response should be deserializable and not null");
        apiResponse!.Status.Should().Be(ApiResponseBaseStatus.Success);
    }

    [Fact]
    public async Task GetTodoById_WithValidId_ShouldReturnSuccess()
    {
        // Arrange
        var client = _factory.CreateClient();

        // First create a todo
        var createRequest = new CreateTodoReq
        {
            Title = "Test Todo for Get",
            Description = "Test Description",
            IsCompleted = false
        };
        var createJson = JsonHelper.Serialize(createRequest);
        var createContent = new StringContent(createJson, Encoding.UTF8, "application/json");
        await client.PostAsync("/api/TodoList/CreateTodo", createContent);

        // Act - Get the created todo (assuming it gets ID 1)
        var response = await client.GetAsync("/api/TodoList/GetTodoById/1");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var responseContent = await response.Content.ReadAsStringAsync();

        // Deserialize the response
        var apiResponse = JsonHelper.DeserializeApiResponse<TodoListResp>(responseContent);
        apiResponse.Should().NotBeNull("API response should be deserializable and not null");
        apiResponse!.Status.Should().Be(ApiResponseBaseStatus.Success);
    }

    [Fact]
    public async Task GetTodoById_WithInvalidId_ShouldReturnNotFound()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/TodoList/GetTodoById/999");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var responseContent = await response.Content.ReadAsStringAsync();

        // Deserialize the response
        var apiResponse = JsonHelper.DeserializeApiResponse<TodoListResp>(responseContent);
        apiResponse.Should().NotBeNull("API response should be deserializable and not null");
        apiResponse!.Status.Should().Be(ApiResponseBaseStatus.Failed);
    }
    #endregion

    #region Update
    [Fact]
    public async Task UpdateTodo_WithValidData_ShouldReturnSuccess()
    {
        // Arrange
        var client = _factory.CreateClient();

        // First create a todo
        var createRequest = new CreateTodoReq
        {
            Title = "Original Todo",
            Description = "Original Description",
            IsCompleted = false
        };
        var createJson = JsonHelper.Serialize(createRequest);
        var createContent = new StringContent(createJson, Encoding.UTF8, "application/json");
        await client.PostAsync("/api/TodoList/CreateTodo", createContent);

        // Update the todo
        var updateRequest = new UpdateTodoReq
        {
            Id = 1,
            Title = "Updated Todo",
            Description = "Updated Description",
            IsCompleted = true
        };
        var updateJson = JsonHelper.Serialize(updateRequest);
        var updateContent = new StringContent(updateJson, Encoding.UTF8, "application/json");

        // Act
        var response = await client.PutAsync("/api/TodoList/UpdateTodo", updateContent);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var responseContent = await response.Content.ReadAsStringAsync();

        // Deserialize the response
        var apiResponse = JsonHelper.DeserializeApiResponse<string>(responseContent);
        apiResponse.Should().NotBeNull("API response should be deserializable and not null");
        apiResponse!.Status.Should().Be(ApiResponseBaseStatus.Success);
    }

    [Fact]
    public async Task UpdateTodo_WithInvalidId_ShouldReturnFailure()
    {
        // Arrange
        var client = _factory.CreateClient();
        // Update a non-existing todo
        var updateRequest = new UpdateTodoReq
        {
            Id = 999,
            Title = "Non-existing Todo",
            Description = "This should not exist",
            IsCompleted = false
        };
        var updateJson = JsonHelper.Serialize(updateRequest);
        var updateContent = new StringContent(updateJson, Encoding.UTF8, "application/json");
        
        // Act
        var response = await client.PutAsync("/api/TodoList/UpdateTodo", updateContent);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var responseContent = await response.Content.ReadAsStringAsync();
        
        // Deserialize the response
        var apiResponse = JsonHelper.DeserializeApiResponse<string>(responseContent);
        apiResponse.Should().NotBeNull("API response should be deserializable and not null");
        apiResponse!.Status.Should().Be(ApiResponseBaseStatus.Failed);
    }
    #endregion

    #region Delete
    [Fact]
    public async Task DeleteTodo_WithValidId_ShouldReturnSuccess()
    {
        // Arrange
        var client = _factory.CreateClient();

        // First create a todo
        var createRequest = new CreateTodoReq
        {
            Title = "Todo to Delete",
            Description = "Description to Delete",
            IsCompleted = false
        };
        var createJson = JsonHelper.Serialize(createRequest);
        var createContent = new StringContent(createJson, Encoding.UTF8, "application/json");
        var responseCreate = await client.PostAsync("/api/TodoList/CreateTodo", createContent);
        var responseContentCreate = await responseCreate.Content.ReadAsStringAsync();

        // Act
        var response = await client.DeleteAsync("/api/TodoList/DeleteTodo/1");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var responseContent = await response.Content.ReadAsStringAsync();

        // Deserialize the response
        var apiResponse = JsonHelper.DeserializeApiResponse<string>(responseContent);
        apiResponse.Should().NotBeNull("API response should be deserializable and not null");
        apiResponse!.Status.Should().Be(ApiResponseBaseStatus.Success);
    }

    [Fact]
    public async Task DeleteTodo_WithInvalidId_ShouldReturnFailure()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.DeleteAsync("/api/TodoList/DeleteTodo/999");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var responseContent = await response.Content.ReadAsStringAsync();

        // Deserialize the response
        var apiResponse = JsonHelper.DeserializeApiResponse<string>(responseContent);
        apiResponse.Should().NotBeNull("API response should be deserializable and not null");
        apiResponse!.Status.Should().Be(ApiResponseBaseStatus.Failed);
    }
    #endregion
}