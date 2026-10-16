using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StudentManagementv1.Application.Contracts;
using StudentManagementv1.Application.DTOs.Email;
using StudentManagementv1.Application.DTOs.Registration;
using StudentManagementv1.Application.Interfaces;
using StudentManagementv1.Application.Interfaces.CodeGeneration;
using StudentManagementv1.Application.Interfaces.Course;
using StudentManagementv1.Application.Interfaces.Registration;
using StudentManagementv1.Domain.Entities;
using StudentManagementv1.Infrastructure.Persistence.Context;
using StudentManagementv1.Infrastructure.Persistence.Identity;

namespace StudentManagementv1.Infrastructure.Services.Registration
{
    public class StudentRegistrationService : IStudentRegistrationService
    {
        private readonly IGenericRepository _repository;
        private readonly IStudentCodeService _studentCodeService;
        private readonly IPermanentIdentificationNumberService _pinService;
        private readonly IRegistrationCodeService _registrationCodeService;
        private readonly IPasswordGenerationService _passwordGenerationService;
        private readonly IEmailService _emailService;
        private readonly ILogger<StudentRegistrationService> _logger;
        private readonly ICourseServiceClient _courseServiceClient;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        private const string StoredProcedure =
            "erpsystem.sp_register_student";

        public StudentRegistrationService(
            IGenericRepository repository,
            IStudentCodeService studentCodeService,
            IPermanentIdentificationNumberService pinService,
            IRegistrationCodeService registrationCodeService,
            IPasswordGenerationService passwordGenerationService,
            IEmailService emailService,
            ILogger<StudentRegistrationService> logger,
            ICourseServiceClient courseServiceClient,
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)

        {
            _repository = repository;
            _studentCodeService = studentCodeService;
            _pinService = pinService;
            _registrationCodeService = registrationCodeService;
            _passwordGenerationService = passwordGenerationService;
            _emailService = emailService;
            _logger = logger;
            _courseServiceClient = courseServiceClient;
            _context = context;
            _userManager = userManager;
        }

        //public async Task<RegisterStudentResponseDto> RegisterStudentAsync(RegisterStudentRequestDto request)
        //{
        //    var course = await _courseServiceClient.GetCourseByIdAsync(request.CourseId);

        //    if (course == null)
        //    {
        //        throw new KeyNotFoundException("Course not found.");
        //    }

        //    if (course.FeesAmount == null)
        //    {
        //        throw new InvalidOperationException(
        //            "Fees are not configured for the selected course.");
        //    }

        //    var actualFees = course.FeesAmount.Value;
        //    var discount = (decimal)(request.Discount ?? 0);

        //    if (discount < 0 || discount > actualFees)
        //    {
        //        throw new ArgumentException(
        //            "Discount cannot be negative or greater than course fees.");
        //    }

        //    var finalFees = actualFees - discount;

        //    var studentCode =
        //        await _studentCodeService.GenerateStudentCodeAsync();

        //    var password =
        //        _passwordGenerationService.GeneratePassword();

        //    var permanentIdentificationNumber =
        //        await _pinService.GeneratePermanentIdentificationNumberAsync(
        //            request.BranchId);

        //    var registrationCode =
        //        await _registrationCodeService.GenerateRegistrationCodeAsync(
        //            request.BranchId,
        //            request.RegistrationDate);

        //    var result =
        //        await _repository.ExecuteQueryAsync<RegisterStudentResultDto>(
        //            StoredProcedure,

