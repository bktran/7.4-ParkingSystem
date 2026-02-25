namespace _7._4_ParkingSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ParkingSystem lot = new ParkingSystem(1, 1, 0);
            lot.AddCar(1);
            lot.AddCar(2);
            lot.AddCar(3);
            lot.AddCar(1);

            Console.WriteLine("Parking Input: ");
            lot.DisplayParkingInput();
            Console.WriteLine();
            Console.WriteLine("Parking Output: ");
            lot.DisplayParkingOutput();

        }
    }
}
