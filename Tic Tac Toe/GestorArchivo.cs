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

        public List<string> LeerPartidasArchivo()
        {
            List<string> lista = new List<string>();

            try
            {
                StreamReader sR = new StreamReader("historial.txt");

                using (sR)
                {
                    string linea;

                    while ((linea = sR.ReadLine()) != null)
                    {
                        lista.Add(linea);
                    }
                }
            }
            catch (FileNotFoundException)
            {

            }

            return lista;
        }

        public void MostrarHistorial()
        {
            List<string> historial = LeerPartidasArchivo();
            int numeroPartida = 1;

            Console.Clear();

            if (historial.Count == 0)
            {
                Console.WriteLine("No hay partidas guardadas");
            }
            else
            {
                for (int i = 0; i + 3 < historial.Count; i += 4)
                {
                    Console.WriteLine($"Partida {numeroPartida}");
                    Console.WriteLine(historial[i]);
                    Console.WriteLine(historial[i + 1]);
                    Console.WriteLine(historial[i + 2]);
                    Console.WriteLine(historial[i + 3]);

                    numeroPartida++;
                }
            }

            Console.Write("Presione cualquier tecla para volver...");
            Console.ReadKey(true);
        }
    }
}
