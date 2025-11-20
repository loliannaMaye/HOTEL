using HotelRS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace HotelRS.Repository
{
    public interface ILoginRepository
    {
        MUserR ValidateUser(string username, string password, string expectedRole);
    }
}
