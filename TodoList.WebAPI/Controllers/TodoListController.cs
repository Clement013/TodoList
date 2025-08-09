using Microsoft.AspNetCore.Mvc;
using TodoList.Service.Interfaces;
using TodoList.Service.DTOs;
using TodoList.WebAPI.Models;
using TodoList.Common.API;
using TodoList.Common.Helpers;

namespace TodoList.WebAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class TodoListController(ITodoService todoService) : Controller
    {
        private readonly ITodoService _todoService = todoService;

        #region Create Todo List
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponseBase<CreatedTodoResp>), StatusCodes.Status200OK)]

        public IActionResult CreateTodo(CreateTodoReq req)
        {
            if (req == null)
            {
                return BadRequest("Request cannot be null.");
            }
            var todoStoreDTO = new TodoStoreDTO
            {
                Title = req.Title,
                Description = req.Description,
                IsCompleted = req.IsCompleted
            };
            int result = _todoService.AddTodo(todoStoreDTO);
            if (result > 0)
            {
                return Ok(new ApiResponseBase<CreatedTodoResp>()
                {
                    Data = new CreatedTodoResp
                    {
                        Id = result,
                        Title = todoStoreDTO.Title,
                        Description = todoStoreDTO.Description,
                        IsCompleted = todoStoreDTO.IsCompleted,
                        UpdatedAt = DateTime.Now // Assuming the update time is now
                    },
                    Message = "Todo item created successfully.",
                    Status = ApiResponseBaseStatus.Success
                });
            }
            else
            {
                return Ok(new ApiResponseBase<CreatedTodoResp>()
                {
                    Message = MessageHelper.convertMessageListToMessage(
                        _todoService.LastErrorMessages),
                    Status = ApiResponseBaseStatus.Failed,
                    Data = null
                });
            }
        }
        #endregion

        #region Get All Todos
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponseBase<List<TodoListResp>>), StatusCodes.Status200OK)]
        public IActionResult GetAllTodos()
        {
            var todos = _todoService.GetAllTodoList();
            return Ok(new ApiResponseBase<List<TodoListResp>>()
            {
                Data = todos.Select(todo => new TodoListResp
                {
                    Id = todo.Id,
                    Title = todo.Title,
                    Description = todo.Description,
                    IsCompleted = todo.IsCompleted,
                    CreatedAt = todo.CreatedAt,
                    UpdatedAt = todo.UpdatedAt
                }).ToList(),
                Message = "Todos retrieved successfully.",
                Status = ApiResponseBaseStatus.Success
            });
        }
        #endregion

        #region Get Todo By Id
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponseBase<TodoListResp>), StatusCodes.Status200OK)]
        public IActionResult GetTodoById(int id)
        {
            var todo = _todoService.GetTodoById(id);
            if (todo == null)
            {
                return Ok(new ApiResponseBase<TodoListResp>()
                {
                    Message = MessageHelper.convertMessageListToMessage(_todoService.LastErrorMessages),
                    Status = ApiResponseBaseStatus.Failed,
                    Data = null
                });
            }
            return Ok(new ApiResponseBase<TodoListResp>()
            {
                Data = new()
                {
                    Id = todo.Id,
                    Title = todo.Title,
                    Description = todo.Description,
                    IsCompleted = todo.IsCompleted,
                    CreatedAt = todo.CreatedAt,
                    UpdatedAt = todo.UpdatedAt
                },
                Message = "Todo item retrieved successfully.",
                Status = ApiResponseBaseStatus.Success
            });
        }
        #endregion

        #region Update Todo
        [HttpPut]
        [ProducesResponseType(typeof(ApiResponseBase<string>), StatusCodes.Status200OK)]
        public IActionResult UpdateTodo(UpdateTodoReq req)
        {
            if (req == null)
            {
                return Ok(new ApiResponseBase<string>()
                {
                    Data = null,
                    Message = "Request cannot be null.",
                    Status = ApiResponseBaseStatus.Failed
                });
            }
            TodoStoreDTO todoStoreDTO = new()
            {
                Id = req.Id,
                Title = req.Title,
                Description = req.Description,
                IsCompleted = req.IsCompleted
            };

            bool result = _todoService.UpdateTodo(todoStoreDTO);
            if (result)
            {
                return Ok(new ApiResponseBase<string>()
                {
                    Data = null,
                    Message = "Todo item updated successfully.",
                    Status = ApiResponseBaseStatus.Success
                });
            }
            else
            {
                return Ok(new ApiResponseBase<string>()
                {
                    Message = MessageHelper.convertMessageListToMessage(
                        _todoService.LastErrorMessages),
                    Status = ApiResponseBaseStatus.Failed,
                    Data = null
                });
            }
        }
        #endregion

        #region Delete Todo
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponseBase<string>), StatusCodes.Status200OK)]
        public IActionResult DeleteTodo(int id)
        {
            bool result = _todoService.DeleteTodo(id);
            if (result)
            {
                return Ok(new ApiResponseBase<string>()
                {
                    Message = "Todo item deleted successfully.",
                    Status = ApiResponseBaseStatus.Success,
                    Data = null
                });
            }
            else
            {
                return Ok(new ApiResponseBase<string>()
                {
                    Message = MessageHelper.convertMessageListToMessage(
                        _todoService.LastErrorMessages),
                    Status = ApiResponseBaseStatus.Failed,
                    Data = null
                });
            }
        }
        #endregion
    }
}
