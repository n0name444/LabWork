namespace ConsoleApp1
{
    internal class Program
    {
        static double Metod(double x, double z, double a, double b)
        {
            if ((x + 3) < 0)
            {
                throw new ArgumentException("Под корнем меньше нуля", nameof(x));
            }
            if (z == 0)
            {
                throw new DivideByZeroException("Деление на ноль");
            }
            if (a <= 0 || a == 1)
            {
                throw new ArgumentException("Не правильное основание логарифма", nameof(a));
            }
            if (b <= 0)
            {
                throw new ArgumentException("Число b должно быть больше нуля", nameof(b));
            }
            double y = Math.Sqrt(x + 3) / z + Math.Log(b, a);
            return y;

        }
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Введите x: ");
                double x = double.Parse(Console.ReadLine());
                Console.Write("Введите z: ");
                double z = double.Parse(Console.ReadLine());
                Console.Write("Введите a: ");
                double a = double.Parse(Console.ReadLine());
                Console.Write("Введите b: ");
                double b = double.Parse(Console.ReadLine());
                double y = Metod(x, z, a, b);
                Console.WriteLine($"Результат: {y}");

            }

            catch (FormatException)
            {
                Console.WriteLine("Текст не соответствует формату");
            }

            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

        }
    }
}
