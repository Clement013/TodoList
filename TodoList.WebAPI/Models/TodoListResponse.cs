using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace TodoList.WebAPI.Models
{
    public class CreatedTodoResp
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public string? Description { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
    public class TodoListResp
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public string? Description { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
