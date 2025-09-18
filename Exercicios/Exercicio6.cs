namespace Exercicios
{
    class Exercicio6
    {
        public static int Exercicio(int limit = 100)
        {
            //diferença entre a soma do quadrado de todos os numeros até 100 e a soma de todos os numeros ate 100 ao quadrado
            int totalSum = 0;
            int squareSum = 0;

            for (int i = 1; i <= limit; i++)
            {
                totalSum += i;
                squareSum += i * i;
            }

            int squareTotal = totalSum*totalSum ;

            return squareTotal - squareSum;
        }
    }
}