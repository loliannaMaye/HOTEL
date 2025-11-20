using HotelRS.Models;
using HotelRS.Repository;
using HotelRS.Views;

namespace HotelRS.Presenters
{
    public class LoginPresenter
    {
        private readonly ILoginView _view;
        private readonly ILoginRepository _repo;
        private readonly string _role;

        public LoginPresenter(ILoginView view, ILoginRepository repo, string role)
        {
            _view = view;
            _repo = repo;
            _role = role;
        }

        public void Login()
        {
            var user = _repo.ValidateUser(_view.Username, _view.Password, _role);
            if (user != null)
            {
                _view.ShowMessage($"Welcome, {_role}!", "Login Successful");
                _view.OpenDashboard(_role);
            }
            else
            {
                _view.ShowMessage("Invalid username or password.", "Login Failed");
            }
        }
    }
}
