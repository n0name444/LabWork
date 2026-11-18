using System.Data;

namespace ConsoleApp1
{


    class Person
    {
        private string name;
        protected DateTime birthDate;
        public Person()
        {
            name = "Имя";
            birthDate = DateTime.Now;
        }
        public Person(string name, DateTime birthDate)
        {
            this.name = name;
            this.birthDate = birthDate;
        }
        public virtual void Print()
        {
            Console.WriteLine($"Имя:{name}");
            Console.WriteLine($"Дата рождения {birthDate}");

        }
        public int GetAge()
        {
            int age = DateTime.Now.Year - birthDate.Year;
            if (DateTime.Now.Date < birthDate.AddYears(age).Date)
            {
                age--;
            }
            return age;
        }

    }
    class Worker : Person
    {
        protected int seniority;
        protected int salary;
        public Worker() : base()
        {
            seniority = 0;
            salary = 0;
        }
        public Worker(string name, DateTime birthDate, int seniority, int salary) : base(name, birthDate)
        {
            this.salary = salary;
            this.seniority = seniority;
        }
        public override void Print()
        {
            base.Print();
            Console.WriteLine($"Стаж: {seniority}");
            Console.WriteLine($"Зп: {salary}");
        }
        public int GetStartWorkAge()
        {
            return GetAge() - seniority;
        }
    }

    internal class Program
    {

        static void Main(string[] args)
        {
            Person person1 = new Person();
            Person person2 = new Person("Иван", new DateTime(2008, 8, 8));
            person1.Print();
            person2.Print();
            Worker worker1 = new Worker();
            Worker worker2 = new Worker("Иван", new DateTime(2008, 8, 8), 10, 1200000);
            worker1.Print();
            worker2.Print();
            Console.WriteLine($"Возраст работы: {worker2.GetStartWorkAge()}");

        }
    }
}
