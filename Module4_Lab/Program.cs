using System;
namespace FactoryMethodTransport
{
    public interface ITransport
    {
        string Model { get; }
        int Speed { get; }
        void Move();
        void FuelUp();
    }
    public class Car : ITransport
    {
        public string Model { get; }
        public int Speed { get; }
        public Car(string model, int speed) { Model = model; Speed = speed; }
        public void Move() => Console.WriteLine($"Автомобиль {Model} едет со скоростью {Speed} км/ч.");
        public void FuelUp() => Console.WriteLine($"Автомобиль {Model} заправлен бензином.");
    }
    public class Motorcycle : ITransport
    {
        public string Model { get; }
        public int Speed { get; }
        public Motorcycle(string model, int speed) { Model = model; Speed = speed; }
        public void Move() => Console.WriteLine($"Мотоцикл {Model} мчится со скоростью {Speed} км/ч.");
        public void FuelUp() => Console.WriteLine($"Мотоцикл {Model} заправлен бензином.");
    }
    public class Plane : ITransport
    {
        public string Model { get; }
        public int Speed { get; }
        public Plane(string model, int speed) { Model = model; Speed = speed; }
        public void Move() => Console.WriteLine($"Самолет {Model} летит со скоростью {Speed} км/ч.");
        public void FuelUp() => Console.WriteLine($"Самолет {Model} заправлен авиационным керосином.");
    }
    public class Bicycle : ITransport
    {
        public string Model { get; }
        public int Speed { get; }
        public Bicycle(string model, int speed) { Model = model; Speed = speed; }
        public void Move() => Console.WriteLine($"Велосипед {Model} движется со скоростью {Speed} км/ч.");
        public void FuelUp() => Console.WriteLine($"Велосипед {Model} не требует топлива, только педали!");
    }
    public abstract class TransportFactory
    {
        public abstract ITransport CreateTransport(string model, int speed);
    }
    public class CarFactory : TransportFactory
    {
        public override ITransport CreateTransport(string model, int speed) => new Car(model, speed);
    }
    public class MotorcycleFactory : TransportFactory
    {
        public override ITransport CreateTransport(string model, int speed) => new Motorcycle(model, speed);
    }
    public class PlaneFactory : TransportFactory
    {
        public override ITransport CreateTransport(string model, int speed) => new Plane(model, speed);
    }
    public class BicycleFactory : TransportFactory
    {
        public override ITransport CreateTransport(string model, int speed) => new Bicycle(model, speed);
    }
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Выберите тип транспорта: car, moto, plane, bike");
            string choice = Console.ReadLine()?.ToLower();

            Console.Write("Введите модель транспорта: ");
            string model = Console.ReadLine();

            Console.Write("Введите скорость (км/ч): ");
            int speed = int.Parse(Console.ReadLine());

            TransportFactory factory = choice switch
            {
                "car" => new CarFactory(),
                "moto" => new MotorcycleFactory(),
                "plane" => new PlaneFactory(),
                "bike" => new BicycleFactory(),
                _ => null
            };
            if (factory == null)
            {
                Console.WriteLine("Неизвестный тип транспорта.");
                return;
            }
            ITransport transport = factory.CreateTransport(model, speed);

            transport.Move();
            transport.FuelUp();
        }
    }
}