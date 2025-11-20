using HotelRS.Models;
using System.Collections.Generic;

namespace HotelRS.Views
{
    public interface IRoomView
    {
        void DisplayRooms(IEnumerable<MRoom> rooms);
        void ShowMessage(string message, string caption = "Info");
    }
}
