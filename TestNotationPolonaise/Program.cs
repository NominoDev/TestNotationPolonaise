using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Text;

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


        static double Polonaise(string formule)
        {
            //fonctions utiles
            double ToDouble(string str)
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

            double ToPositiveInt(string str)
            {
                double resultat = 0;
                try
                {
                    resultat = int.Parse(str);
                    if (resultat < 0)
                    {
                        throw new Exception();
                    }
                }
                catch
                {
                    resultat = double.NaN;
                }
                return resultat;
            }

            bool OpérateurValide(string operateur)
            {
                return (new[] { "/", "+", "-", "*" }).Contains(operateur);
            }

            void RemoveKey(string[] vec, int k)
            {
                for (int j = k; j < vec.Length - 1; j++)
                {
                    vec[j] = vec[j + 1];
                }
                vec[vec.Length - 1] = null;
            }

            double Calculer(string operateur, double nb1, double nb2)
            {
                if (double.IsNaN(nb1) || double.IsNaN(nb2) || (!OpérateurValide(operateur))) // le calcul est faux dans ce cas on retourne nan
                {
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
                    return nb2!=0? nb1/nb2 : double.NaN;
                }
            }

            string[] calcul = formule.Split(' '); // je découpe ma formule en tableau

            // met tout les éléments qui sont pas des opérateurs et pas des nombres entier positif à NaN
            for (int i = 0; i<calcul.Length; i++)
            {
                string élément = calcul[i];
                if (!OpérateurValide(élément) && double.IsNaN(ToPositiveInt(élément)))
                {
                    return double.NaN;
                }
            }

            if (calcul.Length == 1) {
                return ToDouble(calcul[0]);
            }
            else if (calcul.Length == 2)
            {
                return double.NaN;
            }

            bool resteOperateurs() // fonction qui check si il reste des opérateurs dans le tableau
            {
                return calcul.Contains("+") || calcul.Contains("-") || calcul.Contains("*") || calcul.Contains("/");
            }

            bool peutItérer(int i)
            {
                return i < (calcul.Length - 2) && calcul[i+1] != null && calcul[i + 2]!= null ? true : false;
            }

            int realLength()
            {
                int reste = 0;
                foreach (var élement in calcul)
                {
                    if (élement == null) {continue;}
                    reste += 1;
                }
                return reste;
            }

            while (true)
            {
                int NbDeCalculEffectué = 0;
                for (int i = 0; peutItérer(i); i++)
                {

                    // on prend 3 cases pour un éventuel calcul
                    string operateur = calcul[i];
                    double nb1 = ToDouble(calcul[i + 1]);
                    double nb2 = ToDouble(calcul[i + 2]);

                    // plus rien à calculer
                    if (!resteOperateurs())
                    {
                        break;
                    }

                    // si un des trois n'est pas valid alors on continue l'itération
                    if (!OpérateurValide(operateur) || double.IsNaN(nb1) || double.IsNaN(nb2))
                    {
                        continue;
                    }

                    double résultat = Calculer(operateur, nb1, nb2);

                    // si le résultat est NaN alors la formule n'est pas bonne et on return directement
                    if (double.IsNaN(résultat))
                    {
                        return double.NaN;
                    }

                    // dans le tableau l'opérateur deviens le résultat et on supprime les deux nombres à coté
                    calcul[i] = résultat.ToString();
                    RemoveKey(calcul, i + 2);
                    RemoveKey(calcul, i + 1);
                    NbDeCalculEffectué++;
                }

                //aucun calcul éffectué et plus d'opérateurs alors je peux break
                if (NbDeCalculEffectué == 0 || !resteOperateurs())
                {
                    break;
                }
            }
            return realLength() == 1? ToDouble(calcul[0]) : double.NaN;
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