using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagementv1.Application.Exceptions
{
    public class ConflictException : Exception
    {
        public ConflictException(string message) 
            : base(message) 
        {
        }
    }
}
