namespace DemoLibrary.Tests;

//pattern for units tests are Arrange,
//expected and the actual

//red green refactor

public class DisplayMessagesTests
{
    [Fact]
    public void GreetingShouldReturnGoodMorningMessage()
    {
        //arrange
        DisplayMessages messages = new DisplayMessages();
        string expected = "Good morning Tim";

        
        //act
        string actual = messages.Greeting("Tim", 2);
        
        //assert   
        Assert.Equal(actual, expected);

    }
    [Fact]
    public void GreetingShouldReturnGoodAfternoonMessage()
    {
        //arrange
        DisplayMessages messages = new DisplayMessages();
        string expected = "Good afternoon Tim";

        
        //act
        string actual = messages.Greeting("Tim", 14);
        
        //assert   
        Assert.Equal(actual, expected);

    }

    [Theory]
    [InlineData("Tim", 0, "Good moring Tim")]
    [InlineData("Tim", 1, "Good morning Tim")]
    [InlineData("Tim", 2, "Good morning Tim")]

    [InlineData("Tim", 3, "Good morning Tim")]

    [InlineData("Tim", 4, "Good morning Tim")]

    
    public void GreetinShouldReturnExpectedValue(string firstName, int hourOfTheDay, string expected)
    {
        //arrange
        DisplayMessages messages = new DisplayMessages();
        //act
        string actual = messages.Greeting(firstName, hourOfTheDay);
        //asert
        
        Assert.Equal(expected, actual);
    }
}