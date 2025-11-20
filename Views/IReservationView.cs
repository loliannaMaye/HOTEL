using HotelRS.Models;
using System.Collections.Generic;

namespace HotelRS.Views
{
    public interface IReservationView
    {
        void DisplayReservations(IEnumerable<MReservation> reservations);
        void ShowMessage(string message, string caption = "Info");
        void LoadGuestList(IEnumerable<MGuest> guests);
    }
}
