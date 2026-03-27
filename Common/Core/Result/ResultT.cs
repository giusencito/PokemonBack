using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Core.Result
{
    public sealed class ResultT<T> : Result
    {
        private readonly T? _value;
        private ResultT(
        T value
        ) : base()
        {
            _value = value;
        }
        private ResultT(
        Error error
         ) : base(error)
        {
            _value = default;
        }
        public T Value =>
        IsSuccess ? _value! : throw new InvalidOperationException("Value can not be accessed when IsSuccess is false");

        public static implicit operator ResultT<T>(Error error) =>
        new(error);

        public static implicit operator ResultT<T>(T value) =>
        new(value);

        public static ResultT<T> Success(T value) =>
        new(value);
        public static ResultT<T> Failure(Error error) =>
        new(error);
    }
}
