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
        private GestorArchivo gestorArchivo;

        public Juego(Jugador jugador1, Jugador jugador2, GestorArchivo gestorArchivo)
        {
            this.jugador1 = jugador1;
            this.jugador2 = jugador2;
            this.tablero = new Tablero(this.jugador1, this.jugador2);
            this.gestorArchivo = gestorArchivo;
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

            Console.SetCursorPosition(0, 0);
            tablero.Dibujar();

            for (int fila = 8; fila <= 10; fila++)
            {
                Console.SetCursorPosition(0, fila);
                Console.Write(new string(' ', Console.WindowWidth));
            }

            Console.SetCursorPosition(0, 8);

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
                Console.ForegroundColor = ConsoleColor.Yellow;

                ganador = "Empate";

                Console.WriteLine("Empate!");

                Console.ResetColor();

                Console.Write("Presione cualquier tecla para volver al menú...");
                Console.ReadKey(true);
            }
            else if (estadoJuego == EstadoJuego.GanadorJugador1)
            {
                Console.ForegroundColor = jugador1.Color;

                ganador = jugador1.Nombre;

                Console.WriteLine($"Gana {jugador1.Nombre} ({jugador1.Simbolo})!");
                Console.ResetColor();
                Console.Write("Presione cualquier tecla para volver al menú...");
                Console.ReadKey(true);
            }
            else if (estadoJuego == EstadoJuego.GanadorJugador2)
            {
                Console.ForegroundColor = jugador2.Color;

                ganador = jugador2.Nombre;

                Console.WriteLine($"Gana {jugador2.Nombre} ({jugador2.Simbolo})!");
                Console.ResetColor();
                Console.Write("Presione cualquier tecla para volver al menú...");
                Console.ReadKey(true);
            }

            historialPartidas = new HistorialPartidas(ganador, turnos);
            gestorArchivo.GuardarPartida(historialPartidas);
        }
    }
}