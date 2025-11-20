using HotelRS.Models;
using HotelRS.Presenters;
using HotelRS.Repository;
using HotelRS.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace HotelRS.Forms
{
    public partial class Reservations : Form, IReservationView
    {
        private ReservationPresenter _presenter;
        private ReservationRepository reservationRepository;
        private bool isAdmin;
        private string role;
        public Reservations()
        {
            InitializeComponent();
            reservationRepository = new ReservationRepository();
            var repository = new ReservationRepository();
            _presenter = new ReservationPresenter(this, repository);
            LoadReservations();
      

        }
        private void Reservations_Load(object sender, EventArgs e)
        {
            List<MReservation> reservations = reservationRepository.GetAll().ToList();

            DisplayReservations(reservations);
        }
            
        private void LoadReservations()
        {
            _presenter.LoadReservations();
        }
        public void DisplayReservations(IEnumerable<MReservation> reservations)
        {
            dgvReservations.AutoGenerateColumns = true; 
            dgvReservations.DataSource = reservations.ToList();
        }
        
    
        public void ShowMessage(string message, string caption = "Info")
        {
            MessageBox.Show(message, caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void LoadGuestList(IEnumerable<MGuest> guests)
        {
           
        }
        private void BtnEditRes_Click(object sender, EventArgs e)
        {
           
    if (dgvReservations.CurrentRow == null) return;

    var reservation = (MReservation)dgvReservations.CurrentRow.DataBoundItem;
    if (reservation == null || reservation.ReservationID == 0) return;

    int selectedGuestID = reservation.GuestID;

    var existing = _presenter.GetReservationById(reservation.ReservationID);
    if (existing == null)
    {
        MessageBox.Show("Reservation no longer exists. Please refresh.", "Error");
        _presenter.LoadReservations();
        return;
    }

    using (var form = new ReservationForm(_presenter, existing, selectedGuestID))
    {
        if (form.ShowDialog() == DialogResult.OK)
        {
            _presenter.LoadReservations(); 
        }
    }
        }

        private void BtnGIRes_Click(object sender, EventArgs e)
        {   GuestInformation guestInfo = new GuestInformation();
            guestInfo.Show();
            this.Hide();
        }

        private void BtnDeleteRes_Click(object sender, EventArgs e)
        {
            if (dgvReservations.CurrentRow == null) return;

            int reservationID = (int)dgvReservations.CurrentRow.Cells["ReservationID"].Value;

            var result = MessageBox.Show(
                $"Are you sure you want to delete reservation ID {reservationID}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                _presenter.DeleteReservation(reservationID);
            }
        }

        private void AdRess_Click(object sender, EventArgs e)
        {
            var newReservation = new MReservation();

            int guestID = 0;

            using (var reservationForm = new ReservationForm(_presenter, newReservation, guestID))
            {
                if (reservationForm.ShowDialog() == DialogResult.OK)
                {
                    LoadReservations();
                }
            }
        }

        private void dgvReservations_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            for (int i = 0; i < e.RowCount; i++)
            {
                int rowIndex = e.RowIndex + i;
                dgvReservations.Rows[rowIndex].Cells["ReservationID"].Value = rowIndex + 1;
            }
        }

        private void BtnDashRes_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard(role);
            dashboard.Show();
            this.Hide();
        }

        private void BtnRoRes_Click(object sender, EventArgs e)
        {
            Rooms rooms = new Rooms(isAdmin);
            rooms.Show();
            this.Hide();
        }

        private void BtnServRes_Click(object sender, EventArgs e)
        {
            Services services = new Services(isAdmin);
            services.Show();
            this.Hide();
        }

        private void BtnPayRes_Click(object sender, EventArgs e)
        {
            Payments payments = new Payments();
            payments.Show();
            this.Hide();
        }

        private void BtnStaffRes_Click(object sender, EventArgs e)
        {
            Staff staff = new Staff(isAdmin);
            staff.Show();
            this.Hide();
        }
    }
}
    
