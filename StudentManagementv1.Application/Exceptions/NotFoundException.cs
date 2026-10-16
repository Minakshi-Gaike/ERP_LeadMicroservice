using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagementv1.Application.Exceptions
{
    public class NotFoundException : Exception 
    { 
        public NotFoundException(string message) : base(message) 
        { } 
    }
}
