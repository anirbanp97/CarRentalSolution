using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IAuthService
    {
        bool Register(string username, string password, string role);
        (int userId, string username, string role)? Login(string username, string password);
    }
}
