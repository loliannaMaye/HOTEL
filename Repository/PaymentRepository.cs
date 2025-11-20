using HotelRS.Forms;
using HotelRS.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;

namespace HotelRS.Repository
{
    public class PaymentRepository : IPaymentRepository
    {
        public IEnumerable<MPayment> GetAll()
        {
            var paymentList = new List<MPayment>();
            using (SqlConnection conn = SQLConnection.SQLConnections.GetConnection())
            {
                string query = "SELECT * FROM Payments";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    paymentList.Add(new MPayment
                    {
                        PaymentID = Convert.ToInt32(reader["PaymentID"]),
                        ReservationID = Convert.ToInt32(reader["ReservationID"]),
                        PaymentMethod = reader["PaymentMethod"].ToString(),
                        PaymentStatus = reader["PaymentStatus"].ToString(),
                        Subtotal = Convert.ToInt32(reader["Subtotal"]),
                        Discount = Convert.ToInt32(reader["Discount"]),
                        AmountDue = Convert.ToInt32(reader["AmountDue"]),
                        CashReceived = Convert.ToInt32(reader["CashReceived"]),
                        ProcessedBy = reader["ProcessedBy"].ToString(),
                        TransactionDate = Convert.ToDateTime(reader["TransactionDate"])
                    });
                }
            }
            return paymentList;
        }

        public void Add(MPayment payment)
        {
            using (SqlConnection conn = SQLConnection.SQLConnections.GetConnection())
            {
                string queryPayment = @"
                INSERT INTO Payments
                (PaymentID, ReservationID, GuestID, PaymentMethod, PaymentStatus, Subtotal, Discount, AmountDue, CashReceived, ChangeDue, ProcessedBy, TransactionDate)
                 VALUES
                (@ReservationID, @GuestID, @PaymentMethod, @PaymentStatus, @Subtotal, @Discount, @AmountDue, @CashReceived, @ChangeDue, @ProcessedBy, @TransactionDate);
                 SELECT SCOPE_IDENTITY();";

                SqlCommand cmd = new SqlCommand(queryPayment, conn);
                cmd.Parameters.AddWithValue("@RPaymentD", payment.PaymentID);
                cmd.Parameters.AddWithValue("@ReservationID", payment.ReservationID);
                cmd.Parameters.AddWithValue("@PaymentMethod", payment.PaymentMethod);
                cmd.Parameters.AddWithValue("@PaymentStatus", payment.PaymentStatus);
                cmd.Parameters.AddWithValue("@Subtotal", payment.Subtotal);
                cmd.Parameters.AddWithValue("@Discount", payment.Discount);
                cmd.Parameters.AddWithValue("@AmountDue", payment.AmountDue);
                cmd.Parameters.AddWithValue("@CashReceived", payment.CashReceived);
                cmd.Parameters.AddWithValue("@ChangeDue", payment.ChangeDue);
                cmd.Parameters.AddWithValue("@ProcessedBy", payment.ProcessedBy);
                cmd.Parameters.AddWithValue("@TransactionDate", payment.TransactionDate);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(MPayment payment)
        {
            using (SqlConnection conn = SQLConnection.SQLConnections.GetConnection())
            {
                string queryPayment = @"
                INSERT INTO Payments
                (PaymentID,ReservationID, GuestID, PaymentMethod, PaymentStatus, Subtotal, Discount, AmountDue, CashReceived, ChangeDue, ProcessedBy, TransactionDate)
                 VALUES
                (@ReservationID, @GuestID, @PaymentMethod, @PaymentStatus, @Subtotal, @Discount, @AmountDue, @CashReceived, @ChangeDue, @ProcessedBy, @TransactionDate);
                 SELECT SCOPE_IDENTITY();";

                SqlCommand cmd = new SqlCommand(queryPayment, conn);
                cmd.Parameters.AddWithValue("@PaymentID", payment.PaymentID);
                cmd.Parameters.AddWithValue("@ReservationID", payment.ReservationID);
                cmd.Parameters.AddWithValue("@PaymentMethod", payment.PaymentMethod);
                cmd.Parameters.AddWithValue("@PaymentStatus", payment.PaymentStatus);
                cmd.Parameters.AddWithValue("@Subtotal", payment.Subtotal);
                cmd.Parameters.AddWithValue("@Discount", payment.Discount);
                cmd.Parameters.AddWithValue("@AmountDue", payment.AmountDue);
                cmd.Parameters.AddWithValue("@CashReceived", payment.CashReceived);
                cmd.Parameters.AddWithValue("@ChangeDue", payment.ChangeDue);
                cmd.Parameters.AddWithValue("@ProcessedBy", payment.ProcessedBy);
                cmd.Parameters.AddWithValue("@TransactionDate", payment.TransactionDate);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int employeeID)
        {
            using (SqlConnection conn = SQLConnection.SQLConnections.GetConnection())
            {
                string query = "DELETE FROM Payments WHERE PaymentID=@PaymentID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PaymentID", employeeID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
