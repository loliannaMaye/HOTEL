using HotelRS.Models;
using HotelRS.Repository;
using HotelRS.Views;
using System.Collections.Generic;

namespace HotelRS.Presenter
{
    public class ServicePresenter
    {
        private readonly IServiceView _view;
        private readonly ServiceRepository _repo;

        public ServicePresenter(IServiceView view, ServiceRepository repo)
        {
            _view = view;
            _repo = repo;
        }
        public IEnumerable<MService> GetAllServices()
        {
            return _repo.GetAll(); 
        }


        public void LoadServices()
        {
            var services = _repo.GetAll();
            _view.DisplayServices(services);
        }

        public void AddService(MService service)
        {
            _repo.Add(service);
            LoadServices();
            _view.ShowMessage("Service added successfully!");
        }

        public void UpdateService(MService service)
        {
            _repo.Update(service);
            LoadServices();
            _view.ShowMessage("Service updated successfully!");
        }

        public void DeleteService(int serviceID)
        {
            _repo.Delete(serviceID);
            LoadServices();
            _view.ShowMessage("Service deleted successfully!");
        }
    }
}
