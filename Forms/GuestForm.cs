using HotelRS.Models;
using HotelRS.Repository;
using HotelRS.Views;
using HotelRS.Presenters;
using System;
using System.Net.NetworkInformation;
using System.Windows.Forms;
using HotelRS.Views.Interfaces;

namespace HotelRS.Forms
{
    public partial class GuestForm : Form
    {
        private GuestPresenter _presenter;
        private MGuest _guest;
        private string presenter;

        public GuestForm(GuestPresenter presenter, MGuest guest = null)
        {
            InitializeComponent();
            _presenter = presenter;
            _guest = guest;
             InitializeComboBoxes(); 

            if (_guest != null)
                LoadGuestData();
        }

        public GuestForm(string presenter)
        {
            this.presenter = presenter;
        }

        private void InitializeComboBoxes()
        {
            // Suffix options
            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new string[] { "Jr.", "Sr.", "I", "II", "III", "IV", "V" });

            // State / Province options
            comboBox3.Items.Clear();
            comboBox3.Items.AddRange(new string[]
            {
        "Metro Manila", "Cebu", "Davao", "Laguna", "Pampanga", "Bulacan", "Cavite"
            });

            // Country options
            comboBox2.Items.Clear();
            comboBox2.Items.AddRange(new string[] { "Philippines", "USA", "Canada", "Australia" });

            // ID Type options
            comboBox5.Items.Clear();
            comboBox5.Items.AddRange(new string[] { "Passport", "Driver's License", "PhilHealth", "SSS", "TIN" });
        }

        private void LoadGuestData()
        {
            textBox1.Text = _guest.LastName;
            textBox2.Text = _guest.FirstName;
            textBox3.Text = _guest.MiddleName;
            comboBox1.Text = _guest.Suffix;
            dateTimePicker1.Value = _guest.Birthdate;
            textBox12.Text = _guest.Email;
            textBox10.Text = _guest.ContactNumber;
            textBox5.Text = _guest.HouseNumber;
            textBox8.Text = _guest.ApartmentBuilding;
            textBox7.Text = _guest.Street;
            textBox4.Text = _guest.Barangay;
            textBox9.Text = _guest.City;
            comboBox3.Text = _guest.StateProvince;
            textBox11.Text = _guest.PostalCode.ToString();
            comboBox2.Text = _guest.Country;
            textBox15.Text = _guest.CardholderName;
            textBox14.Text = _guest.IDName;
            comboBox5.Text = _guest.IDType;
            textBox13.Text = _guest.IDNumber;
        }

        private void BtnSaveG_Click(object sender, EventArgs e)
        {
            var guest = _guest ?? new MGuest();

            guest.LastName = textBox1.Text;
            guest.FirstName = textBox2.Text;
            guest.MiddleName = textBox3.Text;
            guest.Suffix = comboBox1.SelectedItem?.ToString();
            guest.Birthdate = dateTimePicker1.Value;
            guest.Email = textBox12.Text;
            guest.ContactNumber = textBox10.Text;
            guest.HouseNumber = textBox5.Text;
            guest.ApartmentBuilding = textBox8.Text;
            guest.Street = textBox7.Text;
            guest.Barangay = textBox4.Text;
            guest.City = textBox9.Text;
            guest.StateProvince = comboBox3.SelectedItem?.ToString();
            guest.PostalCode = int.TryParse(textBox11.Text, out int postal) ? postal : 0;
            guest.Country = comboBox2.SelectedItem?.ToString();
            guest.CardholderName = textBox15.Text;
            guest.IDName = textBox14.Text;
            guest.IDType = comboBox5.SelectedItem?.ToString();
            guest.IDNumber = textBox13.Text;

            _presenter.SaveGuest(guest);
            Close();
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

        private void BtnClearG_Click(object sender, EventArgs e)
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

            System.Windows.Forms.MessageBox.Show(
                "All fields have been cleared.",
                "Cleared",
                System.Windows.Forms.MessageBoxButtons.OK,
                System.Windows.Forms.MessageBoxIcon.Information
            );
        }

        private void BtnCancelResF_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
