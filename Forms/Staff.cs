using HotelRS.Models;
using HotelRS.Presenter;
using HotelRS.Repository;
using HotelRS.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace HotelRS.Forms
{
    public partial class Staff : Form, IStaffView
    {
        private readonly StaffPresenter _presenter;
        private readonly bool _isAdmin;
        private bool isAdmin;
        private string role;
        public Staff(bool isAdmin)
        {
            InitializeComponent();
            _isAdmin = isAdmin;

            _presenter = new StaffPresenter(this, new StaffRepository());
            _presenter.LoadStaff();

            ApplyRoleRestrictions();
        }
        private void ApplyRoleRestrictions()
        {
            BtnAddSff.Visible = _isAdmin;
            BtnEditStff.Visible = _isAdmin;
            BtnDeleteSff.Visible = _isAdmin;

            dataGridViewServStff.ReadOnly = !_isAdmin;
            dataGridViewServStff.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewServStff.MultiSelect = false;
        }
        public void DisplayStaff(IEnumerable<MStaff> staffList)
        {
            dataGridViewServStff.DataSource = null;
            dataGridViewServStff.DataSource = staffList.ToList();

            dataGridViewServStff.Columns["EmployeeID"].HeaderText = "Employee ID";
            dataGridViewServStff.Columns["FirstName"].HeaderText = "First Name";
            dataGridViewServStff.Columns["MiddleName"].HeaderText = "Middle Name";
            dataGridViewServStff.Columns["LastName"].HeaderText = "Last Name";
            dataGridViewServStff.Columns["Suffix"].HeaderText = "Suffix";
            dataGridViewServStff.Columns["Birthdate"].HeaderText = "Birthdate";
            dataGridViewServStff.Columns["Email"].HeaderText = "Email";
            dataGridViewServStff.Columns["ContactNumber"].HeaderText = "Contact";
            dataGridViewServStff.Columns["FullAddress"].HeaderText = "Address";  
            dataGridViewServStff.Columns["Role"].HeaderText = "Role";
            dataGridViewServStff.Columns["Department"].HeaderText = "Department";
            dataGridViewServStff.Columns["AssignedStatus"].HeaderText = "Status";
            

            dataGridViewServStff.Columns["FullAddress"].DisplayIndex = 10;
        }

        public void ShowMessage(string message, string caption = "Info")
        {
            MessageBox.Show(message, caption);
        }

        private void BtnAddSff_Click(object sender, EventArgs e)
        {
            var staffForm = new StaffForm(_presenter,_isAdmin); 
            staffForm.ShowDialog();
        }

        private void BtnEditStff_Click(object sender, EventArgs e)
        {

            if (dataGridViewServStff.CurrentRow != null)
            {
                var staff = (MStaff)dataGridViewServStff.CurrentRow.DataBoundItem;
                var staffForm = new StaffForm(_presenter,_isAdmin, staff); 
                staffForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Please select a staff record to edit.", "Warning");
            }
        }

        private void BtnDeleteSff_Click(object sender, EventArgs e)
        {

            if (dataGridViewServStff.CurrentRow != null)
            {
                var staff = (MStaff)dataGridViewServStff.CurrentRow.DataBoundItem;
                var confirm = MessageBox.Show($"Are you sure you want to delete {staff.FullName}?",
                                              "Confirm Delete",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    _presenter.DeleteStaff(staff.EmployeeID);
                }
            }
            else
            {
                MessageBox.Show("Please select a staff record to delete.", "Warning");
            }
        }

        private void BtnDashStff_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard(role);
            dashboard.Show();
            this.Hide();
        }

        private void BtnGIStff_Click(object sender, EventArgs e)
        {
            GuestInformation guest = new GuestInformation();
            guest.Show();
            this.Hide();
        }

        private void BtnResStff_Click(object sender, EventArgs e)
        {
            Reservations reservations = new Reservations();
            reservations.Show();
            this.Hide();
        }
        private void BtnRoStff_Click(object sender, EventArgs e)
        {
            Rooms rooms = new Rooms(_isAdmin);
            rooms.Show();
            this.Hide();
        }
        private void BtnPayStff_Click(object sender, EventArgs e)
        {
            Payments payments = new Payments();
            payments.Show();
            this.Hide();
        }

        private void BtnServStff_Click(object sender, EventArgs e)
        {
            Services services = new Services(isAdmin);
            services.Show();
            this.Hide();
        }
    }
}
