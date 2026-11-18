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
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Time time = new Time();
            time.Hours = 15;
            time.Minutes = 15;
            time.Seconds = 15;
            Console.WriteLine($"{time.Hours}:{time.Minutes}:{time.Seconds}");
        }
    }
}
