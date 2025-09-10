namespace Exercicios
{
    class Exercicio
    {


        static public int Exercicio1(int limit = 1000)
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

        static public int Exercicio2(int limit = 4000000)
        {
            //retornar a soma de todos os números da sequência fibonacci até 4 milhões
            int lastNumber = 0;
            int currentNumber = 1;
            int sum = 0;

            while (currentNumber <= limit)
            {
                currentNumber += lastNumber;
                lastNumber = currentNumber - lastNumber;

                Console.WriteLine("Fibonacci:" + currentNumber);

                if (currentNumber % 2 == 0)
                {
                    sum += currentNumber;

                }

            }

            return sum;
        }

        public static long Exercicio3(long number = 600851475143)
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