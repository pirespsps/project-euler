namespace Exercicios
{
    class Exercicio3
    {
        public static long Exercicio(long number = 600851475143)
        {
            //retornar o maior número primo divisor do número informado (600851475143)

            long factor = 2;

            while (number != 1)
            {
                for (long i = factor; i <= number; i++)
                {
                    if (number % i == 0)
                    {
                        factor = i;
                        break;
                    }
                }
                number /= factor;
            }

            return factor;
        }
    }
}