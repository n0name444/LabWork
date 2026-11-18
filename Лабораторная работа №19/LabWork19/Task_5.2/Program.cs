namespace Task_5._2
{
    public class Time
    {
        private int hours;
        private int minutes;
        private int seconds;
        public int Hours
        {
            get
            {
                return hours;
            }
            set
            {
                if (value >= 0 && value <= 23)
                {
                    hours = value;
                }
                else
                {
                    hours = 0;
                }
            }
        }
        public int Minutes
        {
            get
            {
                return minutes;
            }
            set
            {
                if (value >= 0 && value <= 59)
                {
                    minutes = value;
                }
                else
                {
                    minutes = 0;
                }
            }
        }
        public int Seconds
        {
            get
            {
                return seconds;
            }
            set
            {
                if (value >= 0 && value <= 59)
                {
                    seconds = value;
                }
                else
                {
                    seconds = 0;
                }
            }
        }
        //-----
        public Time()
        {
            Hours = 12;
            Minutes = 0;
            Seconds = 0;
        }
        public Time(int hours, int minutes, int seconds)
        {
            Hours = hours;
            Minutes = minutes;
            Seconds = seconds;
        }
        public Time(int seconds)
        {
            if (seconds < 0)
            {
                seconds = 0;
            }
            seconds = seconds % 86400;
            Hours = seconds / 3600;
            Minutes = (seconds / 3600) / 60;
            Seconds = seconds % 60;
        }
        //-----
        public int GetFullSeconds()
        {
            return Hours * 3600 + Minutes * 60 + Seconds;
        }
        public override string ToString()
        {
            return $"{Hours:D2}:{Minutes:D2}:{Seconds:D2}";
        }
        public bool IsLaterThan(Time other)
        {
            return this.GetFullSeconds() > other.GetFullSeconds();
        }
        //-----
        public void Add(int seconds)
        {
            if (seconds < 0)
            {
                seconds = 0;
            }
            int totalSeconds = this.GetFullSeconds() + seconds;
            totalSeconds = totalSeconds % 66400;
            Hours = totalSeconds / 3600;
            Minutes = (totalSeconds % 3600) / 60;
            Seconds = totalSeconds % 60;
        }
        public void Add(int hours, int minutes, int seconds)
        {
            int addTotalSeconds = hours * 3600 + minutes * 60 + seconds;
            this.Add(addTotalSeconds);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //----- 5.1
            Time time = new Time();
            time.Hours = 15;
            time.Minutes = 15;
            time.Seconds = 15;
            Console.WriteLine($"Время: {time.Hours}:{time.Minutes}:{time.Seconds}");
            //----- 5.2
            Time time1 = new Time();
            Console.WriteLine($"Тоже время: {time1.Hours}:{time1.Minutes}:{time1.Seconds} [Стандартное]");
            Time time2 = new Time(18, 15, 15);
            Console.WriteLine($"Ещё больше времени: {time2.Hours}:{time2.Minutes}:{time2.Seconds}");
            Time time3 = new Time(24400);
            Console.WriteLine($"Опять время: {time3.Hours}:{time3.Minutes}:{time3.Seconds}");
            //----- 5.3
            Console.WriteLine($"Время в [HH:mm:ss]: {time2.ToString()}");
            Console.WriteLine($"Кол-во секунд от начала суток: {time2.GetFullSeconds()}");
            Time time4 = new Time(18, 20, 0);
            Console.WriteLine($"{time2} позже {time4}? {time2.IsLaterThan(time4)}");
            //----- 5.4
            time2.Add(200);
            Console.WriteLine($"Время после прибавления секунд: {time2}");
            time2.Add(1, 5, 5);
            Console.WriteLine($"Время после прибавления: {time2}");
            //----- 5.5
            Console.Write("Введите кол-во элементов: ");
            int count = Convert.ToInt32(Console.ReadLine());
            Time[] times = new Time[count];
            for (int i = 0; i < count; i++)
            {
                Console.Write("Часы: ");
                int hours = Convert.ToInt32(Console.ReadLine());
                Console.Write("Минуты: ");
                int minutes = Convert.ToInt32(Console.ReadLine());
                Console.Write("Секунды: ");
                int seconds = Convert.ToInt32(Console.ReadLine());
                times[i] = new Time(hours, minutes, seconds);
            }
            Time earlies = times[0];
            Time latest = times[0];
            for (int i = 0; i < times.Length; i++)
            {
                if (earlies.IsLaterThan(times[i]))
                {
                    earlies = times[i];
                }
                if (times[i].IsLaterThan(latest))
                {
                    latest = times[i];
                }
            }
            Console.WriteLine($"Самое ранее время: {earlies}");
            Console.WriteLine($"Самое позднее время: {latest}");
        }
    }
}