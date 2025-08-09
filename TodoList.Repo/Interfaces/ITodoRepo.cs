using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoList.Data;

namespace TodoList.Repo.Interfaces
{
    public interface ITodoRepo : IRepo
    {
        #region Create
        int Insert(string title, string description, bool isCompleted);
        #endregion

        #region Read
        List<Todo> FindAll();

        Todo FindById(int id);
        #endregion

        #region Update
        bool Update(int id, string title, string description, bool isCompleted);
        #endregion

        #region Delete
        bool Delete(int id);
        #endregion
    }
}
