using HotelRS.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace HotelRS.Repository
{
    public class ServiceRepository
    {
        public IEnumerable<MService> GetAll()
        {
            var services = new List<MService>();
            using (SqlConnection conn = SQLConnection.SQLConnections.GetConnection())
            {
                string query = "SELECT * FROM Services_tbl";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    services.Add(new MService
                    {
                        ServiceID = Convert.ToInt32(reader["ServiceID"]),
                        ServiceType = reader["ServiceType"].ToString(),
                        ServiceName = reader["ServiceName"].ToString(),
                        PricePerQuantity = Convert.ToDecimal(reader["PricePerQuantity"]),
                        ServiceStatus = reader["ServiceStatus"].ToString()
                    });
                }
            }
            return services;
        }

        public void Add(MService service)
        {
            using (SqlConnection conn = SQLConnection.SQLConnections.GetConnection())
            {
                string query = @"INSERT INTO Services_tbl 
                                 (ServiceType, ServiceName, PricePerQuantity, ServiceStatus)
                                 VALUES (@ServiceType,@ServiceName,@PricePerQuantity,@ServiceStatus)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ServiceType", service.ServiceType);
                cmd.Parameters.AddWithValue("@ServiceName", service.ServiceName);
                cmd.Parameters.AddWithValue("@PricePerQuantity", service.PricePerQuantity);
                cmd.Parameters.AddWithValue("@ServiceStatus", service.ServiceStatus);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(MService service)
        {
            using (SqlConnection conn = SQLConnection.SQLConnections.GetConnection())
            {
                string query = @"UPDATE Services_tbl SET 
                                 ServiceType=@ServiceType, ServiceName=@ServiceName, 
                                 PricePerQuantity=@PricePerQuantity, ServiceStatus=@ServiceStatus
                                 WHERE ServiceID=@ServiceID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ServiceType", service.ServiceType);
                cmd.Parameters.AddWithValue("@ServiceName", service.ServiceName);
                cmd.Parameters.AddWithValue("@PricePerQuantity", service.PricePerQuantity);
                cmd.Parameters.AddWithValue("@ServiceStatus", service.ServiceStatus);
                cmd.Parameters.AddWithValue("@ServiceID", service.ServiceID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int serviceID)
        {
            using (SqlConnection conn = SQLConnection.SQLConnections.GetConnection())
            {
                string query = "DELETE FROM Services_tbl WHERE ServiceID=@ServiceID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ServiceID", serviceID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
