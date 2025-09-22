using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThemePark
{
    public class ThemePark
    {
        public string Name;
        public List<Zones> zones = new List<Zones> ();

        public ThemePark(string name)
        {
            Name = name;
        }

        public void AddZone()
        {
            zones.Add(new Zones(Name));
        }

        public void ShowZones()
        {
            Console.WriteLine("---ZONES---");
            foreach (Zones z in zones)
            {
                Console.WriteLine($"--{z.ZoneName}--");
                z.ShowRides();
            }
        }
    }
}
