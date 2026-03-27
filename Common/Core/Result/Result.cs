using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Common.Core.Result
{
    public class Result
    {
        protected Result()
        {
            IsSuccess = true;
            Error = default;
        }
        protected Result(Error error)
        {
            IsSuccess = false;
            Error = error;
        }
        public bool IsSuccess { get; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public Error? Error { get; }
        
    }
}
