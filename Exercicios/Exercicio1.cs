using System.Linq;

namespace Exercicios
{
    class Exercicio1
    {


        static public int Exercicio(int limit = 1000)
        {
            //soma de todos os números até 1000 que são divisiveis por 5 e por 3 
            int sum = 0;

            for (int i = limit; i >= 0; i--)
            {
                if (i % 5 == 0)
                {
                    sum += i;
                }
                else if (i % 3 == 0)
                {
                    sum += i;
                }
            }
            return sum;
        }

        public static int Exercicio4(int number = 3) {
            //retornar o maior palindromo que é produto de 2 números de 3 digitos
            //achar um palindromo -> verificar se 2 números multiplicados resultam nele
            //cortar o número em 2 (998 e depois espela 899)

            int max = 999;
            string inverse = "" + max + (""+max).Reverse();
            int palindrome = int.Parse(inverse);

            return palindrome;
        }

    }
}