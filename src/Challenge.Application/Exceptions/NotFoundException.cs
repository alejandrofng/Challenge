using System;
using System.Collections.Generic;
using System.Text;

namespace Challenge.Application.Exceptions
{
    public sealed class NotFoundException : AppException
    {
        public NotFoundException(string message) : base("NOT_FOUND", message)
        {
        }
    }
}
