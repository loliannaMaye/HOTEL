using HotelRS.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace HotelRS.Repository
{
    public class GuestRepository : IGuestInterface
    {
        public IEnumerable<MGuest> GetAll()
        {
            var guests = new List<MGuest>();

            using (SqlConnection conn = SQLConnection.SQLConnections.GetConnection())
            {
                string query = @"SELECT * FROM Guests_tbl";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    guests.Add(new MGuest
                    {
                        GuestID = Convert.ToInt32(reader["GuestID"]),
                        LastName = reader["LastName"].ToString(),
                        FirstName = reader["FirstName"].ToString(),
                        MiddleName = reader["MiddleName"].ToString(),
                        Suffix = reader["Suffix"].ToString(),
                        Birthdate = Convert.ToDateTime(reader["Birthdate"]),
                        Email = reader["Email"].ToString(),
                        ContactNumber = reader["ContactNumber"].ToString(),
                        HouseNumber = reader["HouseNumber"].ToString(),
                        ApartmentBuilding = reader["ApartmentBuilding"].ToString(),
                        Street = reader["Street"].ToString(),
                        Barangay = reader["Barangay"].ToString(),
                        City = reader["City"].ToString(),
                        StateProvince = reader["StateProvince"].ToString(),
                        PostalCode = Convert.ToInt32(reader["PostalCode"]),
                        Country = reader["Country"].ToString(),
                        CardholderName = reader["CardholderName"].ToString(),
                        IDName = reader["IDName"].ToString(),
                        IDType = reader["IDType"].ToString(),
                        IDNumber = reader["IDNumber"].ToString()
                    });
                }
            }

            return guests;
        }

        public void Add(MGuest guest)
        {
            using (SqlConnection conn = SQLConnection.SQLConnections.GetConnection())
            {
                string query = @"INSERT INTO Guests_tbl
                (LastName, FirstName, MiddleName, Suffix, Birthdate, Email, ContactNumber,
                 HouseNumber, ApartmentBuilding, Street, Barangay, City, StateProvince, PostalCode,
                 Country, CardholderName, IDName, IDType, IDNumber)
                 VALUES
                 (@LastName, @FirstName, @MiddleName, @Suffix, @Birthdate, @Email, @ContactNumber,
                 @HouseNumber, @ApartmentBuilding, @Street, @Barangay, @City, @StateProvince, @PostalCode,
                 @Country, @CardholderName, @IDName, @IDType, @IDNumber)";

                SqlCommand cmd = new SqlCommand(query, conn);
                AddParameters(cmd, guest);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(MGuest guest)
        {
            using (SqlConnection conn = SQLConnection.SQLConnections.GetConnection())
            {
                string query = @"UPDATE Guests_tbl SET
                    LastName=@LastName, FirstName=@FirstName, MiddleName=@MiddleName, Suffix=@Suffix,
                    Birthdate=@Birthdate, Email=@Email, ContactNumber=@ContactNumber,
                    HouseNumber=@HouseNumber, ApartmentBuilding=@ApartmentBuilding, Street=@Street,
                    Barangay=@Barangay, City=@City, StateProvince=@StateProvince, PostalCode=@PostalCode,
                    Country=@Country, CardholderName=@CardholderName, IDName=@IDName, IDType=@IDType, IDNumber=@IDNumber
                    WHERE GuestID=@GuestID";

                SqlCommand cmd = new SqlCommand(query, conn);
                AddParameters(cmd, guest);
                cmd.Parameters.AddWithValue("@GuestID", guest.GuestID);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int guestID)
        {
            using (SqlConnection conn = SQLConnection.SQLConnections.GetConnection())
            {
                string query = "DELETE FROM Guests_tbl WHERE GuestID=@GuestID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@GuestID", guestID);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void AddParameters(SqlCommand cmd, MGuest guest)
        {
            cmd.Parameters.AddWithValue("@LastName", guest.LastName);
            cmd.Parameters.AddWithValue("@FirstName", guest.FirstName);
            cmd.Parameters.AddWithValue("@MiddleName", guest.MiddleName);
            cmd.Parameters.AddWithValue("@Suffix", guest.Suffix ?? string.Empty);
            cmd.Parameters.AddWithValue("@Birthdate", guest.Birthdate);
            cmd.Parameters.AddWithValue("@Email", guest.Email);
            cmd.Parameters.AddWithValue("@ContactNumber", guest.ContactNumber);
            cmd.Parameters.AddWithValue("@HouseNumber", guest.HouseNumber ?? string.Empty);
            cmd.Parameters.AddWithValue("@ApartmentBuilding", guest.ApartmentBuilding ?? string.Empty);
            cmd.Parameters.AddWithValue("@Street", guest.Street ?? string.Empty);
            cmd.Parameters.AddWithValue("@Barangay", guest.Barangay ?? string.Empty);
            cmd.Parameters.AddWithValue("@City", guest.City ?? string.Empty);
            cmd.Parameters.AddWithValue("@StateProvince", guest.StateProvince ?? string.Empty);
            cmd.Parameters.AddWithValue("@PostalCode", guest.PostalCode);
            cmd.Parameters.AddWithValue("@Country", guest.Country ?? string.Empty);
            cmd.Parameters.AddWithValue("@CardholderName", guest.CardholderName ?? string.Empty);
            cmd.Parameters.AddWithValue("@IDName", guest.IDName ?? string.Empty);
            cmd.Parameters.AddWithValue("@IDType", guest.IDType ?? string.Empty);
            cmd.Parameters.AddWithValue("@IDNumber", guest.IDNumber ?? string.Empty);
        }
        public static List<int> GetAllGuestIDs()
        {
            List<int> guestIDs = new List<int>();

            using (SqlConnection conn = SQLConnection.SQLConnections.GetConnection())
            {
                string query = "SELECT GuestID FROM Guests_tbl"; // your table name
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open(); // <-- you MUST open the connection

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        guestIDs.Add(reader.GetInt32(0));
                    }
                }
            }

            return guestIDs;
        }
    }

}
