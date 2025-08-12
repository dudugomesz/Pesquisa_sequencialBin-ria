using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pesquisa_sequencialBinária
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numeroProcurado = 77;
            bool achou = false;
            int[] vetorOrdenado = new int[250];
            for (int i = 0; i < 250; i++)
            {
                vetorOrdenado[i] = i + 1;

                if (vetorOrdenado[i] == numeroProcurado)
                {
                    Console.WriteLine("Número encontrado na posição: " + i);
                    achou = true;
                    break;
                }
            }
              if (!achou)
              {
                    Console.WriteLine("Número não encontrado.");
              }
            
        }
    }
}
