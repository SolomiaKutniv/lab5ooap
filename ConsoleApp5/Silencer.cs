using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    class Silencer : AccessoryDecorator
    {
        public Silencer(Weapon weapon)
        {
            this.weapon = weapon;
        }

        public override string GetDescription()
        {
            return weapon.GetDescription() + ", Silencer";
        }

        public override double Cost()
        {
            return weapon.Cost() + 150;
        }

        public override double Weight()
        {
            return weapon.Weight() + 0.4;
        }

        public override int Year()
        {
            return weapon.Year();
        }
    }
}
