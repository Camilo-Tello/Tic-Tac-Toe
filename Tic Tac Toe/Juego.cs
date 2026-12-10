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
            tablero.Limpiar();
            Jugador jugadorActual = jugador1;

            while (true)
            {
                Console.Clear();
                tablero.Dibujar();
                MostrarTurno(jugadorActual);
                PedirYColocarJugada(jugadorActual);

                if (jugadorActual == jugador1)
                {
                    jugadorActual = jugador2;
                }
                else
                {
                    jugadorActual = jugador1;
                }
            }
        }

        private void MostrarTurno(Jugador jugadorActual)
        {
            Console.Write("Turno de ");
            Console.ForegroundColor = jugadorActual.Color;
            Console.WriteLine($"{jugadorActual.Nombre} ({jugadorActual.Simbolo})");
            Console.ResetColor();
        }

        private void PedirYColocarJugada(Jugador jugadorActual)
        {
            bool jugadaValida = false;

            while (!jugadaValida)
            {
                int fila = PedirFilaColumna("Fila (1-3): ") - 1;
                int columna = PedirFilaColumna("Columna (1-3): ") - 1;

                jugadaValida = tablero.ColocarSimbolo(
                    fila,
                    columna,
                    jugadorActual.Simbolo);

                if (!jugadaValida)
                {
                    Console.WriteLine("Casilla ocupada, vuelve a intentarlo\n");
                    Thread.Sleep(1000);
                }
            }
        }

        private int PedirFilaColumna(string mensaje)
        {
            Console.Write(mensaje);

            int respuesta;
            while (!int.TryParse(Console.ReadLine(), out respuesta) ||
                   respuesta < 1 ||
                   respuesta > 3)
            {
                Console.WriteLine("Entrada no válida. Debe ser un número entre 1 y 3.");
                Console.Write(mensaje);
            }

            return respuesta;
        }
    }
}