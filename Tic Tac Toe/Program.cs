using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Tic_Tac_Toe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Jugador jugador1 = new Jugador("Jugador 1", 'X', ConsoleColor.Blue);
            Jugador jugador2 = new Jugador("Jugador 2", 'O', ConsoleColor.Red);
            GestorArchivo gestorArchivo = new GestorArchivo();
            Juego juego = new Juego(jugador1, jugador2, gestorArchivo);
            Personalizacion personalizacion = new Personalizacion(jugador1, jugador2);
            Menu menu = new Menu(juego, personalizacion, gestorArchivo);

            menu.MostrarMenu();
        }
    }
}
