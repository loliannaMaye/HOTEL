using HotelRS.Models;
using System.Collections.Generic;

namespace HotelRS.Views.Interfaces
{
    public interface IGuestView
    {
        void DisplayGuests(IEnumerable<MGuest> guests);
        void ShowMessage(string message, string caption);
    }
}