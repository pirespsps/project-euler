namespace Exercicios
{
    class Exercicio7
    {
        public static int Exercicio(int find = 10_001)
        {
            //achar o 10001 primo (dá para otimizar fatorando)

            List<int> primeNumbers = [];
            primeNumbers.Add(1);
            primeNumbers.Add(3);
            primeNumbers.Add(5);
            primeNumbers.Add(7);
            

            while (primeNumbers.Count != find+1)
            {

                bool isFind = false;

                while (!isFind)
                {
                    int lastPrime = primeNumbers.Last();
                    

                    for (int i = lastPrime + 2; i != 0; i += 2)
                    {
                        bool isPrime = true;

                        if (i % 2 == 0)
                        {
                            continue;
                        }

                        for (int j = 3; j < i; j += 2)
                        {
                            if (i % j == 0)
                            {
                                isPrime = false;
                                break;
                            }

                        }

                        if (isPrime)
                        {
                            primeNumbers.Add(i);
                            isFind = true;
                            break;
                        }
                    }

                }

            }

            return primeNumbers[find];
        }
    }
}