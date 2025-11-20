using HotelRS.Models;
using HotelRS.Presenter;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace HotelRS.Forms
{
    public partial class ServiceForm : Form
    {
        private readonly ServicePresenter _presenter;
        private readonly MService _service;
        public ServiceForm(ServicePresenter presenter, MService service = null)
        {
            InitializeComponent();
            _presenter = presenter;
            _service = service;
            LoadComboBoxes();
            LoadServiceIDs();

            if (_service != null)
            {
                comboBox2.SelectedValue = _service.ServiceID;
                CmbServType.SelectedItem = _service.ServiceType;
                TxtbxServName.Text = _service.ServiceName;
                TxtPricePerQ.Text = _service.PricePerQuantity.ToString();
                comboBox1.SelectedItem = _service.ServiceStatus;
            }
          
        }
        private void LoadComboBoxes()
        {
            List<string> serviceTypes = new List<string>
    {
        "Room Service",
        "Food Service",
        "Laundry",
        "Spa",
        "Other"
    };
            CmbServType.DataSource = serviceTypes;

            List<string> serviceStatuses = new List<string>
    {
        "Active",
        "Inactive"
    };
            comboBox1.DataSource = serviceStatuses;
        }
        private void LoadServiceIDs()
        {
            var services = _presenter.GetAllServices().ToList();

            comboBox2.DataSource = services;
            comboBox2.DisplayMember = "ServiceName";  
            comboBox2.ValueMember = "ServiceID";      
            comboBox2.SelectedIndex = -1;             
            comboBox2.Enabled = false;

        }

        private void BtnSaveServF_Click(object sender, EventArgs e)
        {
            if (_presenter == null)
            {
                MessageBox.Show("Presenter not initialized.", "Error");
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtbxServName.Text) || CmbServType.SelectedIndex == -1 || comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill in all required fields.", "Validation Error");
                return;
            }

            if (_service == null)
            {
                var newService = new MService
                {
                    ServiceType = CmbServType.SelectedItem.ToString(),
                    ServiceName = TxtbxServName.Text.Trim(),
                    PricePerQuantity = decimal.TryParse(TxtPricePerQ.Text.Trim(), out var price) ? price : 0,
                    ServiceStatus = comboBox1.SelectedItem.ToString()
                };
                _presenter.AddService(newService);
            }
            else
            {
                _service.ServiceType = CmbServType.SelectedItem.ToString();
                _service.ServiceName = TxtbxServName.Text.Trim();
                _service.PricePerQuantity = decimal.TryParse(TxtPricePerQ.Text.Trim(), out var price) ? price : 0;
                _service.ServiceStatus = comboBox1.SelectedItem.ToString();
                _presenter.UpdateService(_service);
            }

            this.Close();
        }

        private void BtnClearServF_Click(object sender, EventArgs e)
        {
            if (_service == null) 
            {
                CmbServType.SelectedIndex = -1;
                TxtbxServName.Clear();
                TxtPricePerQ.Clear();
                comboBox1.SelectedIndex = -1;
            }
        }

        private void BtnCancelRoF_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
