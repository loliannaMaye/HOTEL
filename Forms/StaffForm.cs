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
    public partial class StaffForm : Form
    {
        private readonly StaffPresenter _presenter;
        private readonly MStaff _staff;
        private readonly bool _isAdmin;
        private StaffPresenter presenter;

        public StaffForm(StaffPresenter presenter,bool isAdmin, MStaff staff = null)
        {
            InitializeComponent();
            _isAdmin = isAdmin;

            _presenter = presenter;
            _staff = staff;

            textBox18.ReadOnly = true;
            textBox6.ReadOnly = true;

            LoadComboBoxes();
            PopulateRolesCombo();
            PopulateStatusCombo();

            if (_staff != null)
                LoadStaffData();

            _presenter.LoadStaff();
        }
        private void LoadComboBoxes()
        {
            comboBox1.DataSource = new List<string> { "", "Jr.", "Sr.", "III", "IV" }; // Suffix
            comboBox2.DataSource = new List<string> { "", "Philippines", "USA", "Canada", "Japan" };
            comboBox3.DataSource = new List<string> { "", "NCR", "Region IV-A", "Region I", "Region II" };
        }

        private void PopulateRolesCombo()
        {
            comboBox6.Items.Clear();
            comboBox6.Items.AddRange(new string[] { "Admin", "FrontDesk", "Housekeeping", "Chef", "Maintenance", "Security" });
        }

        private void PopulateStatusCombo()
        {
            comboBox4.DataSource = new List<string> { "Active", "Inactive" };
        }

       
        public void ShowMessage(string message, string caption = "Info")
        {
            MessageBox.Show(message, caption);
        }

        private void LoadStaffData()
        {
            textBox18.Text = _staff.EmployeeID.ToString(); 
            textBox2.Text = _staff.FirstName;
            textBox3.Text = _staff.MiddleName; 
            textBox1.Text = _staff.LastName; 
            comboBox1.SelectedItem = _staff.Suffix;
            dateTimePicker1.Value = _staff.Birthdate; 
            textBox6.Text = _staff.Age.ToString(); 
            textBox12.Text = _staff.Email; 
            textBox10.Text = _staff.ContactNumber; 
            textBox5.Text = _staff.HouseNumber; 
            textBox8.Text = _staff.ApartmentBuilding; 
            textBox7.Text = _staff.Street; 
            textBox4.Text = _staff.Barangay; 
            textBox9.Text = _staff.City; 
            comboBox3.SelectedItem = _staff.StateProvince; 
            textBox11.Text = _staff.PostalCode.ToString(); 
            comboBox2.SelectedItem = _staff.Country; 
            comboBox6.SelectedItem = _staff.Role; 
            comboBox7.SelectedItem = _staff.Department; 
            comboBox4.SelectedItem = _staff.AssignedStatus; 
            comboBox5.SelectedValue = _staff.ServiceID; 
            comboBox8.SelectedValue = _staff.ServiceID.ToString();
        }
        private void BtnSaveStff_Click(object sender, EventArgs e)
        {
            var staffToSave = new MStaff
            {
                FirstName = textBox2.Text,
                MiddleName = textBox3.Text,
                LastName = textBox1.Text,
                Suffix = comboBox1.SelectedItem?.ToString(),
                Birthdate = dateTimePicker1.Value,
                Email = textBox12.Text,
                ContactNumber = textBox10.Text,
                HouseNumber = textBox5.Text,
                ApartmentBuilding = textBox8.Text,
                Street = textBox7.Text,
                Barangay = textBox4.Text,
                City = textBox9.Text,
                StateProvince = comboBox3.SelectedItem?.ToString(),
                PostalCode = int.TryParse(textBox11.Text, out int p) ? p : 0,
                Country = comboBox2.SelectedItem?.ToString(),
                Role = comboBox6.SelectedItem?.ToString(),
                Department = comboBox7.SelectedItem?.ToString(),
                AssignedStatus = comboBox4.SelectedItem?.ToString(),
                ServiceID = int.TryParse(textBox8.Text, out int sid) ? sid : 0
            };

            if (_staff == null)
                _presenter.AddStaff(staffToSave);
            else
            {
                staffToSave.EmployeeID = _staff.EmployeeID; 
                _presenter.UpdateStaff(staffToSave);
            }
        }

        private void BtnClearStff_Click(object sender, EventArgs e)
        {
            foreach (Control control in this.Controls)
            {
                if (control is System.Windows.Forms.TextBox txt && !txt.ReadOnly)
                    txt.Clear();

                if (control is System.Windows.Forms.ComboBox cmb)
                    cmb.SelectedIndex = -1;
            }

            dateTimePicker1.Value = DateTime.Now;
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            DateTime birthdate = dateTimePicker1.Value;
            DateTime today = DateTime.Now;

            int age = (int)((today - birthdate).TotalDays / 365.25);
            textBox6.Text = age.ToString();

            if (birthdate > today)
            {
                MessageBox.Show("Birthdate cannot be in the future.", "Invalid Birthdate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dateTimePicker1.Value = today;
                textBox6.Clear();
                return;
            }

            if (age < 18)
            {
                MessageBox.Show("Staff must be at least 18 years old.", "Age Restriction", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox6.Clear();
                return;
            }
        }
       
        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox5.SelectedItem is MService selectedService)
            {
                textBox8.Text = selectedService.ServiceID.ToString();

                switch (selectedService.ServiceType)
                {
                    case "Room Service":
                        comboBox7.Text = "Housekeeping";
                        break;
                    case "Food Service":
                        comboBox7.Text = "Food & Beverage";
                        break;
                    case "FrontDesk":
                        comboBox7.Text = "Reception";
                        break;
                    default:
                        comboBox7.Text = "General";
                        break;
                }
            }
        }

        private void BtnCancelStff_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
