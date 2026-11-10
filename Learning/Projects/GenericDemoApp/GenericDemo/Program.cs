using System.Globalization;
using System.Security.Cryptography;

namespace GenericDemo
{
    class Program
    {
        public static void Main(string[] args)
        {
            
            // List<string> stringList = new List<string>();
            // List<int> intList = new List<int>();
            //
            // string result = FizzBuzz("tests");
            // Console.WriteLine($"Tests: {result}");
            //
            // result = FizzBuzz(123);
            //
            // Console.WriteLine($"123 : {result}");
            //
            // result = FizzBuzz(true);
            //
            // Console.WriteLine($"true : {result}");
            //
            // result = FizzBuzz(new PersonModel { FirstName = "Andrew", LastName = "Ha" });
            //
            // Console.WriteLine($"PersonModel: {result}");

            GenericHelper<PersonModel> peopleHelper = new GenericHelper<PersonModel>();
            peopleHelper.CheckItemAndAdd(new PersonModel{FirstName = "Andrew", LastName = "Ha", HasError = true});

            foreach (var item in peopleHelper.RejectedItems)
            {
                Console.WriteLine($"{item.FirstName} {item.LastName} was rejected");
            }
            
            Console.ReadLine();
            
        }
        //
        // private static string FizzBuzz<T>(T item)
        // {
        //     // 3 fizz 5 buzz 3 and 5 fizzbuzz
        //     int itemLength = item.ToString().Length;
        //     string output = "";
        //     if (itemLength % 3 == 0)
        //     {
        //         output += "Fizz";
        //     }
        //
        //     if (itemLength % 5 == 0)
        //     {
        //         output += "Buzz";
        //     }
        //
        //     return output;
        // }

        public class PersonModel :IErrorCheck
        {
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public bool HasError { get; set; }
        }
//can limit both T and U if there is a second generic just add where U : class 
        public class GenericHelper<T> where T: IErrorCheck 
        {
            public List<T> Items { get; set; } = new List<T>();
            public List<T> RejectedItems { get; set; } = new List<T>();
            
            public void CheckItemAndAdd(T item)
            {
                if (item.HasError == false)
                {
                    Items.Add(item);
                }
                else RejectedItems.Add(item);
            }

        }

        public class CarModel : IErrorCheck
        {
            public string  Manufacturer { get; set; }
            public int YearManufactured { get; set; }
            public bool HasError { get; set; }
        }
        
        public interface IErrorCheck
        { 
            bool HasError { get; set; }
        }
    }
    
}