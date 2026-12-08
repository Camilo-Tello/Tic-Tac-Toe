using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicTacToe;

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
    }
}
