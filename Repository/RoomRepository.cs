using HotelRS.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace HotelRS.Repository
{
    public class RoomRepository : IRoomRepository
    {

        public IEnumerable<MRoom> GetAll()
        {
            var rooms = new List<MRoom>();

            using (SqlConnection conn = SQLConnection.SQLConnections.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Rooms_tbl", conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    rooms.Add(new MRoom
                    {
                        RoomID = Convert.ToInt32(reader["RoomID"]),
                        RoomNumber = Convert.ToInt32(reader["RoomNumber"]),
                        RoomType = reader["RoomType"].ToString(),
                        PricePerNight = Convert.ToDecimal(reader["PricePerNight"]),
                        Capacity = Convert.ToInt32(reader["Capacity"]),
                        RoomStatus = reader["RoomStatus"].ToString()
                    });

                }
            }

            return rooms;
        }

        public void Add(MRoom room)
        {
            using(SqlConnection conn = SQLConnection.SQLConnections.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(@"INSERT INTO Rooms_tbl 
                    (RoomNumber, RoomType, PricePerNight, Capacity, RoomStatus) 
                    VALUES (@RoomNumber, @RoomType, @PricePerNight, @Capacity, @RoomStatus)", conn);

                cmd.Parameters.AddWithValue("@RoomNumber", room.RoomNumber);
                cmd.Parameters.AddWithValue("@RoomType", room.RoomType);
                cmd.Parameters.AddWithValue("@PricePerNight", room.PricePerNight);
                cmd.Parameters.AddWithValue("@Capacity", room.Capacity);
                cmd.Parameters.AddWithValue("@RoomStatus", room.RoomStatus);

                cmd.ExecuteNonQuery();
            }
        }

        public void Update(MRoom room)
        {
            using (SqlConnection conn = SQLConnection.SQLConnections.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(@"UPDATE Rooms_tbl SET
                    RoomNumber = @RoomNumber,
                    RoomType = @RoomType,
                    PricePerNight = @PricePerNight,
                    Capacity = @Capacity,
                    RoomStatus = @RoomStatus
                    WHERE RoomID = @RoomID", conn);

                cmd.Parameters.AddWithValue("@RoomID", room.RoomID);
                cmd.Parameters.AddWithValue("@RoomNumber", room.RoomNumber);
                cmd.Parameters.AddWithValue("@RoomType", room.RoomType);
                cmd.Parameters.AddWithValue("@PricePerNight", room.PricePerNight);
                cmd.Parameters.AddWithValue("@Capacity", room.Capacity);
                cmd.Parameters.AddWithValue("@RoomStatus", room.RoomStatus);

                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int roomID)
        {
            using (SqlConnection conn = SQLConnection.SQLConnections.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Rooms_tbl WHERE RoomID = @RoomID", conn);
                cmd.Parameters.AddWithValue("@RoomID", roomID);
                cmd.ExecuteNonQuery();
            }
        }
        public MRoom GetRoomByNumber(int roomNumber)
        {
            using (SqlConnection conn = SQLConnection.SQLConnections.GetConnection())
            {
                conn.Open();

                string query = "SELECT RoomID, RoomNumber, RoomType, Capacity, PricePerNight FROM Rooms_tbl WHERE RoomNumber = @RoomNumber";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@RoomNumber", roomNumber);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new MRoom
                        {
                            RoomID = reader.GetInt32(reader.GetOrdinal("RoomID")),
                            RoomNumber = reader.GetInt32(reader.GetOrdinal("RoomNumber")),
                            RoomType = reader.GetString(reader.GetOrdinal("RoomType")),
                            Capacity = reader.GetInt32(reader.GetOrdinal("Capacity")),
                            PricePerNight = reader.GetDecimal(reader.GetOrdinal("PricePerNight"))
                        };
                    }
                }
            }

            return null; // not found
        }

    }
}
