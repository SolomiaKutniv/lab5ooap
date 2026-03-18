using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    class AutomaticRifle : Weapon
    {
        public AutomaticRifle()
        {
            Description = "Automatic Rifle";
        }

        public override double Cost()
        {
            return 1500;
        }

        public override double Weight()
        {
            return 4.5;
        }

        public override int Year()
        {
            return 2015;
        }
    }
}
