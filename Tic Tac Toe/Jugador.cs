using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tic_Tac_Toe
{

    namespace TicTacToe
    {
        public class Jugador
        {
            public string Nombre { get; set; }
            public char Simbolo { get; set; }
            public ConsoleColor Color { get; private set; }

            public Jugador(string nombre, char simbolo, ConsoleColor color)
            {
                Nombre = nombre;
                Simbolo = simbolo;
                Color = color;
            }

            public override string ToString()
            {
                return $"{Nombre} ({Simbolo})";
            }

            public void CambiarColor(ConsoleColor nuevoColor)
            {
                Color = nuevoColor;
            }
        }
    }

}
