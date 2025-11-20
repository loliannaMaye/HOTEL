using HotelRS.Forms;
using HotelRS.Presenters;
using HotelRS.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelRS
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            GuestInformation view = new GuestInformation(); 


            Application.Run(new TitlePage());
        }
    }
}
    