using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tic_Tac_Toe
{
    public class GestorArchivo
    {
        public void GuardarPartida(HistorialPartidas historialPartidas)
        {
            StreamWriter sW = new StreamWriter("historial.txt", true);

            using(sW)
            {
                sW.WriteLine(historialPartidas.ToString());
            }
        }
    }
}
