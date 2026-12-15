using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Tic_Tac_Toe
{
    public class Personalizacion
    {
        private Jugador jugador1;
        private Jugador jugador2;

        public Personalizacion(Jugador jugador1, Jugador jugador2)
        {
            this.jugador1 = jugador1;
            this.jugador2 = jugador2;
        }

        public void MostrarMenu()
        {
            Console.WriteLine("╔═════════════════════╗");
            Console.WriteLine("║ 1. Cambiar símbolos ║");
            Console.WriteLine("║ 2. Cambiar colores  ║");
            Console.WriteLine("║ 3. Volver           ║");
            Console.WriteLine("╚═════════════════════╝");

            Console.Write("\n\nElige una opción (1, 2, 3): ");
            int opcion;

            while (!int.TryParse(Console.ReadLine(), out opcion) || opcion < 1 || opcion > 3)
            {
                Console.WriteLine("Opción no válida. Elija un número del 1 al 3.");
                Thread.Sleep(3000);
                Console.Write("Elige una opción (1, 2, 3): ");
            }

            switch (opcion)
            {
                case 1:
                    CambiarSimbolos();
                    break;
                case 2:
                    CambiarColores();
                    break;
                case 3:
                    return;
            }
        }

        public void CambiarSimbolos()
        {

        }

        public void CambiarColores()
        {

        }
    }
}
