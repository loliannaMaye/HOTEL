using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelRS.Forms
{
    public partial class TitlePage : Form
    {
        public TitlePage()
        {
            InitializeComponent();

            panel1.BackColor = Color.FromArgb(80, 255, 255, 255);
        }

        private void BtnAdLog_Click_1(object sender, EventArgs e)
        {
            AdminLogin adminLogin = new AdminLogin();
            adminLogin.Show();
            this.Hide();
        }

        private void BtnFDDeskLog_Click_1(object sender, EventArgs e)
        {

            FrontDesk frontDeskLogin = new FrontDesk();
            frontDeskLogin.Show();
            this.Hide();
        }
    }
}
