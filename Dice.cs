using System;
using System.Collections.Generic;
using System.Runtime.Serialization.Formatters;
using System.Text;

namespace HeroesVsMonsters
{
    internal class Dice
    {



        private static Random _random = new Random();
        // Lance 4d6 et retourne la somme des 3 meilleurs
        public static int Rolld6()
        {

            int[] rolls = new int[4];

            // 1. Lancer 4 dés à 6 faces

            for (int i = 0; i < rolls.Length; i++)
            {
                rolls[i] = _random.Next(1, 7);

            }
            // 2. Array.Sort va trier ce que contient rolls du plus petit au plus grand

            Array.Sort(rolls);

            // 3. Sommer les 3 derniers

            int result = rolls[1] + rolls[2] + rolls[3];

            return result;
          
        }
    }
}
