using HotelRS.Models;
using HotelRS.Presenters;
using HotelRS.Repository;
using HotelRS.Views;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace HotelRS.Forms
{
    public partial class Payments : Form, IPaymentsView
    {
        private readonly PaymentPresenter _presenter;
        private PaymentPresenter _paymentPresenter;
        private bool isAdmin;
        private string role;
        public Payments()
        {
            InitializeComponent();

            var reservationRepository = new ReservationRepository();
            var paymentRepository = new PaymentRepository();
            _presenter = new PaymentPresenter(this, paymentRepository, reservationRepository);
          
            Load += Payments_Load;
        }

        private void Payments_Load(object sender, EventArgs e)
        {
            _presenter.LoadPayment();
        }

        public void DisplayPayments(IEnumerable<MPayment> payments)
        {
            dataGridViewPay.AutoGenerateColumns = false;
            dataGridViewPay.Columns.Clear();

            dataGridViewPay.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PaymentID",
                HeaderText = "Payment ID"
            });
            dataGridViewPay.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ReservationID",
                HeaderText = "Reservation ID"
            });
            dataGridViewPay.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PaymentMethod",
                HeaderText = "Payment Method"
            });
            dataGridViewPay.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TransactionDate",
                HeaderText = "Transaction Date"
            });
            dataGridViewPay.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TotalRoomCharge",
                HeaderText = "Total Room Charge",
                DefaultCellStyle = { Format = "C2" }
            });
            dataGridViewPay.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "AdditionalServices",
                HeaderText = "Additional Services"
            });
            dataGridViewPay.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Subtotal",
                HeaderText = "Subtotal",
                DefaultCellStyle = { Format = "C2" }
            });
            dataGridViewPay.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Discount",
                HeaderText = "Discounts/Promotions",
                DefaultCellStyle = { Format = "C2" }
            });
            dataGridViewPay.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "AmountDue",
                HeaderText = "Total Amount Due",
                DefaultCellStyle = { Format = "C2" }
            });
            dataGridViewPay.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CashReceived",
                HeaderText = "Cash Received",
                DefaultCellStyle = { Format = "C2" }
            });
            dataGridViewPay.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ChangeDue",
                HeaderText = "Change Due",
                DefaultCellStyle = { Format = "C2" }
            });
            dataGridViewPay.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProcessedBy",
                HeaderText = "Processed By"
            });

            dataGridViewPay.DataSource = payments.ToList();
        }

        public void ShowMessage(string message, string caption = "Info")
        {
            MessageBox.Show(message, caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Edit selected payment
        private void BtnEditPay_Click(object sender, EventArgs e)
        {
            if (dataGridViewPay.CurrentRow != null)
            {
               
                var payment = (MPayment)dataGridViewPay.CurrentRow.DataBoundItem;
                int reservationID = payment.ReservationID;
                string processedBy = payment.ProcessedBy;
                MReservation selectedReservation = _presenter.GetReservationById(reservationID);
                var paymentForm = new PaymentForm(_paymentPresenter, selectedReservation, processedBy);
                paymentForm.ShowDialog();

                _paymentPresenter.LoadPayment();
            }
            else
            {
                MessageBox.Show("Please select a payment to edit.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDeletePay_Click(object sender, EventArgs e)
        {
            if (dataGridViewPay.CurrentRow == null)
            {
                MessageBox.Show("Please select a payment to delete.", "Warning");
                return;
            }

            var payment = (MPayment)dataGridViewPay.CurrentRow.DataBoundItem;

            var result = MessageBox.Show($"Are you sure you want to delete Payment {payment.PaymentID}?",
                                         "Confirm Delete",
                                         MessageBoxButtons.YesNo,
                                         MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                _presenter.DeletePayment(payment.PaymentID);
            }
        }


        private void BtnAddPay_Click_1(object sender, EventArgs e)
        {
            if (dataGridViewPay.CurrentRow != null) // get from reservation list
            {
                var reservation = (MReservation)dataGridViewPay.CurrentRow.DataBoundItem;
                int reservationID = reservation.ReservationID;
                string processedBy = Environment.UserName;
                MReservation selectedReservation = _presenter.GetReservationById(reservationID);
                var paymentForm = new PaymentForm(_paymentPresenter, selectedReservation, processedBy);
                paymentForm.ShowDialog();

                _paymentPresenter.LoadPayment();
            }
            else
            {
                MessageBox.Show("Please select a reservation first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDashPay_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard(role);
            dashboard.Show();
            this.Hide();
        }

        private void BtnGIPay_Click(object sender, EventArgs e)
        {
            GuestInformation guest = new GuestInformation();
            guest.Show();
            this.Hide();
        }

        private void BtnResPay_Click(object sender, EventArgs e)
        {
            Reservations reservations = new Reservations();
            reservations.Show();
            this.Hide();
        }

        private void BtnRoPay_Click(object sender, EventArgs e)
        {
            Rooms rooms = new Rooms(isAdmin);
            rooms.Show();
            this.Hide();
        }

        private void BtnServPay_Click(object sender, EventArgs e)
        {
            Services services = new Services(isAdmin);
            services.Show();
            this.Hide();
        }

        private void BtnStaffPay_Click(object sender, EventArgs e)
        {
            Staff staff = new Staff(isAdmin);
            staff.Show();
            this.Hide();
        }
    }
}
