using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tic_Tac_Toe
{
    public class Tablero
    {
        private char[,] casillas = new char[3, 3];
        private Jugador jugador1;
        private Jugador jugador2;

        public Tablero(Jugador jugador1, Jugador jugador2)
        {
            this.jugador1 = jugador1;
            this.jugador2 = jugador2;

            Limpiar();
        }

        public void Limpiar()
        {
            for (int fila = 0; fila < 3; fila++)
            {
                for (int columna = 0; columna < 3; columna++)
                {
                    casillas[fila, columna] = ' ';
                }
            }
        }

        public void Dibujar()
        {
            Console.ForegroundColor = ConsoleColor.White;

            Console.WriteLine("    1   2   3");
            Console.WriteLine("  +---+---+---+");
            Console.WriteLine("1 |   |   |   |");
            Console.WriteLine("  +---+---+---+");
            Console.WriteLine("2 |   |   |   |");
            Console.WriteLine("  +---+---+---+");
            Console.WriteLine("3 |   |   |   |");
            Console.WriteLine("  +---+---+---+");

            Console.ResetColor();

            for (int fila = 0; fila < 3; fila++)
            {
                for (int columna = 0; columna < 3; columna++)
                {
                    char simbolo = casillas[fila, columna];

                    if (simbolo == jugador1.Simbolo)
                    {
                        DibujarSimbolo(simbolo, jugador1.Color, fila, columna);
                    }
                    else if (simbolo == jugador2.Simbolo)
                    {
                        DibujarSimbolo(simbolo, jugador2.Color, fila, columna);
                    }
                }
            }

            Console.SetCursorPosition(0, 8);
        }

        private void DibujarSimbolo(char simbolo, ConsoleColor color, int fila, int columna)
        {
            Console.SetCursorPosition(4 + columna * 4, 2 + fila * 2);

            Console.ForegroundColor = color;
            Console.Write(simbolo);
            Console.ResetColor();
        }

        public bool ColocarSimbolo(int fila, int columna, char simbolo)
        {
            if (fila < 0 || fila > 2 || columna < 0 || columna > 2)
            {
                return false;
            }
            if (casillas[fila, columna] != ' ')
            {
                return false;
            }

            casillas[fila, columna] = simbolo;

            return true;
        }

        public bool EstaLleno()
        {
            for (int fila = 0; fila < 3; fila++)
            {
                for (int columna = 0; columna < 3; columna++)
                {
                    if (casillas[fila, columna] == ' ')
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        public bool VerificarGanador(char simbolo)
        {
            for (int fila = 0; fila < 3; fila++)
            {
                if (casillas[fila, 0] == simbolo &&
                    casillas[fila, 1] == simbolo &&
                    casillas[fila, 2] == simbolo)
                {
                    return true;
                }
            }

            for (int columna = 0; columna < 3; columna++)
            {
                if (casillas[0, columna] == simbolo &&
                    casillas[1, columna] == simbolo &&
                    casillas[2, columna] == simbolo)
                {
                    return true;
                }
            }

            if (casillas[0, 0] == simbolo &&
                casillas[1, 1] == simbolo &&
                casillas[2, 2] == simbolo)
            {
                return true;
            }

            if (casillas[0, 2] == simbolo &&
                casillas[1, 1] == simbolo &&
                casillas[2, 0] == simbolo)
            {
                return true;
            }

            return false;
        }
    }
}
