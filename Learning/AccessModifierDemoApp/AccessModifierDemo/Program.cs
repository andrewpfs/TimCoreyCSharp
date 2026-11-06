using DemoLibrary;

namespace AccessModifierDemo
{
    class Program
    {
        public static void Main(string[] args)
        {
            Person person = new Person();


            DataAccess data = new DataAccess();
            // data.getConnectionString(); doesnt work due tot he fact its internal
            person.SavePerson();
            Console.ReadLine();
        }
    }
}