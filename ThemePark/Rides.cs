using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThemePark
{
    public class Rides
    {
        public string Name;
        public int Duration;
        public int HeightRestriction;
        public string Type;
        public int AgeRestriction;

        public Rides (string name, int duration, int heightRestriction, string type, int ageRestriction)
        {
            Name = name;
            Duration = duration;
            HeightRestriction = heightRestriction;
            Type = type;
            AgeRestriction = ageRestriction;
        }
    }
}
