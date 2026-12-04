using System;

namespace Lab3Matthieu
{
    class Program
    {
        static void Main(string[] args)
        {
            Car myCar = new Car("Peugeot", "306", 2001);

            myCar.DisplayInformation();
            myCar.Accelerate();
        }
    }
}
