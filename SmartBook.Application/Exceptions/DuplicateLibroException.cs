using System;

namespace SmartBook.Application.Exceptions
{
    public class DuplicateLibroException : Exception
    {
        public DuplicateLibroException()
        {
        }

        public DuplicateLibroException(string message) : base(message)
        {
        }

        public DuplicateLibroException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
