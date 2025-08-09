using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using TodoList.Common.Extensions;

namespace TodoList.Service
{
    public interface IService
    {
        List<string> LastErrorMessages { get; }
    }

    public class _BaseService: IService
    {
        protected List<string> _lastErrorMessages;
        protected readonly ILogger _logger;

        public List<string> LastErrorMessages
        {
            get
            {
                if (_lastErrorMessages == null)
                {
                    this._lastErrorMessages = new List<string>();
                }

                return this._lastErrorMessages;
            }
            protected set
            {
                _lastErrorMessages = value;
            }
        }

        protected void LogError(object obj)
        {
            _logger.LogError("System Error: {0}", obj.ToJSON());
        }
    }
}
