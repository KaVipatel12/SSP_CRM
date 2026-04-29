using System;

namespace CRM_Api.Exceptions
{
    public class IncompleteChecklistException : Exception
    {
        public IncompleteChecklistException(string message) : base(message)
        {
        }
    }
}