        //            new StoredProcedureParameter
        //            {
        //                Name = "@student_name",
        //                Value = request.StudentName.Trim()
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@last_name",
        //                Value = request.LastName.Trim()
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@gender",
        //                Value = request.Gender.Trim()
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@mobile_number",
        //                Value = request.MobileNumber.Trim()
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@email_address",
        //                Value = request.EmailAddress.Trim()
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@password",
        //                Value = password
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@birth_date",
        //                Value = request.BirthDate
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@profile_photo",
        //                Value = DBNull.Value
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@parent_name",
        //                Value = request.ParentName
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@parent_number",
        //                Value = request.ParentNumber
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@student_code",
        //                Value = studentCode
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@whatsapp_number",
        //                Value = request.WhatsappNumber
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@local_address",
        //                Value = request.LocalAddress
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@permanent_address",
        //                Value = request.PermanentAddress.Trim()
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@permanent_identification_number",
        //                Value = permanentIdentificationNumber
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@aadhar_card_number",
        //                Value = request.AadharCardNumber.Trim()
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@aadhar_card_photo",
        //                Value = request.AadharCardPhoto
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@branch_id",
        //                Value = request.BranchId
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@qualification",
        //                Value = request.Qualification.Trim()
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@passing_year",
        //                Value = request.PassingYear
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@university",
        //                Value = request.University
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@medium",
        //                Value = request.Medium
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@percentage",
        //                Value = request.Percentage
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@registration_date",
        //                Value = request.RegistrationDate
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@discount",
        //                Value = request.Discount
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@current_status",
        //                Value = request.CurrentStatus
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@course_id",
        //                Value = request.CourseId
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@lead_id",
        //                Value = request.LeadId
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@registration_code",
        //                Value = registrationCode
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@payment_date",
        //                Value = request.PaymentDate
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@payment_amount",
        //                Value = request.PaymentAmount
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@payment_mode",
        //                Value = request.PaymentMode.Trim()
        //            },

        //            new StoredProcedureParameter
        //            {
        //                Name = "@payment_description",
        //                Value = request.PaymentDescription
        //            }

        //            //new StoredProcedureParameter
        //            //{
        //            //    Name = "@is_paid",
        //            //    Value = request.IsPaid ?? 0
        //            //}
        //        );

        //    var response = result.FirstOrDefault();

        //    if (response?.StatusCode == 200)
        //    {
        //        var existingUser = await _userManager.FindByNameAsync(studentCode);

        //        if (existingUser == null)
        //        {
        //            var user = new ApplicationUser
        //            {
        //                UserName = studentCode,
        //                Email = request.EmailAddress.Trim(),
        //                PhoneNumber = request.MobileNumber.Trim(),
        //                EmailConfirmed = false,
        //                IsActive = true
        //            };

        //            var identityResult = await _userManager.CreateAsync(user, password);

        //            if (!identityResult.Succeeded)
        //            {
        //                var errors = string.Join(
        //                    ", ",
        //                    identityResult.Errors.Select(e => e.Description));

        //                _logger.LogError(
        //                    "Student registration succeeded, but Identity account creation failed for {StudentCode}. Errors: {Errors}",
        //                    studentCode,
        //                    errors);

        //                throw new InvalidOperationException(
        //                    "Student registration succeeded, but login account creation failed. Please contact the administrator.");
        //            }


        //            var roleResult = await _userManager.AddToRoleAsync(user, "Student");

        //            if (!roleResult.Succeeded)
        //            {
        //                var errors = string.Join(
        //                    ", ",
        //                    roleResult.Errors.Select(e => e.Description));

        //                _logger.LogError(
        //                    "Identity account created, but Student role assignment failed for {StudentCode}. Errors: {Errors}",
        //                    studentCode,
        //                    errors);

        //                throw new InvalidOperationException(
        //                    "Student account was created, but role assignment failed. Please contact the administrator.");
        //            }

        //        }
        //    }

        //    // Send email only after successful database registration.
        //    if (response?.StatusCode == 200)
        //    {
        //        try
        //        {
        //            var emailRequest = new EmailRequestDto
        //            {
        //                ToEmail = request.EmailAddress.Trim(),
        //                Subject = "CIIT Student Registration Details",

        //                Body = $"""
        //                <html>
        //                <body style="font-family: Arial, sans-serif; line-height: 1.6;">
        //                    <h2>Welcome to CIIT Training Institute</h2>

