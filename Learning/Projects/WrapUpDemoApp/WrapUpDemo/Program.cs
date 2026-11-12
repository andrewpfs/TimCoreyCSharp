using System.Runtime.CompilerServices;

namespace WrapUpDemo
{
    class Program
    {
        public static void Main(string[] args)
        {

            List<PersonModel> people = new List<PersonModel>
            {
                new PersonModel{FirstName = "Andrew" ,LastName = "HaDarnIt", Email = "andrew@kappa.com"},
                new PersonModel{FirstName = "Sue" ,LastName = "Storm", Email = "sue@stormy.com"},
                new PersonModel{FirstName = "John" ,LastName = "Smith", Email = "John34728@aol.com"}
            };

            List<CarModel> cars = new List<CarModel>
            {
                new CarModel{Manufacturer = "Toyota", Model = "darnCorolla"},
                new CarModel{Manufacturer = "Toyota", Model = "Highlander"},
                new CarModel{Manufacturer = "Ford", Model = "heckMustang"}
            };
            DataAccess<PersonModel> peopleData = new DataAccess<PersonModel>();
            peopleData.BadEntryFound += PeopleDataOnBadEntryFound;
            peopleData.SaveToCSV(people, @"/Users/andrew/Documents/projects/CSharp/Learning/Projects/WrapUpDemoApp/people.csv");
            
            DataAccess<CarModel> carData = new DataAccess<CarModel>();
            carData.BadEntryFound += CarDataOnBadEntryFound;
            carData.SaveToCSV(cars, @"/Users/andrew/Documents/projects/CSharp/Learning/Projects/WrapUpDemoApp/cars.csv");

            Console.ReadLine();
        }

        private static void CarDataOnBadEntryFound(object? sender, CarModel e)
        {
            Console.WriteLine($"Bad Entry found for {e.Manufacturer} {e.Model}");
        }

        private static void PeopleDataOnBadEntryFound(object? sender, PersonModel e)
        {
            Console.WriteLine($"Bad Entry found for {e.FirstName} {e.LastName}");
        }
    }
    //generics extension method...
    public class DataAccess<T> where T : new()
    {

        public event EventHandler<T> BadEntryFound;
        
        public void SaveToCSV(List<T> items, string filePath)
        {
            List<string> rows = new List<string>();
            T entry = new T();
            var cols = entry.GetType().GetProperties();
            
            string row = "";
            foreach (var col in cols)
            {
                row += $",{col.Name},";
            }
            row = row.Substring(1);
            rows.Add(row);
            foreach (var item in items)
            {
                row = "";
                bool badWordDetected = false;
                foreach (var property in cols)
                {
                    string val = property.GetValue(item, null).ToString();
                    badWordDetected = BadWordDetector(val);
                    if (badWordDetected)
                    {
                        BadEntryFound?.Invoke(this,item);
                        break;
                    }
                    row += $",{val }";
                }

                if (badWordDetected == false) 
                {
                    row = row.Substring(1);
                    rows.Add(row);
                }
        
            }
            
            File.WriteAllLines(filePath, rows);
        }

        private bool BadWordDetector(string stringToTest)
        {
            bool output = false;
            string lowercaseTest = stringToTest.ToLower();

            if (lowercaseTest.Contains("darn") || lowercaseTest.Contains("heck"))
            {
                return true;
            }

            return output;
        }
    }
    
}