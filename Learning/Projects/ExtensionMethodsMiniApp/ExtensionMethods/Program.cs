namespace ExtensionMethods
{
    class Program
    {
        public static void Main(string[] args)
        {
            PersonModel person = new PersonModel();
            person.FirstName = "What is your first name: ".RequestString();
            person.LastName = "What is your last name: ".RequestString();

            person.Age = "What is your age ".RequestInt(0,120);
            person.NumberOfChildren = "How many children do you have ".RequestInt();
            Console.ReadLine();
        }
    }
}