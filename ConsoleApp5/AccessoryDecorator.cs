using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    abstract class AccessoryDecorator : Weapon
    {
        public Weapon weapon;

        public abstract override string GetDescription();
        public abstract override double Cost();
        public abstract override double Weight();
        public abstract override int Year();
    }
}
