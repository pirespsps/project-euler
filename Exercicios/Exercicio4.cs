using System.Security.Cryptography.X509Certificates;

namespace Exercicios
{
    class Exercicio4
    {
        public static string Exercicio()
        {
            //retornar o maior palindromo que é produto de 2 números de 3 digitos

            int palindrome = 999_999;

            int[] result = [-1, -1];
            int index = 1;

            while (result[0] == -1)
            {

                if (index % 10 == 0)
                { 
                    palindrome -= 110;
                }
                else
                {
                    palindrome -= 1100;    
                }

                result = Exercicio4.FindFactors(palindrome);

                if (result[0] != -1)
                {
                    break;
                }

                index += 1;
            }

            return "Resultado: " + result[0] + " - " + result[1] + " Palindromo: " + result[0]*result[1];
        }

        public static int[] FindFactors(int palindrome)
        {
            int[] numbers = [-1, -1];

            for (int i = 999; i >= 100; i--)
            {
                if (palindrome % i == 0)
                {
                    int result = palindrome / i;

                    if (result < 1000 && result > 99)
                    {
                        numbers[0] = i;
                        numbers[1] = result;
                        break;
                    }

                }
            }

            return numbers;
        }

    }
}