        //                    <p>Dear {System.Net.WebUtility.HtmlEncode(request.StudentName.Trim())},</p>

        //                    <p>
        //                        Your student registration has been completed successfully.
        //                        Please find your login credentials below.
        //                    </p>

        //                    <h3>Login Credentials</h3>

        //                    <table border="1" cellpadding="8" cellspacing="0"
        //                           style="border-collapse: collapse;">
        //                        <tr>
        //                            <td><strong>Username (Student Code)</strong></td>
        //                            <td>{System.Net.WebUtility.HtmlEncode(studentCode)}</td>
        //                        </tr>
        //                        <tr>
        //                            <td><strong>Password</strong></td>
        //                            <td>{System.Net.WebUtility.HtmlEncode(password)}</td>
        //                        </tr>
        //                    </table>

        //                    <h3>Registration Details</h3>

        //                    <table border="1" cellpadding="8" cellspacing="0"
        //                           style="border-collapse: collapse;">
        //                        <tr>
        //                            <td><strong>Permanent Identification Number (PIN)</strong></td>
        //                            <td>{System.Net.WebUtility.HtmlEncode(permanentIdentificationNumber)}</td>
        //                        </tr>
        //                        <tr>
        //                            <td><strong>Registration Code</strong></td>
        //                            <td>{System.Net.WebUtility.HtmlEncode(registrationCode)}</td>
        //                        </tr>
        //                    </table>

        //                    <p>
        //                        Please keep your login credentials secure and do not share
        //                        your password with anyone.
        //                    </p>

        //                    <p>
        //                        Regards,<br />
        //                        CIIT Training Institute
        //                    </p>
        //                </body>
        //                </html>
        //                """
        //            };

        //            await _emailService.SendEmailAsync(emailRequest);
        //        }
        //        catch (Exception ex)
        //        {
        //            // Registration is already complete. Email failure must not
        //            // change the successful registration response.
        //            _logger.LogError(
        //                ex,
        //                "Student registered successfully, but email sending failed. Email: {EmailAddress}, StudentCode: {StudentCode}",
        //                request.EmailAddress,
        //                studentCode);
        //        }
        //    }

        //    return new RegisterStudentResponseDto
        //    {
        //        StatusCode = response?.StatusCode ?? 500,
        //        Message = response?.Message
        //            ?? "Student registration failed."
        //    };
        //}



