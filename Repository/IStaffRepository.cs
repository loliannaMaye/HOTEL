using HotelRS.Models;
using System.Collections.Generic;

namespace HotelRS.Repository
{
    public interface IStaffRepository
    {
        IEnumerable<MStaff> GetAll();
        void Add(MStaff staff);
        void Update(MStaff staff);
        void Delete(int employeeID);
    }
}
