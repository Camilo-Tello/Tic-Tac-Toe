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
                Console.Clear();
                Console.WriteLine("Opción no válida. Elija un número del 1 al 3.");
                Thread.Sleep(3000);

                Console.WriteLine("╔═════════════════════╗");
                Console.WriteLine("║ 1. Cambiar símbolos ║");
                Console.WriteLine("║ 2. Cambiar colores  ║");
                Console.WriteLine("║ 3. Volver           ║");
                Console.WriteLine("╚═════════════════════╝");

                Console.Write("\n\nElige una opción (1, 2, 3): ");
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
            Console.WriteLine("╔══════════════════════════════════╗");
            Console.WriteLine("║ 1. Cambiar símbolo del jugador 1 ║");
            Console.WriteLine("║ 2. Cambiar símbolo del jugador 2 ║");
            Console.WriteLine("║ 3. Volver                        ║");
            Console.WriteLine("╚══════════════════════════════════╝");

            Console.Write("\n\nElige una opción (1, 2, 3): ");
            int opcion;

            while (!int.TryParse(Console.ReadLine(), out opcion) || opcion < 1 || opcion > 3)
            {
                Console.Clear();
                Console.WriteLine("Opción no válida. Elija un número del 1 al 3.");
                Thread.Sleep(3000);

                Console.WriteLine("╔══════════════════════════════════╗");
                Console.WriteLine("║ 1. Cambiar símbolo del jugador 1 ║");
                Console.WriteLine("║ 2. Cambiar símbolo del jugador 2 ║");
                Console.WriteLine("║ 3. Volver                        ║");
                Console.WriteLine("╚══════════════════════════════════╝");

                Console.Write("\n\nElige una opción (1, 2, 3): ");
            }

            switch (opcion)
            {
                case 1:
                    AsignarNuevoSimbolo(jugador1, jugador2);
                    break;
                case 2:
                    AsignarNuevoSimbolo(jugador2, jugador1);
                    break;
                case 3:
                    return;
            }
        }

        public void CambiarColores()
        {
            Console.WriteLine("╔════════════════════════════════╗");
            Console.WriteLine("║ 1. Cambiar color del jugador 1 ║");
            Console.WriteLine("║ 2. Cambiar color del jugador 2 ║");
            Console.WriteLine("║ 3. Volver                      ║");
            Console.WriteLine("╚════════════════════════════════╝");

            Console.Write("\n\nElige una opción (1, 2, 3): ");
            int opcion;

            while (!int.TryParse(Console.ReadLine(), out opcion) || opcion < 1 || opcion > 3)
            {
                Console.Clear();
                Console.WriteLine("Opción no válida. Elija un número del 1 al 3.");
                Thread.Sleep(3000);

                Console.WriteLine("╔════════════════════════════════╗");
                Console.WriteLine("║ 1. Cambiar color del jugador 1 ║");
                Console.WriteLine("║ 2. Cambiar color del jugador 2 ║");
                Console.WriteLine("║ 3. Volver                      ║");
                Console.WriteLine("╚════════════════════════════════╝");

                Console.Write("\n\nElige una opción (1, 2, 3): ");

            }

            switch (opcion)
            {
                case 1:
                    OpcionesColor(jugador1, jugador2);
                    break;
                case 2:
                    OpcionesColor(jugador2, jugador1);
                    break;
                case 3:
                    return;
            }
        }

        private void AsignarNuevoSimbolo(Jugador jugador, Jugador rival)
        {
            Console.Write($"Ingrese el nuevo símbolo para {jugador}: ");
            char nuevoSimbolo;

            while (!char.TryParse(Console.ReadLine(), out nuevoSimbolo) || nuevoSimbolo == rival.Simbolo || nuevoSimbolo == ' ')
            {
                Console.Clear();
                
                if(nuevoSimbolo == ' ')
                {
                    Console.WriteLine("El símbolo no puede ser espacio");
                    Thread.Sleep(3000);
                }
                else if (nuevoSimbolo == rival.Simbolo)
                {
                    Console.WriteLine($"El símbolo debe ser diferente al del rival ({rival.Simbolo})");
                    Thread.Sleep(3000);
                }
                else
                {
                    Console.WriteLine("El símbolo debe ser un solo carácter");
                    Thread.Sleep(3000);
                }
                
                Console.Write($"\n\nIngrese el nuevo símbolo para {jugador}: ");
            }

            jugador.Simbolo = nuevoSimbolo;
        }

        private void OpcionesColor(Jugador jugador, Jugador rival)
        {
            Console.WriteLine("╔═════════════╗");
            Console.WriteLine("║   COLORES   ║");
            Console.WriteLine("╠═════════════╣");
            Console.WriteLine("║ 1. Azul     ║");
            Console.WriteLine("║ 2. Rojo     ║");
            Console.WriteLine("║ 3. Amarillo ║");
            Console.WriteLine("║ 4. Verde    ║");
            Console.WriteLine("║ 5. Magenta  ║");
            Console.WriteLine("║ 6. Cyan     ║");
            Console.WriteLine("╚═════════════╝");

            Console.Write($"\n\nIngrese el nuevo color para {jugador} (1 - 6): ");
            int opcion;

            while (!int.TryParse(Console.ReadLine(), out opcion) || opcion < 1 || opcion > 6)
            {
                Console.Clear();
                Console.WriteLine("Opción no válida. Elija un número del 1 al 6.");
                Thread.Sleep(3000);

                Console.WriteLine("╔═════════════╗");
                Console.WriteLine("║   COLORES   ║");
                Console.WriteLine("╠═════════════╣");
                Console.WriteLine("║ 1. Azul     ║");
                Console.WriteLine("║ 2. Rojo     ║");
                Console.WriteLine("║ 3. Amarillo ║");
                Console.WriteLine("║ 4. Verde    ║");
                Console.WriteLine("║ 5. Magenta  ║");
                Console.WriteLine("║ 6. Cyan     ║");
                Console.WriteLine("╚═════════════╝");

                Console.Write($"\n\nIngrese el nuevo color para {jugador} (1 - 6): ");
            }

            ConsoleColor color = jugador.Color;

            switch (opcion)
            {
                case 1:
                    color = ConsoleColor.Blue;
                    break;
                case 2:
                    color = ConsoleColor.Red;
                    break;
                case 3:
                    color = ConsoleColor.Yellow;
                    break;
                case 4:
                    color = ConsoleColor.Green;
                    break;
                case 5:
                    color = ConsoleColor.Magenta;
                    break;
                case 6:
                    color = ConsoleColor.Cyan;
                    break;
            }

            while (color == rival.Color)
            {
                Console.Clear();
                Console.WriteLine("El color debe ser diferente al del rival.");
                Thread.Sleep(3000);

                Console.WriteLine("╔═════════════╗");
                Console.WriteLine("║   COLORES   ║");
                Console.WriteLine("╠═════════════╣");
                Console.WriteLine("║ 1. Azul     ║");
                Console.WriteLine("║ 2. Rojo     ║");
                Console.WriteLine("║ 3. Amarillo ║");
                Console.WriteLine("║ 4. Verde    ║");
                Console.WriteLine("║ 5. Magenta  ║");
                Console.WriteLine("║ 6. Cyan     ║");
                Console.WriteLine("╚═════════════╝");

                Console.Write($"\n\nIngrese el nuevo color para {jugador} (1 - 6): ");

                while (!int.TryParse(Console.ReadLine(), out opcion) ||
                       opcion < 1 || opcion > 6)
                {
                    Console.WriteLine("Opción no válida. Elija un número del 1 al 6.");
                    Console.Write($"Ingrese el nuevo color para {jugador} (1 - 6): ");
                }

                switch (opcion)
                {
                    case 1:
                        color = ConsoleColor.Blue;
                        break;
                    case 2:
                        color = ConsoleColor.Red;
                        break;
                    case 3:
                        color = ConsoleColor.Yellow;
                        break;
                    case 4:
                        color = ConsoleColor.Green;
                        break;
                    case 5:
                        color = ConsoleColor.Magenta;
                        break;
                    case 6:
                        color = ConsoleColor.Cyan;
                        break;
                }
            }

            jugador.CambiarColor(color);
            Console.Clear();
            Console.Write("Color cambiado con éxito! Presione cualquier tecla...");
            Console.ReadKey(true);
        }
    }
}
