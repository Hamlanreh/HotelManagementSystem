using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Shared.Results
{
    public class BaseResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class BaseResult<T> : BaseResult
    {
        public T? Data { get; set; }
    }
}
