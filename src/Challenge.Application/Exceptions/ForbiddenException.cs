using System;
using System.Collections.Generic;
using System.Text;

namespace Challenge.Application.Exceptions
{
    public sealed class ForbiddenException : AppException
    {
        public ForbiddenException(string message) : base("auth.forbidden", message)
        {
        }
    }
}
