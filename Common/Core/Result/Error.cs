using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Core.Result
{
    public class Error
    {
        private Error(
        string code,
        string description,
        ErrorType errorType,
        int status
        )
        {
            Code = code;
            Description = description;
            ErrorType = errorType;
            Status = status;
        }
        public string Code { get; }
        public string Description { get; }
        public int Status { get; }
        public ErrorType ErrorType { get; }
        public static Error Failure(string code, string description) =>
        new(code, description, ErrorType.Failure,400);
        public static Error NotFound(string code, string description) =>
        new(code, description, ErrorType.NotFound,404);
        public static Error Unauthorized(string code, string description) =>
        new(code, description, ErrorType.AccessUnAuthorized,401);
        public static Error Conflict(string code, string description) =>
        new(code, description, ErrorType.Conflict,400);
    }
}
