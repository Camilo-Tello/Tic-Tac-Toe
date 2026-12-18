using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Tic_Tac_Toe
{
    public class Menu
    {
        private Juego juego;
        private Personalizacion personalizacion;
        private GestorArchivo gestorArchivo;

        public Menu(Juego juego, Personalizacion personalizacion, GestorArchivo gestorArchivo)
        {
            this.juego = juego;
            this.personalizacion = personalizacion;
            this.gestorArchivo = gestorArchivo;
        }

        public void MostrarMenu()
        {
            int opcion = 0;

            while (opcion != 4)
            {
                Console.Clear();
                
                Console.WriteLine("╔══════════════════════════════╗");
                Console.WriteLine("║        MENÚ PRINCIPAL        ║");
                Console.WriteLine("╠══════════════════════════════╣");
                Console.WriteLine("║  1. Jugar                    ║");
                Console.WriteLine("║  2. Personalizar jugadores   ║");
                Console.WriteLine("║  3. Ver historial            ║");
                Console.WriteLine("║  4. Salir                    ║");
                Console.WriteLine("╚══════════════════════════════╝");

                Console.Write("\n\nElige una opción (1 - 4): ");

                while (!int.TryParse(Console.ReadLine(), out opcion) || opcion < 1 || opcion > 4)
                {
                    Console.Clear();
                    Console.WriteLine("Opción no válida. Elija un número del 1 al 4.");
                    Thread.Sleep(3000);

                    Console.Clear();

                    Console.WriteLine("╔══════════════════════════════╗");
                    Console.WriteLine("║        MENÚ PRINCIPAL        ║");
                    Console.WriteLine("╠══════════════════════════════╣");
                    Console.WriteLine("║  1. Jugar                    ║");
                    Console.WriteLine("║  2. Personalizar jugadores   ║");
                    Console.WriteLine("║  3. Ver historial            ║");
                    Console.WriteLine("║  4. Salir                    ║");
                    Console.WriteLine("╚══════════════════════════════╝");

                    Console.Write("\n\nElige una opción (1 - 4): ");
                }

                switch (opcion)
                {
                    case 1:
                        juego.Jugar();
                        break;
                    case 2:
                        personalizacion.MostrarMenu();
                        break;
                    case 3:
                        gestorArchivo.MostrarHistorial();
                        break;
                    case 4:
                        return;
                }
            }
        }
    }
}
