namespace AbstractClassDemo
{
    class Program
    {
        public static void Main(string[] args)
        {

            Car car = new Car();
            
            
            Console.ReadLine();
        }
    }





    public class Vehicle 
    {
        public string VIN { get; set; }
        public string Model { get; set; }
        public string Manufacturer { get; set; }
        public int YearManufactured { get; set; }
        
        
        
    }

    public class Car : Vehicle
    {
        public int NumberOfWheels { get; set; } = 4;
    }
}