        public async Task<RegisterStudentResponseDto> RegisterStudentAsync(
            RegisterStudentRequestDto request)
        {
            var course = await _courseServiceClient.GetCourseByIdAsync(request.CourseId);

            if (course == null)
                throw new KeyNotFoundException("Course not found.");

            if (course.FeesAmount == null)
                throw new InvalidOperationException(
                    "Fees are not configured for the selected course.");

            var actualFees = course.FeesAmount.Value;
            var discount = (decimal)(request.Discount ?? 0);

            if (discount < 0 || discount > actualFees)
                throw new ArgumentException(
                    "Discount cannot be negative or greater than course fees.");

            var email = request.EmailAddress.Trim();
            var mobileNumber = request.MobileNumber.Trim();

            var existingUser = await _userManager.FindByEmailAsync(email);

            if (existingUser != null)
            {
                return new RegisterStudentResponseDto
                {
                    StatusCode = 409,
                    Message = "An account with this email already exists."
                };
            }

            var studentCode =
                await _studentCodeService.GenerateStudentCodeAsync();

            var password = _passwordGenerationService.GeneratePassword();

            var permanentIdentificationNumber =
                await _pinService.GeneratePermanentIdentificationNumberAsync(
                    request.BranchId);

            var registrationCode =
                await _registrationCodeService.GenerateRegistrationCodeAsync(
                    request.BranchId,
                    request.RegistrationDate);

            var strategy = _context.Database.CreateExecutionStrategy();

            var response = await strategy.ExecuteAsync(async () =>
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync();

                try
                {
                    // 1. Create Identity user.
                    var user = new ApplicationUser
                    {
                        UserName = studentCode,
                        Email = email,
                        PhoneNumber = mobileNumber,
                        EmailConfirmed = false,
                        IsActive = true
                    };

                    var identityResult =
                        await _userManager.CreateAsync(user, password);

                    if (!identityResult.Succeeded)
                    {
                        var errors = string.Join(
                            ", ",
                            identityResult.Errors.Select(e => e.Description));

                        throw new InvalidOperationException(
                            $"Identity account creation failed: {errors}");
                    }

                    // 2. Assign Student role.
                    var roleResult =
                        await _userManager.AddToRoleAsync(user, "Student");

                    if (!roleResult.Succeeded)
                    {
                        var errors = string.Join(
                            ", ",
                            roleResult.Errors.Select(e => e.Description));

                        throw new InvalidOperationException(
                            $"Student role assignment failed: {errors}");
                    }

                    // 3. Execute student registration stored procedure.
                    var results =
                        await _repository.ExecuteQueryAsync<RegisterStudentResultDto>(
                            StoredProcedure,

                            new StoredProcedureParameter
                            {
                                Name = "@student_name",
                                Value = request.StudentName.Trim()
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@last_name",
                                Value = request.LastName.Trim()
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@gender",
                                Value = request.Gender.Trim()
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@mobile_number",
                                Value = mobileNumber
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@email_address",
                                Value = email
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@password",
                                Value = password
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@birth_date",
                                Value = request.BirthDate
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@profile_photo",
                                Value = DBNull.Value
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@parent_name",
                                Value = request.ParentName
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@parent_number",
                                Value = request.ParentNumber
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@student_code",
                                Value = studentCode
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@whatsapp_number",
                                Value = request.WhatsappNumber
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@local_address",
                                Value = request.LocalAddress
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@permanent_address",
                                Value = request.PermanentAddress.Trim()
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@permanent_identification_number",
                                Value = permanentIdentificationNumber
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@aadhar_card_number",
                                Value = request.AadharCardNumber.Trim()
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@aadhar_card_photo",
                                Value = request.AadharCardPhoto
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@branch_id",
                                Value = request.BranchId
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@qualification",
                                Value = request.Qualification.Trim()
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@passing_year",
                                Value = request.PassingYear
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@university",
                                Value = request.University
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@medium",
                                Value = request.Medium
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@percentage",
                                Value = request.Percentage
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@registration_date",
                                Value = request.RegistrationDate
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@discount",
                                Value = request.Discount
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@current_status",
                                Value = request.CurrentStatus
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@course_id",
                                Value = request.CourseId
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@lead_id",
                                Value = request.LeadId
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@registration_code",
                                Value = registrationCode
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@payment_date",
                                Value = request.PaymentDate
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@payment_amount",
                                Value = request.PaymentAmount
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@payment_mode",
                                Value = request.PaymentMode.Trim()
                            },
                            new StoredProcedureParameter
                            {
                                Name = "@payment_description",
                                Value = request.PaymentDescription
                            }
                        );

                    var result = results.FirstOrDefault();

                    if (result == null)
                    {
                        throw new InvalidOperationException(
                            "Student registration returned no response.");
                    }

                    if (result.StatusCode != 200)
                    {
                        await transaction.RollbackAsync();

                        return result;
                    }

                    await transaction.CommitAsync();

                    return result;
                }
                catch
                {
                    try
                    {
                        await transaction.RollbackAsync();
                    }
                    catch (Exception rollbackException)
                    {
                        _logger.LogError(
                            rollbackException,
                            "Failed to roll back student registration.");
                    }

                    throw;
                }
            });

