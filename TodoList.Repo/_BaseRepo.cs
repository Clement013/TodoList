using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoList.Repo
{
    public interface IRepo
    {
        List<string> LastErrors { get; set; }
    }

    public class _BaseRepo : IRepo
    {
        private List<string> _lastErrors;
        public List<string> LastErrors
        {
            get
            {
                if (_lastErrors == null)
                {
                    this._lastErrors = new List<string>();
                }

                return this._lastErrors;
            }
            set
            {
                _lastErrors = value;
            }
        }

        protected void ProcessAndSetErrorMessages(DbUpdateException ex)
        {
            LastErrors.Add($"DbUpdateException error details - {ex?.InnerException?.InnerException?.Message}");

            foreach (var eve in ex.Entries)
            {
                LastErrors.Add(string.Format("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                    eve.Entity.GetType().Name, eve.State));
            }

        }
    }
}
