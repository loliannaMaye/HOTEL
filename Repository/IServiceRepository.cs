using HotelRS.Models;
using System.Collections.Generic;

namespace HotelRS.Repository
{
    public interface IServiceRepository
    {
        IEnumerable<MService> GetAllService();
        void Add(MService service);
        void Update(MService service);
        void Delete(int serviceID);
    }
}
