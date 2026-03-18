using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    class NightVision : AccessoryDecorator
    {
        public NightVision(Weapon weapon)
        {
            this.weapon = weapon;
        }

        public override string GetDescription()
        {
            return weapon.GetDescription() + ", Night Vision";
        }

        public override double Cost()
        {
            return weapon.Cost() + 300;
        }

        public override double Weight()
        {
            return weapon.Weight() + 0.6;
        }

        public override int Year()
        {
            return weapon.Year();
        }
    }
}