            // Send email only after successful transaction.
            if (response.StatusCode == 200)
            {
                try
                {
                    var emailRequest = new EmailRequestDto
                    {
                        ToEmail = email,
                        Subject = "CIIT Student Registration Details",
                        Body = $"""
                <html>
                <body style="font-family: Arial, sans-serif; line-height: 1.6;">
                    <h2>Welcome to CIIT Training Institute</h2>
                    <p>Dear {System.Net.WebUtility.HtmlEncode(request.StudentName.Trim())},</p>
                    <p>Your student registration has been completed successfully.</p>

                    <h3>Login Credentials</h3>
                    <table border="1" cellpadding="8" cellspacing="0"
                           style="border-collapse: collapse;">
                        <tr>
                            <td><strong>Username (Student Code)</strong></td>
                            <td>{System.Net.WebUtility.HtmlEncode(studentCode)}</td>
                        </tr>
                        <tr>
                            <td><strong>Password</strong></td>
                            <td>{System.Net.WebUtility.HtmlEncode(password)}</td>
                        </tr>
                    </table>

                    <h3>Registration Details</h3>
                    <table border="1" cellpadding="8" cellspacing="0"
                           style="border-collapse: collapse;">
                        <tr>
                            <td><strong>Permanent Identification Number (PIN)</strong></td>
                            <td>{System.Net.WebUtility.HtmlEncode(permanentIdentificationNumber)}</td>
                        </tr>
                        <tr>
                            <td><strong>Registration Code</strong></td>
                            <td>{System.Net.WebUtility.HtmlEncode(registrationCode)}</td>
                        </tr>
                    </table>

                    <p>Please keep your login credentials secure.</p>
                    <p>Regards,<br />CIIT Training Institute</p>
                </body>
                </html>
                """
                    };

                    await _emailService.SendEmailAsync(emailRequest);
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Student registration succeeded, but email sending failed for {EmailAddress}, StudentCode {StudentCode}.",
                        email,
                        studentCode);
                }
            }

