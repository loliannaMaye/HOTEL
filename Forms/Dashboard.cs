using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HotelRS.Presenters;

namespace HotelRS.Forms
{
    public partial class Dashboard : Form
    {
        private readonly string _role;
        private bool isAdmin;

        public Dashboard(string role)
        {
            InitializeComponent();
            _role = (role ?? string.Empty).Trim();
            ApplyRoleRestrictions();
        }

        private void ApplyRoleRestrictions()
        {
            if (string.Equals(_role, "FrontDesk", StringComparison.OrdinalIgnoreCase))
            {
                BtnStaffDash.Visible = false;
                BtnServDash.Visible = false;
                isAdmin = false;
            }
            else if (string.Equals(_role, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                BtnStaffDash.Visible = true;
                BtnServDash.Visible = true;
                isAdmin = true;
            }
            else
            {
                BtnStaffDash.Visible = false;
                BtnServDash.Visible = false;
                isAdmin = false;
            }
        }

        private void BtnGIDash_Click(object sender, EventArgs e)
        {
            GuestInformation guestForm = new GuestInformation();
            guestForm.Show();
            this.Hide();
        }

        private void BtnResDash_Click(object sender, EventArgs e)
        {
            Reservations reservations = new Reservations();
            reservations.Show();
            this.Hide();
        }

        private void BtnRoDash_Click(object sender, EventArgs e)
        {
            Rooms rooms = new Rooms(isAdmin);
            rooms.Show();
            this.Hide();
        }

        private void BtnServDash_Click(object sender, EventArgs e)
        {
            Services services = new Services(isAdmin);
            services.Show();
            this.Hide();
        }

        private void BtnPayDash_Click(object sender, EventArgs e)
        {
            Payments payments = new Payments();
            payments.Show();
            this.Hide();
        }

        private void BtnStaffDash_Click(object sender, EventArgs e)
        {
            Staff staff = new Staff(isAdmin);
            staff.Show();
            this.Hide();
        }
    }
}
