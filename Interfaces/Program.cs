using System;

namespace OOPDemo
{
    // Define the interface
    interface IMovable
    {
        void Move();
    }

    // Class Car implementing IMovable
    class Car : IMovable
    {
        public void Move()
        {
            Console.WriteLine("Car is moving");
        }
    }

    // Class Bicycle implementing IMovable
    class Bicycle : IMovable
    {
        public void Move()
        {
            Console.WriteLine("Bicycle is moving");
        }
    }

    // Main Program
    class Program
    {
        static void Main(string[] args)
        {
            // Create Car object
            IMovable car = new Car();
            car.Move();  // Output: Car is moving

            // Create Bicycle object
            IMovable bicycle = new Bicycle();
            bicycle.Move();  // Output: Bicycle is moving

            Console.ReadLine(); // Keep console open
        }
    }
}

