using System.Text;

namespace HW18
{
    class Car
    {
        public string Name { get; set; }
        public string Body { get; set; } = "";
        public int Engine { get; set; }
        public int Wheels { get; set; }
        public string Gearbox { get; set; } = "";

        public Car(string name)
        {
            Name = name;
        }

        public override string ToString()
        {
            return Name + ": корпус - " + Body + ", двигун - " + Engine + " к.с., колеса - R" + Wheels + ", КПП - " + Gearbox;
        }
    }

    abstract class CarBuilder
    {
        public Car Car { get; protected set; }

        protected CarBuilder(string name)
        {
            Car = new Car(name);
        }

        public abstract void BuildBody();
        public abstract void BuildEngine();
        public abstract void BuildWheels();
        public abstract void BuildGearbox();
    }

    class DaewooLanosBuilder : CarBuilder
    {
        public DaewooLanosBuilder() : base("Daewoo Lanos")
        {
        }

        public override void BuildBody()
        {
            Car.Body = "Седан";
        }

        public override void BuildEngine()
        {
            Car.Engine = 98;
        }

        public override void BuildWheels()
        {
            Car.Wheels = 13;
        }

        public override void BuildGearbox()
        {
            Car.Gearbox = "5 Manual";
        }
    }

    class FordProbeBuilder : CarBuilder
    {
        public FordProbeBuilder() : base("Ford Probe")
        {
        }

        public override void BuildBody()
        {
            Car.Body = "Купе";
        }

        public override void BuildEngine()
        {
            Car.Engine = 160;
        }

        public override void BuildWheels()
        {
            Car.Wheels = 14;
        }

        public override void BuildGearbox()
        {
            Car.Gearbox = "4 Auto";
        }
    }

    class BmwX1Builder : CarBuilder
    {
        public BmwX1Builder() : base("BMW X1")
        {
        }

        public override void BuildBody()
        {
            Car.Body = "Універсал";
        }

        public override void BuildEngine()
        {
            Car.Engine = 120;
        }

        public override void BuildWheels()
        {
            Car.Wheels = 16;
        }

        public override void BuildGearbox()
        {
            Car.Gearbox = "4 Manual";
        }
    }

    class HyundaiGetzBuilder : CarBuilder
    {
        public HyundaiGetzBuilder() : base("Hyundai Getz")
        {
        }

        public override void BuildBody()
        {
            Car.Body = "Хетчбек";
        }

        public override void BuildEngine()
        {
            Car.Engine = 66;
        }

        public override void BuildWheels()
        {
            Car.Wheels = 13;
        }

        public override void BuildGearbox()
        {
            Car.Gearbox = "4 Auto";
        }
    }

    class Shop
    {
        public void Construct(CarBuilder builder)
        {
            builder.BuildBody();
            builder.BuildEngine();
            builder.BuildWheels();
            builder.BuildGearbox();
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Shop shop = new Shop();
            CarBuilder[] builders =
            {
                new DaewooLanosBuilder(),
                new FordProbeBuilder(),
                new BmwX1Builder(),
                new HyundaiGetzBuilder()
            };

            Console.WriteLine("=== Збирання автомобілів ===");
            foreach (CarBuilder builder in builders)
            {
                shop.Construct(builder);
                Console.WriteLine(builder.Car);
            }
        }
    }
}
