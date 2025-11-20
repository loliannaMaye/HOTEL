using HotelRS.Models;
using HotelRS.Presenters;
using HotelRS.Repository;
using HotelRS.Views;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace HotelRS.Forms
{
    public partial class ReservationForm : Form, IReservationView
    {
        private readonly ReservationPresenter _presenter;
        private MReservation _reservation;
        private readonly MGuest _selectedGuest;
        private PaymentPresenter _paymentPresenter;

        public ReservationForm(ReservationPresenter presenter, MReservation reservation, int guestI)
        {
            InitializeComponent();
            _presenter = presenter;
            _reservation = reservation;

            InitializeReservationControls();
            InitializeServices();
            _presenter.LoadGuests();
            LoadRoomNumbers();
            List<int> guestIDs = GuestRepository.GetAllGuestIDs();
            cmbGuestID.DataSource = guestIDs;
       
            if (_reservation.ReservationID != 0)
                LoadReservationData();
                
            else
                UpdateNumberOfNights();

        }

        private void InitializeReservationControls()
        {

            cmbRoomType.Items.Clear();
            cmbRoomType.Items.AddRange(new string[] { "Single", "Double", "Family", "Suite", "Deluxe" });

            comboBox5.Items.Clear();
            comboBox5.Items.AddRange(new string[] { "Pending", "Confirmed", "Checked-in", "Checked-out", "Cancelled" });
            comboBox5.SelectedItem = "Pending";

            chkLaundry.Checked = chkFoodDelivery.Checked = chkHouseKeeping.Checked = chkMassage.Checked = false;

            chkLaundry.CheckedChanged += (s, e) => UpdateServices();
            chkFoodDelivery.CheckedChanged += (s, e) => UpdateServices();
            chkHouseKeeping.CheckedChanged += (s, e) => UpdateServices();
            chkMassage.CheckedChanged += (s, e) => UpdateServices();

            numLaundry.ValueChanged += (s, e) => UpdateServices();
            numFood.ValueChanged += (s, e) => UpdateServices();
            numHouseKeeping.ValueChanged += (s, e) => UpdateServices();
            numMassage.ValueChanged += (s, e) => UpdateServices();

        }

        private void LoadRoomNumbers()
        {
            var rooms = _presenter.GetAllRooms().ToList();
            cmbRoomNumber.DisplayMember = "RoomNumber";
            cmbRoomNumber.ValueMember = "RoomNumber";
            cmbRoomNumber.DataSource = rooms;

            cmbRoomNumber.SelectedIndexChanged += (s, e) =>
            {
                if (cmbRoomNumber.SelectedValue == null) return;
                var selectedRoom = rooms.FirstOrDefault(r => r.RoomNumber == (int)cmbRoomNumber.SelectedValue);
                if (selectedRoom != null)
                {
                    cmbRoomType.SelectedItem = selectedRoom.RoomType;
                    txtCapacity.Text = selectedRoom.Capacity.ToString();
                    txtPricePerNight.Text = selectedRoom.PricePerNight.ToString("0.00");

                    _reservation.RoomID = selectedRoom.RoomID;
                    _reservation.RoomNumber = selectedRoom.RoomNumber;
                    _reservation.RoomType = selectedRoom.RoomType;
                    _reservation.Capacity = selectedRoom.Capacity;
                    _reservation.PricePerNight = selectedRoom.PricePerNight;

                    UpdateTotalPrice();
                }
            };
        }

        private void LoadReservationData()
        {
            if (_reservation == null) return;

            txtReservationID.Text = _reservation.ReservationID.ToString();
            cmbRoomNumber.SelectedValue = _reservation.RoomNumber;
            cmbRoomType.SelectedItem = _reservation.RoomType ?? "";
            txtPricePerNight.Text = _reservation.PricePerNight.ToString("0.00");
            txtCapacity.Text = _reservation.Capacity.ToString();
            txtNumberOfGuests.Text = _reservation.NumberOfGuests.ToString();
            txtSpecialRequests.Text = _reservation.SpecialRequests ?? "";
            comboBox5.SelectedItem = _reservation.ReservationStatus ?? "Pending";

            // Ensure valid dates
            dtpCheckIn.Value = _reservation.CheckInDate < dtpCheckIn.MinDate ? DateTime.Now : _reservation.CheckInDate;
            dtpCheckOut.Value = _reservation.CheckOutDate <= dtpCheckIn.Value ? dtpCheckIn.Value.AddDays(1) : _reservation.CheckOutDate;

            // Services checkboxes
            chkLaundry.Checked = _reservation.SelectedServices.Any(s => s.ServiceName == "Laundry");
            chkFoodDelivery.Checked = _reservation.SelectedServices.Any(s => s.ServiceName == "Food Delivery");
            chkHouseKeeping.Checked = _reservation.SelectedServices.Any(s => s.ServiceName == "House Keeping");
            chkMassage.Checked = _reservation.SelectedServices.Any(s => s.ServiceName == "Massage");

            // NumericUpDowns for service quantities
            numLaundry.Value = _reservation.SelectedServices.FirstOrDefault(s => s.ServiceName == "Laundry")?.Quantity ?? 0;
            numFood.Value = _reservation.SelectedServices.FirstOrDefault(s => s.ServiceName == "Food Delivery")?.Quantity ?? 0;
            numHouseKeeping.Value = _reservation.SelectedServices.FirstOrDefault(s => s.ServiceName == "House Keeping")?.Quantity ?? 0;
            numMassage.Value = _reservation.SelectedServices.FirstOrDefault(s => s.ServiceName == "Massage")?.Quantity ?? 0;

            UpdateTotalPrice();
        }
        private void UpdateNumberOfNights()
        {
            if (dtpCheckOut.Value.Date <= dtpCheckIn.Value.Date)
                dtpCheckOut.Value = dtpCheckIn.Value.AddDays(1);

            _reservation.NumberOfNights = (dtpCheckOut.Value.Date - dtpCheckIn.Value.Date).Days;
            NumberOfNights.Text = _reservation.NumberOfNights.ToString();
            UpdateTotalPrice();
        }
        public void LoadGuestList(IEnumerable<MGuest> guests)
        {

            cmbGuestID.DisplayMember = "GuestID";  
            cmbGuestID.ValueMember = "GuestID";
            cmbGuestID.DataSource = guests.ToList();

        }
        private void UpdateTotalPrice()
        {
            decimal roomTotal = _reservation.PricePerNight * _reservation.NumberOfNights;
            decimal serviceTotal = _reservation.SelectedServices.Sum(s => s.TotalPrice);
            txtTotalCost.Text = (roomTotal + serviceTotal).ToString("C2");
        }

        private void txtRoomType_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbRoomType.SelectedItem.ToString())
            {
                case "Single":
                    _reservation.Capacity = 1;
                    _reservation.PricePerNight = 1500m;
                    break;
                case "Double":
                    _reservation.Capacity = 2;
                    _reservation.PricePerNight = 2500m;
                    break;
                case "Family":
                    _reservation.Capacity = 4;
                    _reservation.PricePerNight = 3500m;
                    break;
                case "Suite":
                    _reservation.Capacity = 6;
                    _reservation.PricePerNight = 5000m;
                    break;
            }

            txtCapacity.Text = _reservation.Capacity.ToString();
            txtPricePerNight.Text = _reservation.PricePerNight.ToString("F2");
            UpdateTotalPrice();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRoomNumber.SelectedValue == null) return;

            var selectedRoom = _presenter.GetAllRooms().FirstOrDefault(r => r.RoomNumber == (int)cmbRoomNumber.SelectedValue);
            if (selectedRoom != null)
            {
                cmbRoomType.SelectedItem = selectedRoom.RoomType;
                txtCapacity.Text = selectedRoom.Capacity.ToString();
                txtPricePerNight.Text = selectedRoom.PricePerNight.ToString("0.00");

                _reservation.RoomID = selectedRoom.RoomID;
                _reservation.RoomNumber = selectedRoom.RoomNumber;
                _reservation.RoomType = selectedRoom.RoomType;
                _reservation.Capacity = selectedRoom.Capacity;
                _reservation.PricePerNight = selectedRoom.PricePerNight;

                UpdateTotalPrice();
            }
        }

        private void BtnSaveResF_Click(object sender, EventArgs e)
        {
            if (cmbGuestID.SelectedValue == null)
            {
                MessageBox.Show("Please select a guest.");
                return;
            }

            _reservation.GuestID = (int)cmbGuestID.SelectedValue;
            _reservation.CheckInDate = dtpCheckIn.Value;
            _reservation.CheckOutDate = dtpCheckOut.Value;
            _reservation.RoomNumber = (int)cmbRoomNumber.SelectedValue;
            _reservation.RoomType = cmbRoomType.Text;
            _reservation.PricePerNight = decimal.Parse(txtPricePerNight.Text);
            _reservation.Capacity = int.Parse(txtCapacity.Text);
            _reservation.NumberOfGuests = int.Parse(txtNumberOfGuests.Text);
            _reservation.SpecialRequests = txtSpecialRequests.Text;
            _reservation.ReservationStatus = comboBox5.SelectedItem?.ToString() ?? "Pending";

            UpdateServices(); // ensure latest services

            if (_reservation.ReservationID == 0)
                _presenter.AddReservation(_reservation);
            else
                _presenter.UpdateReservation(_reservation);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void txtNumberofGuest_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(txtNumberOfGuests.Text, out int guests))
            {
                if (guests > _reservation.Capacity + 2)
                {
                    guests = _reservation.Capacity + 2;
                    txtNumberOfGuests.Text = guests.ToString();
                    MessageBox.Show($"Too many guests. Max allowed is {_reservation.Capacity + 2}.");
                }
                _reservation.NumberOfGuests = guests;
                UpdateTotalPrice();
            }
        }
        private void InitializeServices()
        {
            chkLaundry.CheckedChanged += (s, e) => ServiceCheckboxChanged(chkLaundry, numLaundry);
            chkFoodDelivery.CheckedChanged += (s, e) => ServiceCheckboxChanged(chkFoodDelivery, numFood);
            chkHouseKeeping.CheckedChanged += (s, e) => ServiceCheckboxChanged(chkHouseKeeping, numHouseKeeping);
            chkMassage.CheckedChanged += (s, e) => ServiceCheckboxChanged(chkMassage, numMassage);

            numLaundry.ValueChanged += (s, e) => UpdateServices();
            numFood.ValueChanged += (s, e) => UpdateServices();
            numHouseKeeping.ValueChanged += (s, e) => UpdateServices();
            numMassage.ValueChanged += (s, e) => UpdateServices();

            numLaundry.Enabled = numFood.Enabled = numHouseKeeping.Enabled = numMassage.Enabled = false;
        }
        private void ServiceCheckboxChanged(CheckBox chk, NumericUpDown num)
        {
            num.Enabled = chk.Checked; 
            if (!chk.Checked)
                num.Value = 0; 
            UpdateServices(); 
        }

        private void UpdateServices()
        {

            _reservation.SelectedServices.Clear();

            // Example: use predefined price per service
            decimal laundryPrice = 200;
            decimal foodPrice = 150;
            decimal housekeepingPrice = 100;
            decimal massagePrice = 500;

            if (chkLaundry.Checked && numLaundry.Value > 0)
                _reservation.SelectedServices.Add(new MServiceSelection { ServiceName = "Laundry", Quantity = (int)numLaundry.Value, PricePerQuantity = laundryPrice });
            if (chkFoodDelivery.Checked && numFood.Value > 0)
                _reservation.SelectedServices.Add(new MServiceSelection { ServiceName = "Food Delivery", Quantity = (int)numFood.Value, PricePerQuantity = foodPrice });
            if (chkHouseKeeping.Checked && numHouseKeeping.Value > 0)
                _reservation.SelectedServices.Add(new MServiceSelection { ServiceName = "House Keeping", Quantity = (int)numHouseKeeping.Value, PricePerQuantity = housekeepingPrice });
            if (chkMassage.Checked && numMassage.Value > 0)
                _reservation.SelectedServices.Add(new MServiceSelection { ServiceName = "Massage", Quantity = (int)numMassage.Value, PricePerQuantity = massagePrice });

            UpdateTotalPrice(); // recalc total
        }

        private void dtpCheckIn_ValueChanged(object sender, EventArgs e)
        {
            UpdateNumberOfNights();

        }

        private void dtpCheckOut_ValueChanged(object sender, EventArgs e)
        {
             UpdateNumberOfNights();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var result = System.Windows.Forms.MessageBox.Show(
                "Are you sure you want to clear all fields?",
                "Confirm Clear",
                System.Windows.Forms.MessageBoxButtons.YesNo,
                System.Windows.Forms.MessageBoxIcon.Question
            );
            if (result != System.Windows.Forms.DialogResult.Yes)
                return;
            ClearAllInputs(this);
            _reservation = null;
            System.Windows.Forms.MessageBox.Show(
                "All fields have been cleared.",
                "Cleared",
                System.Windows.Forms.MessageBoxButtons.OK,
                System.Windows.Forms.MessageBoxIcon.Information
            );
        }

        private void ClearAllInputs(System.Windows.Forms.Control parent)
        {
            foreach (System.Windows.Forms.Control ctrl in parent.Controls)
            {
                if (ctrl is System.Windows.Forms.TextBox tb)
                {
                    tb.Clear();
                    tb.BackColor = System.Drawing.Color.White;
                }
                else if (ctrl is System.Windows.Forms.ComboBox cb)
                {
                    cb.SelectedIndex = -1;
                }
                else if (ctrl is System.Windows.Forms.DateTimePicker dp)
                {
                    dp.Value = DateTime.Now;
                }
                else
                {
                    ClearAllInputs(ctrl);
                }
            }
        }

        private void BtnCancelResF_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnBackGuest_Click(object sender, EventArgs e)
        {

        }
        public void ShowMessage(string message, string caption = "Info")
        {
            MessageBox.Show(message, caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void DisplayReservations(IEnumerable<MReservation> reservations)
        {

        }

        private void ReservationForm_Load(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void txtTotalCost_TextChanged(object sender, EventArgs e)
        {

        }

        private void BtnPayRes_Click(object sender, EventArgs e)
        {

            if (_reservation == null || _reservation.ReservationID == 0)
            {
                MessageBox.Show("Please save the reservation first.", "Error");
                return;
            }

            string processedBy = Environment.UserName;

            PaymentForm paymentForm = new PaymentForm(_paymentPresenter, _reservation, processedBy);
            paymentForm.ShowDialog();

        }
    }
}
