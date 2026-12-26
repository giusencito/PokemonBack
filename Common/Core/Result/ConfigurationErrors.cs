using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Core.Result
{
    public static class ConfigurationErrors
    {
        public static Error NotFound(Guid id) =>
            Error.NotFound("Configurations.NotFound", $"Configuration with Id: {id} not found");
        public static Error NotFound(string name) =>
           Error.NotFound("Configurations.NotFound", $"Configuration with Name: {name} not found");

        public static Error Unauthorized(string description) =>
            Error.Unauthorized("Configurations.Unauthorized", description);

        public static Error Conflict(string name) =>
            Error.Conflict("Configurations.Conflict", $"Configuration with Name: {name} already exists");

        public static Error CreateFailure =>
            Error.Failure("Configurations.CreateFailure", $"Something went wrong in creating configuration");

        public static Error UpdateFailure =>
            Error.Failure("Configurations.UpdateFailure", $"Something went wrong in updating configuration");

        public static Error DeleteFailure =>
            Error.Failure("Configurations.DeleteFailure", $"Something went wrong in deleting configuration");
        public static Error Perzonalized(string error) =>
            Error.Failure("Configurations.Perzonalized", error);
    }
}
