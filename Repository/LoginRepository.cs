using HotelRS.Models;
using System;
using System.Data.SqlClient;
using System.Threading;

namespace HotelRS.Repository
{
    public class LoginRepository : ILoginRepository
    {
        public MUserR ValidateUser(string username, string password, string role)
        {
            using (SqlConnection conn = SQLConnection.SQLConnections.GetConnection())
            {
                string query = "SELECT * FROM Users_tbl WHERE Username=@Username AND Password=@Password AND Role=@Role";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);
                cmd.Parameters.AddWithValue("@Role", role);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new MUserR
                    {
                        UserID = Convert.ToInt32(reader["UserID"]),
                        Username = reader["Username"].ToString(),
                        Role = reader["Role"].ToString()
                    };
                }
                return null;
            }
        }
    }
}
