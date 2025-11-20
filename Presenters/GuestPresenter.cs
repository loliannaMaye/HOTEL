using HotelRS.Models;
using HotelRS.Repository;
using HotelRS.Views.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace HotelRS.Presenters
{
    public class GuestPresenter
    {
        private readonly IGuestView _view;
        private readonly IGuestInterface _repo;

        public GuestPresenter(IGuestView view, IGuestInterface repo)
        {
            _view = view;
            _repo = repo;
        }

        public void LoadGuests()
        {
            var guests = _repo.GetAll();   
            _view.DisplayGuests(guests);
        }


        public void SaveGuest(MGuest guest)
        {
            if (guest.GuestID == 0)
                _repo.Add(guest);
            else
                _repo.Update(guest);

            LoadGuests();
            _view.ShowMessage("Guest saved successfully!", "Success");
        }

        public void DeleteGuest(int guestID)
        {
            _repo.Delete(guestID);
            LoadGuests();
            _view.ShowMessage("Guest deleted successfully!", "Success");
        }
    }
}
