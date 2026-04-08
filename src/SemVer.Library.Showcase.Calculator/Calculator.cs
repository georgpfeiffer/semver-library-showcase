namespace SemVer.Library.Showcase.Calculator;

/// <summary>
/// A tiny arithmetic helper used by the semver showcase.
/// </summary>
public static class Calculator
{
    /// <summary>
    /// Returns the sum of two numbers.
    /// </summary>
    /// <param name="a">The first addend.</param>
    /// <param name="b">The second addend.</param>
    public static double Add(double a, double b) => a + b;

    /// <summary>
    /// Returns the difference of two numbers.
    /// </summary>
    /// <param name="a">The minuend.</param>
    /// <param name="b">The subtrahend.</param>
    public static double Subtract(double a, double b) => a - b;

    /// <summary>
    /// Returns the product of two numbers.
    /// </summary>
    /// <param name="a">The first factor.</param>
    /// <param name="b">The second factor.</param>
    public static double Multiply(double a, double b) => a * b;

    /// <summary>
    /// Returns the quotient of two numbers.
    /// </summary>
    /// <param name="a">The dividend.</param>
    /// <param name="b">The divisor. Must not be zero.</param>
    /// <exception cref="DivideByZeroException">Thrown when <paramref name="b"/> is zero.</exception>
    public static double Divide(double a, double b)
    {
        if (b == 0)
        {
            throw new DivideByZeroException("Divisor must not be zero.");
        }

        return a / b;
    }
}
