using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Program
    {
        static void Main(string[] args)
        {

            WeaponFacade facade = new WeaponFacade(); // створюється об'єкт

            //цикл створення комплектів
            bool work = true;

            while (work)
            {
                facade.ChooseWeapon(); //метод вибору зброї
                facade.ChooseAccessory(); //метод додавання аксесуару
                facade.PrintWeapon(); //виведення комплекту

                Console.WriteLine("\nСтворити ще комплект?");
                Console.WriteLine("1 - Так");
                Console.WriteLine("інше - Ні");

                if (Console.ReadLine() != "1")
                    work = false;
            }

            facade.ShowAllWeapons(); //показ усіх комплектів
            facade.FindMostExpensive(); //пошук найдорожчої зброї
            facade.Revaluation(); //Переоцінка через рік випуску

            Console.ReadKey();
        }
    }
}
