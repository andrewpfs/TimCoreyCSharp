namespace EventDemo
{
    class Program
    {
        public static void Main(string[] args)
        {
            CollegeClassModel history = new CollegeClassModel("History 101", 3);
            CollegeClassModel math = new CollegeClassModel("Calculus 201", 2);

            
            history.EnrollmentFull += CollegeClassOnEnrollmentFull;
            math.EnrollmentFull += CollegeClassOnEnrollmentFull;
            
            history.SignUpStudent("Tim Corey").PrintToConsole();
            history.SignUpStudent("Andrew Ha").PrintToConsole();
            history.SignUpStudent("Sue Sells").PrintToConsole();
            history.SignUpStudent("Mary Jones").PrintToConsole();
            history.SignUpStudent("Joe Smith").PrintToConsole();
            Console.WriteLine();
            math.SignUpStudent("Sue Storm").PrintToConsole();
            math.SignUpStudent("Mary Jones").PrintToConsole();
            math.SignUpStudent("Joe Smith").PrintToConsole();
            
            
            
            Console.ReadLine();
        }

        private static void CollegeClassOnEnrollmentFull(object? sender, string e)
        {

          //  CollegeClassModel model = (CollegeClassModel)sender;
            
            Console.WriteLine();
            Console.WriteLine(e);
           // Console.WriteLine($"{model.CourseTitle}: Full");
            Console.WriteLine();
        }

    }

    public static class ConsoleHelpers
    {
        public static void PrintToConsole(this string message)
        {
            Console.WriteLine(message);
        }
    }
    
    
    public class CollegeClassModel
    {

        public event EventHandler<string> EnrollmentFull;
        
        
        private List<string> enrolledStudents = new List<string>();
        private List<string> waitingList = new List<string>();

        public string CourseTitle { get; private set; }
        public int MaximumStudents { get; private set; } 
        
        public CollegeClassModel(string title, int maximumStudents)
        {
            CourseTitle = title;
            MaximumStudents = maximumStudents;
        }

        public string SignUpStudent(string studentName)
        {
            string output = "";
            if (enrolledStudents.Count < MaximumStudents)
            {
                enrolledStudents.Add(studentName);
                output = $"{studentName} has been enrolled in {CourseTitle}";
                if (enrolledStudents.Count == MaximumStudents)
                {               
                    EnrollmentFull?.Invoke(this, $"{CourseTitle} is now full") ;
                }
            }
            else
            {
                waitingList.Add(studentName);
                output = $"{studentName} has been added to the waitlist in {CourseTitle}";
            }

            return output;
        }
    }
}