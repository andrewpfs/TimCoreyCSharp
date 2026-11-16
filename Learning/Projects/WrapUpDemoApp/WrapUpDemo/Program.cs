using System.Net;
using System.Security.Cryptography.X509Certificates;

namespace WrapUpDemo
{
    class Program
    {
        public static void Main(string[] args)
        {
            string filePath = @"/Users/andrew/Documents/projects/CSharp/Learning/Projects/WrapUpDemoApp/";
            List<PersonModel> people = new List<PersonModel>
            {
                new PersonModel { FirstName = "Andrew", LastName = "Ha", Email = "andrew@aol.com" },
                new PersonModel { FirstName = "Sue", LastName = "Storm", Email = "suestorm@gmail.com" },
                new PersonModel { FirstName = "John", LastName = "Smith", Email = "Johnsmiths@gmail.com" }
            };

            List<CarModel> cars = new List<CarModel>
            {
                new CarModel { Manufactuer = "Toyota", Model = "Corolla" },
                new CarModel { Manufactuer = "Toyota", Model = "Highlander" },
                new CarModel { Manufactuer = "Ford", Model = "Mustang" }
            };
            
            people.SaveToCSV(filePath+"people.txt");
            cars.SaveToCSV(filePath+"cars.txt");
            Console.ReadLine();
        }
    }
    
    public static class DataAccess
    {
        public static void SaveToCSV<T>(this List<T> items, string filePath) where T : new()
        {

            List<string> rows = new List<string>();
            T entry = new T();
            var cols = entry.GetType().GetProperties();

            string row = "";
            foreach (var property in cols)
            {
                row += $",{property.Name}";
            }

            row = row.Substring(1);
            Console.WriteLine(row);
            rows.Add(row);
            foreach(var item in items)
            {
                row = "";

                foreach (var property in cols)
                {
                    string val = property.GetValue(item, null ).ToString();
                    row += $",{val}";
                    Console.WriteLine($"Thisi sthe row output:{ row}");
                }

                row = row.Substring(1);
                rows.Add(row);
            }
            File.WriteAllLines(filePath,rows);
        }
    }
}