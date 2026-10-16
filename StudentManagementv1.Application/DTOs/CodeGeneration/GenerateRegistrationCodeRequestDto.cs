using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace StudentManagementv1.Application.DTOs.CodeGeneration
{
    public class GenerateRegistrationCodeRequestDto
    {
        [Required]
        public int StudentId { get; set; }

        [Required]
        public DateTime RegistrationDate { get; set; }
    }
}
