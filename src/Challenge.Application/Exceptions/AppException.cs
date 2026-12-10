namespace Challenge.Application.Exceptions
{
    public class AppException : Exception
    {
        public AppException(string code, string message) : base(message)
        {
            Code = code;
        }

        public string Code { get; }
    }
}
