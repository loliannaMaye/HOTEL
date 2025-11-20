using HotelRS.Models;
using HotelRS.Repository;
using HotelRS.Views;

namespace HotelRS.Presenters
{
    public class AdminLoginPresenter
    {
        private readonly IAdminLoginView _view;
        private readonly ILoginRepository _repo;

        public AdminLoginPresenter(IAdminLoginView view, ILoginRepository repo)
        {
            _view = view;
            _repo = repo;
        }

        public void Login()
        {
            var user = _repo.ValidateUser(_view.Username, _view.Password, "Admin");
            if (user != null)
            {
                _view.ShowMessage("Welcome, Admin!", "Login Successful");
                _view.OpenAdminDashboard();
            }
            else
            {
                _view.ShowMessage("Invalid credentials for Admin account!", "Login Failed");
            }
        }
    }
}
