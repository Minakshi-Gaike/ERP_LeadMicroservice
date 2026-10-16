using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StudentManagementv1.Application.DTOs.Registration;
using StudentManagementv1.Application.DTOs.StudentDetails;
using StudentManagementv1.Application.DTOs.StudentPayment;
using StudentManagementv1.Application.DTOs.StudentQualification;
using StudentManagementv1.Application.DTOs.StudentRegistration;
using StudentManagementv1.Domain.Entities;
using StudentManagementv1.Infrastructure.Persistence.Identity;

namespace StudentManagementv1.Infrastructure.Persistence.Context
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<StudentDetails> StudentDetails => Set<StudentDetails>();

        public DbSet<StudentRegistration> StudentRegistrations => Set<StudentRegistration>();

        public DbSet<StudentPayment> StudentPayments => Set<StudentPayment>();

        public DbSet<StudentQualification> StudentQualifications => Set<StudentQualification>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.HasDefaultSchema("erpsystem");

            modelBuilder.Entity<StudentDetails>(entity =>
            {
                entity.ToTable("tblstudent_details");
                entity.HasKey(x => x.StudentId);

                entity.Property(x => x.StudentId)
                    .HasColumnName("student_id");

                entity.Property(x => x.StudentName)
                    .HasColumnName("student_name");

                entity.Property(x => x.Gender)
                    .HasColumnName("gender");

                entity.Property(x => x.MobileNumber)
                    .HasColumnName("mobile_number");

                entity.Property(x => x.EmailAddress)
                    .HasColumnName("email_address");

                entity.Property(x => x.Password)
                    .HasColumnName("password");

                entity.Property(x => x.BirthDate)
                    .HasColumnName("birth_date");

                entity.Property(x => x.ProfilePhoto)
                    .HasColumnName("profile_photo");

                entity.Property(x => x.Qualification)
                    .HasColumnName("qualification");

                entity.Property(x => x.ParentName)
                    .HasColumnName("parent_name");

                entity.Property(x => x.ParentNumber)
                    .HasColumnName("parent_number");

                entity.Property(x => x.StudentCode)
                    .HasColumnName("student_code");

                entity.Property(x => x.LastName)
                    .HasColumnName("last_name");

                entity.Property(x => x.WhatsappNumber)
                    .HasColumnName("whatsapp_number");

                entity.Property(x => x.LocalAddress)
                    .HasColumnName("local_address");

                entity.Property(x => x.PermanentAddress)
                    .HasColumnName("permanent_address");

                entity.Property(x => x.PermanentIdentificationNumber)
                    .HasColumnName("permanent_identification_number");

                entity.Property(x => x.AadharCardNumber)
                    .HasColumnName("aadhar_card_number");

                entity.Property(x => x.AadharCardPhoto)
                    .HasColumnName("aadhar_card_photo");

                entity.Property(x => x.BranchId)
                    .HasColumnName("branch_id");
            });

            modelBuilder.Entity<StudentRegistration>(entity =>
            {
                entity.ToTable("tblstudent_registrations");
                entity.HasKey(x => x.RegistrationId);

                entity.Property(x => x.RegistrationId)
                    .HasColumnName("registration_id")
                    .ValueGeneratedOnAdd();

                entity.Property(x => x.StudentId)
                    .HasColumnName("student_id");

                entity.Property(x => x.RegistrationDate)
                    .HasColumnName("registration_date");

                entity.Property(x => x.Discount)
                    .HasColumnName("discount");

                entity.Property(x => x.CurrentStatus)
                    .HasColumnName("current_status")
                    .HasMaxLength(20);

                entity.Property(x => x.CourseId)
                    .HasColumnName("course_id");

                entity.Property(x => x.LeadId)
                    .HasColumnName("lead_id");

                entity.Property(x => x.RegistrationCode)
                    .HasColumnName("registration_code")
                    .HasMaxLength(20)
                    .IsRequired();
            });

            modelBuilder.Entity<StudentPayment>(entity =>
            {
                entity.ToTable("tblstudent_payments");

                entity.HasKey(x => x.PaymentId);

                entity.Property(x => x.PaymentId)
                    .HasColumnName("payment_id");

                entity.Property(x => x.RegistrationId)
                    .HasColumnName("registration_id");

                entity.Property(x => x.PaymentDate)
                    .HasColumnName("payment_date");

                entity.Property(x => x.PaymentAmount)
                    .HasColumnName("payment_amount");

                entity.Property(x => x.PaymentMode)
                    .HasColumnName("payment_mode");

                entity.Property(x => x.PaymentDescription)
                    .HasColumnName("payment_description");

                entity.Property(x => x.IsPaid)
                    .HasColumnName("is_paid");
            });

            modelBuilder.Entity<StudentQualification>(entity =>
            {
                entity.ToTable("tblstudent_qualifications");

                entity.HasKey(x => x.QualificationId);

                entity.Property(x => x.QualificationId)
                    .HasColumnName("qualification_id")
                    .ValueGeneratedOnAdd();

                entity.Property(x => x.StudentId)
                    .HasColumnName("student_id");

                entity.Property(x => x.Qualification)
                    .HasColumnName("qualification")
                    .HasMaxLength(100);

                entity.Property(x => x.PassingYear)
                    .HasColumnName("passing_year");

                entity.Property(x => x.University)
                    .HasColumnName("university")
                    .HasMaxLength(100);

                entity.Property(x => x.Medium)
                    .HasColumnName("medium")
                    .HasMaxLength(20);

                entity.Property(x => x.Percentage)
                    .HasColumnName("percentage");
            });


            modelBuilder.Entity<RegisterStudentResultDto>().HasNoKey();

            modelBuilder.Entity<StudentDetailsResponseDto>(entity =>
            {
                entity.HasNoKey();

                entity.Property(x => x.StudentId)
                    .HasColumnName("student_id");

                entity.Property(x => x.StudentName)
                    .HasColumnName("student_name");

                entity.Property(x => x.Gender)
                    .HasColumnName("gender");

                entity.Property(x => x.MobileNumber)
                    .HasColumnName("mobile_number");

                entity.Property(x => x.EmailAddress)
                    .HasColumnName("email_address");

                entity.Property(x => x.BirthDate)
                    .HasColumnName("birth_date");

                entity.Property(x => x.ProfilePhoto)
                    .HasColumnName("profile_photo");

                entity.Property(x => x.Qualification)
                    .HasColumnName("qualification");

                entity.Property(x => x.ParentName)
                    .HasColumnName("parent_name");

                entity.Property(x => x.ParentNumber)
                    .HasColumnName("parent_number");

                entity.Property(x => x.StudentCode)
                    .HasColumnName("student_code");

                entity.Property(x => x.LastName)
                    .HasColumnName("last_name");

                entity.Property(x => x.WhatsappNumber)
                    .HasColumnName("whatsapp_number");

                entity.Property(x => x.LocalAddress)
                    .HasColumnName("local_address");

                entity.Property(x => x.PermanentAddress)
                    .HasColumnName("permanent_address");

                entity.Property(x => x.PermanentIdentificationNumber)
                    .HasColumnName("permanent_identification_number");

                entity.Property(x => x.AadharCardNumber)
                    .HasColumnName("aadhar_card_number");

                entity.Property(x => x.AadharCardPhoto)
                    .HasColumnName("aadhar_card_photo");

                entity.Property(x => x.BranchId)
                    .HasColumnName("branch_id");

                entity.Property(x => x.BranchName)
                    .HasColumnName("branch_name");

                entity.Property(x => x.BranchCode)
                    .HasColumnName("branch_code");
            });

            modelBuilder.Entity<RestoreStudentResultDto>().HasNoKey();

            modelBuilder.Entity<StudentQualificationResponseDto>(entity =>
            {
                entity.HasNoKey();

                entity.Property(e => e.QualificationId)
                    .HasColumnName("qualification_id");

                entity.Property(e => e.StudentId)
                    .HasColumnName("student_id");

                entity.Property(e => e.StudentName)
                    .HasColumnName("student_name");

                entity.Property(e => e.Qualification)
                    .HasColumnName("qualification");

                entity.Property(e => e.PassingYear)
                    .HasColumnName("passing_year");

                entity.Property(e => e.University)
                    .HasColumnName("university");

                entity.Property(e => e.Medium)
                    .HasColumnName("medium");

                entity.Property(e => e.Percentage)
                    .HasColumnName("percentage");
            });

            modelBuilder.Entity<RestoreQualificationResultDto>().HasNoKey();

            modelBuilder.Entity<RegistrationResponseDto>(entity =>
            {
                entity.HasNoKey();

                entity.Property(e => e.RegistrationId)
                    .HasColumnName("registration_id");

                entity.Property(e => e.StudentId)
                    .HasColumnName("student_id");

                entity.Property(e => e.StudentName)
                    .HasColumnName("student_name");

                entity.Property(e => e.LastName)
                    .HasColumnName("last_name");

                entity.Property(e => e.RegistrationDate)
                    .HasColumnName("registration_date");

                entity.Property(e => e.Discount)
                    .HasColumnName("discount");

                entity.Property(e => e.CurrentStatus)
                    .HasColumnName("current_status");

                entity.Property(e => e.CourseId)
                    .HasColumnName("course_id");

                entity.Property(e => e.CourseName)
                    .HasColumnName("course_name");

                entity.Property(e => e.LeadId)
                    .HasColumnName("lead_id");

                entity.Property(e => e.RegistrationCode)
                    .HasColumnName("registration_code");
            });

            modelBuilder.Entity<RestoreRegistrationResultDto>().HasNoKey();

            modelBuilder.Entity<StudentPaymentResponseDto>(entity =>
            {
                entity.HasNoKey();

                entity.Property(x => x.PaymentId)
                    .HasColumnName("payment_id");

                entity.Property(x => x.PaymentDate)
                    .HasColumnName("payment_date");

                entity.Property(x => x.PaymentAmount)
                    .HasColumnName("payment_amount");

                entity.Property(x => x.PaymentMode)
                    .HasColumnName("payment_mode");

                entity.Property(x => x.PaymentDescription)
                    .HasColumnName("payment_description");

                entity.Property(x => x.IsPaid)
                    .HasColumnName("is_paid");

                entity.Property(x => x.RegistrationId)
                    .HasColumnName("registration_id");

                entity.Property(x => x.RegistrationCode)
                    .HasColumnName("registration_code");

                entity.Property(x => x.StudentId)
                    .HasColumnName("student_id");

                entity.Property(x => x.StudentName)
                    .HasColumnName("student_name");

                entity.Property(x => x.LastName)
                    .HasColumnName("last_name");
            });

            modelBuilder.Entity<RestoreStudentPaymentResultDto>()
                .HasNoKey();

            modelBuilder.Entity<StudentRegistrationResponseDto>(entity =>
            {
                entity.HasNoKey();

                entity.Property(e => e.Student_Id).HasColumnName("student_id");
                entity.Property(e => e.Student_Name).HasColumnName("student_name");
                entity.Property(e => e.Last_Name).HasColumnName("last_name");
                entity.Property(e => e.Gender).HasColumnName("gender");
                entity.Property(e => e.Mobile_Number).HasColumnName("mobile_number");
                entity.Property(e => e.Email_Address).HasColumnName("email_address");
                entity.Property(e => e.Birth_Date).HasColumnName("birth_date");
                entity.Property(e => e.Profile_Photo).HasColumnName("profile_photo");
                entity.Property(e => e.Student_Qualification).HasColumnName("student_qualification");
                entity.Property(e => e.Parent_Name).HasColumnName("parent_name");
                entity.Property(e => e.Parent_Number).HasColumnName("parent_number");
                entity.Property(e => e.Student_Code).HasColumnName("student_code");
                entity.Property(e => e.Whatsapp_Number).HasColumnName("whatsapp_number");
                entity.Property(e => e.Local_Address).HasColumnName("local_address");
                entity.Property(e => e.Permanent_Address).HasColumnName("permanent_address");
                entity.Property(e => e.Permanent_Identification_Number).HasColumnName("permanent_identification_number");
                entity.Property(e => e.Aadhar_Card_Number).HasColumnName("aadhar_card_number");
                entity.Property(e => e.Aadhar_Card_Photo).HasColumnName("aadhar_card_photo");

                entity.Property(e => e.Branch_Id).HasColumnName("branch_id");
                entity.Property(e => e.Branch_Name).HasColumnName("branch_name");
                entity.Property(e => e.Branch_Code).HasColumnName("branch_code");

                entity.Property(e => e.Qualification_Id).HasColumnName("qualification_id");
                entity.Property(e => e.Qualification_Name).HasColumnName("qualification_name");
                entity.Property(e => e.Passing_Year).HasColumnName("passing_year");
                entity.Property(e => e.University).HasColumnName("university");
                entity.Property(e => e.Medium).HasColumnName("medium");
                entity.Property(e => e.Percentage).HasColumnName("percentage");

                entity.Property(e => e.Registration_Id).HasColumnName("registration_id");
                entity.Property(e => e.Registration_Date).HasColumnName("registration_date");
                entity.Property(e => e.Discount).HasColumnName("discount");
                entity.Property(e => e.Current_Status).HasColumnName("current_status");
                entity.Property(e => e.Course_Id).HasColumnName("course_id");
                entity.Property(e => e.Course_Name).HasColumnName("course_name");
                entity.Property(e => e.Lead_Id).HasColumnName("lead_id");
                entity.Property(e => e.Registration_Code).HasColumnName("registration_code");

                entity.Property(e => e.Payment_Id).HasColumnName("payment_id");
                entity.Property(e => e.Payment_Date).HasColumnName("payment_date");
                entity.Property(e => e.Payment_Amount).HasColumnName("payment_amount");
                entity.Property(e => e.Payment_Mode).HasColumnName("payment_mode");
                entity.Property(e => e.Payment_Description).HasColumnName("payment_description");
                entity.Property(e => e.Is_Paid).HasColumnName("is_paid");
            });

          
modelBuilder.Entity<RegisterExistingStudentCourseResponseDto>(entity =>
{
    entity.HasNoKey();

    entity.Property(x => x.StatusCode)
        .HasColumnName("StatusCode");

    entity.Property(x => x.Message)
        .HasColumnName("Message");

    entity.Property(x => x.RegistrationId)
        .HasColumnName("RegistrationId");

    entity.Property(x => x.ActualFees)
        .HasColumnName("ActualFees");

    entity.Property(x => x.Discount)
        .HasColumnName("Discount");

    entity.Property(x => x.FinalFees)
        .HasColumnName("FinalFees");

    entity.Property(x => x.PaidAmount)
        .HasColumnName("PaidAmount");

    entity.Property(x => x.RemainingBalance)
        .HasColumnName("RemainingBalance");
});


        }
    }
}