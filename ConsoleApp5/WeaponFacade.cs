using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    class WeaponFacade
    {
        public Weapon weapon; //поточний комплект
        List<Weapon> arsenal = new List<Weapon>(); //список створених комплектів

        public void ChooseWeapon() //метод вибору зброї
        {
            Console.Clear();
            Console.WriteLine("Оберіть зброю:");
            Console.WriteLine("1 - Pistol");
            Console.WriteLine("2 - Automatic Rifle");
            Console.WriteLine("3 - Machine Gun");
            Console.WriteLine("інше - Exit");

            int choose = Convert.ToInt32(Console.ReadLine());

            switch (choose) //створює об'єкт на основі вибору користувача
            {
                case 1: weapon = new Pistol(); break;
                case 2: weapon = new AutomaticRifle(); break;
                case 3: weapon = new MachineGun(); break;
                default: weapon = null; break;
            }
        }

        public void ChooseAccessory() //метод додавання аксесуару
        {
            if (weapon == null) return;

            bool flag = true;

            while (flag) 
            {
                Console.Clear();
                Console.WriteLine("Оберіть аксесуар:");
                Console.WriteLine("1 - Scope");
                Console.WriteLine("2 - Silencer");
                Console.WriteLine("3 - Night Vision");
                Console.WriteLine("інше - Exit");

                int choose = Convert.ToInt32(Console.ReadLine());

                switch (choose)
                {
                    case 1: weapon = new Scope(weapon); break;
                    case 2: weapon = new Silencer(weapon); break;
                    case 3: weapon = new NightVision(weapon); break;
                    default: flag = false; break;
                }
            }

            arsenal.Add(weapon); //після завершення циклу комплект зберігається у списку
        }

        public void PrintWeapon() //виведення комплекту
        {
            if (weapon != null)
            {
                Console.WriteLine("\nВаш комплект:");
                Console.WriteLine(weapon.ToString());
            }
        }

        public void ShowAllWeapons() //показ усіх комплектів
        {
            if (arsenal.Count == 0)
            {
                Console.WriteLine("Арсенал порожній.");
                return;
            }

            Console.WriteLine("\nУсі комплекти зброї:\n");

            int i = 1;

            foreach (var w in arsenal)
            {
                Console.WriteLine(i + ". " + w.ToString());
                i++;
            }
        }

        public void FindMostExpensive() //пошук найдорожчої зброї
        {
            if (arsenal.Count == 0) return;

            Weapon max = arsenal[0];

            foreach (var w in arsenal)
            {
                if (w.Cost() > max.Cost())
                    max = w;
            }

            Console.WriteLine("\nНайдорожчий комплект:");
            Console.WriteLine(max.ToString());
        }

        public void Revaluation()
        {
            Console.WriteLine("\nПереоцінка через рік випуску:");

            foreach (var w in arsenal)
            {
                double price = w.Cost(); //береться ціна

                if (w.Year() < 2015) //якщо зброя стара
                    price *= 0.8; //ціна зменшується на 20%

                Console.WriteLine(w.GetDescription() + " -> нова ціна: " + price);
            }
        }
    }
}
