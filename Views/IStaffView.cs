using HotelRS.Models;
using System.Collections.Generic;

namespace HotelRS.Views
{
    public interface IStaffView
    {
        void DisplayStaff(IEnumerable<MStaff> staffList);
        void ShowMessage(string message, string caption = "Info");
    }
}
