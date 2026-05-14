using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ArcadeLog
{
    public class Program
    {
        // Argumento:
        // args[0]: Caminho para o ficheiro (formato "nome pontuação" por linha)
        private static void Main(string[] args)
        {
            // Lê o Ficheiro e Cria os Scores
            List<Score> scores = new List<Score>();
            // CÓDIGO AQUI
            string s;
            int z;

            List<string> nome = new List<string>();
            List<string> numero = new List<string>();

            using (StreamReader sr = new StreamReader(args[0]))
            {
                while ((s = sr.ReadLine()) != null)
                {
                    foreach(Char cha in s)
                    {
                        if(cha == '1' || cha == '2' || cha == '3' || cha == '4' || cha == '5' || cha == '6' || cha == '7' || cha == '8' || cha == '9')
                        {
                            numero.Add(Convert.ToString(cha));
                        }
                        else
                        {
                            nome.Add(Convert.ToString(cha));
                        }
                    }

                    String teste;
                    teste = string.Join(", ", nome);
                    int teste2 = 0;

                    foreach(string numeroteste in numero)
                    {
                        teste2 = teste2 + Convert.ToInt32(numeroteste);
                    }


                    Score novo = new Score(teste, teste2);
                    scores.Add(novo);
                }
            }

            foreach(Score scor in scores)
            {
                Console.WriteLine(scor.Name);
                Console.WriteLine(scor.Points);
            }

            // Ordena os Scores
            // CÓDIGO AQUI

            // Agrupa por Medalha e Imprime (Gold → Silver → Bronze)
            // Escreve a lista no ficheiro ranking.txt
            // CÓDIGO AQUI

            Console.WriteLine("Ranking guardado em 'ranking.txt'.");

            // Ordena por Nome e Escreve em alpha.txt

            using (StreamWriter sw = new StreamWriter("ArcadeLog/ranking.txt"))
            {
                foreach (Score scorfinal in scores)
                {
                    sw.Write(scorfinal.Name);
                    sw.Write(scorfinal.Points);
                    sw.WriteLine();
                }
            }

            // Este programa mostra o seguinte no ecrã (exemplo: scores.txt com "Kronos 7400", "Luna 3800", "Rex 520", "Phantom 6100"):
            //
            // Kronos [Gold]: 7400
            // Phantom [Silver]: 6100
            // Luna [Bronze]: 3800
            // Rex [Bronze]: 520
            // Ranking guardado em 'ranking.txt'.
        }
    }
}
