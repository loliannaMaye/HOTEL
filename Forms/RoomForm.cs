using HotelRS.Models;
using HotelRS.Presenter;
using HotelRS.Presenters;
using System;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace HotelRS.Forms
{
    public partial class RoomForm : Form
    {
        private MRoom _room;
        private int _reservationID; 
        private readonly bool _isAdmin;
        private readonly RoomPresenter _presenter;
        
        public RoomForm(bool isAdmin, RoomPresenter presenter,MRoom room = null, int reservationID = 0)
        {
            InitializeComponent();
            _room = room;
            _reservationID = reservationID;
            _presenter = presenter ?? throw new ArgumentNullException(nameof(presenter));
            _room = room;
            _isAdmin = isAdmin;
            this.Load += RoomForm_Load;
            if (_room != null)
                LoadRoomData();
            LoadServiceIDs();
            comboBox2.Enabled = false;

        }

        private void RoomForm_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new string[] { "Single", "Double", "Triple", "Suite", "Deluxe" });

            comboBox3.Items.Clear();
            comboBox3.Items.AddRange(new string[] { "Available", "Occupied", "Maintenance" });
            if (_room != null)
                LoadRoomData();
        }
        private void LoadServiceIDs()
        {
            var room = _presenter.GetAll()?.ToList(); 

            if (room == null || room.Count == 0)
                return;

            comboBox2.DataSource = room;
            comboBox2.DisplayMember = "RoomName";  
            comboBox2.ValueMember = "RoomID";      
            comboBox2.SelectedIndex = -1;             
            comboBox2.Enabled = false;

        }
        private void LoadRoomData()
        {
            if (_room != null)
            {
                comboBox2.Text = _room.RoomID.ToString();
                textBox3.Text = _room.RoomNumber.ToString();
                comboBox1.Text = _room.RoomType;
                textBox5.Text = _room.PricePerNight.ToString();
                textBox1.Text = _room.Capacity.ToString();
                comboBox3.Text = _room.RoomStatus;
            }
            else
            {
                comboBox2.Text = "Auto"; 
            }
        }
        
        public void ShowMessage(string message, string caption = "Info")
        {
            MessageBox.Show(message, caption);
        }

        private void ClearAllInputs(Control parent)
        {
            foreach (Control control in this.Controls)
            {
                if (control is System.Windows.Forms.TextBox txt && !txt.ReadOnly)
                    txt.Clear();

                if (control is System.Windows.Forms.ComboBox cmb)
                    cmb.SelectedIndex = -1;
            }
        }

        private void BtnCancelRoF_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnSaveRo_Click_1(object sender, EventArgs e)
        {
            var room = _room ?? new MRoom();

            room.RoomNumber = Convert.ToInt32(textBox3.Text);
            room.RoomType = comboBox1.SelectedItem?.ToString() ?? "";
            room.PricePerNight = decimal.Parse(textBox5.Text);
            room.Capacity = int.Parse(textBox1.Text);
            room.RoomStatus = comboBox3.SelectedItem?.ToString() ?? "";

            if (_room == null)
            {
                // Add new room
                _presenter.AddRoom(room);
            }
            else
            {
                // Update existing room
                _presenter.UpdateRoom(room);
            }

            this.Close();
        }

        private void BtnClearRo_Click_1(object sender, EventArgs e)
        {

            var result = MessageBox.Show("Are you sure you want to clear all fields?", "Confirm Clear", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                ClearAllInputs(this);
                _room = null;
                MessageBox.Show("All fields have been cleared.", "Cleared", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnBackRo_Click(object sender, EventArgs e)
        {
        }
    }
}