using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;

namespace ArcadeLog
{
    public class Score : IComparable<Score>
    {
        // Variável de Instância Privada: points (int)
        private int points;

        // Propriedade Auto-Implementada Só de Leitura: Name (string)
        public string Name {get;}

        // Propriedade: Points (int), sempre entre 0 e 9999
        public int Points
        {
            get
            {
                if(points < 0)
                {
                    return 0;
                }
                if(points > 9999)
                {
                    return 9999;
                }
                else
                {
                    return points;
                }
            }
        }

        // Propriedade Só de Leitura: Medal (string)
        public string Medal
        {
            get
            {
                if(Points >= 7000)
                {
                    return "Gold";
                }
                else if(Points >= 4000 && Points < 7000)
                {
                    return "Silver";
                }
                else
                {
                    return "Bronze";
                }
            }
        }

        // Construtor: aceita nome e pontuação
        public Score(string nome, int pontuação)
        {
            points = pontuação;
            Name = nome;
        }

        public int CompareTo(Score other)
        {
            // CÓDIGO AQUI
            
            return 0; // substitua o return
        }

        public override string ToString()
        {
            // CÓDIGO AQUI
            return $"{Name} [{Medal}]: {points}"; // substitua o return
        }
    }
}