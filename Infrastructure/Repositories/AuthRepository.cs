using Application.Services;
using Infrastructure.Data;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly SqlHelper _db;

        public AuthRepository(SqlHelper db)
        {
            _db = db;
        }

        public bool Register(string username, string passwordHash, string role)
        {
            try
            {
                _db.ExecuteNonQuery("sp_RegisterUser",
                    new SqlParameter("@Username", username),
                    new SqlParameter("@PasswordHash", passwordHash),
                    new SqlParameter("@Role", role));
                return true;
            }
            catch
            {
                return false;
            }
        }

        public (int UserId, string Username, string PasswordHash, string Role)? GetUserByUsername(string username)
        {
            var dt = _db.ExecuteDataTable("sp_LoginUser",
                new SqlParameter("@Username", username));

            if (dt.Rows.Count == 0) return null;

            var row = dt.Rows[0];
            return (
                Convert.ToInt32(row["UserId"]),
                row["Username"].ToString() ?? "",
                row["PasswordHash"].ToString() ?? "",
                row["Role"].ToString() ?? ""
            );
        }
    }
}
