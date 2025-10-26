using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirportSevice.Models
{
    internal class City
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public Countries? Country { get; set; }
    }
}
