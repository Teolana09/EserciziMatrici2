namespace EserciziMatrici2
{
    internal class Program
    {
        static bool BordiUguali(int[,] m)
        {
            bool risposta = false;
            int num1 = m[0, 0];
            int num2 = m[0, m.GetLength(1) - 1];
            int num3 = m[m.GetLength(0) - 1, 0];
            int num4 = m[m.GetLength(0) - 1, m.GetLength(1) - 1];
            if (num1 == num2 && num2 == num3 && num3 == num4)
            {
                risposta = true;
            }
            else
            {
                risposta = false;
            }
            return risposta;
        }
        static bool SommaDiagonali(int[,] m2)
        {
            int somma2 = 0;
            bool risposta;
            int somma = 0;
            int j = m2.GetLength(0) - 1;
            for (int i = 0; i < m2.GetLength(0); i++)
            {
                somma += m2[i, i];
                somma2 += m2[i, j];
                j--;

            }
            if (somma == somma2)
            {
                risposta = true;
            }
            else
            {
                risposta = false;
            }
            return risposta;
        }
        static string NumCompresi(int[,] m, int num1, int num2)
        {

            bool numCompresi = false;

            string risultato = " ";
            for (int i = 0; i < m.GetLength(0); i++)
            {
                for (int j = 0; j < m.GetLength(1); j++)
                {
                    if (m[i, j] >= num1 || m[i, j] <= num2)
                    {
                        numCompresi = true;
                    }
                    else
                    {
                        numCompresi = false;
                    }
                }

            }
            if (numCompresi == true)
            {

                risultato = "i numeri dentro la matrice sono compresi tra n,m";

            }
            else
            {
                risultato = "i numeri dentro la matrice non sono compresi tra n,m";
            }

            return risultato;
        }




        static void Main(string[] args)
        {
            string risultato1 = "";
            int risultato2;
            int[,] m = { { 1, 2 }, { 3, 4 }, { 5, 6 }, { 7, 8 }, { 9, 10 } };
            int[,] m2 = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };

            //esercizio 1
            Console.WriteLine("Progetto Matrici2 11/03/2026");
            int num1 = 0;
            int num2 = 0;
            string risultato = "";
            risultato1 = (NumCompresi(m, num1, num2));

            Console.WriteLine(risultato1);

            // esercizio 2
            Console.WriteLine("Progetto Matrici2 num 2 11/03/2026");
            int somma = 0;
            int somma2 = 0;
            bool risposta = false;
            risposta = SommaDiagonali(m2);
            if (risposta == true)
            {
                Console.WriteLine("la somma delle diagonali è uguale");
            }
            else
            {
                Console.WriteLine("la somma delle diagonali non è uguale");
            }


            //esercizio 3
            Console.WriteLine("Progetto Matrici2 num 3 11/03/2026");
            int[,] m3 = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
            bool risposta2 = false;
            risposta2 = BordiUguali(m3);
            if (risposta2 == true)
            {
                Console.WriteLine("i bordi della matrice sono uguali");
            }
            else
            {
                Console.WriteLine("i bordi della matrice non sono uguali");

            }
        }
    }
}
