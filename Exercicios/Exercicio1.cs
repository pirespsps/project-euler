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

    }
}