using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Speedrent_E_scooter_Vermietung
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            string name = "";
            double drivetime = 0;
            string tarifname = "";
            int tarif = 0;
            double price = 0;
            int grundgebuehr = 2;

            Console.WriteLine("Willkommen bei SpeedRent!");
            Console.WriteLine("Gebe deinen Namen ein : ");
            name = Console.ReadLine();
            Console.Clear();
            Console.WriteLine($"Hallo {name}, wie lange möchtest du fahren? ( Angabe in Minuten )");
            double.TryParse(Console.ReadLine(), out drivetime);

           
            Console.WriteLine("Welchen Tarif möchtest du wählen?");
            do
            {
                Console.WriteLine("Wähle 1 für  | Standard: 0,25 € pro Minute");
            Console.WriteLine("Wähle 2 für  | Premium: 0,20 € pro Minute + 2 € Grundgebühr");
            Console.WriteLine("Wähle 3 für  | Tageskarte: 15 €, unabhängig von der Zeit");
            int.TryParse(Console.ReadLine(), out tarif);
            Console.Clear();

           



            switch (tarif)
                {
                    case 1:
                        price = drivetime * 0.25;
                        tarifname = "Standart";

                        break;

                    case 2:
                        price = drivetime * 0.25 + grundgebuehr;
                        tarifname = "Premium";

                        break;

                    case 3:
                        price = 15;
                        tarifname = "Tageskarte";

                        break;
                    default:
                        Console.WriteLine("Gebe einen gültigen Wert ein !");
                        break;
                }

        } while (tarif < 1 || tarif > 3);

            if(drivetime > 60  && tarif !=3)
            {
                price = price * 0.9;
            }


                    Console.WriteLine($"Kundenname |{name}");
                    Console.WriteLine($"Tarifname |{tarifname}");
                    Console.WriteLine($"Fahrzeit |{drivetime} min");
                    Console.WriteLine($"Gesamtbetrag | {price} €");




                    Console.ReadKey();
                }
            }
}
       