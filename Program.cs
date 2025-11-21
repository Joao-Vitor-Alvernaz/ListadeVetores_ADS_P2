using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListadeVetores
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int[]> ListadeJogos = new List<int[]>(); //Lista de vetores, cada vetor um jogo

            Console.Write("Quantos jogos deseja realizar?  :");
            int quantjogos = Convert.ToInt32(Console.ReadLine());
            Console.Write("Quantos números cada aposta?  :");
            int quantnumeros = Convert.ToInt32(Console.ReadLine());
            Console.Write("Gerando apostas..... ");

            GerarJogos(ListadeJogos,quantjogos, quantnumeros);
            Console.WriteLine("\nJogos Gerados com sucesso!");

            ImprimirJogos(ListadeJogos);

            Console.ReadKey();
        }

        public static void GerarJogos(List<int[]> Jogos,int quantjogos, int quantnumeros)
        {
            Random random = new Random();
            

            Console.Write("Os números serão de 1 até quanto?  :");
            int faixamaior = Convert.ToInt32(Console.ReadLine());

            for(int i = 0; i < quantjogos; i++)
            {
                int[] jogo = new int[quantnumeros];
                int indice = 0;
                while(indice < quantnumeros)
                {
                    int numeros = random.Next(1,faixamaior+1);
                    if (!jogo.Contains(numeros))
                    {
                        jogo[indice] = numeros;
                        indice++;
                    }
                }
                Array.Sort( jogo );
                Jogos.Add( jogo );
            }
        }

        public static void ImprimirJogos(List<int[]> jogos)
        {
            if(jogos.Count != 0)
            {
                for (int i = 0; i < jogos.Count; i++) //Controla cada jogo da lista
                {
                    Console.Write($"Jogo {i + 1}: ");
                    foreach (int item in jogos[i])
                    {
                        Console.Write($"{item} ");
                    }
                    Console.Write("\n");
                }
            }
            else
            {
                Console.WriteLine("Não temos jogos nesta aposta!");
            }
        }
    }
}
