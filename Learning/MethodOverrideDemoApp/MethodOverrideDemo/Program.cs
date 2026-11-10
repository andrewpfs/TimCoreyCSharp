namespace MethodOverrideDemo
{
    class Program
    {
        public static void Main(string[] args)
        {
            Person person = new Person
            {
                FirstName = "Andrew",
               // LastName = "Ha",
                Email = "andrewiscool@gmail.com"
            };
            Console.WriteLine(person);
            
            Console.ReadLine();
        }
    }

    public class Person
    {
        public string FirstName { get; set; } 
        public string Email { get; set; }

        public override string ToString()
        {
            return $"{FirstName} {Email}";
        }
    }
}