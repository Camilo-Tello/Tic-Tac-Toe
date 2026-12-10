using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Tic_Tac_Toe
{
    public class Juego
    {
        private Jugador jugador1;
        private Jugador jugador2;
        private Tablero tablero;

        public Juego(Jugador jugador1, Jugador jugador2)
        {
            this.jugador1 = jugador1;
            this.jugador2 = jugador2;
            this.tablero = new Tablero(this.jugador1, this.jugador2);
        }

        public void Jugar()
        {
            Console.Clear();
            tablero.Limpiar();
            tablero.Dibujar();
        }
    }
}