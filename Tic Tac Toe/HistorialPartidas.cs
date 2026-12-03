using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tic_Tac_Toe
{
    public struct HistorialPartidas
    {
        public string Ganador { get; private set; }
        public int Turnos { get; private set; }
        public DateTime FechaHora { get; private set; }

        public HistorialPartidas(string ganador, int turnos)
        {
            Ganador = ganador;
            Turnos = turnos;
            FechaHora = DateTime.Now;
        }

        public override string ToString()
        {
            return $"Ganador: {Ganador}\nTurnos: {Turnos}\nFecha y hora: {FechaHora}\n{new string('-', 35)}";
        }
    }
}
