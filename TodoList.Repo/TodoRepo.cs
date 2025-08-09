using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoList.Data;
using TodoList.Repo.Interfaces;

namespace TodoList.Repo
{
    public class TodoRepo(TodoDbContext dbContext) : _BaseRepo, ITodoRepo
    {
        protected readonly TodoDbContext _dbContext = dbContext;

        #region Create
        public int Insert(string title, string description, bool isCompleted)
        {
            try
            {
                Todo todo = new()
                {
                    Title = title,
                    Description = description,
                    IsCompleted = isCompleted,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now,
                    IsDeleted = false, // Assuming 1 means not deleted
                    DeletedAt = null
                };
                _dbContext.Todos.Add(todo);
                _dbContext.SaveChanges();
                return todo.Id;
            }
            catch (DbUpdateException ex)
            {
                this.ProcessAndSetErrorMessages(ex);
                return 0;
            }
        }
        #endregion

        #region Read
        public List<Todo> FindAll()
        {
            return _dbContext.Todos.Where(x => x.IsDeleted == false).ToList();
        }
        public Todo FindById(int id)
        {
            return _dbContext.Todos.FirstOrDefault(x => x.Id == id);
        }
        #endregion

        #region Update
        public bool Update(int id, string title, string description, bool isCompleted)
        {
            try
            {
                var todo = _dbContext.Todos.FirstOrDefault(x => x.Id == id);
                if (todo == null)
                {
                    return false; // Not found
                }
                todo.Title = title;
                todo.Description = description;
                todo.IsCompleted = isCompleted;
                todo.UpdatedAt = DateTime.Now;
                _dbContext.SaveChanges();
                return true;
            }
            catch (DbUpdateException ex)
            {
                this.ProcessAndSetErrorMessages(ex);
                return false;
            }
        }
        #endregion

        #region Delete
        public bool Delete(int id)
        {
            try
            {
                var todo = _dbContext.Todos.Where(x => x.IsDeleted == false).FirstOrDefault(x => x.Id == id);
                if (todo == null)
                {
                    return false; // Not found
                }
                todo.IsDeleted = true;
                todo.DeletedAt = DateTime.Now;
                _dbContext.SaveChanges();
                return true;
            }
            catch (DbUpdateException ex)
            {
                this.ProcessAndSetErrorMessages(ex);
                return false;
            }
        }
        #endregion

    }
}
