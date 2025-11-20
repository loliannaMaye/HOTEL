using HotelRS.Models;
using HotelRS.Repository;
using HotelRS.Views;
using System.Collections.Generic;
using System.Linq;

namespace HotelRS.Presenters
{
    public class ReservationPresenter
    {
        private readonly IReservationView _view;
        private readonly IReservationInterface _repository;

        public ReservationPresenter(IReservationView view, IReservationInterface repository)
        {
            _view = view;
            _repository = repository;
        }

        public void LoadReservations()
        {
            var reservations = _repository.GetAll();
            _view.DisplayReservations(reservations);
        }

        public void AddReservation(MReservation reservation)
        {
            _repository.Add(reservation);
            _view.ShowMessage("Reservation added successfully.");
            LoadReservations();
        }

        public void UpdateReservation(MReservation reservation)
        {
            _repository.Update(reservation);
            _view.ShowMessage("Reservation updated successfully.");
            LoadReservations();
        }

        public void DeleteReservation(int reservationID)
        {
            _repository.Delete(reservationID);
            _view.ShowMessage("Reservation deleted successfully.");
            LoadReservations();
        }
        public MReservation GetReservationById(int reservationID)
        {
            return _repository.GetAll().FirstOrDefault(r => r.ReservationID == reservationID);
        }
        public void LoadGuests()
        {
            var guests = _repository.GetGuests();
            _view.LoadGuestList(guests);
        }
        public MRoom GetRoomByNumber(int roomNumber)
        {
            return _repository.GetRoomByNumber(roomNumber);
        }
        public IEnumerable<MRoom> GetAllRooms()
        {
            return _repository.GetAllRooms();
        }

    }

}
