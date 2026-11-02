//Capture the information about each guest (assume at least one guest and unknown maxiumum)
// Info to capture first name, lastnmae ,message to host
// once done loop through each guest and print their information
using GuestBookLibrary.Models;

namespace ConsoleUI
{
    class Program
    {
        public static void Main(string[] args)
        {
            List<GuestModel> guests = new List<GuestModel>();

            GetGuestInformation(guests);
            PrintGuestInformation(guests);
        }
        private static void GetGuestInformation(List<GuestModel> guests)
        {
            string moreGuestsComing = "";

            do
            {
                GuestModel guest = new GuestModel();
                guest.FirstName = GetInformationFromConsole("What is your first name? ");
                guest.LastName = GetInformationFromConsole("What is your last name? ");
                guest.MessageToHost = GetInformationFromConsole("What is your message to the host? ");
                moreGuestsComing = GetInformationFromConsole("Are more guests coming (yes/no)? ");

                
                guests.Add(guest);
                Console.Clear();
                
            } while (moreGuestsComing.ToLower() == "yes");
        }

        private static void PrintGuestInformation(List<GuestModel> guests)
        {
            foreach (GuestModel guest in guests)
            {
                Console.WriteLine(guest.GuestInfo);
            }
        }

        private static string GetInformationFromConsole(string message)
        {
            string output = "";
            Console.WriteLine(message);
            output = Console.ReadLine();
            return output;
        }
    }
    
}