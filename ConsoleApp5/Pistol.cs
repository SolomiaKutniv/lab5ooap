using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    class Pistol : Weapon
    {
        public Pistol()
        {
            Description = "Pistol";
        }

        public override double Cost()
        {
            return 500;
        }

        public override double Weight()
        {
            return 1.2;
        }

        public override int Year()
        {
            return 2018;
        }
    }
}
