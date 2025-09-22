using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThemePark
{
    public class Visitor
    {
        public string Name;
        public int Age;
        public int Height;

        public Visitor (string name, int age, int height)
        {
            Name = name;
            Age = age;
            Height = height;
        }
        public void CriteriaMet(Visitor v, Rides r)
        {
            bool canRide = false;

            if (Age >= r.AgeRestriction && Height >= r.HeightRestriction) 
            {
                canRide = true;
            }
        }
    }
}
