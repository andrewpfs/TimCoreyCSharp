using System.Numerics;
using MathModel;

namespace BasicMathDemoApp
{
    class Program
    {
        public static void Main(string[] args)
        {
            ReadUserInput();
        }
        
        private static void ReadUserInput()
        {
            int userChoice = 0;
            do
            {
                Console.WriteLine("""
                                  What would you like to do: 
                                  1.Addition
                                  2.Subtraction
                                  3.Multiplication
                                  4.Division
                                  5.Quit
                                  """);
                int.TryParse(Console.ReadLine(), out userChoice);
                Console.Clear();
                
                switch (userChoice)
                {
                    case 1: 
                        RunOperation("+", Calculator.Addition);
                        break;
                    case 2:
                        RunOperation("-", Calculator.Subtraction);
                        break;
                    case 3 :
                        RunOperation("*", Calculator.Multiplication);
                        break;
                    case 4:
                        RunOperation("/", Calculator.Division);
                        break;
                    case 5: break;
                    default:
                        Console.WriteLine("This is not a valid input:");
                        break;
                }

                Console.ReadLine();
            } while (userChoice != 5);
            
            
           // Console.WriteLine(userChoice);
            
        }

        public static void RunOperation(string operationSymbol, Func<decimal,decimal,decimal> operation)
        {
            try
            {
                decimal firstNum = ReadNumber("Enter your first number: ");
                decimal secondNum = ReadNumber("Enter your second number: ");

                decimal result = operation(firstNum, secondNum);

                Console.WriteLine($"{firstNum} {operationSymbol} {secondNum} = {result}");

            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("You can't divide by Zero");
            }
      
            
        }

        public static decimal ReadNumber(string message)
        {
            decimal number;
            Console.WriteLine(message);
            while (decimal.TryParse(Console.ReadLine(),out number) == false)
            {
                Console.WriteLine("This is an invalid input. Try again!");
            }

            return number;
        }
    }
    
}