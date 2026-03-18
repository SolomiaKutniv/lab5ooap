using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    class MachineGun : Weapon
    {
        public MachineGun()
        {
            Description = "Machine Gun";
        }

        public override double Cost()
        {
            return 2500;
        }

        public override double Weight()
        {
            return 7.5;
        }

        public override int Year()
        {
            return 2012;
        }
    }
}
