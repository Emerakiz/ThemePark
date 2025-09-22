using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThemePark
{
    public class Zones
    {
        public string ZoneName { get; set; }
        public List<Rides> Rides { get; set; } = new List<Rides>();

        public Zones(string zoneName)
        {
            ZoneName = zoneName;
        }

        public void AddRide(Rides ride)
        {
            Rides.Add(ride);
        }

        public void ShowRides()
        {
            Console.WriteLine($"--{ZoneName} Rides--");
            foreach(Rides r in Rides)
            {
                Console.WriteLine($"{r.Name}, {r.Type} | Minimum age: {r.AgeRestriction} | Minimum height: {r.HeightRestriction} | Duration: {r.Duration}");
            }
        }
    }
}
