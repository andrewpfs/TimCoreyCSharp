using MathModel;

namespace MathTests.cs;

public class CalculationTests
{
    [Fact]
    public void Add_FiveAndFive_ReturnsTen()
    {
        decimal actual = Calculator.Addition(5, 5);

        Assert.Equal(10, actual);
    }

    [Fact]
    public void Subtract_TenAndFive_ReturnsFive()
    {
        decimal actual = Calculator.Subtraction(10, 5);
        Assert.Equal(5, actual);
    }

    [Fact]
    public void Multiply_FiveAndTwo_ReturnsTen()
    {
        decimal actual = Calculator.Multiplication(5, 2);
        Assert.Equal(10,actual);
    }

    [Fact]
    public void Divide_TenAndTwo_ReturnsFive()
    {
        decimal actual = Calculator.Division(10, 2);
        Assert.Equal(5,actual);
    }

    [Theory]
    [InlineData(1,2,3)]
    [InlineData(200,2,202)]
    [InlineData(300,200,500)]
    [InlineData(13.5,20.1,33.6)]
    [InlineData(0.1,0.2,.3)]


    public void Add_ReturnsSum(
        decimal firstNum,
        decimal secondNum,
        decimal expected)
    {
        decimal actual = Calculator.Addition(firstNum, secondNum);
        Assert.Equal(expected,actual);
    }

}