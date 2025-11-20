using HotelRS.Models;
using HotelRS.Presenter;
using HotelRS.Presenters;
using HotelRS.Repository;
using HotelRS.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;


namespace HotelRS.Forms
{
    public partial class Rooms : Form, IRoomView
    {
        private readonly RoomPresenter _presenter;
        private readonly bool _isAdmin;
        public Rooms(bool isAdmin)
        {
            InitializeComponent();
            _presenter = new RoomPresenter(this, new RoomRepository());
            _presenter.LoadRooms();
            _isAdmin = isAdmin;
            this.Load += Rooms_Load;
            BtnAddRo.Click += BtnAddRo_Click;
            BtnEditRo.Click += BtnEditRo_Click;
            BtnDeleteRo.Click += BtnDeleteRo_Click;
            BtnResRo.Click += BtnResRo_Click;
        }
        private void Rooms_Load(object sender, EventArgs e)
        {
            _presenter.LoadRooms();
        }
       
        public void DisplayRooms(IEnumerable<MRoom> rooms)
        {
            dataGridViewRo.DataSource = rooms.ToList();
        }
        public void ShowMessage(string message, string caption = "Info")
        {
            MessageBox.Show(message, caption);
        }

        private void BtnAddRo_Click(object sender, EventArgs e)
        {
            var roomForm = new RoomForm(_isAdmin,_presenter);
            roomForm.ShowDialog();
            _presenter.LoadRooms();
        }

        private void BtnEditRo_Click(object sender, EventArgs e)
        {

            if (dataGridViewRo.CurrentRow != null)
            {
                var room = (MRoom)dataGridViewRo.CurrentRow.DataBoundItem;
                var roomForm = new RoomForm(_isAdmin,_presenter,room);
                roomForm.ShowDialog();
                _presenter.LoadRooms();
            }
            else
            {
                MessageBox.Show("Please select a room to edit.");
            }
        }

        private void BtnDeleteRo_Click(object sender, EventArgs e)
        {

            if (dataGridViewRo.CurrentRow != null)
            {
                var room = (MRoom)dataGridViewRo.CurrentRow.DataBoundItem;
                var result = MessageBox.Show($"Are you sure you want to delete Room {room.RoomNumber}?",
                                             "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    _presenter.DeleteRoom(room.RoomID);
                }
            }
            else
            {
                MessageBox.Show("Please select a room to delete.");
            }
        }

        private void BtnResRo_Click(object sender, EventArgs e)
        {
            Reservations reservations = new Reservations();
            reservations.Show();
            this.Hide();
        }
    }
}
