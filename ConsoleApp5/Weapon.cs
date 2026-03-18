using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    abstract class Weapon
    {
        string description = "Unknown Weapon";

        public string Description
        {
            set { description = value; }
        }

        public virtual string GetDescription()
        {
            return description;
        }

        public abstract double Cost();
        public abstract double Weight();
        public abstract int Year();

        public override string ToString()
        {
            return GetDescription() +
                   " | Ціна: " + Cost() +
                   "$ | Вага: " + Weight() +
                   " кг | Рік: " + Year();
        }
    }
}
