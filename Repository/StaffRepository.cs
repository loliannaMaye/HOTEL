using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using HotelRS.Models;

namespace HotelRS.Repository
{
    public class StaffRepository : IStaffRepository
    {
        public IEnumerable<MStaff> GetAll()
        {
            var staffList = new List<MStaff>();
            using (SqlConnection conn = SQLConnection.SQLConnections.GetConnection())
            {
                string query = "SELECT * FROM Staff_tbl";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    staffList.Add(new MStaff
                    {
                        EmployeeID = Convert.ToInt32(reader["EmployeeID"]),
                        FirstName = reader["FirstName"].ToString(),
                        MiddleName = reader["MiddleName"].ToString(),
                        LastName = reader["LastName"].ToString(),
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
                        Role = reader["Role"].ToString(),
                        Department = reader["Department"].ToString(),
                        AssignedStatus = reader["AssignedStatus"].ToString(),
                        ServiceID = Convert.ToInt32(reader["ServiceID"])
                    });
                }
            }
            return staffList;
        }

        public void Add(MStaff staff)
        {
            using (SqlConnection conn = SQLConnection.SQLConnections.GetConnection())
            {
                string query = @"INSERT INTO Staff_tbl
                                 (FirstName, MiddleName, LastName, Suffix, Birthdate, Email, ContactNumber,
                                  HouseNumber, ApartmentBuilding, Street, Barangay, City, StateProvince, PostalCode, Country,
                                  Role, Department, AssignedStatus, ServiceID)
                                 VALUES
                                 (@FirstName, @MiddleName, @LastName, @Suffix, @Birthdate, @Email, @ContactNumber,
                                  @HouseNumber, @ApartmentBuilding, @Street, @Barangay, @City, @StateProvince, @PostalCode, @Country,
                                  @Role, @Department, @AssignedStatus, @ServiceID)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@FirstName", staff.FirstName);
                cmd.Parameters.AddWithValue("@MiddleName", staff.MiddleName);
                cmd.Parameters.AddWithValue("@LastName", staff.LastName);
                cmd.Parameters.AddWithValue("@Suffix", staff.Suffix ?? "");
                cmd.Parameters.AddWithValue("@Birthdate", staff.Birthdate);
                cmd.Parameters.AddWithValue("@Email", staff.Email);
                cmd.Parameters.AddWithValue("@ContactNumber", staff.ContactNumber);
                cmd.Parameters.AddWithValue("@HouseNumber", staff.HouseNumber);
                cmd.Parameters.AddWithValue("@ApartmentBuilding", staff.ApartmentBuilding);
                cmd.Parameters.AddWithValue("@Street", staff.Street);
                cmd.Parameters.AddWithValue("@Barangay", staff.Barangay);
                cmd.Parameters.AddWithValue("@City", staff.City);
                cmd.Parameters.AddWithValue("@StateProvince", staff.StateProvince);
                cmd.Parameters.AddWithValue("@PostalCode", staff.PostalCode);
                cmd.Parameters.AddWithValue("@Country", staff.Country);
                cmd.Parameters.AddWithValue("@Role", staff.Role);
                cmd.Parameters.AddWithValue("@Department", staff.Department);
                cmd.Parameters.AddWithValue("@AssignedStatus", staff.AssignedStatus);
                cmd.Parameters.AddWithValue("@ServiceID", staff.ServiceID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(MStaff staff)
        {
            using (SqlConnection conn = SQLConnection.SQLConnections.GetConnection())
            {
                string query = @"UPDATE Staff_tbl SET
                                 FirstName=@FirstName, MiddleName=@MiddleName, LastName=@LastName, Suffix=@Suffix,
                                 Birthdate=@Birthdate, Email=@Email, ContactNumber=@ContactNumber,
                                 HouseNumber=@HouseNumber, ApartmentBuilding=@ApartmentBuilding, Street=@Street, Barangay=@Barangay,
                                 City=@City, StateProvince=@StateProvince, PostalCode=@PostalCode, Country=@Country,
                                 Role=@Role, Department=@Department, AssignedStatus=@AssignedStatus, ServiceID=@ServiceID
                                 WHERE EmployeeID=@EmployeeID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EmployeeID", staff.EmployeeID);
                cmd.Parameters.AddWithValue("@FirstName", staff.FirstName);
                cmd.Parameters.AddWithValue("@MiddleName", staff.MiddleName);
                cmd.Parameters.AddWithValue("@LastName", staff.LastName);
                cmd.Parameters.AddWithValue("@Suffix", staff.Suffix ?? "");
                cmd.Parameters.AddWithValue("@Birthdate", staff.Birthdate);
                cmd.Parameters.AddWithValue("@Email", staff.Email);
                cmd.Parameters.AddWithValue("@ContactNumber", staff.ContactNumber);
                cmd.Parameters.AddWithValue("@HouseNumber", staff.HouseNumber);
                cmd.Parameters.AddWithValue("@ApartmentBuilding", staff.ApartmentBuilding);
                cmd.Parameters.AddWithValue("@Street", staff.Street);
                cmd.Parameters.AddWithValue("@Barangay", staff.Barangay);
                cmd.Parameters.AddWithValue("@City", staff.City);
                cmd.Parameters.AddWithValue("@StateProvince", staff.StateProvince);
                cmd.Parameters.AddWithValue("@PostalCode", staff.PostalCode);
                cmd.Parameters.AddWithValue("@Country", staff.Country);
                cmd.Parameters.AddWithValue("@Role", staff.Role);
                cmd.Parameters.AddWithValue("@Department", staff.Department);
                cmd.Parameters.AddWithValue("@AssignedStatus", staff.AssignedStatus);
                cmd.Parameters.AddWithValue("@ServiceID", staff.ServiceID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int employeeID)
        {
            using (SqlConnection conn = SQLConnection.SQLConnections.GetConnection())
            {
                string query = "DELETE FROM Staff_tbl WHERE EmployeeID=@EmployeeID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
