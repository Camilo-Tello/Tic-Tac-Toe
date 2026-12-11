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
        private HistorialPartidas historialPartidas;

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
            EstadoJuego estadoJuego = EstadoJuego.EnCurso;
            int turnos = 0;

            while (estadoJuego == EstadoJuego.EnCurso)
            {
                Console.Clear();

                tablero.Dibujar();
                MostrarTurno(jugadorActual);
                PedirYColocarJugada(jugadorActual);
                turnos++;
                estadoJuego = EvaluarEstado(jugadorActual);

                if (jugadorActual == jugador1)
                {
                    jugadorActual = jugador2;
                }
                else
                {
                    jugadorActual = jugador1;
                }
            }

            CerrarPartida(estadoJuego, turnos);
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

        private EstadoJuego EvaluarEstado(Jugador jugadorActual)
        {
            if (tablero.VerificarGanador(jugadorActual.Simbolo))
            {
                if (jugadorActual == jugador1)
                {
                    return EstadoJuego.GanadorJugador1;
                }
                else
                {
                    return EstadoJuego.GanadorJugador2;
                }
            }

            if (tablero.EstaLleno())
            {
                return EstadoJuego.Empate;
            }
            else
            {
                return EstadoJuego.EnCurso;
            }
        }

        private void CerrarPartida(EstadoJuego estadoJuego, int turnos)
        {
            string ganador = "";

            if (estadoJuego == EstadoJuego.Empate)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;

                ganador = "Empate";

                Console.Write("Empate!\nPresione cualquier tecla para volver al menú...");
                Console.ReadKey(true);
                
                Console.ResetColor();
            }
            else if (estadoJuego == EstadoJuego.GanadorJugador1)
            {
                Console.Clear();
                Console.ForegroundColor = jugador1.Color;

                ganador = jugador1.Nombre;

                Console.Write($"Gana {jugador1.Nombre} ({jugador1.Simbolo})!\nPresione cualquier tecla para volver al menú...");
                Console.ReadKey(true);

                Console.ResetColor();
            }
            else if (estadoJuego == EstadoJuego.GanadorJugador2)
            {
                Console.Clear();
                Console.ForegroundColor = jugador2.Color;

                ganador = jugador2.Nombre;

                Console.Write($"Gana {jugador2.Nombre} ({jugador2.Simbolo})!\nPresione cualquier tecla para volver al menú...");
                Console.ReadKey(true);

                Console.ResetColor();
            }

            historialPartidas = new HistorialPartidas(ganador, turnos);
        }
    }
}
