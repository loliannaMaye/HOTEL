using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelRS.Views
{
    public interface ILoginView
    {  
        string Username { get; }
        string Password { get; }
        void ShowMessage(string message, string caption = "Info");
        void OpenDashboard(string role);
    }
}
