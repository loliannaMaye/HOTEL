using HotelRS.Models;
using HotelRS.Presenters;
using HotelRS.Repository;
using HotelRS.Views.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace HotelRS.Forms
{
    public partial class GuestInformation : Form, IGuestView
    {
        private GuestPresenter _presenter;
        private string role;
        private bool isAdmin;
        public GuestInformation()
        {
            InitializeComponent();
            this.Load += GuestInformation_Load;
            IGuestInterface repo = new GuestRepository();
            _presenter = new GuestPresenter(this, repo);
        }

        private void GuestInformation_Load(object sender, EventArgs e)
        {
            _presenter.LoadGuests();
        }

        public void DisplayGuests(IEnumerable<MGuest> guests)
        {
            dataGridViewGI.AutoGenerateColumns = false; 
            dataGridViewGI.Columns.Clear();
            dataGridViewGI.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Guest ID",
                DataPropertyName = "GuestID",
                Name = "GuestID"
            });

            dataGridViewGI.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Full Name",
                DataPropertyName = "FullName",
                Name = "FullName"
            });

            dataGridViewGI.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Full Address",
                DataPropertyName = "FullAddress",
                Name = "FullAddress"
            });

            dataGridViewGI.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Email",
                DataPropertyName = "Email",
                Name = "Email"
            });

            dataGridViewGI.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Contact Number",
                DataPropertyName = "ContactNumber",
                Name = "ContactNumber"
            });

            dataGridViewGI.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Card Info",
                DataPropertyName = "CardInfo",
                Name = "CardInfo"
            });

            dataGridViewGI.DataSource = guests.ToList();
        }

        public List<int> GetGuestIDs()
        {
            List<int> guestIDs = new List<int>();
            foreach (DataGridViewRow row in dataGridViewGI.Rows)
            {
                if (!row.IsNewRow) // ignore empty row at the end
                {
                    guestIDs.Add(Convert.ToInt32(row.Cells["GuestID"].Value));
                }
            }
            return guestIDs;
        }
        public void ShowMessage(string message, string caption)
        {
            MessageBox.Show(message, caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnAddG_Click(object sender, EventArgs e)
        {
            var form = new GuestForm(_presenter);
            form.ShowDialog();
        }

        private void BtnEditG_Click(object sender, EventArgs e)
        {

            if (dataGridViewGI.CurrentRow == null) return;

            int guestID = (int)dataGridViewGI.CurrentRow.Cells["GuestID"].Value;
            var guest = (MGuest)dataGridViewGI.CurrentRow.DataBoundItem;

            var form = new GuestForm(_presenter, guest);
            form.ShowDialog();
        }

        private void BtnDeleteG_Click(object sender, EventArgs e)
        {
            if (dataGridViewGI.CurrentRow == null) return;

            int guestID = (int)dataGridViewGI.CurrentRow.Cells["GuestID"].Value;
            _presenter.DeleteGuest(guestID);
        }

        private void BtnResG_Click(object sender, EventArgs e)
        {
            Reservations reservations = new Reservations();
            reservations.Show();
            this.Hide();
        }

        private void BtnDashG_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard(role);
            dashboard.Show();
            this.Hide();
        }

        private void BtnRoG_Click(object sender, EventArgs e)
        {
            Rooms rooms = new Rooms(isAdmin);
            rooms.Show();
            this.Hide();
        }

        private void BtnServG_Click(object sender, EventArgs e)
        {
            Services services = new Services(isAdmin);
            services.Show();
            this.Hide();
        }

        private void BtnPayG_Click(object sender, EventArgs e)
        {
            Payments payment= new Payments();
            payment.Show();
            this.Hide();
        }

        private void BtnStaffGI_Click(object sender, EventArgs e)
        {
            Staff staff = new Staff(isAdmin);
            staff.Show();
            this.Hide();
        }
    }
}
