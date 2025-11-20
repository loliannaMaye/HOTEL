using HotelRS.Models;
using HotelRS.Repository;
using HotelRS.Views;
using System.Collections.Generic;

namespace HotelRS.Presenters
{
    public class RoomPresenter
    {
        private readonly IRoomView _view;
        private readonly IRoomRepository _repo;

        public RoomPresenter(IRoomView view, IRoomRepository repo)
        {
            _view = view;
            _repo = repo;
        }

        public void LoadRooms()
        {
            var rooms = _repo.GetAll();
            _view.DisplayRooms(rooms);
        }

        public void AddRoom(MRoom room)
        {
            _repo.Add(room);
            LoadRooms();
            _view.ShowMessage("Room added successfully!");
        }

        public void UpdateRoom(MRoom room)
        {
            _repo.Update(room);
            LoadRooms(); 
            _view.ShowMessage("Room updated successfully!");
        }

        public void DeleteRoom(int roomID)
        {
            _repo.Delete(roomID);
            LoadRooms(); 
            _view.ShowMessage("Room deleted successfully!");
        }
        public IEnumerable<MRoom> GetAll()
        {
            return _repo.GetAll();
        }
        public MRoom GetRoomByNumber(int roomNumber)
        {
            return _repo.GetRoomByNumber(roomNumber);
        }


    }
}
