namespace Antonova_Lab7_class7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student();
            Student student1 = new Student("Mika");
            Student student2 = new Student("Mika", 24);
            Student student3 = new Student("Mika", 24, "ISP-231");
            Console.WriteLine(student);
            student.name = "Polina";
            student.age = 18;
            student.group = "ISP-231";
            student.PrintInfo();
            student1.name = "Anastasia";
            student1.age = 18;
            student1.group = "ISP-231";
            student1.PrintInfo();
            Console.WriteLine($"{student.name} совершеннолетний - {student.IsAdult()}");
            Car car = new Car();
            car.model = "Bmw";
            car.Accelerate(80);
            Player player = new Player();
            Console.WriteLine(player.GetHealth());
            player.TakeDamage(40);
            Televisor tV = new Televisor();
            tV.SetVolume(78);
            tV.SetVolume(145);
            Personc.Print();
            Console.WriteLine();
            BankAccount account = new BankAccount();
            account.Deposit(50);
            account.Withdraw(23);
            Person bob = new(68);
            bob.CheckAge();
            Person tom = new(37);
            tom.CheckAge();
            Console.WriteLine(Person.retire);
            Person.retire = 67;
            Console.Write("Введите количество карт для выбора: ");
            string line = Console.ReadLine();
            if (int.TryParse(line, out int num))
            {
                foreach (string card in CardPicker.PickSomeCards(num))
                {
                    Console.WriteLine(card);
                }
            }
            else
            {
                Console.WriteLine("Введите корректное число.");


            }

        }
        class Personc
        {
            static public void Print()
            {
                Console.WriteLine("Hello");
            }
        }
    }
}