            return new RegisterStudentResponseDto
            {
                StatusCode = response.StatusCode,
                Message = response.Message
            };
        }

        public async Task<List<StudentRegistrationResponseDto>> GetAllAsync()
        {
            return await _repository.ExecuteQueryAsync<StudentRegistrationResponseDto>("erpsystem.sp_get_student_registration",
                    new StoredProcedureParameter
                    {
                        Name = "@Type",
                        Value = "GetAll"
                    });
        }

        public async Task<StudentRegistrationResponseDto> GetByIdAsync(int studentId)
        {
            if (studentId <= 0)
            {
                throw new ArgumentException(
                    "Please provide a valid student ID.");
            }

            var result = await _repository.ExecuteQueryAsync<StudentRegistrationResponseDto>(
                    "erpsystem.sp_get_student_registration",
                    new StoredProcedureParameter
                    {
                        Name = "@Type",
                        Value = "GetById"
                    },
                    new StoredProcedureParameter
                    {
                        Name = "@student_id",
                        Value = studentId
                    });

            var student = result.FirstOrDefault();

            if (student == null)
            {
                throw new KeyNotFoundException(
                    $"Student with ID {studentId} was not found.");
            }

            return student;
        }
        public async Task<CourseFeesResponseDto> GetCourseFeesAsync(int courseId,decimal discount = 0)
        {
            if (courseId <= 0)
            {
                throw new ArgumentException(
                    "Please provide a valid course ID.");
            }

            if (discount < 0)
            {
                throw new ArgumentException(
                    "Discount cannot be negative.");
            }

            var course = await _courseServiceClient.GetCourseByIdAsync(courseId);

            if (course == null)
            {
                throw new KeyNotFoundException(
                    "Course not found.");
            }

            if (course.FeesAmount == null)
            {
                throw new InvalidOperationException(
                    "Fees are not configured for the selected course.");
            }

            decimal actualFees = course.FeesAmount.Value;

            if (discount > actualFees)
            {
                throw new ArgumentException(
                    "Discount cannot be greater than course fees.");
            }

            decimal finalFees = actualFees - discount;

            return new CourseFeesResponseDto
            {
                CourseId = course.CourseId,
                CourseName = course.CourseName,
                ActualFees = actualFees,
                Discount = discount,
                FinalFees = finalFees
            };
        }

        public async Task<RegisterExistingStudentCourseResponseDto>RegisterExistingStudentCourseAsync(
                RegisterExistingStudentCourseRequestDto request)
        {
            if (request.StudentId <= 0)
                throw new ArgumentException("Please provide a valid student ID.");

            if (request.CourseId <= 0)
                throw new ArgumentException("Please select a valid course.");

            StudentManagementv1.Domain.Entities.StudentDetails? student =
                await GetExistingStudentAsync(request.StudentId);

            if (student == null)
                throw new KeyNotFoundException("Student not found.");

            if (student.BranchId == null || student.BranchId <= 0)
                throw new InvalidOperationException(
                    "Branch is not configured for this student.");

            var course = await _courseServiceClient.GetCourseByIdAsync(
                request.CourseId);

            if (course == null)
                throw new KeyNotFoundException("Course not found.");

            if (course.FeesAmount == null)
                throw new InvalidOperationException(
                    "Fees are not configured for the selected course.");

            var actualFees = course.FeesAmount.Value;
            var discount = (decimal)request.Discount;

            if (discount < 0 || discount > actualFees)
                throw new ArgumentException(
                    "Discount cannot be negative or greater than course fees.");

            var finalFees = actualFees - discount;
            var paymentAmount = (decimal)request.PaymentAmount;

            if (paymentAmount < 0 || paymentAmount > finalFees)
                throw new ArgumentException(
                    "Payment amount cannot be negative or greater than final fees.");

            if (request.LeadId <= 0)
            {
                throw new ArgumentException("Valid LeadId is required.");
            }

            var registrationDate = DateTime.Now;

            var registrationCode =
                await _registrationCodeService.GenerateRegistrationCodeAsync(
                    student.BranchId.Value,
                    registrationDate);

            var result =
                await _repository.ExecuteQueryAsync<RegisterExistingStudentCourseResponseDto>(
                    "erpsystem.sp_register_existing_student_course",

                    new StoredProcedureParameter
                    {
                        Name = "@student_id",
                        Value = request.StudentId
                    },
                    new StoredProcedureParameter
                    {
                        Name = "@course_id",
                        Value = request.CourseId
                    },
                    new StoredProcedureParameter
                    {
                        Name = "@registration_code",
                        Value = registrationCode
                    },
                    new StoredProcedureParameter
                    {
                        Name = "@discount",
                        Value = discount
                    },
                    new StoredProcedureParameter
                    {
                        Name = "@current_status",
                        Value = "Registered"
                    },
                    new StoredProcedureParameter
                    { 
                        Name = "@lead_id", 
                        Value = request.LeadId 
                    },
                    new StoredProcedureParameter
                    {
                        Name = "@payment_date",
                        Value = request.PaymentDate ?? registrationDate
                    },
                    new StoredProcedureParameter
                    {
                        Name = "@payment_amount",
                        Value = paymentAmount
                    },
                    new StoredProcedureParameter
                    {
                        Name = "@payment_mode",
                        Value = (object?)request.PaymentMode ?? DBNull.Value
                    },
                    new StoredProcedureParameter
                    {
                        Name = "@payment_description",
                        Value = (object?)request.PaymentDescription ?? DBNull.Value
                    },
                    new StoredProcedureParameter
                    {
                        Name = "@is_paid",
                        Value = paymentAmount >= finalFees ? 1 : 0
                    });

            var response = result.FirstOrDefault();

            return response ?? new RegisterExistingStudentCourseResponseDto
            {
                StatusCode = 500,
                Message = "Course registration failed."
            };
        }

        private async Task<StudentManagementv1.Domain.Entities.StudentDetails?>
            GetExistingStudentAsync(int studentId)
        {
            return await _context.StudentDetails
                .FirstOrDefaultAsync(x => x.StudentId == studentId);
        }

    }
}

