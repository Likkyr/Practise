using System;

public class Class1
{
    public class Class1
    {
        // Метод решения уравнения методом половинного деления
        public static double Solve(Func<double, double> func, double a, double b, double tolerance = 1e-6, int maxIterations = 100)
        {
            // Проверка, чтобы функция имела разные знаки на концах интервала
            if (func(a) * func(b) >= 0)
            {
                throw new ArgumentException("Функция должна менять знак на концах интервала [a, b].");
            }

            double c = a;
            int iteration = 0;

            while ((b - a) / 2 > tolerance && iteration < maxIterations)
            {
                // Вычисляем середину интервала
                c = (a + b) / 2;

                // Проверяем, не является ли середина корнем
                if (func(c) == 0)
                {
                    break;
                }

                // Сужаем интервал
                if (func(c) * func(a) < 0)
                {
                    b = c;
                }
                else
                {
                    a = c;
                }

                iteration++;
            }

            return c;
        }
    }


}
}
