using HotelRS.Models;
using System.Collections.Generic;

namespace HotelRS.Repository
{
    public interface IGuestInterface
    {
        IEnumerable<MGuest> GetAll();
        void Add(MGuest guest);
        void Update(MGuest guest);
        void Delete(int guestID);
    }
}
