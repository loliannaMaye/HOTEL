using HotelRS.Models;
using System.Collections.Generic;

namespace HotelRS.Repository
{
    public interface IRoomRepository
    {
        IEnumerable<MRoom> GetAll();
        void Add(MRoom room);
        void Update(MRoom room);
        void Delete(int roomID);
        MRoom GetRoomByNumber(int roomNumber);
    }
}
