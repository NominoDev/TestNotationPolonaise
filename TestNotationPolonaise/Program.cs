using System;
using System.Linq;

namespace TestNotationPolonaise
{
    class Program
    {
        /// <summary>
        /// saisie d'une réponse d'un caractère parmi 2
        /// </summary>
        /// <param name="message">message à afficher</param>
        /// <param name="carac1">premier caractère possible</param>
        /// <param name="carac2">second caractère possible</param>
        /// <returns>caractère saisi</returns>
        static char saisie(string message, char carac1, char carac2)
        {
            char reponse;
            do
            {
                Console.WriteLine();
                Console.Write(message + " (" + carac1 + "/" + carac2 + ") ");
                reponse = Console.ReadKey().KeyChar;
            } while (reponse != carac1 && reponse != carac2);
            return reponse;
        }

        static double ToDouble(string str)
        {
            double resultat = 0;
            try
            {
                resultat = double.Parse(str);
            }
            catch
            {
                resultat = double.NaN;
            }
            return resultat;
        }

        static bool OpérateurValide(string operateur)
        {
            string[] ops = new[] { "/", "+", "-", "*" };
            return ops.Contains(operateur);
        }

        static void RemoveKey(string[] vec, int k)
        {
            for (int j = k; j < vec.Length - 1; j++)
            {
                vec[j] = vec[j + 1];
            }
        }

        static void debug(string msg)
        {
            Console.WriteLine("Debug: " + msg);
        }

        static double Calculer(string operateur, double nb1, double nb2)
        {
            if (double.IsNaN(nb1) || double.IsNaN(nb2) || (!OpérateurValide(operateur))) // le calcul est faux dans ce cas on retourne nan
            {
                debug(nb1+", "+nb2 + ", " + operateur);
                return double.NaN;
            }

            if (operateur == "+")
            {
                return nb1 + nb2;
            }
            else if (operateur == "-")
            {
                return nb1 - nb2;
            }
            else if (operateur == "*")
            {
                return nb1 * nb2;
            }
            else // théoriquement si on se retrouve là alors l'opérateur est forcément "/" car on a check si il était correct au dessus
            {
                return nb1 / nb2;
            }
        }


        static double Polonaise(string formule)
        {
            string[] calcul = formule.Split(' '); // je découpe ma formule en tableau
            bool finished = false; // deviens true si j'ai fini d'itérer dans mon tableau

            double résultatFinale = double.NaN; // résultat final

            bool resteOperateurs() // fonction qui check si il reste des opérateurs dans le tableau
            {
                return calcul.Contains("+") || calcul.Contains("-") || calcul.Contains("*") || calcul.Contains("/");
            }

            do
            {
                int NbDeCalculEffectué = 0;
                for (int i = 0; i <calcul.Length-2; i++)
                {
                    if (!resteOperateurs()){
                        finished = true;
                        break;
                    }
                    
                    string operateur = calcul[i];
                    double nb1 = ToDouble(calcul[i + 1]);
                    double nb2 = ToDouble(calcul[i + 2]);

                    if (!OpérateurValide(operateur) || double.IsNaN(nb1+nb2))
                    {
                        continue;
                    }

                    double résultat = Calculer(operateur, nb1, nb2);

                    if (double.IsNaN(résultat))
                    {
                        return double.NaN;
                    }

                    calcul[i] = résultat.ToString();
                    RemoveKey(calcul, i + 2);
                    RemoveKey(calcul, i + 1);
                    NbDeCalculEffectué++;

                    if (i >= calcul.Length - 3)
                    {
                        finished = NbDeCalculEffectué == 0 ? true : false;
                        résultatFinale = résultat;
                    }
                }
            }
            while (!finished);
            return !double.IsNaN(résultatFinale)? résultatFinale : double.Parse(calcul[0]);
        }

        /// <summary>
        /// Saisie de formules en notation polonaise pour tester la fonction de calcul
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            char reponse;
            // boucle sur la saisie de formules
            do
            {
                Console.WriteLine();
                Console.WriteLine("entrez une formule polonaise en séparant chaque partie par un espace = ");
                string laFormule = Console.ReadLine();
                // affichage du résultat
                Console.WriteLine("Résultat =  " + Polonaise(laFormule));
                reponse = saisie("Voulez-vous continuer ?", 'O', 'N');
            } while (reponse == 'O');
        }
    }
}
