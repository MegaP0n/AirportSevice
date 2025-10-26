using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirportSevice.Models
{
    public class FlightOptions
    {
        public int Id { get; set; }
        public Aircraft? Aircraft { get; set; }
        public Pilot? Pilot { get; set; }
    }
}
