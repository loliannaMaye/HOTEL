using HotelRS.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace HotelRS.Repository
{
    public class ReservationRepository : IReservationInterface
    {
        private readonly string _connectionString = SQLConnection.SQLConnections.GetConnectionString();

        public IEnumerable<MReservation> GetAll()
        {
            var reservations = new List<MReservation>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"SELECT * FROM Reservations_tbl";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var reservation = new MReservation
                        {
                            ReservationID = (int)reader["ReservationID"],
                            GuestID = (int)reader["GuestID"],
                            RoomID = (int)reader["RoomID"],
                            CheckInDate = (DateTime)reader["CheckInDate"],
                            CheckOutDate = (DateTime)reader["CheckOutDate"],
                            NumberOfNights = (int)reader["NumberOfNights"],
                            ReservationStatus = reader["ReservationStatus"].ToString(),
                            RoomNumber = (int)reader["RoomNumber"],
                            RoomType = reader["RoomType"].ToString(),
                            PricePerNight = (decimal)reader["PricePerNight"],
                            Capacity = (int)reader["Capacity"],
                            NumberOfGuests = (int)reader["NumberOfGuests"],
                            SpecialRequests = reader["SpecialRequests"].ToString()
                        };

                        reservation.SelectedServices = GetServicesByReservation(reservation.ReservationID);
                        reservations.Add(reservation);
                    }
                }
            }

            return reservations;
        }

        public List<MServiceSelection> GetServicesByReservation(int reservationID)
        {
            var services = new List<MServiceSelection>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"SELECT * FROM ReservationServices_tbl WHERE ReservationID = @ReservationID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ReservationID", reservationID);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            services.Add(new MServiceSelection
                            {
                                ServiceName = reader["ServiceName"].ToString(),
                                Quantity = Convert.ToInt32(reader["Quantity"]),
                                PricePerQuantity = Convert.ToDecimal(reader["PricePerQuantity"]),
                                ServiceDate = Convert.ToDateTime(reader["ServiceDate"])
                            });
                        }
                    }
                }
            }

            return services;
        }

        public void Add(MReservation reservation)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Reservations_tbl 
                 (GuestID, RoomID, CheckInDate, CheckOutDate, NumberOfNights, ReservationStatus, 
                  RoomNumber, RoomType, PricePerNight, Capacity, NumberOfGuests, SpecialRequests)
                 VALUES
                 (@GuestID, @RoomID, @CheckInDate, @CheckOutDate, @NumberOfNights, @ReservationStatus, 
                  @RoomNumber, @RoomType, @PricePerNight, @Capacity, @NumberOfGuests, @SpecialRequests);
                 SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@GuestID", reservation.GuestID);
                    cmd.Parameters.AddWithValue("@RoomID", reservation.RoomID);
                    cmd.Parameters.AddWithValue("@CheckInDate", reservation.CheckInDate);
                    cmd.Parameters.AddWithValue("@CheckOutDate", reservation.CheckOutDate);
                    cmd.Parameters.AddWithValue("@NumberOfNights", reservation.NumberOfNights);
                    cmd.Parameters.AddWithValue("@ReservationStatus", reservation.ReservationStatus);
                    cmd.Parameters.AddWithValue("@RoomNumber", reservation.RoomNumber);
                    cmd.Parameters.AddWithValue("@RoomType", reservation.RoomType);
                    cmd.Parameters.AddWithValue("@PricePerNight", reservation.PricePerNight);
                    cmd.Parameters.AddWithValue("@Capacity", reservation.Capacity);
                    cmd.Parameters.AddWithValue("@NumberOfGuests", reservation.NumberOfGuests);
                    cmd.Parameters.AddWithValue("@SpecialRequests", reservation.SpecialRequests);
                    
                    int newID = Convert.ToInt32(cmd.ExecuteScalar());
                    foreach (var service in reservation.SelectedServices)
                    {
                        AddService(newID, service, conn);
                    }
                }
            }
        }

        public void Update(MReservation reservation)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"UPDATE Reservations_tbl SET
                                 GuestID=@GuestID, RoomID=@RoomID, CheckInDate=@CheckInDate, CheckOutDate=@CheckOutDate,
                                 NumberOfNights=@NumberOfNights, ReservationStatus=@ReservationStatus, RoomNumber=@RoomNumber,
                                 RoomType=@RoomType, PricePerNight=@PricePerNight, Capacity=@Capacity, NumberOfGuests=@NumberOfGuests,
                                 SpecialRequests=@SpecialRequests
                                 WHERE ReservationID=@ReservationID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@GuestID", reservation.GuestID);
                    cmd.Parameters.AddWithValue("@RoomID", reservation.RoomID);
                    cmd.Parameters.AddWithValue("@CheckInDate", reservation.CheckInDate);
                    cmd.Parameters.AddWithValue("@CheckOutDate", reservation.CheckOutDate);
                    cmd.Parameters.AddWithValue("@NumberOfNights", reservation.NumberOfNights);
                    cmd.Parameters.AddWithValue("@ReservationStatus", reservation.ReservationStatus);
                    cmd.Parameters.AddWithValue("@RoomNumber", reservation.RoomNumber);
                    cmd.Parameters.AddWithValue("@RoomType", reservation.RoomType);
    ;
                    cmd.Parameters.AddWithValue("@Capacity", reservation.Capacity);
                    cmd.Parameters.AddWithValue("@NumberOfGuests", reservation.NumberOfGuests);
                    cmd.Parameters.AddWithValue("@SpecialRequests", reservation.SpecialRequests);
                    cmd.Parameters.AddWithValue("@ReservationID", reservation.ReservationID);

                    cmd.ExecuteNonQuery();

                    // Update services: delete old and insert new
                    string deleteServices = @"DELETE FROM ReservationServices_tbl WHERE ReservationID=@ReservationID";
                    using (SqlCommand delCmd = new SqlCommand(deleteServices, conn))
                    {
                        delCmd.Parameters.AddWithValue("@ReservationID", reservation.ReservationID);
                        delCmd.ExecuteNonQuery();
                    }

                    foreach (var service in reservation.SelectedServices)
                    {
                        AddService(reservation.ReservationID, service, conn);
                    }
                }
            }
        }

        public void Delete(int reservationID)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                // Delete services first
                string deleteServices = @"DELETE FROM ReservationServices_tbl WHERE ReservationID=@ReservationID";
                using (SqlCommand cmd = new SqlCommand(deleteServices, conn))
                {
                    cmd.Parameters.AddWithValue("@ReservationID", reservationID);
                    cmd.ExecuteNonQuery();
                }

                // Delete reservation
                string deleteReservation = @"DELETE FROM Reservations_tbl WHERE ReservationID=@ReservationID";
                using (SqlCommand cmd = new SqlCommand(deleteReservation, conn))
                {
                    cmd.Parameters.AddWithValue("@ReservationID", reservationID);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void AddService(int reservationID, MServiceSelection service, SqlConnection conn)
        {
            string query = @"INSERT INTO ReservationServices_tbl 
                     (ReservationID, ServiceName, Quantity, PricePerQuantity, ServiceDate)
                     VALUES (@ReservationID, @ServiceName, @Quantity, @PricePerQuantity, @ServiceDate)";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ReservationID", reservationID);
                cmd.Parameters.AddWithValue("@ServiceName", service.ServiceName);
                cmd.Parameters.AddWithValue("@Quantity", service.Quantity);
                cmd.Parameters.AddWithValue("@PricePerQuantity", service.PricePerQuantity);

                // Ensure ServiceDate is valid
                DateTime validDate = service.ServiceDate < new DateTime(1753, 1, 1)
                    ? DateTime.Now
                    : service.ServiceDate;

                cmd.Parameters.AddWithValue("@ServiceDate", validDate);

                cmd.ExecuteNonQuery();
            }
        }

        public IEnumerable<MGuest> GetGuests()
        {
            var guests = new List<MGuest>();
            using (var conn = new SqlConnection(SQLConnection.SQLConnections.GetConnectionString()))
            {
                conn.Open();
                string query = "SELECT GuestID, CONCAT(FirstName, ' ', LastName) AS GuestName FROM Guests_tbl";  
                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        guests.Add(new MGuest
                        {
                            GuestID = (int)reader["GuestID"],
                            GuestName = reader["GuestName"].ToString()
                        });
                    }
                }
            }
            return guests;
        }
        public MRoom GetRoomByNumber(int roomNumber)
        {
            using (SqlConnection conn = SQLConnection.SQLConnections.GetConnection())
            {
                conn.Open();
                string query = "SELECT RoomID, RoomNumber, RoomType, Capacity, PricePerNight FROM Rooms_tbl WHERE RoomNumber=@RoomNumber";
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
            return null;
        }
        public IEnumerable<MRoom> GetAllRooms()
        {
            var rooms = new List<MRoom>();

            using (SqlConnection conn = SQLConnection.SQLConnections.GetConnection())
            {
                conn.Open();
                string query = "SELECT RoomID, RoomNumber, RoomType, Capacity, PricePerNight FROM Rooms_tbl";
                SqlCommand cmd = new SqlCommand(query, conn);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        rooms.Add(new MRoom
                        {
                            RoomID = Convert.ToInt32(reader["RoomID"]),
                            RoomNumber = Convert.ToInt32(reader["RoomNumber"]),
                            RoomType = reader["RoomType"].ToString(),
                            Capacity = Convert.ToInt32(reader["Capacity"]),
                            PricePerNight = Convert.ToDecimal(reader["PricePerNight"])
                        });

                    }
                }
            }

            return rooms;
        }
    }
}
