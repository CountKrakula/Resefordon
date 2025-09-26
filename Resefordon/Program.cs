namespace Resefordon
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car("Volvo");
            car.Honk();

            Vehicle vehicle = new Vehicle("GoGo");

            Plane plane = new Plane("Boeing");
            plane.TakeOff();

            Console.WriteLine($"{plane.Speed}");
            Console.WriteLine($"{car.Speed}");

            Console.WriteLine($"{vehicle.Speed}");

            Vehicle v = new Car("Saab");
            v.Speed = 120;

            Console.WriteLine($"{v.Name} goes {v.Speed} km/h");
            Console.ReadKey();

            
        }
    }
}
