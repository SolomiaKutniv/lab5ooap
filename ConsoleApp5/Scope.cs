using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    class Scope : AccessoryDecorator
    {
        public Scope(Weapon weapon)
        {
            this.weapon = weapon;
        }
        
        public override string GetDescription()
        {
            return weapon.GetDescription() + ", Scope";
        }

        public override double Cost()
        {
            return weapon.Cost() + 200;
        }

        public override double Weight()
        {
            return weapon.Weight() + 0.5;
        }

        public override int Year()
        {
            return weapon.Year();
        }
    }
}
