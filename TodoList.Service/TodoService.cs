using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoList.Repo.Interfaces;
using TodoList.Service.DTOs;
using TodoList.Service.DTOs.Validators;
using TodoList.Service.Interfaces;

namespace TodoList.Service
{
    public class TodoService(ITodoRepo todoRepo) : _BaseService, ITodoService
    {
        private readonly ITodoRepo _todoRepo = todoRepo;

        public int AddTodo(TodoStoreDTO todoStoreDTO)
        {
            int db = 0;
            try
            {
                // Backend Validation
                var validator = new TodoStoreDTOValidator();
                var validationResult = validator.Validate(todoStoreDTO);
                if (!validationResult.IsValid)
                {
                    foreach (var error in validationResult.Errors)
                    {
                        LastErrorMessages.Add(error.ErrorMessage);
                    }
                    return db; // Validation failed
                }

                // Insert into the database
                db = _todoRepo.Insert(
                    title: todoStoreDTO.Title,
                    description: todoStoreDTO.Description,
                    isCompleted: todoStoreDTO.IsCompleted
                );
                if (db <= 0)
                {
                    LastErrorMessages.Add("Failed to add todo item.");
                }

                return db; // Return the ID of the newly created todo item

            }
            catch (Exception ex)
            {
                LogError(ex);
                LastErrorMessages.Add(ex.Message);
                return 0;
            }
        }

        public List<TodoStoreDTO> GetAllTodoList()
        {
            try
            {
                var todolist = _todoRepo.FindAll();
                return todolist.Select(detail => new TodoStoreDTO
                {
                    Id = detail.Id,
                    Title = detail.Title,
                    Description = detail.Description,
                    IsCompleted = detail.IsCompleted,
                    CreatedAt = detail.CreatedAt,
                    UpdatedAt = detail.UpdatedAt,
                    IsDeleted = detail.IsDeleted,
                    DeletedAt = detail.DeletedAt
                }).ToList();
            }
            catch (Exception ex)
            {
                LogError(ex);
                LastErrorMessages.Add(ex.Message);
                return [];
            }
        }

        public TodoStoreDTO GetTodoById(int id)
        {
            try
            {
                var detail = _todoRepo.FindById(id);
                if (detail == null)
                {
                    LastErrorMessages.Add("Todo item not found.");
                    return null;
                }
                return new TodoStoreDTO
                {
                    Id = detail.Id,
                    Title = detail.Title,
                    Description = detail.Description,
                    IsCompleted = detail.IsCompleted,
                    CreatedAt = detail.CreatedAt,
                    UpdatedAt = detail.UpdatedAt,
                    IsDeleted = detail.IsDeleted,
                    DeletedAt = detail.DeletedAt
                };
            }
            catch (Exception ex)
            {
                LogError(ex);
                LastErrorMessages.Add(ex.Message);
                return null;
            }
        }

        public bool UpdateTodo(TodoStoreDTO todoStoreDTO)
        {
            try
            {
                // Check Id
                if (todoStoreDTO.Id <= 0)
                {
                    LastErrorMessages.Add("Invalid Id provided for update.");
                    return false; // Invalid Id
                }

                // Backend Validation
                var validator = new TodoStoreDTOValidator();
                var validationResult = validator.Validate(todoStoreDTO);
                if (!validationResult.IsValid)
                {
                    foreach (var error in validationResult.Errors)
                    {
                        LastErrorMessages.Add(error.ErrorMessage);
                    }
                    return false; // Validation failed
                }

                // Find Id
                var existingTodo = _todoRepo.FindById(todoStoreDTO.Id);
                if (existingTodo == null)
                {
                    LastErrorMessages.Add("Todo item not found for update.");
                    return false; // Todo item not found
                }

                // Update the todo item in the database
                bool result = _todoRepo.Update(
                    id: todoStoreDTO.Id,
                    title: todoStoreDTO.Title,
                    description: todoStoreDTO.Description,
                    isCompleted: todoStoreDTO.IsCompleted
                );
                if (!result)
                {
                    LastErrorMessages.Add("Failed to update todo item.");
                }
                return result;
            }
            catch (Exception ex)
            {
                LogError(ex);
                LastErrorMessages.Add(ex.Message);
                return false;
            }
        }

        public bool DeleteTodo(int id)
        {
            try
            {
                // Check Id
                if (id <= 0)
                {
                    LastErrorMessages.Add("Invalid Id provided for deletion.");
                    return false; // Invalid Id
                }
                // Find Id
                var existingTodo = _todoRepo.FindById(id);
                if (existingTodo == null || existingTodo.IsDeleted == true)
                {
                    LastErrorMessages.Add("Todo item not found for deletion.");
                    return false; // Todo item not found
                }
                // Delete the todo item from the database
                bool result = _todoRepo.Delete(id);
                if (!result)
                {
                    LastErrorMessages.Add("Failed to delete todo item.");
                }
                return result;
            }
            catch (Exception ex)
            {
                LogError(ex);
                LastErrorMessages.Add(ex.Message);
                return false;
            }

        }
    }
}
