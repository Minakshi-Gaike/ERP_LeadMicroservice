using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagementv1.Application.Configuration
{
    public class EmailSettings
    { 
        public string EmailId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty; 
        public string Host { get; set; } = string.Empty; 
        public int Port { get; set; } 
        public bool UseSSL { get; set; } 
    }
}
