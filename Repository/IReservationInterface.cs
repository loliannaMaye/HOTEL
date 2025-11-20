using HotelRS.Models;
using System.Collections.Generic;

namespace HotelRS.Repository
{
    public interface IReservationInterface
    {
        IEnumerable<MReservation> GetAll();

        void Add(MReservation reservation);
        void Update(MReservation reservation);

        void Delete(int reservationID);

        List<MServiceSelection> GetServicesByReservation(int reservationID);
        IEnumerable<MGuest> GetGuests();

        MRoom GetRoomByNumber(int roomNumber);
        IEnumerable<MRoom> GetAllRooms();
    }
}
