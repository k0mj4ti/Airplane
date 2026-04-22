using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Airplane
{
    public class Airplanes
    {
        public int id { get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public int seats { get; set; }
        public int range { get; set; }

        public Airplanes(string name, string type, int seats, int range) {
            this.name = name;
            this.type = type;
            this.seats = seats;
            this.range = range;
        }
    }
}
