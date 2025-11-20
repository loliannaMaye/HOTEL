using HotelRS.Models;
using System.Collections.Generic;

namespace HotelRS.Views
{
    public interface IServiceView
    {
        void DisplayServices(IEnumerable<MService> services);
        void ShowMessage(string message, string caption = "Info");
    }
}
