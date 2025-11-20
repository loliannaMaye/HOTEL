using HotelRS.Models;
using HotelRS.Presenter;
using HotelRS.Repository;
using HotelRS.Views;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using System.Xml.Linq;
namespace HotelRS.Forms
{
    public partial class Services : Form, IServiceView
    {
        private readonly ServicePresenter _presenter;
        private readonly bool _isAdmin;
        private string role;
        private bool isAdmin;

        public Services(bool isAdmin)
        {
            InitializeComponent();
            _isAdmin = isAdmin;

            BtnAddServ.Visible = _isAdmin;
            BtnEditServ.Visible = _isAdmin;
            BtnDeleteServ.Visible = _isAdmin;
            dataGridViewServ.ReadOnly = !_isAdmin;

            _presenter = new ServicePresenter(this, new ServiceRepository());
            _presenter.LoadServices();

        }
        public void DisplayServices(IEnumerable<MService> services)
        {
            dataGridViewServ.DataSource = null;
            dataGridViewServ.DataSource = services;

            dataGridViewServ.ReadOnly = !_isAdmin;
        }
        public void ShowMessage(string message, string caption = "Info")
        {
            MessageBox.Show(message, caption);
        }

        private void BtnAddServ_Click(object sender, EventArgs e)
        {
            var inputForm = new ServiceForm(_presenter); 
            inputForm.ShowDialog();
            _presenter.LoadServices();
        }

        private void BtnEditServ_Click(object sender, EventArgs e)
        {
            if (dataGridViewServ.CurrentRow != null)
            {
                var service = (MService)dataGridViewServ.CurrentRow.DataBoundItem;
                var inputForm = new ServiceForm(_presenter, service); 
                inputForm.ShowDialog();
            }
        }

        private void BtnDeleteServ_Click(object sender, EventArgs e)
        {
            if (dataGridViewServ.CurrentRow != null)
            {
                var service = (MService)dataGridViewServ.CurrentRow.DataBoundItem;
                _presenter.DeleteService(service.ServiceID);
                _presenter.LoadServices(); 
            }
        }
        
  
        private void dgvServices_SelectionChanged(object sender, EventArgs e)
        {

            if (dataGridViewServ.CurrentRow != null)
            {
                var service = (MService)dataGridViewServ.CurrentRow.DataBoundItem;
                _presenter.DeleteService(service.ServiceID);
            }
        }

        private void BtnDashServ_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard(role);
            dashboard.Show();
            this.Hide();
        }

        private void BtnGIServ_Click(object sender, EventArgs e)
        {
            GuestInformation guest = new GuestInformation();
            guest.Show();
            this.Hide();
        }

        private void BtnResServ_Click(object sender, EventArgs e)
        {
            Reservations reservations = new Reservations();
            reservations.Show();
            this.Hide();
        }
        private void BtnRoServ_Click(object sender, EventArgs e)
        {
            Rooms rooms = new Rooms(isAdmin);
            rooms.Show();
            this.Hide();
        }

        private void BtnPayServ_Click(object sender, EventArgs e)
        {
            Payments payment = new Payments();
            payment.Show();
            this.Hide();
        }

        private void BtnStaffServ_Click(object sender, EventArgs e)
        {

            Staff staff = new Staff(isAdmin);
            staff.Show();
            this.Hide();
        }
    }
}
