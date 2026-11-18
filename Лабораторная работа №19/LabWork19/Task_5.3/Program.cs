namespace Task_5._1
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
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Time time1 = new Time();
            Console.WriteLine($"{time1.Hours}:{time1.Minutes}:{time1.Seconds}");
            Time time2 = new Time(18, 15, 15);
            Console.WriteLine($"{time2.Hours}:{time2.Minutes}:{time2.Seconds}");
            Time time3 = new Time(24400);
            Console.WriteLine($"{time3.Hours}:{time3.Minutes}:{time3.Seconds}");
        }
    }
}
