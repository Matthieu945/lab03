
namespace Lab3Matthieu
{
    public class Car
    {
        // Properties
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public int Speed { get; set; }

        // Constructor
        public Car(string brand, string model, int year)
        {
            Brand = brand;
            Model = model;
            Year = year;
            Speed = 0;
        }

        // Method 1
        public void Accelerate()
        {
            Speed += 20;
            Console.WriteLine($"{Brand} {Model} is accelerating. Speed: {Speed} km/h");
        }

        // Method 2
        public void Brake()
        {
            Speed = 0;
            Console.WriteLine($"{Brand} {Model} has stopped.");
        }

        // Method 3
        public void DisplayInformation()
        {
            Console.WriteLine($"Brand: {Brand}");
            Console.WriteLine($"Model: {Model}");
            Console.WriteLine($"Year: {Year}");
            Console.WriteLine($"Speed: {Speed} km/h");
        }
    }
}
