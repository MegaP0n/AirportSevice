using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirportSevice.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public SqlMoney Price { get; set; }
        public User? Passenger { get; set; }
    }
}
