namespace Exercicios
{
    class Exercicio2{
        static public int Exercicio(int limit = 4000000)
        {
            //retornar a soma de todos os números pares da sequência fibonacci até 4 milhões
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
    }
}