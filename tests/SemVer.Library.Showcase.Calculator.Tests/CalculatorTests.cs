namespace SemVer.Library.Showcase.Calculator.Tests;

public class CalculatorTests
{
    [Test]
    public void Add_ReturnsSum()
    {
        Assert.That(Calculator.Add(2, 3), Is.EqualTo(5));
    }

    [Test]
    public void Subtract_ReturnsDifference()
    {
        Assert.That(Calculator.Subtract(10, 4), Is.EqualTo(6));
    }

    [Test]
    public void Multiply_ReturnsProduct()
    {
        Assert.That(Calculator.Multiply(6, 7), Is.EqualTo(42));
    }

    [Test]
    public void Divide_ReturnsQuotient()
    {
        Assert.That(Calculator.Divide(20, 5), Is.EqualTo(4));
    }

    [Test]
    public void Divide_ByZero_Throws()
    {
        Assert.Throws<DivideByZeroException>(() => Calculator.Divide(1, 0));
    }
}
