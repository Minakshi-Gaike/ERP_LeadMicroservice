using System.Security.Cryptography;
using StudentManagementv1.Application.Interfaces.CodeGeneration;

namespace StudentManagementv1.Infrastructure.Services.CodeGeneration
{
    public class PasswordGenerationService : IPasswordGenerationService
    {
        public string GeneratePassword(int length = 10)
        {
            const string characters = "ABCDEFGHJKLMNPQRSTUVWXYZ" + "abcdefghijkmnopqrstuvwxyz" + "23456789" + "!@#$%^&*";

            if (length < 4)
            {
                throw new ArgumentException("Password length must be at least 4.", nameof(length));
            }

            var password = new char[length];

            for (int i = 0; i < length; i++)
            {
                password[i] = characters[RandomNumberGenerator.GetInt32(characters.Length)];
            }

            return new string(password);
        }
    }
}