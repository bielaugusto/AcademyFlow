using System;

namespace AcademyFlow.Domain.Exceptions
{
    public class DominioException : Exception
    {
        public DominioException(string message) : base(message)
        {
        }
    }
}
