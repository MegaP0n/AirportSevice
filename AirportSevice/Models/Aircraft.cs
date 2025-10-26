using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirportSevice.Models
{
    public class Aircraft
    {
        public int Id { get; set; }
        public AircraftModel? Model { get; set; }
        public AirlineCompany? AirlineCompany { get; set; }
    }
}
