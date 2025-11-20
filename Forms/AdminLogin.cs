using HotelRS.Presenters;
using HotelRS.Repository;
using HotelRS.Views;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace HotelRS.Forms
{
    public partial class AdminLogin : Form, ILoginView
    {
        private string role;
        private readonly LoginPresenter _presenter;
        public AdminLogin()
        {
            InitializeComponent();
            panel1.BackColor = Color.FromArgb(80, 255, 255, 255);
            var repo = new LoginRepository();
            _presenter = new LoginPresenter(this, repo, "Admin");
        }
        public string Username => textBox1.Text;
        public string Password => textBox2.Text;

        public void ShowMessage(string message, string caption = "Info")
        {
            MessageBox.Show(message, caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        public void OpenDashboard(string role)
        {
            Dashboard dashboard = new Dashboard(role);
            dashboard.Show();
            this.Hide();
        }
        private void BtnBackFD_Click(object sender, EventArgs e)
        {
            TitlePage titlePage = new TitlePage();
            titlePage.Show();
            this.Hide();
        }

        private void BtnAdLog_Click(object sender, EventArgs e)
        {
            _presenter.Login();

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
