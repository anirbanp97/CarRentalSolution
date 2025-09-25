using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Security
{
    //public class PasswordHasher
    //{
    //    public string HashPassword(string password)
    //    {
    //        using var sha256 = SHA256.Create();
    //        var bytes = Encoding.UTF8.GetBytes(password);
    //        var hash = sha256.ComputeHash(bytes);
    //        return Convert.ToBase64String(hash);
    //    }

    //    public bool VerifyPassword(string password, string storedHash)
    //    {
    //        var hashOfInput = HashPassword(password);
    //        return hashOfInput == storedHash;
    //    }
    //}

    //public class PasswordHasher
    //{
    //    public string HashPassword(string password)
    //    {
    //        using var sha256 = System.Security.Cryptography.SHA256.Create();
    //        var bytes = System.Text.Encoding.UTF8.GetBytes(password);
    //        var hash = sha256.ComputeHash(bytes);
    //        return Convert.ToBase64String(hash);
    //    }

    //    public bool VerifyPassword(string password, string storedHash)
    //    {
    //        var hashOfInput = HashPassword(password);
    //        return hashOfInput == storedHash;
    //    }
    //}

    public class PasswordHasher
    {
        // পাসওয়ার্ডকে Hash করা
        public string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        // হ্যাশ verify করা
        public bool VerifyPassword(string password, string storedHash)
        {
            var hashOfInput = HashPassword(password);
            return hashOfInput == storedHash;
        }
    }
}
