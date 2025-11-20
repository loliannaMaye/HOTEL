using HotelRS.Models;
using HotelRS.Presenters;
using HotelRS.Repository;
using HotelRS.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace HotelRS.Forms
{
    public partial class PaymentForm : Form, IPaymentsView
    {
        private readonly PaymentPresenter _presenter;
        private MPayment _payment;
        private readonly MReservation _reservation;

        public PaymentForm(PaymentPresenter presenter, MReservation reservation, string processedBy)
        {
            InitializeComponent();
            var reservationRepository = new ReservationRepository();
            var paymentRepository = new PaymentRepository();
            _presenter = new PaymentPresenter(this, paymentRepository, reservationRepository);

            textBox11.Text = processedBy;

            
            LoadReservationData();

            
            LoadPaymentIDs();

            ComputePaymentFields();

            textBox7.TextChanged += (s, e) => ComputePaymentFields(); 
            textBox3.TextChanged += (s, e) => ComputePaymentFields(); 
        }

        private void LoadReservationData()
        {
            if (_reservation == null) return;

            comboBox2.DataSource = new List<MReservation> { _reservation };
            comboBox2.DisplayMember = "ReservationID";
            comboBox2.ValueMember = "ReservationID";
            comboBox2.SelectedIndex = 0;

            textBoxCheckIn.Text = _reservation.CheckInDate.ToShortDateString();
            textBoxCheckOut.Text = _reservation.CheckOutDate.ToShortDateString();

            decimal roomTotal = _reservation.PricePerNight * _reservation.NumberOfNights;
            textBoxTotalCost.Text = roomTotal.ToString("F2");

            decimal serviceTotal = _reservation.SelectedServices.Sum(s => s.TotalPrice);
            textBox2.Text = serviceTotal.ToString("F2");

            decimal subtotal = roomTotal + serviceTotal;
            textBox8.Text = subtotal.ToString("F2");

            decimal discount = decimal.TryParse(textBox7.Text, out var d) ? d : 0;
            textBox9.Text = (subtotal - discount).ToString("F2");

            decimal cashReceived = decimal.TryParse(textBox3.Text, out var cash) ? cash : 0;
            textBox6.Text = (cashReceived - (subtotal - discount)).ToString("F2");
        }

        private void ComputePaymentFields()
        {
            if (_reservation == null) return;

            decimal roomTotal = _reservation.PricePerNight * _reservation.NumberOfNights;
            decimal serviceTotal = _reservation.SelectedServices.Sum(s => s.TotalPrice);
            decimal subtotal = roomTotal + serviceTotal;

            textBoxTotalCost.Text = roomTotal.ToString("F2");
            textBox2.Text = serviceTotal.ToString("F2");
            textBox8.Text = subtotal.ToString("F2");

            decimal discount = decimal.TryParse(textBox7.Text, out var d) ? d : 0;
            decimal amountDue = subtotal - discount;
            textBox9.Text = amountDue.ToString("F2");

            decimal cashReceived = decimal.TryParse(textBox3.Text, out var cash) ? cash : 0;
            textBox6.Text = (cashReceived - amountDue).ToString("F2");
        }

        private void LoadPaymentIDs()
        {
            var payments = _presenter.GetAll().ToList();
            comboBox3.DataSource = payments;
            comboBox3.DisplayMember = "PaymentID";
            comboBox3.ValueMember = "PaymentID";
            comboBox3.SelectedIndex = -1;
            comboBox3.Enabled = false;
        }

        private void BtnSavePayF_Click(object sender, EventArgs e)
        {
            try
            {
                var payment = _payment ?? new MPayment();

                payment.ReservationID = _reservation.ReservationID;
                payment.PaymentMethod = comboBox1.SelectedItem?.ToString() ?? "Cash";
                payment.TransactionDate = dtpPayF.Value;

                payment.Subtotal = decimal.TryParse(textBox8.Text, out var sub) ? sub : 0;
                payment.Discount = decimal.TryParse(textBox7.Text, out var disc) ? disc : 0;
                payment.AmountDue = decimal.TryParse(textBox9.Text, out var amt) ? amt : 0;
                payment.CashReceived = decimal.TryParse(textBox3.Text, out var cash) ? cash : 0;
                payment.ChangeDue = payment.CashReceived - payment.AmountDue;
                payment.ProcessedBy = textBox11.Text;

                _presenter.SavePayment(payment);

                MessageBox.Show("Payment saved successfully.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving payment: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClearPayF_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to clear all fields?", "Confirm Clear", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            ClearAllInputs(this);
            _payment = null;
        }

        private void ClearAllInputs(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                switch (ctrl)
                {
                    case TextBox tb: tb.Clear(); break;
                    case ComboBox cb: cb.SelectedIndex = -1; break;
                    case DateTimePicker dp: dp.Value = DateTime.Now; break;
                    default: ClearAllInputs(ctrl); break;
                }
            }
        }

        private void BtnCancelPayF_Click(object sender, EventArgs e) => this.Close();

        private void BtnBackResPayF_Click(object sender, EventArgs e)
        {
            Reservations resForm = new Reservations();
            resForm.Show();
            this.Hide();
        }

        private void BtnReceiptPay_Click(object sender, EventArgs e)
        {
            ReceiptForm receipt = new ReceiptForm();
            receipt.Show();
            this.Hide();
        }

        
        public void DisplayPayments(IEnumerable<MPayment> payments)
        {
           
        }

       
        public void ShowMessage(string message, string caption = "Info")
        {
            MessageBox.Show(message, caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

    }
}
