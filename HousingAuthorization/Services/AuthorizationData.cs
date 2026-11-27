using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace HousingAuthorization.Services
{
    internal static class AuthorizationData
    {
        public static string FindRole(string login, string passwordHash)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["HousingDb"].ConnectionString;
            const string query = @"
                SELECT r.RoleCode
                FROM dbo.Users AS u
                INNER JOIN dbo.Roles AS r ON r.RoleID = u.RoleID
                WHERE u.Login = @login AND u.PasswordHash = @passwordHash";

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@login", SqlDbType.NVarChar, 50).Value = login;
                command.Parameters.Add("@passwordHash", SqlDbType.Char, 64).Value = passwordHash;
                connection.Open();
                return command.ExecuteScalar() as string;
            }
        }
    }
}
