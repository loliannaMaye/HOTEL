using HotelRS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelRS.Views
{
    public interface IPaymentsView
    {
        void DisplayPayments(IEnumerable<MPayment> payments);
        void ShowMessage(string message, string caption);
    }
}
