namespace Bank.Domain.Common
{
    public class Result<T>
    {
        public bool Success { get; }
        public string Error { get; }
        public T Data { get; }

        private Result(bool success, T value, string error)
        {
            Success = success;
            Data = value;
            Error = error;
        }

        public static Result<T> Ok(T value) => new(true, value, string.Empty);

        public static Result<T> Fail(string error) => new(false, default!, error);
    }
}

