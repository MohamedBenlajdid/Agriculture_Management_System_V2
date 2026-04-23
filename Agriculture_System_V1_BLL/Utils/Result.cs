using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.Utils
{
    public class Result<T>
    {
        public bool IsSuccess { get; private set; }

        public string Error { get; private set; }

        public T Data { get; private set; }

        public List<string> Errors { get; private set; }

        public static Result<T> Success(T data)
            => new Result<T>
            {
                IsSuccess = true,
                Data = data
            };

        public static Result<T> Failure(string error)
            => new Result<T>
            {
                IsSuccess = false,
                Error = error,
                Errors = new List<string> { error }
            };

        public static Result<T> Failure(List<string> errors)
    => new Result<T>
    {
        IsSuccess = false,
        Errors = errors ?? new List<string>(),
        Error = errors != null && errors.Count > 0 ? errors[0] : null
    };

        public static Result<T> FromValidation(ValidationResult validation)
            => new Result<T>
            {
                IsSuccess = false,
                Errors = new List<string>(validation.Errors)
            };
    }

}
