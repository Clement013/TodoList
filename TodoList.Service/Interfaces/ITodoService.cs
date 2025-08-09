using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoList.Service.DTOs;

namespace TodoList.Service.Interfaces
{
    public interface ITodoService : IService
    {
        int AddTodo(TodoStoreDTO todoStoreDTO);

        List<TodoStoreDTO> GetAllTodoList();

        TodoStoreDTO GetTodoById(int id);

        bool UpdateTodo(TodoStoreDTO todoStoreDTO);

        bool DeleteTodo(int id);
    }
}
