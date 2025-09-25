using Application.Interfaces;
using Microsoft.AspNet.Identity;

//using Microsoft.AspNet.Identity;

//using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepo;
        private readonly PasswordHasher _hasher;

        public AuthService(IAuthRepository authRepo)
        {
            _authRepo = authRepo;
            _hasher = new PasswordHasher();
        }

        public bool Register(string username, string password, string role)
        {
            var hash = _hasher.HashPassword(password);
            return _authRepo.Register(username, hash, role);
        }

        //public (int userId, string username, string role)? Login(string username, string password)
        //{
        //    var user = _authRepo.GetUserByUsername(username);
        //    if (user == null) return null;

        //    if (_hasher.VerifyPassword(password, user.PasswordHash))
        //        return (user.UserId, user.Username, user.Role);

        //    return null;
        //}

        //public (int userId, string username, string role)? Login(string username, string password)
        //{
        //    var user = _authRepo.GetUserByUsername(username);
        //    if (!user.HasValue) return null;

        //    var u = user.Value;

        //    if (_hasher.VerifyPassword(password, u.PasswordHash))
        //        return (u.UserId, u.Username, u.Role);

        //    return null;
        //}

        public (int userId, string username, string role)? Login(string username, string password)
        {
            var user = _authRepo.GetUserByUsername(username);
            if (!user.HasValue) return null;

            var u = user.Value;

            var result = _hasher.VerifyHashedPassword(u.PasswordHash, password);

            if (result == PasswordVerificationResult.Success)
                return (u.UserId, u.Username, u.Role);

            return null;
        }


    }


    public interface IAuthRepository
    {
        bool Register(string username, string passwordHash, string role);
        (int UserId, string Username, string PasswordHash, string Role)? GetUserByUsername(string username);
    }

    
}
