
namespace StudentManagementv1.Application.DTOs.Registration
{
    public class StudentRegistrationResponseDto
    {
        // Student Details
        public int Student_Id { get; set; }
        public string? Student_Name { get; set; }
        public string? Last_Name { get; set; }
        public string? Gender { get; set; }
        public string? Mobile_Number { get; set; }
        public string? Email_Address { get; set; }
        public DateTime? Birth_Date { get; set; }
        public string? Profile_Photo { get; set; }
        public string? Student_Qualification { get; set; }
        public string? Parent_Name { get; set; }
        public string? Parent_Number { get; set; }
        public string? Student_Code { get; set; }
        public string? Whatsapp_Number { get; set; }
        public string? Local_Address { get; set; }
        public string? Permanent_Address { get; set; }
        public string? Permanent_Identification_Number { get; set; }
        public string? Aadhar_Card_Number { get; set; }
        public string? Aadhar_Card_Photo { get; set; }

        // Branch Details
        public int? Branch_Id { get; set; }
        public string? Branch_Name { get; set; }
        public string? Branch_Code { get; set; }

        // Qualification Details
        public int? Qualification_Id { get; set; }
        public string? Qualification_Name { get; set; }
        public int? Passing_Year { get; set; }
        public string? University { get; set; }
        public string? Medium { get; set; }
        public double? Percentage { get; set; }

        // Registration Details
        public int? Registration_Id { get; set; }
        public DateTime? Registration_Date { get; set; }
        public double? Discount { get; set; }
        public string? Current_Status { get; set; }
        public int? Course_Id { get; set; }
        public string? Course_Name { get; set; }
        public int? Lead_Id { get; set; }
        public string? Registration_Code { get; set; }

        // Payment Details
        public int? Payment_Id { get; set; }
        public DateTime? Payment_Date { get; set; }
        public double? Payment_Amount { get; set; }
        public string? Payment_Mode { get; set; }
        public string? Payment_Description { get; set; }
        public int? Is_Paid { get; set; }
    }
}
