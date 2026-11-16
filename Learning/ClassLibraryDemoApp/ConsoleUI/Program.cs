namespace ConsoleUI
{
    class Program
    {
        public static void Main(string[] args)
        {

            Generators generators = new Generators();
            PersonModel person = new PersonModel
            {
                Prefix = "Mr",
                FirstName = "Andrew",
                LastName = "Ha"
            };
            string message = generators.WelcomeMessage("Mr.", "Ha");
            Console.WriteLine(message);
            Console.WriteLine("kp");
        }
    }
}