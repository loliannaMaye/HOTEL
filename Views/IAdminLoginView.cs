namespace HotelRS.Views
{
    public interface IAdminLoginView
    {
        string Username { get; }
        string Password { get; }
        void ShowMessage(string message, string caption = "Info");
        void OpenAdminDashboard();
    }
}
