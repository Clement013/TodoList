using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoList.Common.API
{
    public class ApiResponseBase
    {
        public ApiResponseBaseStatus Status { get; set; }

        public string? Message { get; set; }
    }

    public class ApiResponseBase<T>
    {
        public ApiResponseBaseStatus Status { get; set; }

        public string? Message { get; set; }

        public T? Data { get; set; }
    }

    public enum ApiResponseBaseStatus
    {
        Success = 1,
        Failed,
        Error
    }
}
