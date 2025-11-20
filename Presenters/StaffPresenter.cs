using HotelRS.Models;
using HotelRS.Repository;
using HotelRS.Views;
using System.Collections.Generic;

namespace HotelRS.Presenter
{
    public class StaffPresenter
    {
        private readonly IStaffView _view;
        private readonly IStaffRepository _repo;
        

        public StaffPresenter(IStaffView view, IStaffRepository staffRepo)
        {
            _view = view;
            _repo = staffRepo;
            
        }

        public void LoadStaff()
        {
            var staffList = _repo.GetAll();
            _view.DisplayStaff(staffList);
        }

        public void AddStaff(MStaff staff)
        {
            _repo.Add(staff);
            LoadStaff();
            _view.ShowMessage("Staff added successfully!");
        }

        public void UpdateStaff(MStaff staff)
        {
            _repo.Update(staff);
            LoadStaff();
            _view.ShowMessage("Staff updated successfully!");
        }

        public void DeleteStaff(int employeeID)
        {
            _repo.Delete(employeeID);
            LoadStaff();
            _view.ShowMessage("Staff deleted successfully!");
        }
    }
}

