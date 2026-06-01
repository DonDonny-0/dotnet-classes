using System;

namespace CarClass.src
{
    public static class CarTest
    {
        public static void Run()
        {
            var car = new Car("Toyota", "Corolla", "ABC123", 2018, 14500);
            Console.WriteLine(car.GetCurrentValue());
            Console.WriteLine(car.GetYear());
            Console.WriteLine();
            Console.WriteLine(car);
        }
    }
}
