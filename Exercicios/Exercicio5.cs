using System.Numerics;

namespace Exercicios
{
    class Exercicio5
    {
        public static long Exercicio(int limit = 20)
        {
            //menor número divisivel pelos números de 1-20
            List<int> numbers = new List<int>();
            List<int> factors = new List<int>();
            List<int> primes = Exercicio5.GetPrimeNumbers(limit);

            for (int i = limit; i != 0; i--) //populando array de 1-20
            {
                numbers.Add(i);
            }

            foreach (int prime in primes) //para cada primo checa se é divisivel 2 vezes, na primeira divide,
                                                //na segunda checa se o numero pos divisao é divisivel, se sim, repete
            {
                bool willRepeat;
                bool isFactor = false;

                do
                {
                    willRepeat = false;

                    for (int i = 0; i < numbers.Count; i++)
                    {
                        if (numbers[i] % prime == 0)
                        {
                            isFactor = true;
                            numbers[i] /= prime;
                        }

                        if (numbers[i] % prime == 0)
                        {
                            willRepeat = true;
                        }
                    }

                    if (isFactor)
                    {
                        factors.Add(prime);
                        isFactor = false;
                    }

                } while (willRepeat);
            }


            long result = 1;

            foreach (int factor in factors)
            {
                result *= factor;
            }

            return result;
        }

        public static List<int> GetPrimeNumbers(int limit = 20)
        {
            List<int> primeNumbers = [];

            for (int i = limit; i > 1; i--)
            {
                bool isPrime = true;

                for (int j = 2; j < limit; j++)
                {
                    if (i % j == 0 && i != j)
                    {
                        isPrime = false;
                        break;
                    }

                }

                if (isPrime)
                {
                    primeNumbers.Add(i);
                }

            }

            return primeNumbers;
        }
    
    }
    
}