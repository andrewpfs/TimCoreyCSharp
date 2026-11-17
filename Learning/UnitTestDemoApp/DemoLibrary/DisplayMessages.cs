namespace DemoLibrary;

public class DisplayMessages
{
    public string Greeting(string firstName, int hourOfTheDay)
    {
        
        //mocking (use mocking for faking stuff with dependcies)
        
        //dataaccess da = new datacess
        //ad.writetodb("mydata"); 
        
        string output = "";
        
        if (hourOfTheDay < 12)
        {
            output = $"Good morning {firstName}";
        }
        else if (hourOfTheDay < 18)
        {
            output = $"Good afternoon {firstName}";
        }
        else
        {
            output = $"Good evening {firstName}";
        }

        return output;
    }
}