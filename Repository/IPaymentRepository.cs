using HotelRS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelRS.Repository
{
    public interface IPaymentRepository
    {
        IEnumerable<MPayment> GetAll();
        void Add(MPayment payment);
        void Update(MPayment payment);
        void Delete(int paymentID);
    }
}
