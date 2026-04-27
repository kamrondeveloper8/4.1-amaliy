using System;
namespace Amaliy41
{
    class Dastur
    {
        static void Main()
        {
            //1-vazifa
            int i = 1;
            int sum = 0;

            while (i <= 1000)
            {
                if (i % 2 != 0)
                {
                    sum += i;
                }
                i++;
            }
            Console.WriteLine($"1 dan 1000gacha bo'lgan tog' sonlar yig'indisi {sum}");
            Console.WriteLine("--------------------");

            //2-vazifa
            int[] sonlar = {1,2,3,4,5,6,7,8,9,10};

            int min = sonlar[0];
            int max = sonlar[0];

             for (int i2 = 0; i2 < sonlar.Length; i2++)
            {
                if (sonlar[i2] < min)
                {
                    min = sonlar[i2];
                }
                if (sonlar[i2] > max)
                {
                    max = sonlar[i2];
                }
            }
            int kopaytma = min * max;
            Console.WriteLine($"Array ichidagi eng katta va eng kichik qiymatlarni ko'paytmasi: {kopaytma}");
            Console.WriteLine("--------------------");

            //3-vazifa
            Console.Write("Butun son kiriting: ");
            int x = int.Parse(Console.ReadLine());

            if (x < 0)
            {
                Console.WriteLine("Manfiy son uchun factorial yo'q!");
            }
            else
            {
                int factorial = 1;

                for (int i3 = 1; i3 <= x; i3++)
                {
                    factorial *= i3;
                }

                Console.WriteLine($"{x}-ning factoriali: {factorial}");
            }
            Console.WriteLine("--------------------");
        }
    }
}